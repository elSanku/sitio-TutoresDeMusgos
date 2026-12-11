//INI SPEC-003
namespace Tutores.Domain.Checkout;

public static class SantiagoCommunes
{
    public const string SelectPlaceholder = "Selecciona una comuna";
    public const string OtherOption = "Otra comuna";

    public static IReadOnlyList<string> UrbanCommunes { get; } =
    [
        "Cerrillos",
        "Cerro Navia",
        "Conchalí",
        "El Bosque",
        "Estación Central",
        "Huechuraba",
        "Independencia",
        "La Cisterna",
        "La Florida",
        "La Granja",
        "La Pintana",
        "La Reina",
        "Las Condes",
        "Lo Barnechea",
        "Lo Espejo",
        "Lo Prado",
        "Macul",
        "Maipú",
        "Ñuñoa",
        "Pedro Aguirre Cerda",
        "Peñalolén",
        "Providencia",
        "Pudahuel",
        "Quilicura",
        "Quinta Normal",
        "Recoleta",
        "Renca",
        "San Joaquín",
        "San Miguel",
        "San Ramón",
        "Santiago",
        "Vitacura"
    ];

    public static string ResolveSelectedCommune(string? selectedOption, string? customCommune)
    {
        if (string.IsNullOrWhiteSpace(selectedOption))
        {
            return string.Empty;
        }

        var normalizedOption = selectedOption.Trim();
        if (string.Equals(normalizedOption, SelectPlaceholder, StringComparison.Ordinal))
        {
            return string.Empty;
        }

        if (string.Equals(normalizedOption, OtherOption, StringComparison.Ordinal))
        {
            return customCommune?.Trim() ?? string.Empty;
        }

        return normalizedOption;
    }
}
//FIN SPEC-003
