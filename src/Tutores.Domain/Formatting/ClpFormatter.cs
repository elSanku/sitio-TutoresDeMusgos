//INI SPEC-001
using System.Globalization;

namespace Tutores.Domain.Formatting;

public static class ClpFormatter
{
    // Formato numérico explícito e invariante para evitar dependencia del locale del navegador o SO.
    private static readonly NumberFormatInfo ClpNumberFormat = new()
    {
        NumberGroupSeparator = ".",
        NumberGroupSizes = [3],
        NumberDecimalDigits = 0
    };

    public static string Format(int amountClp) => Format((long)amountClp);

    public static string Format(long amountClp)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amountClp);
        return string.Concat("$", amountClp.ToString("N0", ClpNumberFormat));
    }
}
//FIN SPEC-001
