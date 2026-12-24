using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using TeknikServis.Core.Application.Web;
using TeknikServis.Core.Domain;

namespace TeknikServis.Web;

public sealed class PortalDb(DbContextOptions<PortalDb> options) : DbContext(options)
{
    public DbSet<WebTicket> Tickets => Set<WebTicket>();

    public async Task InitializeAsync()
    {
        await Database.EnsureCreatedAsync();
        await Database.ExecuteSqlRawAsync("PRAGMA journal_mode=WAL;");
        await using var transaction = await Database.BeginTransactionAsync();
        var columns = await Database.SqlQueryRaw<string>("SELECT name AS Value FROM pragma_table_info('Tickets')").ToListAsync();

        if (!columns.Contains(nameof(WebTicket.SerialNumber)))
            await Database.ExecuteSqlRawAsync("""ALTER TABLE "Tickets" ADD COLUMN "SerialNumber" TEXT;""");
        if (!columns.Contains(nameof(WebTicket.CustomerCargoCarrier)))
            await Database.ExecuteSqlRawAsync("""ALTER TABLE "Tickets" ADD COLUMN "CustomerCargoCarrier" TEXT;""");
        if (!columns.Contains(nameof(WebTicket.CustomerCargoTracking)))
            await Database.ExecuteSqlRawAsync("""ALTER TABLE "Tickets" ADD COLUMN "CustomerCargoTracking" TEXT;""");
        if (!columns.Contains(nameof(WebTicket.CustomerCargoVersion)))
            await Database.ExecuteSqlRawAsync("""ALTER TABLE "Tickets" ADD COLUMN "CustomerCargoVersion" INTEGER NOT NULL DEFAULT 0;""");
        if (!columns.Contains(nameof(WebTicket.ShipmentSnapshotJson)))
            await Database.ExecuteSqlRawAsync("""ALTER TABLE "Tickets" ADD COLUMN "ShipmentSnapshotJson" TEXT;""");

        await transaction.CommitAsync();
    }

    protected override void OnModelCreating(ModelBuilder m)
    {
        m.Entity<WebTicket>(e =>
        {
            e.HasKey(x => x.Sequence);
            e.HasIndex(x => x.Id).IsUnique();
            e.HasIndex(x => x.RequestKey).IsUnique();
            e.HasIndex(x => x.TrackingToken).IsUnique();
            e.HasIndex(x => x.Reference).IsUnique();
        });
    }
}

public sealed class WebTicket
{
    public long Sequence { get; set; }
    public Guid Id { get; set; }
    public Guid RequestKey { get; set; }
    public string RequestHash { get; set; } = "";
    public string TrackingToken { get; set; } = "";
    public string Reference { get; set; } = "";
    public DateTime SubmittedUtc { get; set; }
    public DateTime UpdatedUtc { get; set; }
    public long Revision { get; set; }
    public WebServiceStage Stage { get; set; }
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    public string? Email { get; set; }
    public DeviceType DeviceType { get; set; }
    public string Brand { get; set; } = "";
    public string Model { get; set; } = "";
    public string? SerialNumber { get; set; }
    public string Complaint { get; set; } = "";
    public ArrivalMethod ArrivalMethod { get; set; }
    public string? CustomerCargoCarrier { get; set; }
    public string? CustomerCargoTracking { get; set; }
    public long CustomerCargoVersion { get; set; }
    public string? ShipmentSnapshotJson { get; set; }
    public byte[]? Photo { get; set; }
    public string? PhotoExtension { get; set; }
}

public sealed record SubmissionReceipt(string Reference, string TrackingToken, ArrivalMethod ArrivalMethod);
public sealed record TrackingSnapshot(string Reference, DeviceType DeviceType, string Brand, string Model,
    ArrivalMethod ArrivalMethod, WebServiceStage Stage, DateTime UpdatedUtc, WebShipment? Incoming, WebShipment? Outgoing,
    long CargoVersion, DateOnly? EstimatedReady)
{
    public bool CanEditIncoming => ArrivalMethod == ArrivalMethod.Cargo
        && Stage is WebServiceStage.Submitted or WebServiceStage.WaitingForDevice;
}

