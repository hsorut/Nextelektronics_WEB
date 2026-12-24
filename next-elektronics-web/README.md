# Next Elektronik web sitesi

Tokat Merkez’de DJI drone ve robot süpürge servisi için bağımsız ASP.NET Core 10 Razor Pages projesi. Kurumsal sayfalar, üyelik gerektirmeyen başvuru, kişisel servis takibi ve Windows uygulaması için eşitleme uçları bu klasördedir. Web projesinin masaüstü projelerine derleme bağımlılığı yoktur.

## Yerel önizleme

Bu klasörde PowerShell ile çalıştırın. .NET 10 veya üzeri SDK ve ASP.NET Core 10 çalışma zamanı gerekir.

```powershell
$env:ServicePortal__DataDirectory = Join-Path $env:TEMP 'NextElektronics-Onizleme\Web'
dotnet run --project .\TeknikServis.Web.csproj -- --urls http://127.0.0.1:5186
```

[Ana sayfa](http://127.0.0.1:5186) · [Servis başvurusu](http://127.0.0.1:5186/servis-basvurusu) · [Servis takibi](http://127.0.0.1:5186/servis-takibi)

`ServicePortal__DataDirectory` boş bırakıldığında SQLite ve form anahtarları proje kökündeki `App_Data` dizinine yazılır. Web sunucusuna taşırken bu dizin için kalıcı ve özel bir konum kullanın. `wwwroot` yalnızca CSS, JavaScript ve kamuya açık görselleri içerir.

## Windows uygulaması ile eşitleme

Web sitesinin API yolu `/api/entegrasyon/v1` altında çalışır. Site tarafındaki `ServicePortal__BridgeKey` ve Windows uygulamasının `TEKNIKSERVIS_WEB_KEY` ayarı aynı rastgele değeri taşımalıdır. Anahtar en az 32 yazdırılabilir ASCII karakterden oluşur. `TEKNIKSERVIS_WEB_URL` sitenin kök adresidir. HTTPS ya da yerel test için loopback HTTP kullanılır. `TEKNIKSERVIS_ROOT` ile masaüstü denemeleri için ayrı bir veri kökü seçilebilir.

`teknik-servis-yonetimi` klasöründeki 1.1.0 Windows sürümü bu web API’siyle eşitlenir. Bağlantı etkin olana kadar başvurular web veritabanında bekler. **Yeni Servis → Web Başvurusundan Doldur** üzerinden fiziksel kabul yapılır. İki uygulamayı sentetik verilerle çalıştırmak için [ortak önizleme betiğini](../Yerel-Onizleme.ps1) kullanın.

## İşletme bilgileri

`appsettings.json` dosyasında **Next Elektronik** adı, Tokat Merkez servis adresi, telefon, WhatsApp ve Google Haritalar bağlantıları yer alır. `Site` bölümündeki değerler aynı adla başlayan ortam ayarlarıyla güncellenebilir. `Site__DhlCargoNumber`, DHL şubesinde kullanılacak işletme gönderim kodudur. DHL seçilen başvurunun onayında ve kişisel takibinde gösterilir. Başka firma adı ve müşteriye verilen takip numarası formdan girilir.

`Site__PrivacyNoticeUrl` ile onaylanan aydınlatma metninin HTTPS adresi başvuru formuna eklenebilir. Yayın paketi ve ortam ayarları [canlıya alma rehberinde](../Canliya-Alma.md) yer alır.

## Doğrulama

```powershell
dotnet build .\TeknikServis.Web.csproj -c Release
```

Yerel doğrulama sentetik kayıtlarla yapıldı. Başvuru ve takip, yetkili API üzerinden Windows eşitleme bileşeni, fiziksel kabul, geliş kargosu, dönüş kargosu, kargo iadesi, yeni gönderim ve teslim teyidi ayrı SQLite veritabanlarıyla sınandı. Eski web verisinde mevcut başvuru ve takip bağlantısının korunduğu doğrulandı. Edge’de ana sayfa 1440, 768, 390 ve 320 pikselde yatay taşma olmadan çalıştı. Dar ekranda hizmet, başvuru ve takip ekranları da denetlendi.
