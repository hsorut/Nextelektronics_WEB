# Next Elektronik · Teknik Servis Yönetimi 2.0
## Ürün gereksinimleri ve uygulama sözleşmesi

**PRD 1.0 • 17 Aralık 2026 • Windows istemcisi + merkezi sunucu • İlk pilot Next Elektronik**

Bu belge yazılım geliştirme araçlarına tek başına verilebilir. Kod, çalışan ürün, yayın onayı veya test sonucu değildir. Bölüm 0 kararların yetkisini belirler. Bölüm 10 teslim sırasını ve durma koşullarını belirler.

## 0. Karar kaydı

| Kimlik | Bağlayıcı ürün sahibi kararı |
|---|---|
|K01|Windows programı merkezi sunucuya bağlanır. Tarayıcı paneli veya mobil uygulama ana ürün olarak ikame edilemez.|
|K02|İlk işletme Next Elektronik. Sonra aynı altyapıda ayrı hesap, marka ve veri alanlarına sahip işletmeler.|
|K03|Elden kabulde tek ekran ve dört temel alan. Telefon, ad, cihaz, şikâyet. Webden eksiksiz ve çakışmasız başvuru tek eylemle fiziksel kabule dönüşür.|
|K04|Stok girişinde adet görünür ve doğrudan girilebilir. Günlük iş akışları ilk kez kullanan personel için anlaşılır olmalı.|
|K05|Hazır web sitesini koru. Şimdiki kapsam uygulamanın yeniden tasarımı ve mevcut siteye uyum. Bu PRD hazırlanırken geliştirme, veri taşıma veya yayın yapılmaz.|

**Önerilen tasarım kararları** — K01–K05 dışındaki tüm ayrıntılar ürün tasarımı önerisidir. Bu metinle geliştirme istendiğinde aşağıdaki seçimleri sabit uygula. Ürün sahibinin değiştirdiği kararı sürüm kaydına işle. Bağlantısız yazma, maliyet politikası, ücretli işte onay, personel yetkileri ve veri taşıma sonuçları pilot öncesi ayrıca doğrulanır. Fiyat, vergi, saklama süresi, alan adı, sağlayıcı, gerçek anahtarlar ve müşteri verileri burada belirlenmedi. Bunlara değer uydurma. Eksik operasyon bilgisi yalnız ilgili canlı işlemi engeller.

### AI-01 · Uygulayıcıya ilk talimat
1. Bu belgenin tamamını ve erişilebilen proje kaynaklarını oku. İlk çıktıda gereksinim → ekran → sunucu komutu → veri → test eşlemesi ve kaynak farklarını ver. Bir özelliğin mevcut olduğunu çalıştırmadan doğrulanmış sayma.
2. Mevcut 1.1.0 ürününü ve portalı yerinde değiştirme. Yeni çözümü TeknikServisV2 altında, ayrı test verisi ve ayrı veritabanı ile oluştur. Eski koddan doğrulanmış iş kurallarını taşı. Ekran düzenini ve yerel veritabanı bağımlılığını kopyalama.
3. Öncelik sırası ürün sahibinin son açık kararı, K01–K05, çalışan v1 portal sözleşmesi, bu belgenin ayrıntılı kuralları, eski kılavuz. Dış sözleşmeyi bozan çelişkide uygulamayı o noktada durdur, iki kuralı ve gereken kararı açıkça yaz. Diğer bağımsız işleri sürdür.
4. Tanımlanmamış yeni durum, alan zorunluluğu, modül, veri paylaşımı, ücret veya dış servis ekleme. Test verisini yalnız test ortamında kullan. Aktif görünen sahte düğme, bellek içi üretim verisi, başarı taklidi yasak.
5. Her aşamada değişen dosyalar, çalıştırılan komutlar, geçen/kalan testler ve kapsam dışı kalanları raporla. Gerçek test sonucu olmadan “tamamlandı”, “güvenli” veya “kusursuz” yazma.

## 1. Problem, hedef ve ürün sınırı

1.1.0 incelemesi — Masaüstü WPF ve yerel veri kullanıyor. Yeni servis zaten tek sayfa olsa da müşteri, tür, marka, model, fiziksel durum, aksesuarlar, kargo ve diğer kararlar aynı anda dikkat istiyor. Stok kartında “Adet” bulunmuyor. Kullanıcı önce kart açıp sonra “Satın alma” veya “Sayım farkı” arıyor. Bu tespit kaynak ve kılavuz incelemesine dayanır. Kurulu bilgisayardaki olası ayrı bir görüntüleme hatası henüz yeniden üretilmedi.

**V2 sonucu** — Tezgahtaki kişi cihazı kaydeder, teknisyen kendi kuyruğunda görür, kasadaki kişi doğru bakiyeyi tahsil eder. Webden gelen müşteri aynı takip adresini kullanır. Personel aktarma dosyası veya elle eşitleme düğmesi aramaz.

| Başarı ölçümü | Pilot kabul hedefi |
|---|---|
|Yeni kişi ve bilinen cihaz, elden|Ana sayfadan başarı mesajına medyan ≤30 sn, tek form, 4 zorunlu giriş, 1 kayıt eylemi|
|Web kabul|Başvuru satırından 1 eylem, tekrar yazılan alan 0, üretilen servis 1|
|Mevcut ürüne adet ekleme|Stok satırından medyan ≤15 sn, ikinci pencere 0|
|Yeni ürün ve ilk adet|Medyan ≤30 sn, tek kayıt işlemi|
|Öğrenilebilirlik|Ürünü daha önce kullanmamış 5 kişiden en az 4’ü dört görevin tamamını yardım almadan yapar. Kritik kasa, stok veya müşteri eşleme hatası 0.|
|Canlı görünüm|Normal test yükünde sunucu kaydından başka açık istemciye p95 ≤2 sn. Sağlıklı portalda başvuru ve durum aktarımı p95 ≤15 sn.|

Testte aynı yazılı senaryo, sağlıklı ağ, hazır test verisi, açık oturum kullan. Süreler hedef, ölçülmüş sonuç değildir. Her başarısız görevde ilk takılma adımını kaydet, düzelt, yeni kullanıcıyla tekrarla.

**Kapsam** — Servis, müşteri ve cihaz geçmişi, stok, satın alma, satış, kasa, iade, kargo, belgeler, raporlar, personel, roller, işletme ayrımı, yedekleme, geri yükleme, geçiş ve v1 bağlantısı. İlk sürümde her işletmede bir şube ve tek depo. Para birimi TRY. Uygulama kullanıcı dili Türkçe.

**Kapsam dışı** — Mobil uygulama, çevrimdışı işlem kuyruğu, e-fatura, banka/POS tahsilat entegrasyonu, otomatik WhatsApp/SMS, kargo firmasına otomatik kayıt, online ödeme, otomatik abonelik faturalama, çoklu depo, tam muhasebe, web sitesi tasarım değişikliği. Bu işlemler için boş menü ekleme.

## 2. Windows deneyimi

### UX-01 · Ana sayfa
- Windows 10/11 x64. Sol menü sırasıyla Bugün, Servisler, Stok, Satış, Kasa. Altta Ayarlar ve kullanıcı. Müşteriler Servisler içinde sekme, raporlar Kasa içinde. Roller erişemediği menüyü görmez.
- Üst şerit işletme logosu/adı, “Telefon, servis no veya cihaz ara” ve bağlantı durumu. Ctrl+K aramaya gider. Ctrl+Shift+N servis ekler. Escape değişiklik yoksa kapatır, varsa “Düzenlemeye dön / Vazgeç” sorar. Enter açılan öneriyi seçer, ödeme veya teslimi otomatik kaydetmez.
- En üstte görünür “+ Servis ekle”, yanında “Stok ekle”. Altında sayılı iş listeleri Webden gelenler, İşlem bekleyenler, Teslime hazır. Sayaç tıklanınca aynı filtreli sonuç açılır. Teknisyende Webden gelenler yerine Bana atananlar. Yöneticiye Günlük kasa özeti ayrı bağlantı. İlk açılışta grafik, eğitim penceresi veya yapılandırma formu gösterme.
- İşlem bekleyenler = teslim alınmış ve incelemede olan kayıtlar. Kapalı kayıtlar varsayılan listede görünmez. Açık kayıtlar en uzun süredir değişmeyen üstte, eşitlikte servis no. Web listesi geliş zamanı artan. Arama 300 ms gecikmeli, ilk 25 sonuç, sonraki sayfa imleçle. Geri dönünce filtre, kaydırma ve satır korunur.
- Örnek ana ekran sırası “Servis ekle → Webden gelenler (3) → Deniz Ö. · DJI Mini 4 Pro · Gimbal titriyor → Cihazı teslim aldım”. Bu metin test senaryosudur, gerçek ekranda sahte kayıt bulunmaz.

