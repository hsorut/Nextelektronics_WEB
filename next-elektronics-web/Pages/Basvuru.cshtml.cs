using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;
using TeknikServis.Core.Application.Web;
using TeknikServis.Core.Common;
using TeknikServis.Core.Domain;

namespace TeknikServis.Web.Pages;

public sealed class BasvuruModel(TicketStore store, IOptions<SiteInfo> site) : PageModel
{
    [BindProperty] public ApplicationFields Input { get; set; } = new();
    [BindProperty] public IFormFile? Photo { get; set; }
    [BindProperty] public Guid RequestKey { get; set; }
    public SubmissionReceipt? Receipt { get; private set; }
    public bool RequestAlreadyUsed { get; private set; }
    public bool ShowDhlCode { get; private set; }

    public void OnGet(string? tur, string? cihazModeli)
    {
        RequestKey = Guid.NewGuid();
        Input.UseDhl = site.Value.DhlCargoCode is not null;
        Input.DeviceType = tur switch
        {
            "dji-drone" => DeviceType.DjiDrone,
            "robot-supurge" => DeviceType.RobotVacuum,
            _ => default,
        };
        if (Input.DeviceType == DeviceType.DjiDrone)
        {
            Input.Brand = DeviceCatalog.DjiBrand;
            if (!string.IsNullOrWhiteSpace(cihazModeli))
            {
                var requestedModel = cihazModeli.Trim();
                Input.Model = DeviceCatalog.DjiDrones.SelectMany(group => group.Models)
                    .FirstOrDefault(model => model.Equals(requestedModel, StringComparison.OrdinalIgnoreCase));
            }
        }
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        if (RequestKey == Guid.Empty)
        {
            RequestKey = Guid.NewGuid();
            ModelState.Remove(nameof(RequestKey));
            ModelState.AddModelError("", "Form oturumu yenilendi. Bilgilerinizi kontrol edip tekrar gönderin.");
            return Page();
        }

        if (Input.DeviceType == DeviceType.DjiDrone)
        {
            Input.Brand = DeviceCatalog.DjiBrand;
            ModelState.Remove("Input.Brand");
        }

        var carrier = Input.InboundCarrier;
        if (Input.ArrivalMethod == ArrivalMethod.Cargo && Input.UseDhl)
        {
            if (site.Value.DhlCargoCode is null)
                ModelState.AddModelError("", "DHL seçeneği şu anda kullanılamıyor. Kargo firmanızı elle girin.");
            else
                carrier = SiteInfo.DhlCarrierName;
        }

        WebSubmission? submission = null;
        try
        {
            submission = new WebSubmission(Input.Name, Input.Phone, Input.Email, Input.DeviceType, Input.Brand,
                Input.Model, Input.Complaint, Input.ArrivalMethod,
                new WebShipment(carrier ?? "", Input.InboundTracking), Input.SerialNumber).Validate();
        }
        catch (ValidationFailedException ex)
        {
            foreach (var (field, message) in ex.Errors) ModelState.TryAddModelError($"Input.{field}", message);
        }

        WebIntakeFile? file = null;
        if (Photo is not null)
        {
            if (Photo.Length == 0)
                ModelState.AddModelError(nameof(Photo), "Fotoğraf dosyası boş. Başka bir JPEG veya PNG seçin.");
            else if (Photo.Length > WebSubmission.MaxPhotoBytes)
                ModelState.AddModelError(nameof(Photo), "Fotoğraf en fazla 2 MB olabilir.");
            else
            {
                using var memory = new MemoryStream((int)Photo.Length);
                await Photo.CopyToAsync(memory, ct);
                var bytes = memory.ToArray();
                var extension = GetImageExtension(bytes);
                if (extension is null)
                    ModelState.AddModelError(nameof(Photo), "JPEG veya PNG biçiminde bir fotoğraf seçin.");
                else
                    file = new WebIntakeFile(bytes, extension);
            }
        }

        if (!ModelState.IsValid || submission is null) return Page();
        Receipt = await store.SubmitAsync(RequestKey, submission, file, ct);
        ShowDhlCode = Receipt?.ArrivalMethod == ArrivalMethod.Cargo && site.Value.DhlCargoCode is not null
            && SiteInfo.IsDhlCarrier(submission.Incoming?.Carrier);
        if (Receipt is null)
        {
            RequestAlreadyUsed = true;
            ModelState.AddModelError("", "Bu gönderim zaten kaydedilmiş. Yeni bir cihaz için yeni başvuru açın.");
        }
        return Page();
    }

    private static string? GetImageExtension(ReadOnlySpan<byte> bytes)
    {
        ReadOnlySpan<byte> pngHeader = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
        ReadOnlySpan<byte> jpegHeader = [0xFF, 0xD8, 0xFF];
        ReadOnlySpan<byte> jpegEnd = [0xFF, 0xD9];
        if (bytes.Length > 24 && bytes.StartsWith(pngHeader) && bytes[12..16].SequenceEqual("IHDR"u8)) return ".png";
        if (bytes.Length > 16 && bytes.StartsWith(jpegHeader) && bytes.EndsWith(jpegEnd)) return ".jpg";
        return null;
    }

    public sealed class ApplicationFields
    {
        public string? Name { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public DeviceType DeviceType { get; set; }
        public string? Brand { get; set; }
        public string? Model { get; set; }
        public string? SerialNumber { get; set; }
        public string? Complaint { get; set; }
        public ArrivalMethod ArrivalMethod { get; set; }
        public bool UseDhl { get; set; }
        public string? InboundCarrier { get; set; }
        public string? InboundTracking { get; set; }
    }
}
