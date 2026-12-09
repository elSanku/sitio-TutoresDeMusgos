//INI SPEC-001
namespace Tutores.Domain.Checkout;

public sealed record CheckoutForm
{
    public const int MinPhoneDigits = 8;

    public string CustomerName { get; set; } = string.Empty;
    public string Commune { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Notes { get; set; }

    public CheckoutForm Normalize() => new()
    {
        CustomerName = (CustomerName ?? string.Empty).Trim(),
        Commune = (Commune ?? string.Empty).Trim(),
        Phone = (Phone ?? string.Empty).Trim(),
        Notes = string.IsNullOrWhiteSpace(Notes) ? null : Notes.Trim()
    };

    public IReadOnlyList<string> Validate()
    {
        var normalized = Normalize();
        var errors = new List<string>();

        if (string.IsNullOrEmpty(normalized.CustomerName))
        {
            errors.Add("El nombre es obligatorio.");
        }

        if (string.IsNullOrEmpty(normalized.Commune))
        {
            errors.Add("La comuna es obligatoria.");
        }

        if (string.IsNullOrEmpty(normalized.Phone))
        {
            errors.Add("El teléfono o WhatsApp es obligatorio.");
        }
        else if (CountDigits(normalized.Phone) < MinPhoneDigits)
        {
            errors.Add($"El teléfono debe tener al menos {MinPhoneDigits} dígitos.");
        }

        return errors;
    }

    private static int CountDigits(string value)
    {
        var count = 0;
        foreach (var ch in value)
        {
            if (char.IsDigit(ch))
            {
                count++;
            }
        }

        return count;
    }
}
//FIN SPEC-001
