using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;
using TeknikServis.Core.Application.Web;
using TeknikServis.Core.Common;
using TeknikServis.Core.Domain;

namespace TeknikServis.Web.Pages;

public sealed record StatusMessage(string Title, string Detail, int Phase);

public sealed class TakipModel(TicketStore store, IOptions<SiteInfo> site) : PageModel
{
    [BindProperty] public string? Link { get; set; }
    [BindProperty] public bool UseDhl { get; set; }
    [BindProperty] public string? InboundCarrier { get; set; }
    [BindProperty] public string? InboundTracking { get; set; }
    [BindProperty] public long? CargoVersion { get; set; }
    public TrackingSnapshot? Snapshot { get; private set; }
    public StatusMessage? Status { get; private set; }
    public string? Token { get; private set; }
    public string? CargoNotice { get; private set; }
    public bool ShowDhlCode => Snapshot is { ArrivalMethod: ArrivalMethod.Cargo } result
        && site.Value.DhlCargoCode is not null && SiteInfo.IsDhlCarrier(result.Incoming?.Carrier);
    public string UpdatedLocal => Snapshot is null ? "" :
        new SystemClock().ToLocal(DateTime.SpecifyKind(Snapshot.UpdatedUtc, DateTimeKind.Utc)).ToString("dd.MM.yyyy HH:mm");

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        await LoadTrackingAsync(ct);
        return Page();
    }

    public async Task<IActionResult> OnPostIncomingAsync(CancellationToken ct)
    {
        await LoadTrackingAsync(ct);
        if (Snapshot is null) return Page();
        if (!Snapshot.CanEditIncoming)
        {
            ModelState.AddModelError("", "Cihaz kabulü tamamlandı. Kargo bilgileri servis kaydında görüntülenir.");
            return Page();
        }

        if (!ModelState.ContainsKey(nameof(UseDhl))) UseDhl = false;
        if (UseDhl && site.Value.DhlCargoCode is null)
        {
            ModelState.AddModelError("", "DHL seçeneği şu anda kullanılamıyor. Kargo firmanızı elle girin.");
            return Page();
        }

        var v = new Validator();
        var shipment = WebShipment.ValidateIncoming(v, UseDhl ? SiteInfo.DhlCarrierName : InboundCarrier, InboundTracking);
        if (shipment is null && !v.HasErrors)
            v.Add(nameof(InboundCarrier), "Kargo firmasını girin.");
        foreach (var (field, message) in v.Errors) ModelState.TryAddModelError(field, message);
        if (CargoVersion is null or < 0) ModelState.AddModelError("", "Gönderi bilgilerini kontrol edip yeniden kaydedin.");
        if (!ModelState.IsValid || shipment is null) return Page();

        var saved = await store.SetCustomerCargoAsync(Token!, CargoVersion!.Value, shipment, ct);
        ModelState.Remove(nameof(UseDhl));
        ModelState.Remove(nameof(InboundCarrier));
        ModelState.Remove(nameof(InboundTracking));
        await LoadTrackingAsync(ct);
        if (saved)
            CargoNotice = "Gönderi bilgileri kaydedildi. Servis ekibi cihaz kabulünde bu bilgileri görebilir.";
        else
            ModelState.AddModelError("", "Bu başvuru güncellendi. Ekrandaki son kargo bilgilerini kontrol edin.");
        return Page();
    }

    private async Task LoadTrackingAsync(CancellationToken ct)
    {
        var input = Link?.Trim() ?? "";
        const string relativeLinkPrefix = "/servis-takibi#";
        if (input.StartsWith(relativeLinkPrefix, StringComparison.OrdinalIgnoreCase))
            input = input[relativeLinkPrefix.Length..];
        else if (Uri.TryCreate(input, UriKind.Absolute, out var uri) && uri.Scheme is "https" or "http")
            input = uri.Fragment.TrimStart('#');
        else
            input = input.TrimStart('#');

        if (input.Length != 43 || input.Any(c => !char.IsAsciiLetterOrDigit(c) && c is not ('-' or '_')))
        {
            ModelState.AddModelError(nameof(Link), "Başvuruda verilen kişisel takip bağlantısını yapıştırın.");
            return;
        }

        Snapshot = await store.TrackAsync(input, ct);
        if (Snapshot is null)
        {
            ModelState.AddModelError(nameof(Link), "Takip bağlantısına ait bir kayıt bulunamadı.");
            return;
        }

        Token = input;
        if (!ModelState.ContainsKey(nameof(UseDhl)))
            UseDhl = ShowDhlCode || (Snapshot.CanEditIncoming && Snapshot.Incoming is null && site.Value.DhlCargoCode is not null);
        if (!ModelState.ContainsKey(nameof(InboundCarrier))) InboundCarrier = UseDhl ? null : Snapshot.Incoming?.Carrier;
        if (!ModelState.ContainsKey(nameof(InboundTracking))) InboundTracking = Snapshot.Incoming?.TrackingNumber;
        Status = Snapshot.Stage switch
        {
            WebServiceStage.WaitingForDevice => new("Cihaz bekleniyor", "Başvurunuz servis ekibine ulaştı. Süreç cihaz teslim alındığında ilerler.", 1),
            WebServiceStage.Received => new("Cihaz teslim alındı", "Servis ekibimiz cihazınızı teslim aldı.", 2),
            WebServiceStage.Inspecting => new("Arıza tespitinde", "Cihazınız inceleniyor. Ekip gerekli bilgileri sizinle paylaşacak.", 3),
            WebServiceStage.AwaitingApproval => new("Onay bekleniyor", "Servis ekibi teklifiniz için telefon veya WhatsApp üzerinden sizinle iletişime geçer.", 3),
            WebServiceStage.InRepair => new("Onarımda", "Cihazınızın servis işlemleri devam ediyor.", 3),
            WebServiceStage.AwaitingParts => new("Parça bekleniyor", "İşlemin devamı için gerekli parça bekleniyor.", 3),
            WebServiceStage.ExternalService => new("Servis işlemi sürüyor", "Cihazınızın inceleme veya onarım süreci devam ediyor.", 3),
            WebServiceStage.Ready => new("Teslime hazır", "Servis işlemi tamamlandı. Ekibimiz teslim ayrıntılarını paylaşır.", 4),
            WebServiceStage.Shipped => new("Kargoya verildi", "Cihazınız dönüş gönderimi için kargoya teslim edildi.", 4),
            WebServiceStage.Delivered => new("Teslim edildi", "Cihazınızın teslimi kaydedildi.", 4),
            WebServiceStage.Cancelled => new("İptal edildi", "Teslim ve iade bilgileri için servis ekibine ulaşabilirsiniz.", 0),
            WebServiceStage.ReturnedUnrepaired => new("Onarımsız iade edildi", "Cihazınızın onarım yapılmadan teslim edildiği kaydedildi.", 4),
            _ => new("Başvuru alındı", "Başvurunuz oluştu. Servis ekibi teslim bilgileri için sizinle iletişime geçecek.", 1),
        };
    }
}
