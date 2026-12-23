//INI SPEC-001
namespace Tutores.Domain.Checkout;

//INI SPEC-006
public sealed record CheckoutValidationResult(
    string? CustomerNameError = null,
    string? CommuneError = null,
    string? PhoneError = null,
    string? NotesError = null)
{
    public bool IsValid =>
        string.IsNullOrEmpty(CustomerNameError) &&
        string.IsNullOrEmpty(CommuneError) &&
        string.IsNullOrEmpty(PhoneError) &&
        string.IsNullOrEmpty(NotesError);

    public IReadOnlyList<string> ToErrorList()
    {
        var errors = new List<string>(4);
        if (!string.IsNullOrEmpty(CustomerNameError))
        {
            errors.Add(CustomerNameError);
        }

        if (!string.IsNullOrEmpty(CommuneError))
        {
            errors.Add(CommuneError);
        }

        if (!string.IsNullOrEmpty(PhoneError))
        {
            errors.Add(PhoneError);
        }

        if (!string.IsNullOrEmpty(NotesError))
        {
            errors.Add(NotesError);
        }

        return errors;
    }
}
//FIN SPEC-006

public sealed record CheckoutForm
{
    //INI SPEC-006
    public const int MaxCustomerNameLength = 100;
    public const int MaxCommuneLength = 80;
    public const int MaxPhoneLength = 30;
    public const int MinPhoneDigits = 8;
    public const int MaxPhoneDigits = 15;
    public const int MaxNotesLength = 300;
    //FIN SPEC-006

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

    //INI SPEC-006
    public CheckoutValidationResult ValidateFields()
    {
        var normalized = Normalize();

        return new CheckoutValidationResult(
            CustomerNameError: ValidateCustomerName(normalized.CustomerName),
            CommuneError: ValidateCommune(normalized.Commune),
            //INI SPEC-009
            PhoneError: PhoneValidator.Validate(
                normalized.Phone,
                "El teléfono o WhatsApp es obligatorio.",
                MaxPhoneLength,
                MinPhoneDigits,
                MaxPhoneDigits),
            //FIN SPEC-009
            NotesError: ValidateNotes(normalized.Notes));
    }

    public IReadOnlyList<string> Validate() => ValidateFields().ToErrorList();

    private static string? ValidateCustomerName(string customerName)
    {
        if (string.IsNullOrEmpty(customerName))
        {
            return "El nombre es obligatorio.";
        }

        if (customerName.Length > MaxCustomerNameLength)
        {
            return $"El nombre no puede superar los {MaxCustomerNameLength} caracteres.";
        }

        return null;
    }

    private static string? ValidateCommune(string commune)
    {
        if (string.IsNullOrEmpty(commune))
        {
            return "La comuna es obligatoria.";
        }

        if (commune.Length > MaxCommuneLength)
        {
            return $"La comuna no puede superar los {MaxCommuneLength} caracteres.";
        }

        return null;
    }

    //INI SPEC-009: Validación telefónica unificada en PhoneValidator.
    //FIN SPEC-009

    private static string? ValidateNotes(string? notes)
    {
        if (!string.IsNullOrEmpty(notes) && notes.Length > MaxNotesLength)
        {
            return $"Las notas no pueden superar los {MaxNotesLength} caracteres.";
        }

        return null;
    }
    //FIN SPEC-006
}
//FIN SPEC-001
