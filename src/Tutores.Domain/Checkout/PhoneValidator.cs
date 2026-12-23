//INI SPEC-009
namespace Tutores.Domain.Checkout;

internal static class PhoneValidator
{
    public static string? Validate(
        string phone,
        string requiredMessage,
        int maxLength = 30,
        int minDigits = 8,
        int maxDigits = 15)
    {
        if (string.IsNullOrEmpty(phone))
        {
            return requiredMessage;
        }

        if (phone.Length > maxLength)
        {
            return $"El teléfono no puede superar los {maxLength} caracteres.";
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

        if (digits < minDigits)
        {
            return $"El teléfono debe tener al menos {minDigits} dígitos.";
        }

        if (digits > maxDigits)
        {
            return $"El teléfono no puede superar los {maxDigits} dígitos.";
        }

        return null;
    }
}
//FIN SPEC-009
