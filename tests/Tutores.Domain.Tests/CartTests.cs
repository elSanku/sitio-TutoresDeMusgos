//INI SPEC-001
using Tutores.Domain.Entities;
using Tutores.Domain.Formatting;

namespace Tutores.Domain.Tests;

public class CartTests
{
    private static IReadOnlyDictionary<string, Product> CreateCatalog() =>
        new Dictionary<string, Product>(StringComparer.OrdinalIgnoreCase)
        {
            ["tutor-50"] = new Product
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
                Alt = "Tutor vertical de musgo Sphagnum de 50 cm.",
                ShortDescription = "Soporte de 50 cm.",
                Featured = false
            },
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
    [Trait("Requisito", "RF-3")]
    [Trait("Regla", "RN-03")]
    [Trait("Transicion", "TR-01")]
    [Trait("Criterio", "CA-01")]
    [Trait("Criterio", "CL-02")]
    public void RN03_Cart_AddItem_MismoProductoYPack_AcumulaCantidadYCalculaTotalClp()
    {
        var catalog = CreateCatalog();
        var cart = new Cart();

        var firstAdd = cart.AddItem("tutor-70", 1, catalog);
        var secondAdd = cart.AddItem("tutor-70", 1, catalog);
        var packAdd = cart.AddItem("pack-x2-70", 1, catalog);

        Assert.True(firstAdd.IsSuccess);
        Assert.True(secondAdd.IsSuccess);
        Assert.True(packAdd.IsSuccess);
        Assert.Equal(2, cart.Items.Count);
        Assert.Equal(2, cart.Items.Single(i => i.ProductId == "tutor-70").Quantity);
        Assert.Equal(1, cart.Items.Single(i => i.ProductId == "pack-x2-70").Quantity);
        Assert.Equal(3, cart.GetTotalUnits());

        var totalClp = cart.CalculateTotalClp(catalog);
        Assert.Equal(33970L, totalClp);
        Assert.Equal("$33.970", ClpFormatter.Format(totalClp));
    }

    [Fact]
    [Trait("Requisito", "RF-3")]
    [Trait("Regla", "RN-03")]
    [Trait("Transicion", "TR-01")]
    public void RN03_Cart_AddItem_SuperaTope99_LimitaA99UnidadesSinDesbordar()
    {
        var catalog = CreateCatalog();
        var cart = new Cart();

        Assert.True(cart.AddItem("tutor-50", 80, catalog).IsSuccess);
        Assert.True(cart.AddItem("tutor-50", 30, catalog).IsSuccess);
        Assert.Equal(Cart.MaxQuantityPerItem, cart.Items.Single(i => i.ProductId == "tutor-50").Quantity);

        Assert.True(cart.AddItem("tutor-70", 150, catalog).IsSuccess);
        Assert.Equal(Cart.MaxQuantityPerItem, cart.Items.Single(i => i.ProductId == "tutor-70").Quantity);

        Assert.True(cart.AddItem("tutor-70", int.MaxValue, catalog).IsSuccess);
        Assert.Equal(Cart.MaxQuantityPerItem, cart.Items.Single(i => i.ProductId == "tutor-70").Quantity);
    }