### UX-02 · Görsel ve davranış kuralları
Segoe UI, ana yazı 15 DIP, başlık 24, alan yüksekliği en az 40, 8 DIP aralık sistemi, sayfa kenarı 24. Açık zemin #F5F7FA, beyaz yüzey, ana metin #172536, ana düğme #1453A6, hata #A51F28. Renk tek başına anlam taşımaz. Etiketler giriş üzerinde kalıcı. Odak belirgin, sekme sırası görsel sırayla aynı. Denetimlerin erişilebilir adları olmalı. Logo taşarsa orantılı küçült. Marka rengi kontrastı bozarsa varsayılana dön.

1280×720 ve 1366×768 %100, 1920×1080 %125 ve %150, 1366×768 %150 ölçekle test et. 1050 DIP altında menü daralır, 780 altında tek sütun. Pencere kullanılabilir ekranı aşmaz. Gerekirse içerik dikey kayar, ana eylem sabit, yatay form kaydırması yok. Alanlar ve özellikle Adet hiçbir ölçekte kesilmez. Basit işlemlerde iç içe pencere yok.

| Durum | Arayüz |
|---|---|
|Boş|“Henüz servis yok” ve yetkiliyse “İlk servisi ekle”. Filtre sonucu boşsa “Filtreyi temizle”.|
|Yükleniyor|Liste iskeleti veya “Kaydediliyor…”. Aynı eylem çalışırken ikinci çağrı yok.|
|Geçersiz|Hata ilgili alanın altında. İlk hataya odaklan. Girilen veriyi koru.|
|Bağlantı yok|“Sunucuya ulaşılamıyor. Değişiklikler kaydedilmedi.” Son görülen zamanı göster, yazmayı kapat. Yanıtı kaybolan işlemlerde ayrı belirsiz durum kullan.|
|Yanıt kaybı|“Kaydın sonucu kontrol ediliyor.” Aynı işlem kimliğiyle sonucu sorgula, yeni kayıt oluşturma.|
|Çakışma|“Bu kayıt başka bir çalışan tarafından güncellendi.” Güncel değer ve kullanıcının değeri yan yana. Otomatik ezme yok.|
|Başarı|Numara veya yeni bakiye görünür. Yeni kayıt bağlantısı. Ekranı aniden kapatma.|

## 3. Servis kabulü ve onarım

### SR-01 · Tezgâhta yeni servis
“Servis ekle” tek sayfa açar. İlk odak telefon. Menüden müşteri oluşturma, ayrı cihaz kartı, stok seçimi, ücret, teklif, teknisyen atama veya ikinci özet ekranı zorunlu değildir.

| Sıra | Kontrol | Kural |
|---|---|---|
|1|Telefon *|tel klavyesi, en çok 40 karakter. 7–15 ASCII rakam, boşluk, tire, parantez ve yalnız başta +. Görünen biçimi koru. Aramada ayraçları kaldır. Türkiye için 0+10 hane, +90+10 hane ve 10 haneli ulusal numaraları aynı arama anahtarına getir. Uluslararası + ile başlayan diğerlerini ülke koduyla koru.|
|2|Ad soyad / kurum *|1–120. Telefon eşleşirse kartı seçince dolar. “Başka müşteri” her zaman görünür. Telefon tekil değildir.|
|3|Cihaz *|Tek arama alanı. “mini 4” yazınca katalogdan “DJI Mini 4 Pro” seçilir. Seçim tür, marka, modeli doldurur. Serbest girişte 1–160 karakterlik etiketi koru, “Sınıflandırılmadı” olarak işaretle. Tahminle marka yazma. “Model bilinmiyor” açık seçenek.|
|4|Şikâyet *|1–2000 karakter, çok satır. Örnek yer tutucu “Gimbal açılışta titriyor”. Örnek metin veri sayılmaz.|

Altında “Elden teslim” seçili, “Kargo” seçilirse firma (1–80) ve takip no (1–100) açılır. Numara yoksa “Takip numarası yok” ve kısa neden. Webden eksik geldiyse fiziksel kabulde sadece eksik kısmı sor. “Ayrıntı ekle” kapalıdır. Açılınca seri numarası, IMEI, aksesuarlar, fiziksel durum, fotoğraf, e-posta, teknisyen ve iç not görünür. Boş aksesuar/hasar “Kaydedilmedi”dir. “Yok” veya “Hasar gözlenmedi” yalnız açık seçimle oluşur. Aksesuar adı 1–100, adedi 1–9999. Seri no 1–100, IMEI girilirse 15 rakam. E-posta en çok 254. Fotoğraf JPEG/PNG, adet üst sınırı 20, her biri en çok 15 MiB. Web fotoğrafı bu kotaya dahildir.

Birincil eylem **Servisi kaydet**. Çift basmayı kilitle. Sunucu müşteri, cihaz, servis, ilk olay ve numarayı tek işlemde oluşturur. Başarı ekranı “SRV-2026-000001 kaydedildi” ve “Fiş yazdır”, “Servisi aç”, “Yeni kayıt”. Yazdırma zorunlu değildir. Formu sadece kesin başarıdan sonra temizle.

**Koşullu kararlar**
- Aynı telefonda birden fazla kişi varsa adlarla seçim veya yeni kişi. Bir kişi olsa bile otomatik birleştirme yok. Seçilmiş kişinin temel bilgilerini değiştirmek ayrı yetkili eylemdir.
- Seri no/IMEI aynı cihaza gidiyorsa açık servisleri göster. “Kaydı aç” veya “Ayrı servis aç” ve zorunlu neden. İki kimlik iki farklı cihaza işaret ediyorsa kaydı durdur. Yalnız model eşleşmesi engel değildir.
- Aynı telefon ve modelle açık web başvurusu varsa “Web başvurusunu kullan” öner, otomatik bağlama. Formdaki düzenlemeler kaybolmadan karşılaştır.
- Bilinmeyen cihaz etiketini kabul fişinde aynen bas. Doğru cihaz kimliği onarım öncesi teyit edilir. Bilinmeyen seri numarası zorunlu tutulmaz.

### SR-02 · Webden gelen cihaz
Servisler içinde “Webden gelenler” sekmesi, bekleyen sayı, referans, geliş zamanı, müşteri, cihaz, şikâyet, kargo, varsa fotoğraf. Yeni başvuru fiziksel cihaz değildir. Tek tık **Cihazı teslim aldım** yalnız cihaz gerçekten geldiyse kullanılır. Eksiksiz ve çakışmasız başvuruda ikinci form veya genel onay penceresi yok. Yeni müşteri oluştur veya personelin önceden seçtiği müşteriyi kullan. Eşleşme belirsizse yalnız o seçimi sor. Başvuru kimliği bir kez bağlanır. İkinci çalışanda “Bu cihaz zaten alındı · Servisi aç”. Web kaydının ilk hali korunur. Panel düzeltmesi orijinali değiştirmez. Gelmeyen cihaz için yetkili gerekçeli “Başvuruyu kapat” ile kod 11 gönderir, servis numarası üretmez.

### SR-03 · Servis detayı
Üstte numara, durum, müşteri, telefon, cihaz, şikâyet, yetki varsa kalan tutar. Altında bir cümleyle beklenen iş ve tek belirgin düğme. İkincil işlemler “Diğer işlemler” altında. Sonraki bölümler İşlem geçmişi / Parçalar / Ödemeler / Belgeler. Yetkisiz sekme gizli. Kullanıcı serbest durum listesinden rastgele aşama atlayamaz.

