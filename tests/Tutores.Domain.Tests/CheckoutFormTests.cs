//INI SPEC-006
using Tutores.Domain.Checkout;

namespace Tutores.Domain.Tests;

public class CheckoutFormTests
{
    [Fact]
    [Trait("Requisito", "RF-4")]
    [Trait("Regla", "RN-03")]
    public void RN03_CheckoutForm_DatosValidos_RetornaSinErrores()
    {
        var form = new CheckoutForm
        {
            CustomerName = "Camila Rojas",
            Commune = "Ñuñoa",
            Phone = "+56 9 8765 4321",
            Notes = "Dejar en conserjería."
        };

        var result = form.ValidateFields();

        Assert.True(result.IsValid);
        Assert.Empty(form.Validate());
    }

    [Fact]
    [Trait("Requisito", "RF-4")]
    [Trait("Regla", "RN-03")]
    public void RN03_CheckoutForm_TelefonoConCaracteresInvalidos_RetornaError()
    {
        var form = new CheckoutForm
        {
            CustomerName = "Camila Rojas",
            Commune = "Providencia",
            Phone = "91234567abc"
        };

        var result = form.ValidateFields();

        Assert.False(result.IsValid);
        Assert.NotNull(result.PhoneError);
    }

    [Theory]
    [InlineData("1234567")]
    [InlineData("1234567890123456")]
    [Trait("Requisito", "RF-4")]
    [Trait("Regla", "RN-03")]
    public void RN03_CheckoutForm_TelefonoFueraDeRangoDeDigitos_RetornaError(string phone)
    {
        var form = new CheckoutForm
        {
            CustomerName = "Camila Rojas",
            Commune = "Santiago",
            Phone = phone
        };

        var result = form.ValidateFields();

        Assert.False(result.IsValid);
        Assert.NotNull(result.PhoneError);
    }

    [Fact]
    [Trait("Requisito", "RF-4")]
    [Trait("Regla", "RN-03")]
    public void RN03_CheckoutForm_NombreYNotasExcedenLimite_RetornaErrores()
    {
        var form = new CheckoutForm
        {
            CustomerName = new string('a', CheckoutForm.MaxCustomerNameLength + 1),
            Commune = new string('b', CheckoutForm.MaxCommuneLength + 1),
            Phone = "+56 9 1234 5678",
            Notes = new string('c', CheckoutForm.MaxNotesLength + 1)
        };

        var result = form.ValidateFields();

        Assert.False(result.IsValid);
        Assert.NotNull(result.CustomerNameError);
        Assert.NotNull(result.CommuneError);
        Assert.NotNull(result.NotesError);
    }
}
//FIN SPEC-006