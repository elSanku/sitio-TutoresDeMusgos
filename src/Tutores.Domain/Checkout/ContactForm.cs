//INI SPEC-004
namespace Tutores.Domain.Checkout;

public static class ContactSubjects
{
    public const string General = "Consulta general";
    public const string SpecialOrder = "Pedido especial";
    public const string Wholesale = "Compra mayorista viveros";

    public static IReadOnlyList<string> All { get; } =
    [
        General,
        SpecialOrder,
        Wholesale
    ];

    public static bool IsValid(string? subject)
    {
        if (string.IsNullOrWhiteSpace(subject))
        {
            return false;
        }

        var trimmed = subject.Trim();
        foreach (var allowed in All)
        {
            if (string.Equals(allowed, trimmed, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }
}

public sealed record ContactValidationResult(
    string? NameError = null,
    string? EmailError = null,
    string? PhoneError = null,
    string? SubjectError = null,
    string? MessageError = null)
{
    public bool IsValid =>
        string.IsNullOrEmpty(NameError) &&
        string.IsNullOrEmpty(EmailError) &&
        string.IsNullOrEmpty(PhoneError) &&
        string.IsNullOrEmpty(SubjectError) &&
        string.IsNullOrEmpty(MessageError);
}

public sealed record ContactForm
{
    public const int MaxNameLength = 100;
    public const int MaxEmailLength = 150;
    public const int MaxPhoneLength = 30;
    public const int MinPhoneDigits = 8;
    public const int MaxPhoneDigits = 15;
    public const int MaxMessageLength = 1000;

    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Subject { get; set; } = ContactSubjects.General;
    public string Message { get; set; } = string.Empty;
    public string BotField { get; set; } = string.Empty;

    public bool IsSpamTrapTriggered => !string.IsNullOrWhiteSpace(BotField);

    public ContactForm Normalize() => new()
    {
        Name = (Name ?? string.Empty).Trim(),
        Email = (Email ?? string.Empty).Trim(),
        Phone = (Phone ?? string.Empty).Trim(),
        Subject = (Subject ?? string.Empty).Trim(),
        Message = (Message ?? string.Empty).Trim(),
        BotField = (BotField ?? string.Empty).Trim()
    };

    public ContactValidationResult Validate()
    {
        var normalized = Normalize();

        return new ContactValidationResult(
            NameError: ValidateName(normalized.Name),
            EmailError: ValidateEmail(normalized.Email),
            PhoneError: ValidatePhone(normalized.Phone),
            SubjectError: ValidateSubject(normalized.Subject),
            MessageError: ValidateMessage(normalized.Message));
    }

    private static string? ValidateName(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            return "El nombre es obligatorio.";
        }

        if (name.Length > MaxNameLength)
        {
            return $"El nombre no puede superar los {MaxNameLength} caracteres.";
        }

        return null;
    }

    private static string? ValidateEmail(string email)
    {
        if (string.IsNullOrEmpty(email))
        {
            return "El correo electrónico es obligatorio.";
        }

        if (email.Length > MaxEmailLength)
        {
            return $"El correo electrónico no puede superar los {MaxEmailLength} caracteres.";
        }

        if (!IsValidEmailFormat(email))
        {
            return "Ingresa un correo electrónico válido (ejemplo: nombre@dominio.cl).";
        }

        return null;
    }

    private static bool IsValidEmailFormat(string email)
    {
        foreach (var ch in email)
        {
            if (char.IsWhiteSpace(ch))
            {
                return false;
            }
        }

        var atIndex = email.IndexOf('@');
        if (atIndex <= 0 || email.IndexOf('@', atIndex + 1) >= 0)
        {
            return false;
        }

        var domain = email[(atIndex + 1)..];
        if (string.IsNullOrEmpty(domain) ||
            domain.StartsWith('.') ||
            domain.EndsWith('.') ||
            domain.Contains("..", StringComparison.Ordinal))
        {
            return false;
        }

        var lastDotIndex = domain.LastIndexOf('.');
        if (lastDotIndex <= 0)
        {
            return false;
        }

        var tldLength = domain.Length - lastDotIndex - 1;
        return tldLength >= 2;
    }

    private static string? ValidatePhone(string phone)
    {
        if (string.IsNullOrEmpty(phone))
        {
            return "El teléfono es obligatorio.";
        }

        if (phone.Length > MaxPhoneLength)
        {
            return $"El teléfono no puede superar los {MaxPhoneLength} caracteres.";
        }

        var digits = 0;
        foreach (var ch in phone)
        {
            if (char.IsDigit(ch))
            {
                digits++;
                continue;
            }

            if (ch is '+' or ' ' or '-' or '(' or ')')
            {
                continue;
            }

            return "El teléfono contiene caracteres no válidos. Usa solo números, +, espacios, guiones o paréntesis.";
        }

        if (digits < MinPhoneDigits || digits > MaxPhoneDigits)
        {
            return $"El teléfono debe tener entre {MinPhoneDigits} y {MaxPhoneDigits} dígitos.";
        }

        return null;
    }

    private static string? ValidateSubject(string subject) =>
        ContactSubjects.IsValid(subject)
            ? null
            : "Selecciona un motivo de consulta válido.";

    private static string? ValidateMessage(string message)
    {
        if (string.IsNullOrEmpty(message))
        {
            return "El mensaje es obligatorio.";
        }

        if (message.Length > MaxMessageLength)
        {
            return $"El mensaje no puede superar los {MaxMessageLength} caracteres.";
        }

        return null;
    }
}
//FIN SPEC-004
