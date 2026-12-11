//INI SPEC-003
using System.Globalization;
using Tutores.Domain.Checkout;

namespace Tutores.Domain.Tests;

public class SantiagoCommunesTests
{
    [Fact]
    [Trait("Requisito", "RF-6")]
    [Trait("Regla", "RN-04")]
    [Trait("Criterio", "CA-11")]
    public void RN04_SantiagoCommunes_UrbanCommunes_Contiene32ComunasSinDuplicadosEnOrdenAlfabeticoEspanol()
    {
        var communes = SantiagoCommunes.UrbanCommunes;
        var spanishComparer = StringComparer.Create(new CultureInfo("es-CL"), ignoreCase: false);

        Assert.Equal(32, communes.Count);
        Assert.All(communes, c => Assert.False(string.IsNullOrWhiteSpace(c)));
        Assert.Equal(communes.Count, communes.Distinct(StringComparer.OrdinalIgnoreCase).Count());
        Assert.Equal(communes.OrderBy(c => c, spanishComparer).ToArray(), communes.ToArray());
        Assert.Contains("Ñuñoa", communes);
        Assert.Contains("Providencia", communes);
        Assert.Contains("Santiago", communes);
    }

    [Theory]
    [InlineData("Providencia", "Pirque", "Providencia")]
    [InlineData("  Ñuñoa  ", "San Bernardo", "Ñuñoa")]
    [Trait("Requisito", "RF-6")]
    [Trait("Regla", "RN-04")]
    [Trait("Criterio", "CA-11")]
    public void RN04_SantiagoCommunes_ResolveSelectedCommune_ComunaDeLista_DescartaTextoManualPrevio(
        string selectedOption,
        string customCommune,
        string expected)
    {
        var resolved = SantiagoCommunes.ResolveSelectedCommune(selectedOption, customCommune);

        Assert.Equal(expected, resolved);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [Trait("Requisito", "RF-7")]
    [Trait("Regla", "RN-04")]
    [Trait("Criterio", "CA-11")]
    public void RN04_SantiagoCommunes_ResolveSelectedCommune_OtraComunaVaciaOEspacios_RetornaVacio(string? customCommune)
    {
        var resolved = SantiagoCommunes.ResolveSelectedCommune(SantiagoCommunes.OtherOption, customCommune);

        Assert.Equal(string.Empty, resolved);
    }

    [Fact]
    [Trait("Requisito", "RF-6")]
    [Trait("Regla", "RN-04")]
    [Trait("Criterio", "CA-11")]
    public void RN04_SantiagoCommunes_ResolveSelectedCommune_OtraComunaConTexto_RetornaTextoRecortado()
    {
        var resolved = SantiagoCommunes.ResolveSelectedCommune(SantiagoCommunes.OtherOption, "  Pirque  ");

        Assert.Equal("Pirque", resolved);
    }

    [Theory]
    [InlineData(SantiagoCommunes.SelectPlaceholder)]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [Trait("Requisito", "RF-7")]
    [Trait("Regla", "RN-04")]
    [Trait("Criterio", "CA-11")]
    public void RN04_SantiagoCommunes_ResolveSelectedCommune_PlaceholderOVacio_RetornaVacio(string? selectedOption)
    {
        var resolved = SantiagoCommunes.ResolveSelectedCommune(selectedOption, "Pirque");

        Assert.Equal(string.Empty, resolved);
    }
}
//FIN SPEC-003