| Mevcut durum | Birincil işlem | Sonuç ve istisna |
|---|---|---|
|Teslim alındı|İncelemeyi başlat|İncelemede. Teknisyen kendine alabilir.|
|İncelemede|Teklif hazırla|İş özeti ve toplam ücret. Taslak durum değiştirmez. “Müşteriye ilettim” ile yanıt beklenir. Otomatik ileti gönderilmez.|
|Onay bekliyor|Yanıtı kaydet|Onay veya ret, tarih/saat, kanal (telefon, yüz yüze, mesaj), kaydeden ve isteğe bağlı not. Onayda “Onarıma başla”, ret halinde “Tamirsiz iadeye hazırla” veya “Yeniden incele”.|
|Onarımda|Teslime hazırla|Yapılan iş, sonuç ve son tutar. “Parça bekle” ve “Dış servise gönder” ikincil seçenek.|
|Parça bekliyor|Parça geldi|Önceki inceleme veya onarım aşamasına dön. Giriş yapmadan stok artmaz.|
|Dış serviste|Cihaz geri geldi|Firma, amaç ve çıkış zamanı önceden kaydedilmiş olmalı. Dönüş zamanı ve sonuç gir, önceki aşamaya dön.|
|Hazır|Ödeme al / Fazlayı iade et / Teslim et|Bakiyeye göre yalnız uygun işlem. Sıfır bakiyede elden veya kargo seç.|
|Kargoda|Teslimi doğrula|Teyit zamanı ile kapat. “Kargo geri geldi” eski sevki kapatır, Hazır durumuna döner.|
|Teslim edildi / Tamirsiz iade / İptal|Geçmişi görüntüle|Normal düzenleme kapalı. Tamirli teslimden “Garanti kaydı aç” yeni bağlı servis oluşturur.|

**Durum kuralları**
1. Panelde onay alındı ve ret bilgisi teklif üzerinde tutulur. Müşteri onayı kaydedilince inceleme tamamlanmışsa aynı işlemde onarıma başlatma seçeneği sun. Onay ile başlangıç arasındaki sürede portalda İncelemede göster. Ret halinde İncelemede. Aktif onay olmadan ücretli onarım, dış onarım ve parça kullanımı yok. Tanılama amaçlı dış gönderim onay sayılmaz.
2. Ücretsiz ve garanti işinde “Ücretsiz işlem başlat” ile yetkili kişi neden girer, tutar 0. Sonradan ücret doğarsa teklif gerekir. Eski uygulamadaki genel onaysız işlem seçeneği yeni ücretli işlerde kapalıdır. Kapsam veya fiyat değişirse eski onayı dondur, yeni sürüm ve yeni onay iste. Geçmişi koru.
3. Onaylı tutarı son ücret olarak görünür öner, kullanıcı teyit etmeden kesinleştirme. Aşılırsa yeni teklif, azsa gerekçe. Tamirsiz iadede yalnız belgelenmiş onaylı teşhis ücreti alınabilir, diğer durumda 0. Bekleyen dış servis varken teslim veya iptal yok.
4. Elden teslimde alan kişi, zaman ve varsa aksesuar kontrolü. Kargo çıkışında firma, takip no, çıkış tarihi ve teslimat adresi zorunlu. Geri gelen kargonun eski kaydı korunur. Sevk zamanı kabulden, teslim zamanı sevkten önce olamaz.
5. Hatalı kaydı iptal yöneticiye ait. Çıkış yapılmamış, dışarıda cihaz yok, net tahsilat ve kullanılan net parça sıfır olmalı. Fiziksel cihaz işletmedeyse tamirsiz iade akışını kullan. İptal satış/ödeme kaydını silmez. Her değişiklikte kişi, zaman, gerekçe ve önceki durum saklanır.

## 4. Stok ve parça yönetimi

### ST-01 · Stok listesi
Üstte “Ürün veya kod ara”, “Stok ekle”. Sekmeler Tümü / Azalan / Tükenen. Her satırda ürün adı, kod, eldeki adet ve “+ Adet ekle”. Azalan = 0 < eldeki ≤ belirlenmiş eşik. Tükenen = 0. Eşik boşsa azalan filtresine girmez. Arşiv ayrı filtre. Satıra dokununca tarih sıralı hareketler, işlemi yapan, kaynak belge/servis, önceki, fark ve sonraki adet. Maliyet yalnız yetkiliye.

### ST-02 · Stok ekle
Yeni ve mevcut üründe aynı form bileşeni kullanılır. “Adet” sabit etiketle ilk görünümde, ek seçeneklerden önce yer alır. Dar ekranda da saklanmaz. Sıra ve davranış aşağıdaki gibidir.

| Sıra | Alan | Kesin davranış |
|---|---|---|
|1|Ürün|Yazınca ad/kod/barkod sonuçları. Bir sonuç seç veya “Yeni ürün oluştur” ile aynı alandaki adı kullan. Ayrı sayfaya gitme.|
|2|Adet *|Başlangıç boş. Sayısal klavye, doğrudan yazma ve −/+ düğmeleri. Boşken + değeri 1 yapar. 1–999999 tam sayı. Ondalık, eksi, sıfır, bilimsel gösterim ve taşma reddedilir.|
|3|Özet|“Eldeki 8 + Gelen 5 = Yeni stok 13 adet”. Yeni üründe başlangıç 0. Geçersiz girişte sonucu gizle.|
|4|Giriş nedeni *|İki açık seçenek “Elimde zaten var” ve “Yeni satın aldım”. Ön seçim yok. İlk seçenek yeni üründe açılış, mevcut üründe gerekçeli eksik giriş düzeltmesi.|
|5|Birim maliyet|Satın almada zorunlu ve pozitif. Mevcut malda boş olabilir. Boş değer bilinmiyor olarak saklanır. 0 için “Bedelsiz” işareti gerekir, satın almada kabul edilmez.|
|6|Ödeme|Yalnız satın almada “Ödenmedi / Kısmen ödendi / Tamamı ödendi” açık seçim. Ödeme varsa yöntem zorunlu. Kısmi tutar toplamdan küçük ve pozitif.|
|7|Diğer bilgiler|Yeni üründe kod, barkod, kategori, kritik eşik, satış fiyatı. Alımda tedarikçi, belge no, açıklama. İsteğe bağlı.|
|8|Kaydet|“5 adet ekle”. Hemen üzerinde toplam maliyet ve “Kasadan çıkacak … TL” veya “Kasa değişmeyecek”. Başarıda yeni bakiye ve “Başka ürün ekle”.|

Ürün adı 1–160, kod 1–64, barkod 1–64 karakter. Kod boşsa işletme sayacından STK-000001 formatı. Kod ve dolu barkod işletme içinde tekil, arşivdekiler dahil. Aynı ad uyarısı seçim sunar, otomatik birleştirme yok. Kod çatışırsa veriyi koru ve mevcut ürünü açmayı öner. Sadece ürün tanımlama, ikincil “Adetsiz kart oluştur” eylemidir. Bakiye 0, hareket yok. Normal girişte adet kontrolünü atlatamaz.

**Örnek** — İlk kez 12 pervane, birim 150 TL, önceden elde. Tek kayıtta ürün + açılış hareketi, stok 12, kasa farkı 0. Daha sonra 3 adet × 200 TL satın al, 250 TL nakit öde. Yeni stok 15, değer 2.400 TL, ortalama 160 TL, çıkış 250 TL, kalan borç 350 TL. Aynı isteği tekrar gönderince bu sonuçlar değişmez.

