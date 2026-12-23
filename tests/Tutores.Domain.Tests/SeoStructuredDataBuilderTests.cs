//INI SPEC-007
using System.Text.Json;
using Tutores.Domain.Configuration;
using Tutores.Domain.Entities;
using Tutores.Domain.Seo;

namespace Tutores.Domain.Tests;

public class SeoStructuredDataBuilderTests
{
    //INI SPEC-009
    private static SiteConfig CreateConfig() => new()
    {
        BrandName = "El Wn de los Tutores",
        WhatsAppNumber = "+56 9 1234 5678",
        InstagramHandle = "@elwndelostutores",
        SiteBaseUrl = "https://elwndelostutores.cl/"
    };

    [Theory]
    [InlineData("/", "https://elwndelostutores.cl/")]
    [InlineData("", "https://elwndelostutores.cl/")]
    [InlineData("/productos", "https://elwndelostutores.cl/productos")]
    [InlineData("contacto", "https://elwndelostutores.cl/contacto")]
    //FIN SPEC-009
    [Trait("Requisito", "RF-3")]
    public void RF3_Seo_BuildCanonicalUrl_NormalizaRutasSinBarrasDuplicadas(string relativePath, string expected)
    {
        var actual = SeoStructuredDataBuilder.BuildCanonicalUrl(CreateConfig(), relativePath);
        Assert.Equal(expected, actual);
    }

    [Fact]
    [Trait("Requisito", "RF-4")]
    public void RF4_Seo_BuildLocalBusinessJsonLd_IncluyeDatosDeSantiagoYMarca()
    {
        var json = SeoStructuredDataBuilder.BuildLocalBusinessJsonLd(CreateConfig());
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        Assert.Equal("Store", root.GetProperty("@type").GetString());
        //INI SPEC-009
        Assert.Equal("El Wn de los Tutores", root.GetProperty("name").GetString());
        Assert.Equal("+56912345678", root.GetProperty("telephone").GetString());
        Assert.Equal("Santiago", root.GetProperty("address").GetProperty("addressLocality").GetString());
        Assert.Equal("CL", root.GetProperty("address").GetProperty("addressCountry").GetString());
        Assert.Equal("https://elwndelostutores.cl/images/og-tutores.jpg", root.GetProperty("image").GetString());
        //FIN SPEC-009
    }

    [Fact]
    [Trait("Requisito", "RF-4")]
    public void RF4_Seo_BuildCatalogJsonLd_GeneraProductosConOfertaEnClp()
    {
        var products = new[]
        {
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
                Image = "images/productos/tutor-70.webp",
                Alt = "Tutor vertical de 70 cm",
                ShortDescription = "Altura intermedia con musgo Sphagnum."
            }
        };

        var json = SeoStructuredDataBuilder.BuildCatalogJsonLd(CreateConfig(), products);
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        Assert.Equal("ItemList", root.GetProperty("@type").GetString());
        Assert.Equal(1, root.GetProperty("numberOfItems").GetInt32());

        var item = root.GetProperty("itemListElement")[0].GetProperty("item");
        Assert.Equal("Product", item.GetProperty("@type").GetString());
        Assert.Equal("Tutor 70 cm (Mediano)", item.GetProperty("name").GetString());
        Assert.Equal("CLP", item.GetProperty("offers").GetProperty("priceCurrency").GetString());
        Assert.Equal(8990, item.GetProperty("offers").GetProperty("price").GetInt32());
    }

    //INI SPEC-009
    [Fact]
    [Trait("Requisito", "RF-2")]
    [Trait("Criterio", "CA-02")]
    public void RF4_Seo_BuildCatalogJsonLd_EscapaCierreDeScriptSinInvalidarJson()
    {
        const string maliciousDescription = "</script><script>alert(1)</script>";
        var products = new[]
        {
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
                Image = "images/productos/tutor-70.webp",
                Alt = "Tutor vertical de 70 cm",
                ShortDescription = maliciousDescription
            }
        };

        var json = SeoStructuredDataBuilder.BuildCatalogJsonLd(CreateConfig(), products);

        Assert.DoesNotContain("</script", json, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("<\\/script>", json, StringComparison.Ordinal);

        using var doc = JsonDocument.Parse(json);
        var description = doc.RootElement
            .GetProperty("itemListElement")[0]
            .GetProperty("item")
            .GetProperty("description")
            .GetString();
        Assert.Equal(maliciousDescription, description);
    }
    //FIN SPEC-009
}
//FIN SPEC-007