public sealed class TicketStore(PortalDb db)
{
    public async Task<SubmissionReceipt?> SubmitAsync(Guid requestKey, WebSubmission submission, WebIntakeFile? photo,
        CancellationToken ct)
    {
        var digest = photo is null ? null : Convert.ToHexString(SHA256.HashData(photo.Bytes));
        var requestHash = Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new { submission, digest })));
        var token = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
        var reference = "NX-" + Convert.ToHexString(RandomNumberGenerator.GetBytes(6));
        var now = DateTime.UtcNow;

        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO Tickets (Id, RequestKey, RequestHash, TrackingToken, Reference, SubmittedUtc, UpdatedUtc,
                Revision, Stage, Name, Phone, Email, DeviceType, Brand, Model, Complaint, ArrivalMethod,
                Photo, PhotoExtension, CustomerCargoCarrier, CustomerCargoTracking, CustomerCargoVersion, SerialNumber)
            VALUES ({Guid.NewGuid()}, {requestKey}, {requestHash}, {token}, {reference}, {now}, {now},
                {-1}, {(int)WebServiceStage.Submitted}, {submission.Name}, {submission.Phone}, {submission.Email},
                {(int)submission.DeviceType}, {submission.Brand}, {submission.Model}, {submission.Complaint},
                {(int)submission.ArrivalMethod}, {photo?.Bytes}, {photo?.Extension},
                {submission.Incoming?.Carrier}, {submission.Incoming?.TrackingNumber}, {0}, {submission.SerialNumber})
            ON CONFLICT(RequestKey) DO NOTHING
            """, ct);

        var saved = await db.Tickets.Where(x => x.RequestKey == requestKey)
            .Select(x => new { x.RequestHash, x.Reference, x.TrackingToken, x.ArrivalMethod }).SingleAsync(ct);
        return saved.RequestHash == requestHash ? new SubmissionReceipt(saved.Reference, saved.TrackingToken, saved.ArrivalMethod) : null;
    }

    public async Task<TrackingSnapshot?> TrackAsync(string token, CancellationToken ct)
    {
        var item = await db.Tickets.Where(x => x.TrackingToken == token)
            .Select(x => new { x.Reference, x.DeviceType, x.Brand, x.Model, x.ArrivalMethod, x.Stage,
                x.UpdatedUtc, x.CustomerCargoCarrier, x.CustomerCargoTracking, x.CustomerCargoVersion, x.ShipmentSnapshotJson })
            .SingleOrDefaultAsync(ct);
        if (item is null) return null;

        var snapshot = item.ShipmentSnapshotJson is { } json ? JsonSerializer.Deserialize<WebShipmentSnapshot>(json) : null;
        var incoming = snapshot is not null ? snapshot.Incoming : item.CustomerCargoCarrier is { } carrier
            ? new WebShipment(carrier, item.CustomerCargoTracking) : null;
        var outgoing = item.Stage is WebServiceStage.Shipped or WebServiceStage.Delivered or WebServiceStage.ReturnedUnrepaired
            ? snapshot?.Outgoing : null;
        return new TrackingSnapshot(item.Reference, item.DeviceType, item.Brand, item.Model, item.ArrivalMethod,
            item.Stage, item.UpdatedUtc, incoming, outgoing, item.CustomerCargoVersion, snapshot?.EstimatedReady);
    }

    public async Task<bool> SetCustomerCargoAsync(string token, long version, WebShipment shipment, CancellationToken ct)
    {
        var editable = db.Tickets.Where(x => x.TrackingToken == token && x.ArrivalMethod == ArrivalMethod.Cargo
            && (x.Stage == WebServiceStage.Submitted || x.Stage == WebServiceStage.WaitingForDevice));
        var changed = await editable.Where(x => x.CustomerCargoVersion == version
                && (x.CustomerCargoCarrier != shipment.Carrier || x.CustomerCargoTracking != shipment.TrackingNumber))
            .ExecuteUpdateAsync(update => update
                .SetProperty(x => x.CustomerCargoCarrier, shipment.Carrier)
                .SetProperty(x => x.CustomerCargoTracking, shipment.TrackingNumber)
                .SetProperty(x => x.CustomerCargoVersion, x => x.CustomerCargoVersion + 1), ct);
        return changed != 0 || await editable.AnyAsync(x => x.CustomerCargoCarrier == shipment.Carrier
            && x.CustomerCargoTracking == shipment.TrackingNumber, ct);
    }

    public async Task<IReadOnlyList<WebCargoChange>> ReadCargoChangesAsync(IReadOnlyList<WebCargoVersion> known,
        CancellationToken ct)
    {
        var versions = known.ToDictionary(x => x.Id, x => x.Version);
        var ids = versions.Keys.ToArray();
        var changes = await db.Tickets.Where(x => ids.Contains(x.Id) && x.CustomerCargoVersion > 0 && x.CustomerCargoCarrier != null)
            .Select(x => new WebCargoChange(x.Id, x.CustomerCargoVersion,
                new WebShipment(x.CustomerCargoCarrier!, x.CustomerCargoTracking, null, null))).ToListAsync(ct);
        return changes.Where(x => x.Version > versions[x.Id]).ToList();
    }

    public Task<List<WebIntakeTransfer>> GetBatchAsync(long after, CancellationToken ct)
        => db.Tickets.Where(x => x.Sequence > after).OrderBy(x => x.Sequence).Take(WebSubmission.BatchSize)
            .Select(x => new WebIntakeTransfer(x.Id, x.Sequence, x.Reference, DateTime.SpecifyKind(x.SubmittedUtc, DateTimeKind.Utc),
                new WebSubmission(x.Name, x.Phone, x.Email, x.DeviceType, x.Brand, x.Model, x.Complaint, x.ArrivalMethod,
                    x.CustomerCargoCarrier == null ? null : new WebShipment(x.CustomerCargoCarrier, x.CustomerCargoTracking, null, null), x.SerialNumber),
                x.Photo == null ? null : new WebIntakeFile(x.Photo, x.PhotoExtension!), x.CustomerCargoVersion, x.Revision)).ToListAsync(ct);

    public async Task<bool> UpdateStatusAsync(Guid id, WebStatusUpdate update, CancellationToken ct)
    {
        var utc = update.UpdatedUtc.Kind == DateTimeKind.Unspecified
            ? DateTime.SpecifyKind(update.UpdatedUtc, DateTimeKind.Utc)
            : update.UpdatedUtc.ToUniversalTime();
        var now = DateTime.UtcNow;
        if (utc > now) utc = now;
        var cargoJson = update.Shipments is null ? null : JsonSerializer.Serialize(update.Shipments);
        var updated = await db.Tickets.Where(x => x.Id == id && (x.Revision < update.Revision
                || (x.Revision == update.Revision && x.Stage == update.Stage && x.ShipmentSnapshotJson == null && cargoJson != null)))
            .ExecuteUpdateAsync(set => set
                .SetProperty(x => x.Revision, update.Revision)
                .SetProperty(x => x.Stage, update.Stage)
                .SetProperty(x => x.ShipmentSnapshotJson, x => cargoJson ?? x.ShipmentSnapshotJson)
                .SetProperty(x => x.UpdatedUtc, x => x.UpdatedUtc > utc ? x.UpdatedUtc : utc), ct);
        return updated != 0 || await db.Tickets.AnyAsync(x => x.Id == id, ct);
    }
}
