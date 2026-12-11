//INI SPEC-001
using System.Text.Json;
using Tutores.Domain.Entities;

namespace Tutores.Domain.Tests;

public class CatalogValidatorTests
{
    private static readonly JsonSerializerOptions WebJsonOptions = new(JsonSerializerDefaults.Web);

    private static IReadOnlyList<Product> CreateValidCatalog() =>
    [
        new Product
        {
            Id = "tutor-50",
            Slug = "tutor-50-cm-estandar",
            Name = "Tutor 50 cm (Estándar)",
            Category = ProductCategory.Tutor,
            HeightCm = 50,
            DiameterCm = 7,
            MeshApertureMm = 12,
            PriceClp = 6990,
            Image = "/images/productos/tutor-50-cm.webp",
            Alt = "Tutor vertical de musgo Sphagnum de 50 cm con malla plástica rígida.",
            ShortDescription = "Soporte de 50 cm con tramo de anclaje.",
            Featured = false
        },
        new Product
        {
            Id = "tutor-70",
            Slug = "tutor-70-cm-mediano",
            Name = "Tutor 70 cm (Mediano)",
            Category = ProductCategory.Tutor,
            HeightCm = 70,
            DiameterCm = 7,
            MeshApertureMm = 12,
            PriceClp = 8990,
            Image = "/images/productos/tutor-70-cm.webp",
            Alt = "Tutor vertical de musgo Sphagnum de 70 cm para Monstera.",
            ShortDescription = "Altura intermedia libre de óxido.",
            Featured = true
        },
        new Product
        {
            Id = "tutor-100",
            Slug = "tutor-100-cm-alto",
            Name = "Tutor 100 cm (Alto)",
            Category = ProductCategory.Tutor,
            HeightCm = 100,
            DiameterCm = 8,
            MeshApertureMm = 12,
            PriceClp = 11990,
            Image = "/images/productos/tutor-100-cm.webp",
            Alt = "Tutor vertical de musgo Sphagnum de 100 cm reforzado.",
            ShortDescription = "Tutor alto para ejemplares adultos.",
            Featured = true
        },
        new Product
        {
            Id = "pack-x2-70",
            Slug = "pack-x2-tutores-70-cm",
            Name = "Pack x2 (70 cm)",
            Category = ProductCategory.Pack,
            HeightCm = 70,
            DiameterCm = 7,
            MeshApertureMm = 12,
            PriceClp = 15990,
            Image = "/images/productos/pack-x2-70-cm.webp",
            Alt = "Pack de dos tutores de musgo Sphagnum de 70 cm.",
            ShortDescription = "Dos tutores medianos de 70 cm.",
            Featured = false
        },
        new Product
        {
            Id = "pack-x3-mix",
            Slug = "pack-x3-mix-50-70-100-cm",
            Name = "Pack x3 Mix (50+70+100 cm)",
            Category = ProductCategory.Pack,
            HeightCm = 100,
            DiameterCm = 8,
            MeshApertureMm = 12,
            PriceClp = 24990,
            Image = "/images/productos/pack-x3-mix.webp",
            Alt = "Pack mixto de tres tutores de musgo Sphagnum.",
            ShortDescription = "Set con 50 cm, 70 cm y 100 cm.",
            Featured = true
        }
    ];

    [Fact]
    [Trait("Requisito", "RF-1")]
    [Trait("Regla", "RN-01")]
    [Trait("Criterio", "CL-01")]
    public void RN01_CatalogValidator_CatalogoValidoConTutores50_70_100YPacks_RetornaSinErrores()
    {
        var catalog = CreateValidCatalog();

        var errors = CatalogValidator.Validate(catalog);

        Assert.Empty(errors);
        Assert.Contains(catalog, p => p.Category == ProductCategory.Tutor && p.HeightCm == 50);
        Assert.Contains(catalog, p => p.Category == ProductCategory.Tutor && p.HeightCm == 70);
        Assert.Contains(catalog, p => p.Category == ProductCategory.Tutor && p.HeightCm == 100);
        Assert.Contains(catalog, p => p.Category == ProductCategory.Pack);
    }