### ST-03 · Hareket defteri
- Ürün, hareket, bakiye, alım, ödeme, denetim aynı veritabanı işleminde. Birinin hatasında tamamını geri al. Ekranda başarısız kaydı başarılı gösterme.
- Elde = işaretli hareketlerin toplamı. Bakiye satırı kilitlenir, sürüm kontrol edilir. Toplu işlemlerde ürün kimliğine göre sabit sırada kilitle. Elde hiçbir anda negatif olamaz. Hareket düzenlenmez veya silinmez.
- İhtiyaç listesi stok ayırmaz. Kullanım onarımdaki servise bağlı eksi hareket. Geri alma asıl kullanıma bağlı pozitif hareket, net kullanılan adedi aşamaz. Satışta çıkış, tekrar satılabilen iadede giriş. Bunlar ayrıca kasa gideri oluşturmaz.
- Değerleme hareketli ağırlıklı ortalama. Toplam değer kuruş cinsinden tutulur. Çıkış değeri = önceki değer × çıkan / önceki adet, en yakın kuruşa, yarımda yukarı. Son adette kalan değerin tamamı çıkar. İadede asıl çıkış maliyetini oransal kullan, son iadede yuvarlama farkını kapat. Maliyeti bilinmeyen giriş varsa karışık bakiyeyi “Maliyet eksik” işaretle. Satış ve kullanım adedini engelleme, etkilenen maliyetleri sıfır varsayma. Bakiye sıfırlanınca yeni girişle yeni maliyet dönemi başlar. Geçmiş eksik maliyetler işaretli kalır.
- “Sayım yap” yöneticiye açık. Sayılan toplam 0 veya pozitif, farkı sistem hesaplar. Gerekçe zorunlu. Fark sıfırsa hareket yok. Artışta maliyet kuralı açılışla aynı. Sayım kasayı etkilemez. “10 adet ekle” ile “Toplam 10 saydım” birbirine dönüşmez.
- Hatalı alımda bağlı ödeme iadesi ve ters giriş tek işlem. Sonraki hareket varsa otomatik ters kayıt yok, yöneticiye hareket geçmişi ve gerekçeli düzeltme sun. Kalan borçtan fazla ödeme engellenir. Sıfır bakiyeli, borçsuz ve açık ihtiyaçsız kart arşivlenebilir.
- Hata metinleri “Kaç adet geldiğini yazın.”, “Adet 1 ile 999999 arasında tam sayı olmalı.”, “Stokta 2 adet var. 3 adet kullanamazsınız.”, “Stok değişti. Yeni miktarı kontrol edin.” Son durumda özeti yenile, tekrar onay almadan yazma.

## 5. Müşteri, satış, kasa ve belgeler

### MS-01 · Müşteri ve cihaz
Müşteriler sekmesinde telefon/ad ile ara. Kartta iletişim, cihazlar, açık/kapalı servisler, yetki varsa bakiye. Cihazda seri/IMEI, önceki servisler ve garanti bağlantısı. Yeni servis mevcut kişiyi doldurur, şikâyet boş gelir. Telefon değişikliği eski fişi güncellemez. Yanlış eşleştirmeyi yönetici gerekçeyle düzeltir, geçmiş bağı saklanır. Otomatik toplu birleştirme yok. Cihaz başka sahibine geçtiğinde önceki müşterinin iletişimini yeni müşteriye gösterme.

### KS-01 · Kasa
Tüm parasal değerler sunucuda 64 bit tam kuruş. Ekranda 1.250,50 TL biçimi. Fazladan ondalık ve belirsiz ayraç reddedilir. Negatif tutar girilmez, yön işlem türünden gelir. Yöntemler nakit, kart, havale/EFT, diğer (açıklama zorunlu). Program ödeme kaydı tutar. Bankadan çekim yapmaz.

| Olay | Kasa | Stok |
|---|---|---|
|Teklif, onay, iş bitimi|0|0|
|Kapora veya tahsilat|+ alınan|0|
|Tahsilat iadesi|− iade|0|
|Alım|− gerçekten ödenen|+ gelen|
|Sonradan tedarikçi ödemesi|− ödenen|0|
|Serviste parça kullanımı / geri alma|0|− kullanılan / + dönen|
|Satış|+ tahsil edilen|− stoklu satırlar|
|Satış iadesi|− geri ödenen|+ satılabilir iade|
|Açılış veya sayım|0|hesaplanan fark|

Net tahsilat = ödemeler − bağlı iadeler. Kalan = kesin ücret − net tahsilat. Kesin ücret belirlenmeden “Kesinleşmedi” göster, kaporayı ayrı göster. Kesinleşince kalan tutarı aşan yeni ödeme yok. Fazla kapora önce iade edilir. Kalan tam 0 olmadıkça çıkış engellenir. Örnek 1.000 TL kapora, 800 TL son ücret, 200 TL iade, 0 TL bakiye. Her iade asıl işleme bağlıdır, toplam iade ilk tutarı aşamaz. Sonuçlanmış servis ödemesi değişikliği yöneticiye ait düzeltme kaydıyla yapılır, servis teslim geçmişi korunur.

### SAT-01 · Hızlı satış
Ürün/barkod ara, satır ekle, adet varsayılan 1, kayıtlı fiyat yoksa fiyatı sor. Serbest hizmet satırında açıklama, adet ve birim fiyat zorunlu, stok hareketi yok. Satır toplamı = pozitif tam adet × pozitif kuruş fiyatı. Ödeme yöntemi ve tutar, “Kalanı ekle” ile bölünmüş ödeme. Toplam ödeme tam eşit ve yeterli stok varsa “Satışı tamamla”. Satış, satırlar, hareketler, tahsilatlar birlikte yazılır. Kısmi iade orijinal satır fiyatından ve henüz iade edilmemiş adetle sınırlı. Satılabilirlik açık seçim. Hasarlı ürün satılabilir stoka dönmez. İade tutarı ödeme satırlarına dağıtılmadan tamamlanmaz.

### RP-01 · Rapor ve çıktı
- Kasa açılışında bugün. Giriş, çıkış, net nakit akışı, yöntemler ve hareketler. Nakit akışını kâr diye etiketleme. Elle gelir/gider için kategori, açıklama, pozitif tutar, yöntem ve gerçek hareket zamanı. Düzeltme ters kayıt + doğru kayıt, gerekçe zorunlu. Bağlı hareket kaynak modülden düzeltilir.
- Raporlar Tahsilat, Açık servis bakiyesi, Servis özeti, Satış özeti, Stok ve Kasa. Tarih aralığı yerel başlangıç dahil, son günü izleyen gece yarısı hariç. Kasa hareket zamanı, servis kabul zamanı, satış tamamlanma zamanı, stok anlık bakiye. XLSX çıktısı tüm filtreli satırları ve aynı toplamları içerir. Formül olabilecek kullanıcı metnini metin hücresi yaz. Yetkiyi sunucu denetler.
- A4 PDF kabul fişi ve teslim belgesi. İşletme, belge zamanı/sürümü, servis no, ad, maskeli telefon, cihaz, teslim alınan aksesuar, fiziksel durum, imza alanları. Kabulde şikâyet, teslimde sonuç, işlem özeti, kesin ücret, tahsilat ve çıkış yöntemi. Kargoda sevk ile teyit ayrı başlıklar. İç not, parça maliyeti, özel fotoğraf ve kimlik bilgileri basılmaz. Fiş fatura sayılmaz.
- Tekrar yazdırma aynı PDF. Düzeltme yeni gerekçeli sürüm. Yazıcı yoksa PDF kaydet. PDF üretimi veya yazdırma hatası servisi geri almaz. Tekrar deneme yeni servis oluşturmaz.

## 6. Mevcut web sitesiyle sözleşme

### WEB-01 · Değişiklik sınırı
Mevcut başvuru, iletişim ve kişisel takip sayfalarını koru. Portal kendi başvurusunun, gizli takip anahtarının ve kabul öncesi müşteri kargo düzeltmesinin sahibidir. Panel fiziksel kabul, servis, envanter, kasa ve kabul sonrası kargonun sahibidir. Birbirinin veritabanına doğrudan yazamazlar. Aynı portal için tek etkin durum göndericisi çalışır. Eski masaüstü eşitlemesi kesim sırasında durdurulur.

**Kaynak önceliği.** next-elektronics-web altında Program.cs, Integration/WebContracts.cs, Integration/PortalEnums.cs, Integration/Validation.cs ve PortalDb.cs birlikte doğrulanır. Mevcut portal koduyla çelişki çıkarsa uyarlayıcıyı durdur ve farkı bildir. Portalı sessizce değiştirme. Testlerde çalışan portal kullan.

