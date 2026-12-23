//INI SPEC-008
using Tutores.Domain.Entities;

namespace Tutores.Domain.Recommendations;

public enum PlantSpecies
{
    Monstera,
    Philodendron,
    Potus,
    Syngonium
}

public enum PlantHeightRange
{
    Under40Cm,
    From40To75Cm,
    Over75Cm
}

public sealed record TutorRecommendation(
    Product Product,
    string Reason,
    string Tip);

public static class TutorRecommender
{
    public static IReadOnlyList<(PlantSpecies Species, string Label)> SpeciesOptions { get; } =
    [
        (PlantSpecies.Monstera, "Monstera"),
        (PlantSpecies.Philodendron, "Philodendron"),
        (PlantSpecies.Potus, "Potus (Epipremnum)"),
        (PlantSpecies.Syngonium, "Syngonium")
    ];

    public static IReadOnlyList<(PlantHeightRange Range, string Label)> HeightOptions { get; } =
    [
        (PlantHeightRange.Under40Cm, "Menos de 40 cm"),
        (PlantHeightRange.From40To75Cm, "Entre 40 y 75 cm"),
        (PlantHeightRange.Over75Cm, "Más de 75 cm")
    ];

    public static TutorRecommendation? Recommend(
        PlantSpecies species,
        PlantHeightRange heightRange,
        IEnumerable<Product>? catalog)
    {
        if (catalog is null)
        {
            return null;
        }

        var byId = new Dictionary<string, Product>(StringComparer.OrdinalIgnoreCase);
        Product? firstFallback = null;
        foreach (var product in catalog)
        {
            if (product is null || string.IsNullOrWhiteSpace(product.Id))
            {
                continue;
            }

            firstFallback ??= product;
            byId[product.Id.Trim()] = product;
        }

        if (byId.Count == 0)
        {
            return null;
        }

        var preferredId = heightRange switch
        {
            PlantHeightRange.Under40Cm => "tutor-50",
            PlantHeightRange.From40To75Cm => "tutor-70",
            PlantHeightRange.Over75Cm when species is PlantSpecies.Potus or PlantSpecies.Syngonium => "pack-x2-70",
            PlantHeightRange.Over75Cm => "tutor-100",
            _ => "tutor-70"
        };

        if (!byId.TryGetValue(preferredId, out var matched))
        {
            if (preferredId == "pack-x2-70" && byId.TryGetValue("tutor-100", out var altoFallback))
            {
                matched = altoFallback;
            }
            else
            {
                matched = firstFallback!;
            }
        }

        var speciesName = GetSpeciesLabel(species);
        var (reason, tip) = (heightRange, species) switch
        {
            (PlantHeightRange.Under40Cm, _) => (
                $"Para tu {speciesName} joven de menos de 40 cm, el tutor de 50 cm deja margen de crecimiento sin sobrecargar la maceta.",
                "Entierra el tramo inferior libre de musgo hasta el fondo de la maceta para darle estabilidad desde el primer día."
            ),
            (PlantHeightRange.From40To75Cm, _) => (
                $"Con una altura intermedia de 40 a 75 cm, el tutor de 70 cm acompaña los próximos nudos activos de tu {speciesName}.",
                "Humedece el Sphagnum antes de guiar el tallo y apoya los nudos con raíces aéreas contra la malla."
            ),
            (PlantHeightRange.Over75Cm, PlantSpecies.Potus or PlantSpecies.Syngonium) => (
                $"Tu {speciesName} supera los 75 cm y crece rápido en longitud: dos módulos apilables de 70 cm te dan hasta 140 cm de soporte continuo.",
                "Instala el primer módulo en el sustrato y acopla el segundo arriba sin herramientas cuando el tallo alcance el borde."
            ),
            (PlantHeightRange.Over75Cm, _) => (
                $"Para una {speciesName} adulta sobre 75 cm, el tutor de 100 cm con diámetro de 8 cm soporta tallos pesados y hojas de mayor tamaño.",
                "Compacta bien el sustrato alrededor de la base sin musgo y mantén el riego lento desde la parte superior."
            ),
            _ => (
                $"El modelo {matched.Name} se adapta al crecimiento vertical de tu {speciesName}.",
                "Recuerda hidratar el musgo de forma uniforme antes de fijar los tallos."
            )
        };

        return new TutorRecommendation(matched, reason, tip);
    }

    private static string GetSpeciesLabel(PlantSpecies species) => species switch
    {
        PlantSpecies.Monstera => "Monstera",
        PlantSpecies.Philodendron => "Philodendron",
        PlantSpecies.Potus => "Potus",
        PlantSpecies.Syngonium => "Syngonium",
        _ => "trepadora"
    };
}
//FIN SPEC-008