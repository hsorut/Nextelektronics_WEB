# Next Elektronik canlıya alma

Web sitesi ve Windows uygulaması ayrı paketlerdir. Web, müşteri başvurularını ve takip bilgilerini tutar. Windows uygulaması, yetkili eşitleme üzerinden başvuruları alır ve ilgili servis durumlarını siteye gönderir.

## Paketler

- [Web yayın paketi](next-elektronics-web/Yayin/NextElektronics-Web-1.1.0.zip)
- [Windows 10/11 x64 kurulum paketi](teknik-servis-yonetimi/Kurulum/TeknikServis-Kurulum-1.1.0.exe)
- [Yerel önizleme betiği](Yerel-Onizleme.ps1)

## 1. Web sitesini yayımlayın

Web arşivini ASP.NET Core 10 çalışma zamanı bulunan sunucuya çıkarın. Uygulamayı arşivden çıkan dosyaların bulunduğu klasörden `dotnet TeknikServis.Web.dll` komutuyla başlatın. Üretim sürecini barındırma sağlayıcısının servis yöneticisiyle çalıştırın.

| Ortam ayarı | Canlı değer |
| --- | --- |
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `AllowedHosts` | Sitenin alan adı. Birden fazla alan adı kullanılıyorsa `;` ile ayırın. |
| `ServicePortal__DataDirectory` | Kalıcı, özel, yazılabilir dizinin mutlak yolu. Klasör için yalnızca web hizmet hesabına ve yedek yöneticisine erişim verin. |
| `ServicePortal__BridgeKey` | Windows uygulamasıyla paylaşılacak rastgele anahtar. 32 rastgele baytın 64 haneli hex gösterimini kullanabilirsiniz. |
| `ServicePortal__BehindLocalProxy` | HTTPS’i aynı sunucudaki `127.0.0.1` ters vekili sonlandırıyorsa `true`. |
| `Site__BusinessName`, `Site__City` | Pakette Next Elektronik ve Tokat Merkez olarak ayarlı. |
| `Site__ContactName`, `Site__Phone`, `Site__WhatsApp`, `Site__Email`, `Site__Address`, `Site__Hours`, `Site__SocialUrl` | İşletmenin yayımlanmasını onayladığı iletişim ve teslim bilgileri. |
| `Site__MapUrl` ve `Site__MapEmbedUrl` | İletişim ve başvuru sayfalarındaki Google Haritalar yol tarifi ve gömülü harita adresleri. Pakette verilen servis adresiyle ayarlı. |
| `Site__DhlCargoNumber` | DHL şubesine cihaz gönderirken verilen işletme kodu. DHL seçilen başvurunun onayında ve kişisel takibinde gösterilir. |
| `Site__PrivacyNoticeUrl` | İşletmenin onayladığı aydınlatma metninin HTTPS adresi. Başvuru formunda bağlantı olarak görünür. |

Alan adını ve TLS sertifikasını bağlayın. Aynı sunucuda ters vekil kullanıyorsanız Kestrel'i `--urls http://127.0.0.1:5186` ile başlatın. Vekil istemci adresini ve gerçek protokolü `X-Forwarded-For` ve `X-Forwarded-Proto` başlıklarıyla iletmeli, özgün `Host` değerini korumalıdır. [Microsoft Learn ters vekil yapılandırması](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/proxy-load-balancer?view=aspnetcore-10.0)

SQLite ve `form-keys` klasörünü birlikte koruyun. Önceki web verisi taşınacaksa servis kapalıyken tutarlı bir veri kopyası alın ve yeni uygulamayı bu kopyayla başlatın. Böylece başvurular ve kişisel takip bağlantıları korunur. Yedek ve saklama takvimini işletme belirler.

## 2. Windows uygulamasını güncelleyin

