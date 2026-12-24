[CmdletBinding()]
param(
    [ValidateRange(1024, 65535)][int]$Port = 5190,
    [switch]$WebOnly,
    [switch]$SkipBuild
)

$ErrorActionPreference = 'Stop'
$webProject = Join-Path $PSScriptRoot 'next-elektronics-web'
$desktopProject = Join-Path $PSScriptRoot 'teknik-servis-yonetimi\Kaynak\TeknikServis.Desktop'
$webDll = Join-Path $webProject 'bin\Release\net10.0\TeknikServis.Web.dll'
$desktopExe = Join-Path $desktopProject 'bin\Release\net10.0-windows10.0.19041.0\win-x64\TeknikServis.exe'
$dotnet = (Get-Command dotnet -CommandType Application -ErrorAction Stop).Source

if (-not $SkipBuild) {
    $projects = @((Join-Path $webProject 'TeknikServis.Web.csproj'))
    if (-not $WebOnly) { $projects += Join-Path $desktopProject 'TeknikServis.Desktop.csproj' }
    foreach ($project in $projects) {
        Push-Location (Split-Path -Parent $project)
        try {
            & $dotnet build $project -c Release --nologo
            if ($LASTEXITCODE -ne 0) { throw "Önizleme derlenemedi. $project" }
        } finally {
            Pop-Location
        }
    }
}

if (-not (Test-Path -LiteralPath $webDll) -or (-not $WebOnly -and -not (Test-Path -LiteralPath $desktopExe))) {
    throw 'Önizleme dosyaları bulunamadı. Betiği -SkipBuild olmadan çalıştırın.'
}

$previewRoot = Join-Path ([IO.Path]::GetTempPath()) 'NextElektronics-Birlikte-Onizleme'
$address = "http://127.0.0.1:$Port"
$keyBytes = [byte[]]::new(32)
$generator = [Security.Cryptography.RandomNumberGenerator]::Create()
try { $generator.GetBytes($keyBytes) } finally { $generator.Dispose() }
$key = [BitConverter]::ToString($keyBytes).Replace('-', '')
$settings = @{
    ASPNETCORE_ENVIRONMENT = 'Production'
    DOTNET_ENVIRONMENT = 'Production'
    AllowedHosts = '127.0.0.1'
    ServicePortal__BehindLocalProxy = 'false'
    ServicePortal__DataDirectory = Join-Path $previewRoot 'Web'
    ServicePortal__BridgeKey = $key
    TEKNIKSERVIS_ROOT = Join-Path $previewRoot 'Masaustu'
    TEKNIKSERVIS_WEB_URL = $address
    TEKNIKSERVIS_WEB_KEY = $key
}

$previous = @{}
$server = $null
try {
    foreach ($name in $settings.Keys) {
        $previous[$name] = [Environment]::GetEnvironmentVariable($name, 'Process')
        [Environment]::SetEnvironmentVariable($name, $settings[$name], 'Process')
    }

    $server = Start-Process -FilePath $dotnet -ArgumentList ('"{0}" --urls {1}' -f $webDll, $address) `
        -WorkingDirectory $webProject -WindowStyle Hidden -PassThru
    $ready = $false
    for ($attempt = 0; $attempt -lt 30 -and -not $server.HasExited; $attempt++) {
        try {
            $result = Invoke-WebRequest -UseBasicParsing -Uri "$address/api/entegrasyon/v1/basvurular?after=0" `
                -Headers @{ Authorization = "Bearer $key" } -TimeoutSec 2
            $ready = $result.StatusCode -eq 200
            if ($ready) { break }
        } catch {
            Start-Sleep -Milliseconds 280
        }
    }
    if (-not $ready -or $server.HasExited) { throw "Eşitleme önizlemesi açılamadı. $Port bağlantı noktasını kontrol edin." }

    Write-Host "Web önizleme $address"
    Write-Host "Örnek veri klasörü $previewRoot"
    if ($WebOnly) {
        $server.WaitForExit()
    } else {
        $app = Start-Process -FilePath $desktopExe -WorkingDirectory (Split-Path -Parent $desktopExe) -PassThru
        $app.WaitForExit()
    }
} finally {
    if ($server -and -not $server.HasExited) { Stop-Process -InputObject $server }
    foreach ($name in $previous.Keys) {
        [Environment]::SetEnvironmentVariable($name, $previous[$name], 'Process')
    }
}
