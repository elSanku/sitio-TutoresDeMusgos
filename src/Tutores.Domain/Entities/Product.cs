//INI SPEC-001
using System.Text.Json.Serialization;

namespace Tutores.Domain.Entities;

[JsonConverter(typeof(JsonStringEnumConverter<ProductCategory>))]
public enum ProductCategory
{
    [JsonStringEnumMemberName("tutor")]
    Tutor,

    [JsonStringEnumMemberName("pack")]
    Pack
}

public sealed record Product
{
    public string Id { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public ProductCategory Category { get; init; } = ProductCategory.Tutor;
    public int HeightCm { get; init; }
    public int DiameterCm { get; init; }
    public int MeshApertureMm { get; init; }
    public int PriceClp { get; init; }
    public string Image { get; init; } = string.Empty;
    public string Alt { get; init; } = string.Empty;
    public string ShortDescription { get; init; } = string.Empty;
    public bool Featured { get; init; }
}

public static class CatalogValidator
{
    public static IReadOnlyList<string> Validate(IEnumerable<Product>? products)
    {
        if (products is null)
        {
            return ["El catálogo de productos no puede estar vacío."];
        }

        var errors = new List<string>();
        var seenIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var seenSlugs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var count = 0;

        foreach (var product in products)
        {
            var position = count + 1;
            count++;

            if (product is null)
            {
                errors.Add($"El producto en la posición {position} no puede ser nulo.");
                continue;
            }

            var label = string.IsNullOrWhiteSpace(product.Id)
                ? $"en la posición {position}"
                : $"'{product.Id.Trim()}'";

            if (string.IsNullOrWhiteSpace(product.Id))
            {
                errors.Add($"El producto en la posición {position} debe tener un Id no vacío.");
            }
            else if (!seenIds.Add(product.Id.Trim()))
            {
                errors.Add($"El Id '{product.Id.Trim()}' está duplicado en el catálogo.");
            }

            if (string.IsNullOrWhiteSpace(product.Slug))
            {
                errors.Add($"El producto {label} debe tener un Slug no vacío.");
            }
            else if (!seenSlugs.Add(product.Slug.Trim()))
            {
                errors.Add($"El Slug '{product.Slug.Trim()}' está duplicado en el catálogo.");
            }

            if (string.IsNullOrWhiteSpace(product.Name))
            {
                errors.Add($"El producto {label} debe tener un nombre (Name) no vacío.");
            }

            if (!Enum.IsDefined(product.Category))
            {
                errors.Add($"El producto {label} tiene una categoría inválida.");
            }

            if (product.HeightCm <= 0)
            {
                errors.Add($"El producto {label} debe tener una altura (HeightCm) mayor a 0.");
            }

            if (product.DiameterCm <= 0)
            {
                errors.Add($"El producto {label} debe tener un diámetro (DiameterCm) mayor a 0.");
            }

            if (product.MeshApertureMm <= 0)
            {
                errors.Add($"El producto {label} debe tener una apertura de malla (MeshApertureMm) mayor a 0.");
            }

            if (product.PriceClp <= 0)
            {
                errors.Add($"El producto {label} debe tener un precio en CLP (PriceClp) mayor a 0.");
            }

            if (string.IsNullOrWhiteSpace(product.Alt))
            {
                errors.Add($"El producto {label} debe tener un texto alternativo (Alt) obligatorio.");
            }
        }

        if (count == 0)
        {
            errors.Add("El catálogo de productos no puede estar vacío.");
        }

        return errors;
    }
}
//FIN SPEC-001

//INI SPEC-002
public static class CatalogQueries
{
    /// <summary>
    /// Retorna los tutores individuales del catálogo ordenados por altura ascendente,
    /// excluyendo packs y elementos nulos sin depender de Featured.
    /// </summary>
    public static IReadOnlyList<Product> GetIndividualTutorsByHeight(IEnumerable<Product>? products)
    {
        if (products is null)
        {
            return [];
        }

        return products
            .Where(static product => product is not null && product.Category == ProductCategory.Tutor)
            .OrderBy(static product => product.HeightCm)
            .ToArray();
    }

    //INI SPEC-003
    /// <summary>
    /// Filtra los productos del catálogo por categoría preservando el orden original
    /// y descartando elementos nulos. Si category es null, retorna todos los productos válidos.
    /// </summary>
    public static IReadOnlyList<Product> FilterByCategory(
        IEnumerable<Product>? products,
        ProductCategory? category)
    {
        if (products is null)
        {
            return [];
        }

        return products
            .Where(product => product is not null && (!category.HasValue || product.Category == category.Value))
            .ToArray();
    }
    //FIN SPEC-003
}
//FIN SPEC-002
