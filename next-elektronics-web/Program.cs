using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TeknikServis.Core.Application.Web;
using TeknikServis.Core.Common;
using TeknikServis.Web;

var builder = WebApplication.CreateBuilder(args);
const string bridgePath = "/api/entegrasyon/v1";
var bridgeKey = builder.Configuration["ServicePortal:BridgeKey"]?.Trim();
var expectedBridgeHash = bridgeKey is { Length: >= 32 } && bridgeKey.All(c => c is >= '!' and <= '~')
    ? SHA256.HashData(Encoding.UTF8.GetBytes(bridgeKey)) : null;
var behindLocalProxy = builder.Configuration.GetValue<bool>("ServicePortal:BehindLocalProxy");
if (behindLocalProxy)
{
    builder.Services.Configure<ForwardedHeadersOptions>(options =>
    {
        options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
        options.ForwardLimit = 1;
        options.KnownIPNetworks.Clear();
        options.KnownProxies.Clear();
        options.KnownProxies.Add(IPAddress.Loopback);
    });
}

var dataRoot = Path.GetFullPath(builder.Configuration["ServicePortal:DataDirectory"]
    ?? Path.Combine(builder.Environment.ContentRootPath, "App_Data"));
var webRoot = Path.GetFullPath(builder.Environment.WebRootPath
    ?? Path.Combine(builder.Environment.ContentRootPath, "wwwroot"));
var relativePath = Path.GetRelativePath(webRoot, dataRoot);
if (!Path.IsPathRooted(relativePath) && relativePath != ".."
    && !relativePath.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal))
    throw new InvalidOperationException("Başvuru veritabanı wwwroot dışında tutulmalıdır.");
Directory.CreateDirectory(dataRoot);
var dbConnection = new SqliteConnectionStringBuilder
{
    DataSource = Path.Combine(dataRoot, "basvurular.sqlite3"),
    DefaultTimeout = 15,
}.ToString();

builder.Services.AddDbContext<PortalDb>(o => o.UseSqlite(dbConnection));
builder.Services.AddScoped<TicketStore>();
builder.Services.AddRazorPages();
builder.Services.AddDataProtection()
    .SetApplicationName("TeknikServis.Web")
    .PersistKeysToFileSystem(Directory.CreateDirectory(Path.Combine(dataRoot, "form-keys")));
builder.Services.Configure<SiteInfo>(builder.Configuration.GetSection("Site"));
var requestLimit = WebSubmission.MaxPhotoBytes + 64 * 1024;
builder.WebHost.ConfigureKestrel(o => o.Limits.MaxRequestBodySize = requestLimit);
builder.Services.Configure<FormOptions>(o =>
{
    o.MultipartBodyLengthLimit = requestLimit;
    o.ValueCountLimit = 32;
    o.ValueLengthLimit = 4096;
});
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.OnRejected = async (ctx, ct) =>
        await ctx.HttpContext.Response.WriteAsync("Çok sayıda istek alındı. Bir dakika sonra yeniden deneyin.", ct);
    o.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(http =>
    {
        var path = http.Request.Path.Value?.TrimEnd('/').ToLowerInvariant();
        if (!HttpMethods.IsPost(http.Request.Method) || path is not ("/servis-basvurusu" or "/servis-takibi"))
            return RateLimitPartition.GetNoLimiter("diğer");
        var partition = $"{path}/{http.Connection.RemoteIpAddress}";
        return RateLimitPartition.GetFixedWindowLimiter(partition, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = path == "/servis-basvurusu" ? 16 : 45,
            Window = TimeSpan.FromMinutes(1),
        });
    });
});

var app = builder.Build();
await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PortalDb>();
    await db.InitializeAsync();
}

if (behindLocalProxy)
    app.UseForwardedHeaders();

app.UseExceptionHandler("/hata");
app.Use(async (context, next) =>
{
    var headers = context.Response.Headers;
    headers["X-Content-Type-Options"] = "nosniff";
    headers["Referrer-Policy"] = "no-referrer";
    var path = context.Request.Path;
    const string contentPolicy = "default-src 'self'; img-src 'self' data:; base-uri 'self'; form-action 'self'; frame-ancestors 'none'; object-src 'none'";
    headers["Content-Security-Policy"] = path.StartsWithSegments("/iletisim") || path.StartsWithSegments("/servis-basvurusu")
        ? contentPolicy + "; frame-src https://www.google.com"
        : contentPolicy;
    if (path.StartsWithSegments("/servis-basvurusu") || path.StartsWithSegments("/servis-takibi") ||
        path.StartsWithSegments("/api"))
    {
        headers.CacheControl = "no-cache, no-store";
        headers.Pragma = "no-cache";
        headers["X-Robots-Tag"] = "noindex, nofollow";
    }
    if (path.StartsWithSegments(bridgePath) && !IsBridgeAuthorized(context.Request, expectedBridgeHash))
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return;
    }
    await next();
});
app.UseStaticFiles();
app.UseRouting();
app.UseRateLimiter();
app.MapRazorPages();

var bridge = app.MapGroup(bridgePath);
bridge.MapGet("/basvurular", async (long? after, TicketStore store, CancellationToken ct) =>
    Results.Ok(await store.GetBatchAsync(Math.Max(0, after ?? 0), ct)));
bridge.MapPost("/kargo-guncellemeleri", async (List<WebCargoVersion> versions, TicketStore store, CancellationToken ct) =>
{
    if (versions.Count > WebCargoVersion.BatchSize || versions.Any(x => x is null || x.Id == Guid.Empty || x.Version < 0)
        || versions.Select(x => x.Id).Distinct().Count() != versions.Count)
        return Results.BadRequest();
    return Results.Ok(await store.ReadCargoChangesAsync(versions, ct));
});
bridge.MapPut("/basvurular/{id:guid}/durum", async (Guid id, WebStatusUpdate update, TicketStore store, CancellationToken ct) =>
{
    if (!Enum.IsDefined(update.Stage) || update.UpdatedUtc == default ||
        (update.Revision == 0 ? update.Stage != WebServiceStage.WaitingForDevice
            : update.Revision < 0 || update.Stage <= WebServiceStage.WaitingForDevice) ||
        (update.Shipments is { } cargo && (update.Revision == 0
            || !IsShipmentValid(cargo.Incoming) || !IsShipmentValid(cargo.Outgoing))))
        return Results.BadRequest();
    return await store.UpdateStatusAsync(id, update, ct) ? Results.NoContent() : Results.NotFound();
});

await app.RunAsync();

static bool IsBridgeAuthorized(HttpRequest request, byte[]? expectedHash)
{
    var authorization = request.Headers.Authorization.ToString();
    return expectedHash is not null && authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)
        && CryptographicOperations.FixedTimeEquals(expectedHash,
            SHA256.HashData(Encoding.UTF8.GetBytes(authorization[7..])));
}

static bool IsShipmentValid(WebShipment? shipment)
    => shipment is null || (shipment.Carrier is { Length: > 0 and <= Limits.Carrier }
        && shipment.TrackingNumber is null or { Length: > 0 and <= Limits.Tracking });