1. Servis uygulamasından yedek alın ve uygulamayı kapatın.
2. `TeknikServis-Kurulum-1.1.0.exe` dosyasını mevcut Windows kullanıcısıyla çalıştırın. Kurucu aynı uygulama kimliğini kullanır. İlk açılışta yazılım gerekiyorsa şemayı yükseltir ve önceki veritabanı kopyasını `%LOCALAPPDATA%\TeknikServis\Rollback` altında saklar.
3. Windows uygulamasını çalıştıran kullanıcı için `TEKNIKSERVIS_WEB_URL` ve `TEKNIKSERVIS_WEB_KEY` ayarlarını tanımlayın. URL sitenin HTTPS kök adresidir. Anahtar web sunucusunda tanımlanan değerle aynıdır. Uygulama açılırken bu ayarları okur.

Windows PowerShell örneği

```powershell
$siteAddress = Read-Host 'Sitenin HTTPS kök adresi'
$secureKey = Read-Host 'Sunucudaki eşitleme anahtarı' -AsSecureString
$plainKey = [Net.NetworkCredential]::new('', $secureKey).Password
[Environment]::SetEnvironmentVariable('TEKNIKSERVIS_WEB_URL', $siteAddress.Trim(), 'User')
[Environment]::SetEnvironmentVariable('TEKNIKSERVIS_WEB_KEY', $plainKey.Trim(), 'User')
Remove-Variable plainKey, secureKey
```

Windows oturumunu yeniden açtıktan sonra uygulamayı Başlat menüsünden çalıştırın. Bağlantı etkin olduğunda uygulama açılışta eşitler. **Servisler → Web Başvuruları → Eşitle ve yenile** üzerinden elle de eşitleyebilirsiniz.

## 3. Canlı bağlantıyı doğrulayın

1. Sitenin HTTPS bağlantısını, telefon ve WhatsApp düğmelerini, Google Haritalar konumunu ve formdaki aydınlatma bağlantısını kontrol edin.
2. DHL seçerek sentetik bir başvuru oluşturun. Gönderim kodunun onayda ve kişisel takipte göründüğünü doğrulayın. Başka bir firma seçerek elle girilen firma ve gönderi takip numarasını kontrol edin.
3. Windows uygulamasında **Yeni Servis → Web Başvurusundan Doldur** üzerinden aynı başvuruyu açın. Cihaz kabulü, kargo bilgileri ve son durumun kişisel bağlantıya yansıdığını doğrulayın.
4. Geliş ve dönüş kargosu ile başarısız bağlantıdan sonra yeniden eşitlemeyi kontrol edin. Kurum içi not, adres ve kimlik bilgilerinin kişisel takipte görünmediğini doğrulayın.

## Yerel doğrulama sonucu

82 masaüstü testi geçti. 1.1.0 paketinin eşitleme bileşenleriyle web başvurusu, fiziksel kabul, teklif, geliş kargosu, dönüş kargosu, iade, yeniden gönderim ve teslim teyidi sınandı. Önceki masaüstü şeması güncellendi ve sentetik müşteri kaydı ile güncelleme öncesi veritabanı kopyası korundu. WPF ekranında web başvurusuyla kabul formunun dolduğu ve ekip tarafından düzeltilen kargo bilgisinin korunduğu doğrulandı.

Windows test hesabı Başlat menüsü kısayolu ve kaldırma kaydı yazımını engelledi. Bu adımların standart işletme kullanıcısında kontrolü canlı kurulumun parçasıdır.

## Yerel deneme

Ana uygulamayı kapatın ve kök klasörde aşağıdaki komutu çalıştırın. Komuttaki çalıştırma izni yalnızca başlatılan PowerShell oturumu için geçerlidir.

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\Yerel-Onizleme.ps1
```

Web önizlemesi `http://127.0.0.1:5190` adresinde açılır. Betik her çalıştırmada iki tarafa aynı geçici anahtarı verir ve örnek veritabanlarını geçici dizinde tutar. Örnek başvuruyu açtıktan sonra Windows tarafında **Eşitle ve yenile** düğmesini kullanın.