    [Fact]
    [Trait("Requisito", "RF-1")]
    [Trait("Regla", "RN-01")]
    [Trait("Criterio", "CL-01")]
    public void RN01_CatalogValidator_JsonConCategoriaTutorYPack_DeserializaYValidaSinErrores()
    {
        var json = """
        [
          {
            "id": "tutor-50",
            "slug": "tutor-50-cm-estandar",
            "name": "Tutor 50 cm (Estándar)",
            "category": "tutor",
            "heightCm": 50,
            "diameterCm": 7,
            "meshApertureMm": 12,
            "priceClp": 6990,
            "image": "/images/productos/tutor-50-cm.webp",
            "alt": "Tutor vertical de musgo Sphagnum de 50 cm.",
            "shortDescription": "Soporte de 50 cm.",
            "featured": false
          },
          {
            "id": "pack-x2-70",
            "slug": "pack-x2-tutores-70-cm",
            "name": "Pack x2 (70 cm)",
            "category": "pack",
            "heightCm": 70,
            "diameterCm": 7,
            "meshApertureMm": 12,
            "priceClp": 15990,
            "image": "/images/productos/pack-x2-70-cm.webp",
            "alt": "Pack de dos tutores de 70 cm.",
            "shortDescription": "Dos tutores medianos.",
            "featured": true
          }
        ]
        """;

        var products = JsonSerializer.Deserialize<List<Product>>(json, WebJsonOptions);

        Assert.NotNull(products);
        Assert.Equal(ProductCategory.Tutor, products[0].Category);
        Assert.Equal(ProductCategory.Pack, products[1].Category);
        Assert.Contains("\"tutor\"", JsonSerializer.Serialize(products[0], WebJsonOptions));
        Assert.Contains("\"pack\"", JsonSerializer.Serialize(products[1], WebJsonOptions));
        Assert.Empty(CatalogValidator.Validate(products));
    }