### WEB-02 · v1 bağlantısı
Sunucu işçisi işletme başına doğrulanmış HTTPS köküne bağlanır. Yol ön eki /api/entegrasyon/v1. Authorization başlığı Bearer ve yalnız o işletmeye ait anahtar. Anahtar tarayıcıya, yerel depoya, loga veya mobil pakete girmez. Yönlendirmeleri izleme. Üretimde yalnız platform tarafından tanımlanmış tam alan adlarına erişim. ASP.NET web JSON varsayılanları, camelCase, sayısal enum, UTC zaman damgası ve YYYY-MM-DD takvim tarihi. Ek alanları tolere et, bilinmeyen durum kodunu karantinaya al.

| Yöntem ve yol | İstek | Başarı ve işlem |
|---|---|---|
|GET /basvurular?after=0|İlk bağlantı 0, sonra son kalıcı sequence|200, artan sequence, tek seferde en çok 6 kayıt. Dolu sayfadan sonra boş dönene kadar devam et.|
|POST /kargo-guncellemeleri|En çok 100 benzersiz {id,version} nesnesi içeren dizi|200, {id,version,shipment} değişiklik dizisi. Yalnız ileri sürümleri işle.|
|PUT /basvurular/{id}/durum|{revision,stage,updatedUtc,shipments?}|204, 400 sözleşme hatası, 404 eşleşme hatası. Yetkisiz bağlantıyı durdur.|

Alınan nesne id (UUID), sequence (64 bit), reference, submittedUtc, submission, photo?, cargoVersion. Submission = name, phone, email?, deviceType (1 DJI, 2 robot süpürge), brand, model, complaint, arrivalMethod (1 elden, 2 kargo), incoming?. Photo = bytes (Base64), extension. Tek fotoğraf, çözüldükten sonra en çok 2 MiB. Shipment = carrier, trackingNumber?, sentDate?, deliveredDate?. Shipments = incoming?, outgoing?. Takip no için firma zorunlu. Boş alanları uydurma. Dosya uzantısına güvenme. Geçersiz görseli karantinaya al ve başvuru metnini koru.

Örnek kabul isteği, sadece test verisi

```json
{"revision":1,"stage":2,"updatedUtc":"2026-12-17T09:15:00Z","shipments":{"incoming":{"carrier":"DHL","trackingNumber":"TEST-100"},"outgoing":null}}
```

### WEB-03 · Durum eşlemesi
| Kod | Portal enum | Panelde kaynak olay |
|---|---|---|
|0|Submitted|Müşteri başvurdu. Panel bu kodu göndermez.|
|1|WaitingForDevice|Başvuru güvenle alındı, cihaz bekleniyor. Yalnız revision 0, shipments gönderme.|
|2|Received|Cihaz fiziksel olarak alındı.|
|3|Inspecting|İnceleme başladı veya teklife ret sonrası tekrar inceleme.|
|4|AwaitingApproval|Teklif müşteriye iletildi.|
|5|InRepair|İşleme başlandı.|
|6|AwaitingParts|Parça beklemeye geçildi.|
|7|ExternalService|Dış servise teslim edildi.|
|8|Ready|Çıkışa hazır. İade kargosu geri geldiyse de bu durum.|
|9|Shipped|Giden kargo firmaya verildi.|
|10|Delivered|Elden veya teyitli kargo teslimi, tamir veya garanti.|
|11|Cancelled|Gerekçeli iptal.|
|12|ReturnedUnrepaired|Tamirsiz cihazın müşteriye fiilî teslimi.|

İlk pozitif revizyon en az 1. Her müşteriye açık değişiklikte aynı başvuru için monoton artar. Kargo düzeltmesi de yeni revizyondur. Sadece iç not değişikliği gönderilmez. Durumla birlikte geçerli geliş ve dönüş kargosunun tam görüntüsü gönderilir. Yeni sevkte iade edilmiş eski takip numarasını kullanma. Müşteriye teknisyen, iç not, maliyet, ev adresi, fotoğraf, ödeme, özel anahtar gönderilmez.

### WEB-04 · Dayanıklılık ve sınırlar
1. Sağlıklı bağlantıda 5 saniyede bir yeni başvuruları, 10 saniyede bir açık kargoları kontrol et. Her portal için tek kilit. Başvuru + benzersiz portal kimliği + imleç + bekleme olayı birlikte kaydedilir. Arada çökmede son kalıcı imleçten başla. Aynı kimlikle farklı temel içerikte üzerine yazma, uyuşmazlık bildir.
2. Kabulde son kargo sürümünü tekrar sorgula. Personelin düzelttiği alanları koru. İki taraf aynı alanı değiştirmişse iki değeri yan yana sun. Kabulden sonra gecikmiş müşteri düzeltmesini otomatik uygulama, “Kargo bilgisi değişti” uyarısıyla yetkili incelemesine bırak. Portal kapalıyken eldeki bilgilerle kabul edilebilir, bağlantı gelince son değişikliği kontrol et.
3. İş değişikliğiyle aynı işlemde kalıcı gönderim kuyruğu oluştur. Aynı başvurunun olaylarını sırayla ilet. Zaman aşımı 10 sn. Ağ/429/5xx için 5, 15, 60, 300 sn, sonrasında beş dakikada bir tekrar. Retry-After varsa daha erken deneme. 5 başarısızlıkta yöneticiye göster. 400/404 karantina, 401/403 bağlantıyı durdur. “Yeniden dene” aynı olay kimliği ve içerikle gider. Diğer işletmeler etkilenmez.
4. Portal mevcut kimlik için eski revizyonda da 204 döndürebilir. “İletildi” ile “Müşteri ekranında doğrulandı” ayrıdır. v1 üzerinden son revizyon okunamaz. Geçişte son revizyonları portalın yetkili, salt okunur dışa aktarımı ile eşleştir. Eski değer bilinmiyorsa tahmin etme. Sentetik uçtan uca testte kişisel sayfayı gerçekten açıp metni doğrula.
5. v1 panelden yeni web başvurusu oluşturamaz, takip anahtarını vermez, teklif tutarı/online onay taşımaz. Elden açılan kayda sahte takip bağlantısı üretme. Web kaynaklı kayıtta referansı göster. Tüm kayıtlara takip linki, otomatik mesaj ve müşterinin fiyat onayı ayrı portal sürümü ve ayrıca onay gerektirir. “Tam uyum” v1'in gerçek işlevlerinin eksiksiz korunmasıdır.

## 7. Merkezi mimari ve işletmelere satış

### ARC-01 · Sabit teknik tasarım
Önerilen yığın C# / .NET 10, WPF + MVVM Windows x64 istemcisi, ASP.NET Core 10 modüler tek sunucu uygulaması, EF Core, PostgreSQL 17, SignalR, özel S3 uyumlu nesne deposu. Sunucu Linux üzerinde çalışır. Windows yalnız HTTPS API ve yetkili SignalR bağlantısı kullanır. İstemcide kalıcı müşteri veritabanı, ortak yönetici parolası, portal anahtarı veya veritabanı bağlantı bilgisi bulunmaz. Gerekçesi mevcut .NET iş kurallarını yeniden kullanmak ve tek sürümü birden çok işletmeye dağıtabilmektir.

| Bileşen | Sorumluluk |
|---|---|
|Desktop|Görünüm, giriş kontrolü, oturum, geçici form, PDF görüntüleme ve yazıcı|
|Domain + Application|Durum geçişleri, para, stok, izinler, komutlar ve işlem sınırı|
|Api|Kimlik, işletme seçimi, doğrulama, REST, SignalR, sağlık ve sürüm denetimi|
|Infrastructure|PostgreSQL, dosyalar, kalıcı iş kuyruğu, portal bağdaştırıcısı|
|Worker|Sunucuda arka plan görevi, portal eşitleme, PDF ve tekrar denemeleri|
|Migration|Salt okunur eski kaynak çözümleme, deneme aktarımı ve mutabakat|
|Tests|Birim, gerçek PostgreSQL entegrasyonu, v1 sözleşme, WPF kullanıcı akışı ve işletme izolasyonu|

Önce tek sunucu dağıtımı ve paylaşılan veritabanında işletme ayrımı. Ayrı mikroservis, işletme başına kod çatallama ve her PC’de ayrı portal eşitleyici yok. Üretim, prova ve geliştirme sırları, dosyaları ve verileri ayrıdır. Sunucu sağlıksızsa uygulama yazmayı durdurur. Bağlantı kesilince form aynı oturumun belleğinde tutulur. Kapatmada kayıp uyarısı verilir. Sunucuya kaydedilmemiş işlem fişe dönüşmez. Portal geçici kapalıysa manuel servis ve kasa çalışır.

