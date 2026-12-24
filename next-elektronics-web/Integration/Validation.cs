namespace TeknikServis.Core.Common;

public static class Limits
{
    public const int Name = 120;
    public const int BrandModel = 80;
    public const int Note = 2000;
    public const int Carrier = 80;
    public const int Tracking = 100;
    public const int Email = 254;
}

public sealed class Validator
{
    private readonly Dictionary<string, string> _errors = new(StringComparer.Ordinal);

    public bool HasErrors => _errors.Count > 0;
    public IReadOnlyDictionary<string, string> Errors => _errors;

    public void Add(string field, string message) => _errors.TryAdd(field, message);

    public string Required(string? value, string field, string label, int max)
    {
        var result = Optional(value, field, label, max);
        if (result is null) Add(field, $"{label} zorunludur.");
        return result ?? "";
    }

    public string? Optional(string? value, string field, string label, int max)
    {
        var trimmed = value?.Trim();
        if (string.IsNullOrEmpty(trimmed)) return null;
        if (trimmed.Length > max) Add(field, $"{label} en fazla {max} karakter olabilir.");
        return trimmed;
    }

    public void ThrowIfAny()
    {
        if (HasErrors) throw new ValidationFailedException(new Dictionary<string, string>(_errors));
    }
}

public sealed class ValidationFailedException(IReadOnlyDictionary<string, string> errors)
    : Exception(errors.Count == 1 ? errors.First().Value : "Formda düzeltilmesi gereken alanlar var.")
{
    public IReadOnlyDictionary<string, string> Errors { get; } = errors;
}

public static class Normalizers
{
    public static bool TryNormalizePhone(string? input, out string display, out string? error)
    {
        display = "";
        error = null;
        var phone = input?.Trim() ?? "";
        if (phone.Length == 0)
        {
            error = "Ulaşılabilir telefon zorunludur.";
            return false;
        }

        var digitCount = 0;
        for (var i = 0; i < phone.Length; i++)
        {
            var character = phone[i];
            if (char.IsAsciiDigit(character)) digitCount++;
            else if (character is ' ' or '(' or ')' or '-') continue;
            else if (character == '+' && i == 0) continue;
            else
            {
                error = "Telefon yalnızca rakam, boşluk, parantez, tire ve baştaki + içerebilir.";
                return false;
            }
        }

        if (digitCount is < 7 or > 15)
        {
            error = "Telefon en az 7, en çok 15 rakam içermelidir.";
            return false;
        }

        if (phone.Length > 40)
        {
            error = "Telefon en fazla 40 karakter olabilir.";
            return false;
        }

        display = phone;
        return true;
    }

    public static string DigitsOnly(string? input)
        => new((input ?? "").Where(char.IsAsciiDigit).ToArray());

    public static string CollapseSpaces(string text)
        => string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    public static bool IsPlausibleEmail(string email)
    {
        var at = email.IndexOf('@');
        return at > 0 && at == email.LastIndexOf('@') && at < email.Length - 3
            && email.IndexOf('.', at) > at + 1 && !email.Any(char.IsWhiteSpace);
    }
}