    [Fact]
    [Trait("Requisito", "RF-1")]
    [Trait("Regla", "RN-01")]
    public void RN01_CatalogValidator_CatalogoVacioONulo_RetornaError()
    {
        var nullErrors = CatalogValidator.Validate(null);
        var emptyErrors = CatalogValidator.Validate([]);

        Assert.Single(nullErrors);
        Assert.Contains("vacío", nullErrors[0], StringComparison.OrdinalIgnoreCase);
        Assert.Single(emptyErrors);
        Assert.Contains("vacío", emptyErrors[0], StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    [Trait("Requisito", "RF-1")]
    [Trait("Regla", "RN-01")]
    [Trait("Criterio", "CL-01")]
    public void RN01_CatalogValidator_IdDuplicado_RetornaError()
    {
        var catalog = CreateValidCatalog().ToList();
        catalog[1] = catalog[1] with { Id = "TUTOR-50" };

        var errors = CatalogValidator.Validate(catalog);

        Assert.Contains(errors, e => e.Contains("Id", StringComparison.Ordinal) && e.Contains("duplicado", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    [Trait("Requisito", "RF-1")]
    [Trait("Regla", "RN-01")]
    [Trait("Criterio", "CL-01")]
    public void RN01_CatalogValidator_SlugDuplicado_RetornaError()
    {
        var catalog = CreateValidCatalog().ToList();
        catalog[1] = catalog[1] with { Slug = "tutor-50-cm-estandar" };

        var errors = CatalogValidator.Validate(catalog);

        Assert.Contains(errors, e => e.Contains("Slug", StringComparison.Ordinal) && e.Contains("duplicado", StringComparison.OrdinalIgnoreCase));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1500)]
    [Trait("Requisito", "RF-1")]
    [Trait("Regla", "RN-01")]
    [Trait("Criterio", "CL-01")]
    public void RN01_CatalogValidator_PriceClpMenorOIgualACero_RetornaError(int invalidPrice)
    {
        var catalog = CreateValidCatalog().ToList();
        catalog[0] = catalog[0] with { PriceClp = invalidPrice };

        var errors = CatalogValidator.Validate(catalog);

        Assert.Contains(errors, e => e.Contains("PriceClp", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [Trait("Requisito", "RF-1")]
    [Trait("Regla", "RN-01")]
    [Trait("Criterio", "CL-01")]
    public void RN01_CatalogValidator_AltVacioOEspacios_RetornaError(string invalidAlt)
    {
        var catalog = CreateValidCatalog().ToList();
        catalog[0] = catalog[0] with { Alt = invalidAlt };

        var errors = CatalogValidator.Validate(catalog);

        Assert.Contains(errors, e => e.Contains("Alt", StringComparison.Ordinal));
    }

    [Fact]
    [Trait("Requisito", "RF-1")]
    [Trait("Regla", "RN-01")]
    public void RN01_CatalogValidator_CamposYDimensionesInvalidas_RetornaErroresEnEspanol()
    {
        var invalidProduct = new Product
        {
            Id = "",
            Slug = " ",
            Name = "",
            Category = ProductCategory.Tutor,
            HeightCm = 0,
            DiameterCm = -1,
            MeshApertureMm = 0,
            PriceClp = 5000,
            Alt = "Alt válido"
        };

        var errors = CatalogValidator.Validate([invalidProduct]);

        Assert.Equal(6, errors.Count);
        Assert.Contains(errors, e => e.Contains("Id", StringComparison.Ordinal));
        Assert.Contains(errors, e => e.Contains("Slug", StringComparison.Ordinal));
        Assert.Contains(errors, e => e.Contains("Name", StringComparison.Ordinal));
        Assert.Contains(errors, e => e.Contains("HeightCm", StringComparison.Ordinal));
        Assert.Contains(errors, e => e.Contains("DiameterCm", StringComparison.Ordinal));
        Assert.Contains(errors, e => e.Contains("MeshApertureMm", StringComparison.Ordinal));
    }
}
//FIN SPEC-001

//INI SPEC-002
public class CatalogQueriesTests
{
    private static Product CreateTutor(string id, int heightCm, bool featured) => new()
    {
        Id = id,
        Slug = $"{id}-slug",
        Name = $"Tutor {heightCm} cm",
        Category = ProductCategory.Tutor,
        HeightCm = heightCm,
        DiameterCm = 7,
        MeshApertureMm = 12,
        PriceClp = heightCm * 100,
        Image = $"/images/productos/{id}.webp",
        Alt = $"Tutor de {heightCm} cm.",
        ShortDescription = $"Descripción {heightCm} cm.",
        Featured = featured
    };

    private static Product CreatePack(string id, int heightCm, bool featured) => new()
    {
        Id = id,
        Slug = $"{id}-slug",
        Name = $"Pack {heightCm} cm",
        Category = ProductCategory.Pack,
        HeightCm = heightCm,
        DiameterCm = 7,
        MeshApertureMm = 12,
        PriceClp = 15990,
        Image = $"/images/productos/{id}.webp",
        Alt = $"Pack de {heightCm} cm.",
        ShortDescription = "Pack promocional.",
        Featured = featured
    };

    [Fact]
    [Trait("Requisito", "RF-4")]
    [Trait("Regla", "RN-01")]
    [Trait("Criterio", "CA-07")]
    public void RN01_GetIndividualTutorsByHeight_DesordenadoConPacks_RetornaSoloTutoresOrdenadosAscendente()
    {
        var products = new[]
        {
            CreateTutor("tutor-100", 100, true),
            CreatePack("pack-x2-70", 70, true),
            CreateTutor("tutor-50", 50, false),
            CreatePack("pack-x3-mix", 100, true),
            CreateTutor("tutor-70", 70, true)
        };

        var result = CatalogQueries.GetIndividualTutorsByHeight(products);

        Assert.Equal(3, result.Count);
        Assert.All(result, p => Assert.Equal(ProductCategory.Tutor, p.Category));
        Assert.Equal([50, 70, 100], result.Select(p => p.HeightCm).ToArray());
        Assert.Equal(["tutor-50", "tutor-70", "tutor-100"], result.Select(p => p.Id).ToArray());
    }

    [Fact]
    [Trait("Requisito", "RF-4")]
    [Trait("Regla", "RN-01")]
    [Trait("Criterio", "CA-07")]
    public void RN01_GetIndividualTutorsByHeight_IndependienteDeFeatured_IncluyeDestacadosYNoDestacados()
    {
        var products = new[]
        {
            CreateTutor("tutor-50", 50, false),
            CreateTutor("tutor-70", 70, false),
            CreateTutor("tutor-100", 100, false)
        };

        var result = CatalogQueries.GetIndividualTutorsByHeight(products);

        Assert.Equal(3, result.Count);
        Assert.Equal([50, 70, 100], result.Select(p => p.HeightCm).ToArray());
    }

    [Fact]
    [Trait("Requisito", "RF-4")]
    [Trait("Regla", "RN-01")]
    [Trait("Criterio", "CA-08")]
    public void RN01_GetIndividualTutorsByHeight_ListaNulaVaciaOConElementosNulos_DescartaNulosYRetornaVacio()
    {
        Assert.Empty(CatalogQueries.GetIndividualTutorsByHeight(null));
        Assert.Empty(CatalogQueries.GetIndividualTutorsByHeight([]));

        var withNulls = new Product[]
        {
            null!,
            CreatePack("pack-x2-70", 70, true),
            CreateTutor("tutor-70", 70, false),
            null!
        };

        var result = CatalogQueries.GetIndividualTutorsByHeight(withNulls);

        var single = Assert.Single(result);
        Assert.Equal("tutor-70", single.Id);
    }

    //INI SPEC-003
    [Fact]
    [Trait("Requisito", "RF-2")]
    [Trait("Regla", "RN-01")]
    [Trait("Criterio", "CA-09")]
    public void RN01_FilterByCategory_CategoriaNull_RetornaTodosEnOrdenYDescartaNulos()
    {
        var products = new Product[]
        {
            CreateTutor("tutor-50", 50, false),
            null!,
            CreatePack("pack-x2-70", 70, false),
            CreateTutor("tutor-70", 70, true),
            CreatePack("pack-x3-mix", 100, true)
        };

        var result = CatalogQueries.FilterByCategory(products, null);

        Assert.Equal(4, result.Count);
        Assert.Equal(["tutor-50", "pack-x2-70", "tutor-70", "pack-x3-mix"], result.Select(p => p.Id).ToArray());
    }

    [Fact]
    [Trait("Requisito", "RF-2")]
    [Trait("Regla", "RN-01")]
    [Trait("Criterio", "CA-09")]
    public void RN01_FilterByCategory_CategoriaTutor_RetornaSoloTutoresEnOrden()
    {
        var products = new[]
        {
            CreateTutor("tutor-100", 100, true),
            CreatePack("pack-x2-70", 70, false),
            CreateTutor("tutor-50", 50, false),
            CreateTutor("tutor-70", 70, true)
        };

        var result = CatalogQueries.FilterByCategory(products, ProductCategory.Tutor);

        Assert.Equal(3, result.Count);
        Assert.All(result, p => Assert.Equal(ProductCategory.Tutor, p.Category));
        Assert.Equal(["tutor-100", "tutor-50", "tutor-70"], result.Select(p => p.Id).ToArray());
    }

    [Fact]
    [Trait("Requisito", "RF-2")]
    [Trait("Regla", "RN-01")]
    [Trait("Criterio", "CA-09")]
    public void RN01_FilterByCategory_CategoriaPack_RetornaSoloPacksEnOrden()
    {
        var products = new[]
        {
            CreateTutor("tutor-50", 50, false),
            CreatePack("pack-x2-70", 70, false),
            CreateTutor("tutor-70", 70, true),
            CreatePack("pack-x3-mix", 100, true)
        };

        var result = CatalogQueries.FilterByCategory(products, ProductCategory.Pack);

        Assert.Equal(2, result.Count);
        Assert.All(result, p => Assert.Equal(ProductCategory.Pack, p.Category));
        Assert.Equal(["pack-x2-70", "pack-x3-mix"], result.Select(p => p.Id).ToArray());
    }

    [Fact]
    [Trait("Requisito", "RF-2")]
    [Trait("Regla", "RN-01")]
    public void RN01_FilterByCategory_ListaNulaOVacia_RetornaVacio()
    {
        Assert.Empty(CatalogQueries.FilterByCategory(null, null));
        Assert.Empty(CatalogQueries.FilterByCategory(null, ProductCategory.Tutor));
        Assert.Empty(CatalogQueries.FilterByCategory([], ProductCategory.Pack));
    }
    //FIN SPEC-003
}
//FIN SPEC-002
