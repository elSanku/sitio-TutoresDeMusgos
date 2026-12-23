//INI SPEC-008
using System.Text.Json;
using Tutores.Domain.Entities;
using Tutores.Domain.Recommendations;
using Tutores.Domain.Seo;

namespace Tutores.Domain.Tests;

public class TutorRecommenderTests
{
    private static IReadOnlyList<Product> CreateCatalog() =>
    [
        new() { Id = "tutor-50", Slug = "tutor-50-cm-estandar", Name = "Tutor 50 cm (Estándar)", Category = ProductCategory.Tutor, HeightCm = 50, DiameterCm = 7, MeshApertureMm = 12, PriceClp = 6990, Alt = "Tutor 50" },
        new() { Id = "tutor-70", Slug = "tutor-70-cm-mediano", Name = "Tutor 70 cm (Mediano)", Category = ProductCategory.Tutor, HeightCm = 70, DiameterCm = 7, MeshApertureMm = 12, PriceClp = 8990, Alt = "Tutor 70" },
        new() { Id = "tutor-100", Slug = "tutor-100-cm-alto", Name = "Tutor 100 cm (Alto)", Category = ProductCategory.Tutor, HeightCm = 100, DiameterCm = 8, MeshApertureMm = 12, PriceClp = 11990, Alt = "Tutor 100" },
        new() { Id = "pack-x2-70", Slug = "pack-x2-tutores-70-cm", Name = "Pack x2 (70 cm)", Category = ProductCategory.Pack, HeightCm = 70, DiameterCm = 7, MeshApertureMm = 12, PriceClp = 15990, Alt = "Pack x2" }
    ];

    [Theory]
    [InlineData(PlantSpecies.Monstera, PlantHeightRange.Under40Cm, "tutor-50")]
    [InlineData(PlantSpecies.Philodendron, PlantHeightRange.From40To75Cm, "tutor-70")]
    [InlineData(PlantSpecies.Monstera, PlantHeightRange.Over75Cm, "tutor-100")]
    [InlineData(PlantSpecies.Potus, PlantHeightRange.Over75Cm, "pack-x2-70")]
    [InlineData(PlantSpecies.Syngonium, PlantHeightRange.Over75Cm, "pack-x2-70")]
    [Trait("Requisito", "RF-1")]
    public void RF1_Recommender_SeleccionaProductoEsperadoSegunEspecieYAltura(
        PlantSpecies species,
        PlantHeightRange range,
        string expectedId)
    {
        var recommendation = TutorRecommender.Recommend(species, range, CreateCatalog());

        Assert.NotNull(recommendation);
        Assert.Equal(expectedId, recommendation.Product.Id);
        Assert.False(string.IsNullOrWhiteSpace(recommendation.Reason));
        Assert.False(string.IsNullOrWhiteSpace(recommendation.Tip));
    }

    [Fact]
    [Trait("Requisito", "RF-1")]
    public void RF1_Recommender_CatalogoNuloOVacio_RetornaNull()
    {
        Assert.Null(TutorRecommender.Recommend(PlantSpecies.Monstera, PlantHeightRange.Under40Cm, null));
        Assert.Null(TutorRecommender.Recommend(PlantSpecies.Monstera, PlantHeightRange.Under40Cm, []));
    }

    [Fact]
    [Trait("Requisito", "RF-3")]
    public void RF3_Seo_BuildFaqJsonLd_SerializaSeisPreguntasEnFormatoFaqPage()
    {
        var json = SeoStructuredDataBuilder.BuildFaqJsonLd(FaqCatalog.DefaultItems);
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        Assert.Equal("FAQPage", root.GetProperty("@type").GetString());
        Assert.Equal(6, root.GetProperty("mainEntity").GetArrayLength());
    }
}
//FIN SPEC-008