    [Theory]
    [InlineData("producto-inexistente", 1)]
    [InlineData("", 1)]
    [InlineData("   ", 2)]
    [InlineData("tutor-50", 0)]
    [InlineData("tutor-50", -4)]
    [Trait("Requisito", "RF-3")]
    [Trait("Regla", "RN-03")]
    [Trait("Transicion", "TR-01")]
    [Trait("Criterio", "CL-02")]
    public void RN03_Cart_AddItem_Invalido_RechazaSinAlterarEstadoPrevio(string invalidProductId, int invalidQuantity)
    {
        var catalog = CreateCatalog();
        var cart = new Cart();
        cart.AddItem("tutor-70", 2, catalog);

        var result = cart.AddItem(invalidProductId, invalidQuantity, catalog);

        Assert.False(result.IsSuccess);
        Assert.False(string.IsNullOrWhiteSpace(result.ErrorMessage));
        Assert.Single(cart.Items);
        Assert.Equal("tutor-70", cart.Items[0].ProductId);
        Assert.Equal(2, cart.Items[0].Quantity);
        Assert.Equal(2, cart.GetTotalUnits());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-50)]
    [Trait("Requisito", "RF-3")]
    [Trait("Regla", "RN-03")]
    [Trait("Criterio", "CL-02")]
    public void RN03_Cart_UpdateQuantity_MenorA1_EliminaItemDeFormaIdempotente(int targetQuantity)
    {
        var catalog = CreateCatalog();
        var cart = new Cart();
        cart.AddItem("tutor-70", 2, catalog);
        cart.AddItem("pack-x2-70", 1, catalog);

        var firstUpdate = cart.UpdateQuantity("tutor-70", targetQuantity, catalog);
        var idempotentUpdate = cart.UpdateQuantity("tutor-70", targetQuantity, catalog);

        Assert.True(firstUpdate.IsSuccess);
        Assert.True(idempotentUpdate.IsSuccess);
        Assert.Single(cart.Items);
        Assert.Equal("pack-x2-70", cart.Items[0].ProductId);
        Assert.Equal(1, cart.GetTotalUnits());
    }

    [Fact]
    [Trait("Requisito", "RF-3")]
    [Trait("Regla", "RN-03")]
    [Trait("Transicion", "TR-01")]
    public void RN03_Cart_UpdateQuantity_ValidaExistenciaEnCatalogoYTope99()
    {
        var catalog = CreateCatalog();
        var cart = new Cart();
        cart.AddItem("tutor-50", 2, catalog);

        var clampedResult = cart.UpdateQuantity("tutor-50", 120, catalog);
        var invalidResult = cart.UpdateQuantity("no-existe", 3, catalog);

        Assert.True(clampedResult.IsSuccess);
        Assert.False(invalidResult.IsSuccess);
        Assert.False(string.IsNullOrWhiteSpace(invalidResult.ErrorMessage));
        Assert.Single(cart.Items);
        Assert.Equal(Cart.MaxQuantityPerItem, cart.Items[0].Quantity);
    }

    [Fact]
    [Trait("Requisito", "RF-3")]
    [Trait("Regla", "RN-03")]
    public void RN03_Cart_RemoveItem_PresenteYAusente_EsIdempotente()
    {
        var catalog = CreateCatalog();
        var cart = new Cart();
        cart.AddItem("tutor-50", 1, catalog);

        var removedExisting = cart.RemoveItem("tutor-50");
        var removedMissing = cart.RemoveItem("tutor-50");
        var removedBlank = cart.RemoveItem(" ");

        Assert.True(removedExisting);
        Assert.False(removedMissing);
        Assert.False(removedBlank);
        Assert.Empty(cart.Items);
        Assert.Equal(0, cart.GetTotalUnits());
    }

    [Fact]
    [Trait("Requisito", "RF-3")]
    [Trait("Regla", "RN-03")]
    public void RN03_Cart_Clear_VaciaTodosLosItemsYDejaTotalEnCero()
    {
        var catalog = CreateCatalog();
        var cart = new Cart();
        cart.AddItem("tutor-50", 2, catalog);
        cart.AddItem("pack-x2-70", 1, catalog);

        cart.Clear();

        Assert.Empty(cart.Items);
        Assert.Equal(0, cart.GetTotalUnits());
        Assert.Equal(0L, cart.CalculateTotalClp(catalog));
    }

    [Fact]
    [Trait("Requisito", "RF-3")]
    [Trait("Regla", "RN-03")]
    [Trait("Criterio", "CL-02")]
    public void RN03_Cart_Sanitize_DatosCorruptosYDuplicados_DescartaInvalidosYAcumulaHasta99()
    {
        var catalog = CreateCatalog();
        CartItem[] rawItems =
        [
            null!,
            new CartItem(null!, 2),
            new CartItem("   ", 3),
            new CartItem("inexistente", 4),
            new CartItem("tutor-50", 0),
            new CartItem("tutor-50", -5),
            new CartItem("tutor-70", 60),
            new CartItem("TUTOR-70", 50),
            new CartItem("pack-x2-70", 2)
        ];

        var sanitized = Cart.Sanitize(rawItems, catalog);
        var sanitizedNull = Cart.Sanitize(null, catalog);

        Assert.Empty(sanitizedNull.Items);
        Assert.Equal(2, sanitized.Items.Count);
        Assert.Equal(99, sanitized.Items.Single(i => i.ProductId == "tutor-70").Quantity);
        Assert.Equal(2, sanitized.Items.Single(i => i.ProductId == "pack-x2-70").Quantity);
        Assert.Equal(101, sanitized.GetTotalUnits());
        Assert.Equal(99L * 8990 + 2L * 15990, sanitized.CalculateTotalClp(catalog));
    }

    [Fact]
    [Trait("Requisito", "RF-2")]
    [Trait("Requisito", "RF-3")]
    [Trait("Regla", "RN-02")]
    [Trait("Regla", "RN-03")]
    public void RN03_Cart_CalculateTotalClp_MontosAltos_RetornaLongSinDesbordarInt()
    {
        var highPriceCatalog = new Dictionary<string, Product>(StringComparer.OrdinalIgnoreCase)
        {
            ["pack-mayorista"] = new Product
            {
                Id = "pack-mayorista",
                Slug = "pack-mayorista",
                Name = "Pack Mayorista",
                Category = ProductCategory.Pack,
                HeightCm = 100,
                DiameterCm = 8,
                MeshApertureMm = 12,
                PriceClp = 50_000_000,
                Image = "/images/productos/pack.webp",
                Alt = "Pack mayorista de tutores.",
                ShortDescription = "Pack mayorista.",
                Featured = false
            }
        };
        var cart = new Cart();
        cart.AddItem("pack-mayorista", 99, highPriceCatalog);

        var totalClp = cart.CalculateTotalClp(highPriceCatalog);

        Assert.Equal(4_950_000_000L, totalClp);
    }
}
//FIN SPEC-001