### ARC-02 · İşletme yaşam döngüsü
Platform yöneticisi ayrı kısıtlı yönetim aracından işletme kodu, unvan, marka, renk, logo, iletişim ve ilk yönetici daveti oluşturur. Durumlar Kurulum, Aktif, Salt okunur, Kapalı. Kurulumda yalnız işletme sahibi ayar ve bağlantı testi yapar. Aktifte izinler geçerli. Salt okunurda mevcut kayıtlar okunur, dışa aktarım yöneticiye açıktır, iş komutları ve portal işçisi durur. Kapalıda oturumlar iptal edilir, veri silinmez. Portalın ayrıca açık kalabileceği yöneticiye gösterilir. Yeniden etkinleştirmede imleçten devam edilir.

İlk kullanımda işletme kodu ve kişisel hesap. Sonraki açılışta yalnız işletme kodunu hatırla. Birden çok işletmeye üyelik açık seçim gerektirir. Geçişte eski bağlantı, liste, form ve dosya önizlemelerini temizle. Platform yöneticisi lisans ve sağlık bilgisi görür, müşteri içeriğine varsayılan erişimi yoktur. İşletme sahibinin onayladığı kapsam ve bitiş zamanı olmadan destek erişimi verme.

**Satılabilir paket önerisi** — Tek Windows kurucusu, işletmeye özel markalı fiş, merkezi barındırma, personel yetkileri, yedek, güncelleme ve mevcut web bağlantısı. Bir defalık kurulum/veri geçişi hizmeti ile aylık işletme aboneliğini ayrı değerlendir. Kullanıcı sayısı, fiyat ve destek saatleri ticari karardır. Koda fiyat, deneme süresi veya otomatik kapatma gömme. Yeni işletmede portal yoksa web sekmesi gizlenir. Her işletmenin bağımsız portal adresi, anahtarı ve verisi olur. Hazır Next Elektronik sitesi başka işletmeye otomatik kopyalanmaz.

### ACL-01 · Yetki matrisi
Bir kullanıcı birden çok rol alabilir. İzinler birleşir. Varsayılan reddet. Sunucu her kayıt ve dosyada işletme ve işlem iznini doğrular.

| İşlem | İşletme yöneticisi | Kabul | Teknisyen | Kasa |
|---|---|---|---|---|
|Servis aç, webden al, müşteri düzenle|Evet|Evet|Hayır|Hayır|
|İncele, onar, ihtiyaç ve parça kullan|Evet|Hayır|Atanmış veya sahipsiz işi üstlenince|Hayır|
|Teklif hazırla|Evet|Evet|Kendi işi|Hayır|
|Yanıt kaydet, son ücreti teyit et|Evet|Evet|Hayır|Hayır|
|Teknik sonuç kaydet|Evet|Hayır|Kendi işi|Hayır|
|Kargo ve fiziksel teslim|Evet|Evet|Hayır|Hayır|
|Ürün ve adet gör|Evet|Evet|Evet|Evet|
|Stok girişi, sayım, alım, maliyet|Evet|Hayır|Hayır|Hayır|
|Satış, ödeme, bağlı iade|Evet|Hayır|Hayır|Evet|
|Toplu dışa aktar, kasa düzelt, iptal, ayarlar|Evet|Hayır|Hayır|Hayır|

Teknisyen kendi cihaz bilgisi ve şikâyeti görür, telefon maskeli. Kasa ilgili hizmetin numarası, müşteri adı ve ödeme özetini görür. Kabul bakiye görür, genel kasa ve maliyet görmez. Teknik sonuç kaydedildiğinde kabul görevlisine “Ücreti doğrula” işi çıkar, son ücret teyidinden sonra Hazır olur. Tek kişilik işletmede yönetici aynı formda ikisini tamamlar. Ücretsiz işlem ve istisna onayları yöneticiye aittir.

### DATA-01 · Veri bütünlüğü
Tüm iş tablolarında tenant_id, UUID id, created_at UTC, created_by ve sürümlü kayıtlarda bigint version. İşletme kapsamlı birleşik yabancı anahtarlar ve benzersiz dizinler. PostgreSQL satır güvenliği zorunlu. Bağlantı havuzunda her işlemde işletme bağlamını yeniden kur, boşsa erişimi reddet. Uygulama rolü tablo sahibi veya satır güvenliğini aşabilen rol olamaz. Dosya anahtarı, arama, önbellek, yayın grubu, iş kuyruğu ve dışa aktarımlar aynı sınırı uygular.

| Varlıklar | Asgari içerik ve kısıt |
|---|---|
|Tenant, Membership, Invite, Brand|Tekil işletme kodu, kullanıcı, rol, durum, davet bitişi, tema|
|Customer, Device|Ad, telefon görünümü ve arama anahtarı, e-posta, cihaz etiketi, tür, marka, model, seri, IMEI. Telefon tekil değil.|
|WebIntake, PortalCursor, CargoConflict|Portal bağlantısı + uzak id tekil, sequence, reference, ilk veri, cargoVersion, yerel düzeltme, service_id tekil ve boş olabilir|
|Service, ServiceEvent, Accessory, ExternalVisit|No, müşteri, cihaz, şikâyet, kaynak, sorumlu, durum, önceki durum, sonuç, tutar, garanti kaynağı. Olaylar eklemeli.|
|Quote, Decision, Shipment|Servis + teklif sürümü tekil, tutar/kapsam, kanal, karar, zaman, yön, sevk ve iade geçmişi|
|Item, Balance, Movement, Purchase, PartNeed|Kod, barkod, eşik, adet, değer, kaynak, ters hareket bağlantısı, tedarikçi ve borç|
|Sale, Line, Return, ReturnLine, CashEntry|Asıl satış/satır/ödeme ilişkisi, miktar, birim fiyat, yön, yöntem ve tutar|
|Attachment, Document|Özel nesne anahtarı, SHA-256, boyut, tür, sürüm, bağlı kayıt, tarama durumu|
|Audit, Outbox, RequestResult, Counter, ImportMap|Aktör, işlem, sonuç, olay sürümü, tekrar zamanı, istek özeti, eski kaynak kimliği|

SRV-YYYY-NNNNNN işletme ve İstanbul yılı başına işlem içinde kilitli sayaçla artar. İptalde tekrar kullanılmaz. Tarih UTC saklanır, Europe/Istanbul ile görüntülenir. İstemci saatini işlem sırası veya yetki için kullanma.

### API-01 · Panel sunucu sözleşmesi
Dahili kök /api/v2. Bu kök portalın /api/entegrasyon/v1 yolundan ayrıdır. JSON camelCase. Belirtilen yollar zorunlu işlemleri tanımlar. Kodlamadan önce her komutun tam istek/yanıt şemasını OpenAPI dosyasında üret ve iş kurallarıyla karşılaştır. İstemciyi bu sözleşmeden türet.

| Yöntem ve yol | Veri / çıktı |
|---|---|
|GET /me, /dashboard, /search?q=|Yetki, marka, sayaçlar, izinli sonuçlar|
|GET /intakes, POST /intakes/{id}/receive|Başvurular, seçilmiş kişi veya alan düzeltmeleri isteğe bağlı. Başarılı kabul serviceId ve number döndürür.|
|POST /services|phone, name, deviceLabel, complaint, arrivalMethod, isteğe bağlı customerId, deviceId, ayrıntılar. tenantId gövdeden alınmaz.|
|GET /services, /services/{id}, /customers/{id}|Filtreli liste, sürümlü detay ve geçmiş|
|POST /services/{id}/actions/{action}|assign, inspect, quote, send-quote, decide, repair, wait-part, resume, outsource, return-external, use-part, undo-part, finish, ready, collect, refund, deliver, ship, confirm-delivery, return-shipment, cancel, warranty|
|GET /items, /items/{id}/movements|Arama ve hareket dökümü|
|POST /stock/receipts|itemId veya newItem, quantity, reason, unitCostMinor, payment. Yeni bakiye ve kasa etkisi.|
|POST /items/{id}/counts, /purchases/{id}/payments|Sayılan toplam ve gerekçe veya ödeme tutarı ve yöntem|
|POST /sales, /sales/{id}/returns, /cash/entries|Satır, ödeme dağılımları ve asıl belge bağları|
|GET /reports/{kind}, /documents/{id}|İzinli rapor veya dosya akışı|

