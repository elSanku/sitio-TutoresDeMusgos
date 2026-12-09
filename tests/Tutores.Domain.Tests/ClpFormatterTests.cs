//INI SPEC-001
using System.Globalization;
using Tutores.Domain.Formatting;

namespace Tutores.Domain.Tests;

public class ClpFormatterTests
{
    [Theory]
    [InlineData(0, "$0")]
    [InlineData(8990, "$8.990")]
    [InlineData(33970, "$33.970")]
    [InlineData(1234567, "$1.234.567")]
    [Trait("Requisito", "RF-2")]
    [Trait("Regla", "RN-02")]
    [Trait("Criterio", "CA-01")]
    [Trait("Criterio", "CL-03")]
    public void RN02_ClpFormatter_MontosEnterosValidos_FormateaConSeparadorDeMilesYSimboloPeso(
        int amountClp,
        string expected)
    {
        var formatted = ClpFormatter.Format(amountClp);

        Assert.Equal(expected, formatted);
    }

    [Fact]
    [Trait("Requisito", "RF-2")]
    [Trait("Regla", "RN-02")]
    [Trait("Criterio", "CL-03")]
    public void RN02_ClpFormatter_MontoEnteroLargoValido_FormateaSinDecimales()
    {
        var formatted = ClpFormatter.Format(2500000000L);

        Assert.Equal("$2.500.000.000", formatted);
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("fr-FR")]
    [InlineData("es-MX")]
    [Trait("Requisito", "RF-2")]
    [Trait("Regla", "RN-02")]
    [Trait("Criterio", "CL-03")]
    public void RN02_ClpFormatter_DistintasCulturasActivas_EsIndependienteDelLocale(string cultureName)
    {
        var previousCulture = CultureInfo.CurrentCulture;
        var previousUiCulture = CultureInfo.CurrentUICulture;

        try
        {
            var testCulture = CultureInfo.GetCultureInfo(cultureName);
            CultureInfo.CurrentCulture = testCulture;
            CultureInfo.CurrentUICulture = testCulture;

            Assert.Equal("$0", ClpFormatter.Format(0));
            Assert.Equal("$8.990", ClpFormatter.Format(8990));
            Assert.Equal("$33.970", ClpFormatter.Format(33970));
            Assert.Equal("$1.234.567", ClpFormatter.Format(1234567));
        }
        finally
        {
            CultureInfo.CurrentCulture = previousCulture;
            CultureInfo.CurrentUICulture = previousUiCulture;
        }
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-8990)]
    [InlineData(int.MinValue)]
    [Trait("Requisito", "RF-2")]
    [Trait("Regla", "RN-02")]
    public void RN02_ClpFormatter_MontoNegativo_LanzaArgumentOutOfRangeException(int invalidAmountClp)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => ClpFormatter.Format(invalidAmountClp));

        Assert.Equal("amountClp", exception.ParamName);
    }

    [Fact]
    [Trait("Requisito", "RF-2")]
    [Trait("Regla", "RN-02")]
    public void RN02_ClpFormatter_MontoLargoNegativo_LanzaArgumentOutOfRangeException()
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => ClpFormatter.Format(-1L));

        Assert.Equal("amountClp", exception.ParamName);
    }
}
//FIN SPEC-001
