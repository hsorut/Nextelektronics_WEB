using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TeknikServis.Web.Pages;

public sealed record ServicePoint(string Name, string Description);
public sealed record ServicePage(
    string Title,
    string Description,
    string Theme,
    IReadOnlyList<ServicePoint> Items,
    IReadOnlyList<ServicePoint> Preparation,
    string ExampleReport);

public sealed class HizmetModel : PageModel
{
    public ServicePage Service { get; private set; } = null!;
    public string Device { get; private set; } = "";
    public bool IsDrone => Device == "dji-drone";

    public IActionResult OnGet(string tur)
    {
        Device = tur;
        ServicePage? service = tur switch
        {
            "dji-drone" => new("DJI drone servisi",
                "Gövde, gimbal, elektronik ve bağlantı arızaları için cihaz bazında arıza tespiti ve onarım.",
                "pine",
                [
                    new("Gövde ve kollar", "Kasa, katlanır kol, menteşe ve bağlantı noktalarındaki hasarlar incelenir."),
                    new("Gimbal ve kamera", "Görüntü titremesi, gimbal hareketi ve kamera kaynaklı sorunlar değerlendirilir."),
                    new("Motor ve elektronik", "Motor, motor sürücü ve elektronik kart arızalarının kaynağı araştırılır."),
                    new("Sensörler ve bağlantı", "Kumanda bağlantısı, görüntü aktarımı ve sensör hataları incelenir."),
                    new("Bakım ve temizlik", "Genel durum kontrolü, temizlik ve bakım gereksinimleri belirlenir."),
                ],
                [
                    new("Model ve uyarı", "Drone modelini yazın. Kumandada veya uygulamada bir uyarı kodu görünüyorsa açıklamaya ekleyin."),
                    new("Sorunun görüldüğü an", "Sorunun cihaz açılırken, kumandaya bağlanırken, kalkışta ya da uçuş sırasında mı ortaya çıktığını belirtin."),
                    new("İlgili aksesuarlar", "Belirti batarya veya kumandayla ilgiliyse bunu açıklamaya yazın. Hangi parçaların cihazla birlikte gönderileceğini servis ekibiyle netleştirin."),
                ],
                "Drone açılıyor ve kumandaya bağlanıyor. Kalkıştan önce uygulamada gimbal uyarısı görüyorum ve kamera aşağıda kalıyor. Bu durum son uçuştan sonra başladı."),
            "robot-supurge" => new("Robot süpürge servisi",
                "Şarj, emiş, yön bulma ve mop sistemi sorunları için arıza tespiti ve onarım.",
                "sage",
                [
                    new("Batarya ve şarj", "Şarj olamama, çalışma süresinin kısalması ve istasyon sorunları incelenir."),
                    new("Tekerlek, fırça ve emiş", "Hareket, fırça ve emiş performansını etkileyen arızalar araştırılır."),
                    new("Lidar ve sensörler", "Haritalama, yön bulma ve engel algılama sorunları değerlendirilir."),
                    new("Mop ve su sistemi", "Su akışı, pompa ve mop mekanizması kontrol edilir."),
                    new("Elektronik kart ve bakım", "Elektronik kart ile kontrol bileşenleri incelenir, bakım ihtiyaçları belirlenir."),
                ],
                [
                    new("Model ve uyarı", "Cihazın modelini yazın. Robot sesli bir uyarı veriyorsa veya uygulamada hata kodu görünüyorsa açıklamaya ekleyin."),
                    new("Sorunun görüldüğü an", "Robotun şarj olurken, temizliğe başlarken, haritalama yaparken ya da istasyona dönerken ne yaptığını anlatın."),
                    new("İstasyon ve diğer parçalar", "Belirti istasyon, adaptör, su haznesi veya mopla ilgiliyse bunu belirtin. Gönderilecek parçaları servis ekibiyle netleştirin."),
                ],
                "Robot temizliği başlatıyor, ancak istasyona dönerken aynı odada duruyor. Uygulamadaki haritada konumu farklı görünüyor. Son iki temizlikte bu durum tekrarlandı."),
            _ => null,
        };
        if (service is null) return NotFound();
        Service = service;
        return Page();
    }
}