Örnek gövdeler, gerçek kişiye ait olmayan test verisi

```json
{"phone":"0000000000","name":"Test Müşteri","deviceLabel":"DJI Mini 4 Pro","complaint":"Gimbal titriyor","arrivalMethod":"inPerson"}
```
```json
{"newItem":{"name":"Pervane"},"quantity":12,"reason":"opening","unitCostMinor":15000,"payment":null}
```

- Değiştiren komutlarda Idempotency-Key UUID, mevcut nesneye yazmada If-Match sürümü. Aynı işletme, kullanıcı, işlem ve anahtarda aynı gövde önceki sonucu döndürür. Farklı gövde 409. Tekrar kontrolü sürümden önce, yetkilendirmeden sonra. İşlem sonucu ve yan etkiler birlikte kalıcıdır. Farklı anahtarlarda da başvuru tekilliği, stok kilidi ve iade limitleri uygulanır.
- 201 yeni kaynak, 200 güncelleme, 400 biçim, 401 oturum, 403 işlem izni, 404 bulunamadı veya başka işletme, 409 iş çatışması, 412 eski sürüm, 422 alan hatası, 429 hız sınırı, 503 geçici kesinti. Hatalarda code, message, fieldErrors, traceId. Yığın izi veya müşteri verisi yok.
- SignalR yalnız yetkili gruba nesne türü, kimliği, sürüm ve olay kimliği gönderir. İstemci tekrar okur. Eski olaylar atılır. Yeniden bağlanırken açık sayfalar ve sayaçlar yenilenir. Bildirim kopuksa 30 sn aralıkla sorgula. Bildirim doğruluk kaynağı değildir.

## 8. İşletim ve eski uygulamadan geçiş

### OPS-01 · Koruma ve süreklilik
- Önerilen kimlik akışı sistem tarayıcısında OpenID Connect Authorization Code + PKCE. Windows içine istemci sırrı gömme. Yönetici için ikinci faktör zorunlu. Kısa oturum belirteci bellekte, yenileme bilgisi Windows kimlik kasasında. Çıkışta temizle. Personel devre dışı bırakılınca açık oturumu ve canlı kanalını iptal et. 15 dakika hareketsizlikte kilitle, başka kullanıcıya form gösterme.
- Üretim yalnız TLS. Veritabanını internete açma. Anahtarlar sunucu sır deposunda. İşletme erişimi ve dosya izinlerini her istekte doğrula. Görselleri içerik türü ve piksel sınırıyla doğrula, özel depoya yaz, tarama tamamlanmadan açma. Kullanıcı dosya adıyla disk yolu oluşturma.
- Denetimde giriş, başarısız yetki, müşteri düzeltme, kabul, stok, para, durum, yetki değişimi, içe/dışa aktarım, destek erişimi ve geri yükleme olayları. Loglarda telefon, tam form, takip anahtarı, fotoğraf, erişim belirteci ve parola yok. Saklama ve silme sürelerini işletme onayı olmadan sabitleme.
- Hedef veri kaybı en fazla 15 dakika, geri dönüş en fazla 4 saat. Günlük şifreli tam yedek, sürekli işlem günlüğü aktarımı, sürümlü nesne deposu, ayrı erişimle ikinci kopya. Portalın SQLite verisi ve form-keys dizini ayrı tutarlı yedekte korunur. Her ay izole geri yükleme denemesi. Bir işletme için geri dönüşte tüm işletmeleri geri sarma. İzole ortama dön, ilgili işletmeyi seçerek mutabakat yap.
- İzleme ölçüleri son başarılı portal bağlantısı, en yaşlı bekleyen olay, başarısız iş sayısı, API hata oranı, yedek yaşı ve disk kullanımı. Kuyruk 5 dakikadan eski veya yedek hedefi aşılırsa yönetici uyarısı. Başarılı kayıt sayısı ile portal iletimini ayrı göster.
- Windows kurucusu imzalı, güncellemeler imza doğrulamalı. Yeni sunucu önceki desteklenen istemciyle uyum testi geçer. Uyumsuz sürümde açık uyarı ve yazma engeli. Şema değişiklikleri eklemeli başlar. Geri alma provası yapılmadan eski kolon kaldırılmaz.

### MIG-01 · Veri taşıma
1. Eski kurulum sayısı ve ana veri kaynağını belirle. Her PC aynı verinin kopyası varsayılmaz. İşletmenin seçtiği kaynaktan salt okunur yedek al. Prova verisini gerçek işletmeye katma. Eski kaydı silme.
2. Kılavuz ve gerçek şema sürümünü karşılaştır. Customers, Devices, Services, WebIntakes, ServiceAccessories, ServicePhotos, Shipments, Quotes, QuoteDecisions, ServiceStatusEvents, ExternalServiceVisits, ServicePartNeeds, ServiceDocuments, StockItems, StockMovements, StockPurchases, Sales, SaleLines, SaleReturns, SaleReturnLines, CashMovements, BusinessSettings, ImportSessions, ImportRowMaps, NumberSequences ve AuditEvents için kaynak-hedef eşlemesi üret. Bilinmeyen tablo veya durum değerini atlama.
3. Her kaynak için işletme + kaynak örneği + tablo + eski kimlik tekil eşleme. Eski numaralar, web kimlikleri, teklif sürümleri, revizyonlar, belgeler ve garanti bağları korunur. Parolaları veya oturumları kopyalama. Kullanıcıları yeniden davet et. Mevcut web takip anahtarları portalda kalır.
4. Önce izole kuru çalışma. Tablo adetleri, kayıt başına ilişkiler, ürün başına eldeki adet, açık borçlar, servis bakiyeleri, yöntem ve gün bazında kasa, medya SHA-256 değerleri ve sonraki numara karşılaştırılır. Eski hareketler taşındıysa ayrıca açılış hareketi oluşturma. Belirsiz cihaz, yinelenen belge veya bozuk dosyayı raporla. Açıklanamayan farkta canlı geçiş yok.
5. XLSX aktarımında şablon veya başlık eşleme, önizleme, satır/alan hataları ve tekrar kontrolü. Aynı dosyayı iki kere yükleme ikinci hareket yaratmaz. Bozuk satırları sessizce geçme. Kullanıcı onayından önce kalıcı iş verisi yazma.
6. Kesimde eski yazmayı ve eski portal işçisini durdur. Son tutarlı kopyayı aktar. Revizyon ve imleçleri karşılaştır. Geçiş sırasında portala gelenleri kimlikle tekilleştir. Web kuyruğunu aç, sentetik işlemle doğrula, sonra kullanıcıları aç. İki aktif göndericiye izin verme.
7. Sorunda yeni yazmaları dondur, son farkı dışarı al. Yeni iş kaydı yoksa doğrulanmış eski kopyayı ve tek eski göndericiyi aç. Yeni kayıt varsa değişiklikler ve portal revizyonları uzlaştırılmadan eskiye dönme. Süre, sorumlu ve mutabakat sonuçlarını kaydet.

## 9. Kabul testleri ve yayın kapısı

Her test izole işletme ve tekrarlanabilir veriyle başlar. Başarı ekranına ek olarak sunucu verisi, olay adedi ve yetki kontrol edilir. Bunlar yapılacak testlerdir.

