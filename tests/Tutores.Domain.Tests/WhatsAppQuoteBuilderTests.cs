//INI SPEC-001
using Tutores.Domain.Checkout;
using Tutores.Domain.Configuration;
using Tutores.Domain.Entities;

namespace Tutores.Domain.Tests;

public class WhatsAppQuoteBuilderTests
{
    private static IReadOnlyDictionary<string, Product> CreateCatalog() =>
        new Dictionary<string, Product>(StringComparer.OrdinalIgnoreCase)
        {
            ["tutor-70"] = new Product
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
                Alt = "Tutor vertical de musgo Sphagnum de 70 cm.",
                ShortDescription = "Soporte de 70 cm.",
                Featured = true
            },
            ["pack-x2-70"] = new Product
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
                Alt = "Pack de dos tutores de 70 cm.",
                ShortDescription = "Dos tutores de 70 cm.",
                Featured = false
            }
        };

    [Fact]
    [Trait("Requisito", "RF-4")]
    [Trait("Regla", "RN-04")]
    [Trait("Transicion", "TR-02")]
    [Trait("Criterio", "CA-02")]
    public void RN04_WhatsApp_BuildQuote_DatosValidosYCaracteresEspeciales_GeneraUrlSeguraYConservaCarrito()
    {
        var catalog = CreateCatalog();
        var cart = new Cart();
        cart.AddItem("tutor-70", 2, catalog);
        cart.AddItem("pack-x2-70", 1, catalog);

        var form = new CheckoutForm
        {
            CustomerName = "  Ana Ñancupil  ",
            Commune = "  Ñuñoa  ",
            Phone = "  +56 9 8765 4321  ",
            Notes = "  Depto 402 & timbre malo?  "
        };
        var config = new SiteConfig
        {
            BrandName = "Musgo Vivo",
            WhatsAppNumber = "+56 9 0000 0000"
        };

        var result = WhatsAppQuoteBuilder.BuildQuote(cart, catalog, form, config);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Errors);
        Assert.NotNull(result.Url);
        Assert.NotNull(result.Message);

        Assert.StartsWith("https://wa.me/56900000000?text=", result.Url, StringComparison.Ordinal);

        const string prefix = "https://wa.me/56900000000?text=";
        var encodedText = result.Url[prefix.Length..];
        Assert.DoesNotContain("&", encodedText, StringComparison.Ordinal);
        Assert.DoesNotContain("?", encodedText, StringComparison.Ordinal);
        Assert.DoesNotContain("#", encodedText, StringComparison.Ordinal);
        Assert.DoesNotContain("+", encodedText, StringComparison.Ordinal);
        Assert.DoesNotContain(" ", encodedText, StringComparison.Ordinal);

        var decodedMessage = Uri.UnescapeDataString(encodedText);
        Assert.Equal(result.Message, decodedMessage);
        Assert.Contains("Musgo Vivo", decodedMessage, StringComparison.Ordinal);
        Assert.Contains("2 x Tutor 70 cm (Mediano): $17.980", decodedMessage, StringComparison.Ordinal);
        Assert.Contains("1 x Pack x2 (70 cm): $15.990", decodedMessage, StringComparison.Ordinal);
        Assert.Contains("Total: $33.970", decodedMessage, StringComparison.Ordinal);
        Assert.Contains("Nombre: Ana Ñancupil", decodedMessage, StringComparison.Ordinal);
        Assert.Contains("Comuna: Ñuñoa", decodedMessage, StringComparison.Ordinal);
        Assert.Contains("Teléfono: +56 9 8765 4321", decodedMessage, StringComparison.Ordinal);
        Assert.Contains("Notas: Depto 402 & timbre malo?", decodedMessage, StringComparison.Ordinal);

        // El carrito permanece intacto tras generar el enlace hacia WhatsApp (RN-04, TR-02).
        Assert.Equal(2, cart.Items.Count);
        Assert.Equal(3, cart.GetTotalUnits());
        Assert.Equal(33970L, cart.CalculateTotalClp(catalog));
    }

    [Fact]
    [Trait("Requisito", "RF-5")]
    [Trait("Regla", "RN-04")]
    [Trait("Transicion", "TR-02")]
    [Trait("Criterio", "CA-03")]
    public void RN04_WhatsApp_BuildQuote_CarritoVacio_RechazaConErrorEnEspanol()
    {
        var catalog = CreateCatalog();
        var emptyCart = new Cart();
        var form = new CheckoutForm
        {
            CustomerName = "Ana Ñancupil",
            Commune = "Ñuñoa",
            Phone = "+56 9 8765 4321"
        };

        var result = WhatsAppQuoteBuilder.BuildQuote(emptyCart, catalog, form, new SiteConfig());

        Assert.False(result.IsSuccess);
        Assert.Null(result.Url);
        Assert.Null(result.Message);
        Assert.Contains(result.Errors, e => e.Contains("carrito", StringComparison.OrdinalIgnoreCase));
    }

    [Theory]
    [InlineData("   ", "Ñuñoa", "912345678", "nombre")]
    [InlineData("Ana Ñancupil", "   ", "912345678", "comuna")]
    [InlineData("Ana Ñancupil", "Ñuñoa", "   ", "teléfono")]
    [InlineData("Ana Ñancupil", "Ñuñoa", "+56 9 1234", "8 dígitos")]
    [InlineData("Ana Ñancupil", "Ñuñoa", "1234567", "8 dígitos")]
    [Trait("Requisito", "RF-5")]
    [Trait("Regla", "RN-04")]
    [Trait("Transicion", "TR-02")]
    [Trait("Criterio", "CA-03")]
    public void RN04_WhatsApp_BuildQuote_CamposInvalidosOTelefonoCorto_RechazaConErroresEnEspanol(
        string customerName,
        string commune,
        string phone,
        string expectedFragment)
    {
        var catalog = CreateCatalog();
        var cart = new Cart();
        cart.AddItem("tutor-70", 1, catalog);

        var form = new CheckoutForm
        {
            CustomerName = customerName,
            Commune = commune,
            Phone = phone
        };

        var result = WhatsAppQuoteBuilder.BuildQuote(cart, catalog, form, new SiteConfig());

        Assert.False(result.IsSuccess);
        Assert.Null(result.Url);
        Assert.Contains(result.Errors, e => e.Contains(expectedFragment, StringComparison.OrdinalIgnoreCase));
        Assert.Single(cart.Items);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [Trait("Requisito", "RF-4")]
    [Trait("Regla", "RN-04")]
    public void RN04_WhatsApp_BuildQuote_SinNotas_OmiteLineaDeNotasLimpiamente(string? notes)
    {
        var catalog = CreateCatalog();
        var cart = new Cart();
        cart.AddItem("tutor-70", 1, catalog);

        var form = new CheckoutForm
        {
            CustomerName = "Carlos Pérez",
            Commune = "Providencia",
            Phone = "912345678",
            Notes = notes
        };

        var result = WhatsAppQuoteBuilder.BuildQuote(cart, catalog, form, new SiteConfig());

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Message);
        Assert.DoesNotContain("Notas:", result.Message, StringComparison.Ordinal);
        Assert.EndsWith("Teléfono: 912345678", result.Message, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Requisito", "RF-4")]
    [Trait("Regla", "RN-04")]
    public void RN04_WhatsApp_BuildQuote_ConfigWhatsAppSinDigitos_RechazaConErrorEnEspanol()
    {
        var catalog = CreateCatalog();
        var cart = new Cart();
        cart.AddItem("tutor-70", 1, catalog);

        var form = new CheckoutForm
        {
            CustomerName = "Carlos Pérez",
            Commune = "Providencia",
            Phone = "912345678"
        };
        var invalidConfig = new SiteConfig { WhatsAppNumber = "---" };

        var result = WhatsAppQuoteBuilder.BuildQuote(cart, catalog, form, invalidConfig);

        Assert.False(result.IsSuccess);
        Assert.Null(result.Url);
        Assert.Contains(result.Errors, e => e.Contains("WhatsApp", StringComparison.OrdinalIgnoreCase));
    }
}
//FIN SPEC-001
