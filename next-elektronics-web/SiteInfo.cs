using TeknikServis.Core.Common;

namespace TeknikServis.Web;

public sealed class SiteInfo
{
    public const string DhlCarrierName = "DHL Kargo";

    public string BusinessName { get; init; } = "Next Elektronik";
    public string City { get; init; } = "Tokat Merkez";
    public string? Address { get; init; }
    public string? Hours { get; init; }
    public string? ContactName { get; init; }
    public string? Phone { get; init; }
    public string? Email { get; init; }
    public string? WhatsApp { get; init; }
    public string? MapUrl { get; init; }
    public string? MapEmbedUrl { get; init; }
    public string? DhlCargoNumber { get; init; }
    public string? SocialUrl { get; init; }
    public string? PrivacyNoticeUrl { get; init; }

    public string? PhoneLink => Normalizers.TryNormalizePhone(Phone, out var display, out _)
        ? "tel:" + (display.StartsWith('+') ? "+" : "") + Normalizers.DigitsOnly(display)
        : null;

    public string? WhatsAppLink => Normalizers.DigitsOnly(WhatsApp) is { Length: >= 8 and <= 15 } digits
        ? "https://wa.me/" + digits : null;

    public string? DirectionsLink => HttpsUrl(MapUrl);
    public string? MapEmbedLink => Uri.TryCreate(MapEmbedUrl, UriKind.Absolute, out var map)
        && map.Scheme == Uri.UriSchemeHttps && map.Host == "www.google.com"
        && (map.AbsolutePath == "/maps" || map.AbsolutePath == "/maps/embed")
        ? map.AbsoluteUri : null;
    public string? SocialLink => HttpsUrl(SocialUrl);
    public string? PrivacyNoticeLink => HttpsUrl(PrivacyNoticeUrl);
    public string? DhlCargoCode => string.IsNullOrWhiteSpace(DhlCargoNumber) ? null : DhlCargoNumber.Trim();

    public static bool IsDhlCarrier(string? carrier)
    {
        var name = carrier is null ? "" : Normalizers.CollapseSpaces(carrier);
        return name.Equals(DhlCarrierName, StringComparison.OrdinalIgnoreCase)
            || name.Equals("DHL", StringComparison.OrdinalIgnoreCase)
            || name.Equals("DHL eCommerce", StringComparison.OrdinalIgnoreCase);
    }

    private static string? HttpsUrl(string? url) => Uri.TryCreate(url, UriKind.Absolute, out var parsed)
        && parsed.Scheme == Uri.UriSchemeHttps ? parsed.AbsoluteUri : null;
}