| No | Senaryo | Beklenen sonuç |
|---|---|---|
|T01|Dört temel alanı doldur ve kaydet|1 kişi, 1 cihaz, 1 servis, 1 ilk olay. İkinci ekran yok.|
|T02|Aynı telefonda iki kişi|Seçim olmadan mevcut kişi değişmez. Yeni kişi seçilebilir.|
|T03|Açık servisli seri no ve uyumsuz IMEI|Açık kayıt uyarısı, iki farklı kimlikte kayıt engeli.|
|T04|Kabul sırasında çift tık ve bağlantı kaybı|Tek numara. Aynı anahtar önceki sonucu getirir.|
|T05|İki Windows istemcisi aynı web kaydını alır|Tek servis. İkinci ekran mevcut servisi açar.|
|T06|13 portal başvurusu, ikinci sayfada çökme|6+6+1, tekrar sonrası 13 ayrı başvuru. Kayıp veya çift kayıt yok.|
|T07|101 kargo sorgusu ve eşzamanlı düzeltme|100+1 çağrı, yerel değişiklik korunur, çatışma gösterilir.|
|T08|Portal geçici kapalı, sonra açılır|Manuel servis çalışır, kuyruk kalır, son durum gerçek takip sayfasında görünür.|
|T09|Yanlış anahtar veya kayıp uzak kayıt|Yetkisizde bağlantı durur. 404 yalnız ilgili işi ayırır.|
|T10|Eski revizyon 204 döner|Daha yeni müşteri durumu gerilemez. Doğrulandı etiketi verilmez.|
|T11|Yeni ürün 12 adet × 150 TL elde|1 kart, 1 hareket, stok 12, kasa 0.|
|T12|3 adet × 200 TL alım, 250 TL ödeme|T11 sonrası stok 15, ortalama 160 TL, borç 350 TL.|
|T13|Boş, −1, 0, 1,5 ve 1000000 adet|Hiçbirinde kart, hareket veya kasa değişmez.|
|T14|Son 1 parçayı iki teknisyen kullanır|1 başarı, 1 yetersiz stok veya sürüm uyarısı. Stok 0.|
|T15|İhtiyaç 3, kullanım 2, geri alma 1|Net düşüş 1, ek kasa gideri yok. Fazla geri alma reddedilir.|
|T16|Stok 8, sayılan toplam 10|Fark +2. Adet ekle 10 işleminde ayrı başlangıçtan sonuç 18.|
|T17|Ret, yeni teklif, kapsam değişikliği|Eski onay kullanılamaz. Yeni onay öncesi parça düşmez.|
|T18|Kapora 1000 TL, ücret 800 TL|200 TL iade öncesi teslim yasak, sonrasında mümkün.|
|T19|Kargo çıkışı, geri gelme, yeniden sevk, teyit|İki sevk geçmişi. Portalda güncel numara ve doğru son durum.|
|T20|Satışta iki ödeme ve yetersiz stok|Tam geri alma. Yeterli stokta toplam eşitliğiyle başarı.|
|T21|İki adet sat, bir adet iade et|Tek satılabilir ürün döner. Kalan birden fazla iade engellenir.|
|T22|Yazıcı yok ve yeniden PDF|Tek servis. Aynı sürümde dosya özeti aynı. Özel not yok.|
|T23|Kabul çalışanı maliyet ve kasa düzeltme ister|Menü gizli, doğrudan API reddeder, veri değişmez.|
|T24|A işletmesi B kaydını, PDF’ini, raporunu ve canlı grubunu ister|Hiçbir içerik, sayı veya dosya sızmaz. Yetki olayı kaydedilir.|
|T25|Yetki geri çekilirken pencere açık|Sonraki işlem reddedilir, görünüm ve bağlantı temizlenir.|
|T26|Eski veri iki kez aktarılır|Aynı toplamlar, numaralar, geçmiş, dosya özetleri ve takip linkleri.|
|T27|Yedekten yalnız A geri yüklenir|B değişmez, A mutabakatı tam, süre ve kayıp ölçülür.|
|T28|Ölçek ve klavye matrisi|Adet, özet ve kaydet erişilebilir. Tab sırası doğru. Enter tahsilat yapmaz.|
|T29|Sunucu kayıttan önce ve sonra kesilir|Önceki durumda yanlış başarı yok. Sonraki durumda tekrar tek sonuç.|
|T30|Garanti ve tamirsiz iade|Garanti yeni bağlı numara alır. Tamirsiz teslim kodu 12.|
|T31|Yük altında 20 aktif personel, 50000 servis, 10000 ürün|1000 aramada p95 ≤500 ms, dosyasız 500 yazmada p95 ≤1 sn. Ağ gecikmesi ≤80 ms. İşletmeler arası sızıntı yok.|
|T32|Portalda fotoğraflı ve kargolu gerçek test başvurusu|Panelde tek kabul, teklif, onarım, hazır, sevk ve teyit sırasıyla aynı kişisel sayfaya yansır. Özel bilgiler görünmez.|
|T33|Bilinmeyen maliyetle açılış ve eksik maliyetli stok çıkışı|Bilinmeyen değer 0 TL olarak raporlanmaz.|
|T34|Ürün kaydı sonrası ödeme yazımı yapay olarak başarısız|Kart dahil tüm işlem geri alınır. Tekrarda tek kayıt oluşur.|

**Yayın kapısı** — T01–T34, bölüm 1 kullanıcı testleri, portal durum kodlarının tümü, rol matrisi, veri mutabakatı, yedekten dönüş ve imzalı temiz kurulum kanıtı gerekir. Test raporunda sürüm, ortam, beklenen, gerçek, kanıt, hata numarası ve tekrar sonucu yer alır. Veri kaybı, çift ödeme, stok sapması, işletmeler arası erişim, yanlış müşteri teslimi veya çalışmayan ana akış varken pilot açılmaz.

## 10. Uygulama sırası ve teslimler

| Aşama | Çalışma | Çıkış ölçütü |
|---|---|---|
|A · Akış doğrulama|Bugün, Yeni servis, Webden gelenler, Servis detayı, Stok ekle ve Ödeme için tıklanabilir Windows prototipi. Sadece sentetik veri.|5 kişilik görev ölçümü ve ölçek testi. Başarısız akış düzeltilmeden kalan ekranlar çoğaltılmaz.|
|B · Temel|Çözüm, veri şeması, kimlik, işletme ayrımı, iş kuyruğu, API ve canlı olaylar.|İki bağımsız test işletmesi. T23–25 ve T29.|
|C · İlk çalışan akış|Elden ve web kabul, teknik süreç, teklif, takip, teslim, kargo ve PDF.|Portaldan Windows’a ve kişisel sayfaya tam gidiş dönüş.|
|D · Ticari işlemler|Stok, alım, maliyet, satış, tahsilat, iade, kasa, raporlar.|Hareket ve kasa testleri, eşzamanlı işlemler ve hata simülasyonu.|
|E · Geçiş|Prova aktarımı, yedek ve kurtarma, kurucu, güncelleme.|Fark raporu temiz. Tüm yayın kapıları kanıtlı.|
|F · Pilot ve satış|Önce Next Elektronik. Ardından sentetik ikinci işletmede kurulum ve izolasyon provası.|Ürün sahibinin pilot değerlendirmesi ve bağımsız işletme kurulum kontrol listesi.|

Teslim paketi kaynak kodu, kilitli bağımlılıklar, mimari karar kaydı, OpenAPI, veritabanı şeması ve geçişler, boş örnek yapılandırma, test verisi üreticisi, test raporu, Windows kurucusu, sunucu kurulum ve geri alma kılavuzu, yedek geri yükleme tutanağı, bir sayfalık personel hızlı kılavuzu ve işletme açılış listesi içerir. Gerçek sırlar ve müşteri verileri pakete konmaz.

### Başka bir yapay zekâ aracına verilecek başlangıç komutu

> Ekteki PRD 1.0'ı bağlayıcı kapsam olarak oku. Önce K01–K05 kararlarını, erişebildiğin kaynakları ve çelişkileri raporla. Gereksinimleri testlere bağla. Ardından yalnız A aşamasını ayrı Windows çözümünde uygula. Dört alanlı kabulü, tek tıklamalı web kabulünü ve ürünle aynı formdaki Adet alanını önce göster. Gerçek web sitesine, mevcut Windows kurulumuna ve üretim verisine dokunma. Eksik bir kaynak varsa o kaynakla ilgili doğrulama yapmadığını belirt. Yeni iş kuralı uydurma. Çalıştırdığın testleri ve kalan kararları açıkça yaz. Kullanıcı testi yapılmadıysa A aşamasını onaylanmış sayma.
