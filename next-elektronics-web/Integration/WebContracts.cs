using System.Text.Json.Serialization;
using TeknikServis.Core.Common;
using TeknikServis.Core.Domain;

namespace TeknikServis.Core.Application.Web;

public sealed record WebSubmission(string? Name, string? Phone, string? Email, DeviceType DeviceType,
    string? Brand, string? Model, string? Complaint, ArrivalMethod ArrivalMethod,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] WebShipment? Incoming = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? SerialNumber = null)
{
    public const int MaxPhotoBytes = 2 * 1024 * 1024;
    public const int BatchSize = 6;

    public WebSubmission Validate()
    {
        var v = new Validator();
        var name = v.Required(Name, nameof(Name), "Ad soyad", Limits.Name);
        if (!Normalizers.TryNormalizePhone(Phone, out var phone, out var phoneError))
            v.Add(nameof(Phone), phoneError!);
        var email = v.Optional(Email, nameof(Email), "E-posta", Limits.Email);
        if (email is not null && !Normalizers.IsPlausibleEmail(email))
            v.Add(nameof(Email), "E-posta biçimi geçersiz.");

        if (DeviceType is not (DeviceType.DjiDrone or DeviceType.RobotVacuum))
            v.Add(nameof(DeviceType), "Cihaz türünü seçin.");
        var brand = Normalizers.CollapseSpaces(v.Required(DeviceType == DeviceType.DjiDrone ? DeviceCatalog.DjiBrand : Brand,
            nameof(Brand), "Marka", Limits.BrandModel));
        var model = Normalizers.CollapseSpaces(v.Required(Model, nameof(Model), "Model", Limits.BrandModel));
        var serial = v.Optional(SerialNumber, nameof(SerialNumber), "Seri numarası", 100);
        var complaint = v.Required(Complaint, nameof(Complaint), "Arıza açıklaması", Limits.Note);
        if (!Enum.IsDefined(ArrivalMethod))
            v.Add(nameof(ArrivalMethod), "Teslim yöntemini seçin.");
        var incoming = ArrivalMethod == ArrivalMethod.Cargo
            ? WebShipment.ValidateIncoming(v, Incoming?.Carrier, Incoming?.TrackingNumber)
            : null;
        v.ThrowIfAny();
        return new WebSubmission(name, phone, email, DeviceType, brand, model,
            complaint, ArrivalMethod, incoming, serial);
    }
}

public sealed record WebShipment(string Carrier, string? TrackingNumber, DateOnly? SentDate = null, DateOnly? DeliveredDate = null)
{
    public static WebShipment? ValidateIncoming(Validator v, string? carrier, string? trackingNumber)
    {
        var name = v.Optional(carrier, "InboundCarrier", "Kargo firması", Limits.Carrier);
        var tracking = v.Optional(trackingNumber, "InboundTracking", "Kargo takip numarası", Limits.Tracking);
        if (tracking is not null && name is null)
            v.Add("InboundCarrier", "Takip numarasıyla birlikte kargo firmasını girin.");
        return name is null ? null : new WebShipment(name, tracking);
    }
}

public sealed record WebShipmentSnapshot(WebShipment? Incoming, WebShipment? Outgoing, DateOnly? EstimatedReady = null);
public sealed record WebCargoVersion(Guid Id, long Version)
{
    public const int BatchSize = 100;
}
public sealed record WebCargoChange(Guid Id, long Version, WebShipment Shipment);

public sealed record WebIntakeFile(byte[] Bytes, string Extension);

public sealed record WebIntakeTransfer(Guid Id, long Sequence, string Reference, DateTime SubmittedUtc,
    WebSubmission Submission, WebIntakeFile? Photo, long CargoVersion = 0, long Revision = -1);

public enum WebServiceStage
{
    Submitted = 0,
    WaitingForDevice = 1,
    Received = 2,
    Inspecting = 3,
    AwaitingApproval = 4,
    InRepair = 5,
    AwaitingParts = 6,
    ExternalService = 7,
    Ready = 8,
    Shipped = 9,
    Delivered = 10,
    Cancelled = 11,
    ReturnedUnrepaired = 12,
}

public sealed record WebStatusUpdate(long Revision, WebServiceStage Stage, DateTime UpdatedUtc,
    WebShipmentSnapshot? Shipments = null);
