//INI SPEC-004
using Tutores.Domain.Checkout;
using Tutores.Domain.Configuration;

namespace Tutores.Domain.Tests;

public class ContactFormTests
{
    private static ContactForm CreateValidForm() => new()
    {
        Name = "  Camila Rojas  ",
        Email = "  camila.rojas@vivero.cl  ",
        Phone = "  +56 9 8765-4321  ",
        Subject = ContactSubjects.SpecialOrder,
        Message = "  Necesito 6 tutores de 100 cm para monstera.  "
    };

    [Fact]
    [Trait("Requisito", "RF-2")]
    [Trait("Regla", "RN-05")]
    [Trait("Criterio", "CA-13")]
    public void RN05_ContactForm_DatosValidos_NormalizaYValidaSinErrores()
    {
        var form = CreateValidForm();

        var normalized = form.Normalize();
        var result = form.Validate();

        Assert.True(result.IsValid);
        Assert.Null(result.NameError);
        Assert.Null(result.EmailError);
        Assert.Null(result.PhoneError);
        Assert.Null(result.SubjectError);
        Assert.Null(result.MessageError);

        Assert.Equal("Camila Rojas", normalized.Name);
        Assert.Equal("camila.rojas@vivero.cl", normalized.Email);
        Assert.Equal("+56 9 8765-4321", normalized.Phone);
        Assert.Equal(ContactSubjects.SpecialOrder, normalized.Subject);
        Assert.Equal("Necesito 6 tutores de 100 cm para monstera.", normalized.Message);
        Assert.False(normalized.IsSpamTrapTriggered);
    }

    [Theory]
    [InlineData("a@b")]
    [InlineData("a@b.c")]
    [InlineData("a@.cl")]
    [InlineData("a@b.")]
    [InlineData("a@b..cl")]
    [InlineData("@dominio.cl")]
    [InlineData("sin-arroba.cl")]
    [InlineData("dos@@dominio.cl")]
    [InlineData("con espacio@dominio.cl")]
    [InlineData("   ")]
    [Trait("Requisito", "RF-2")]
    [Trait("Regla", "RN-05")]
    [Trait("Criterio", "CA-13")]
    public void RN05_ContactForm_EmailInvalido_RechazaConErrorEnEspanol(string invalidEmail)
    {
        var form = CreateValidForm();
        form.Email = invalidEmail;

        var result = form.Validate();

        Assert.False(result.IsValid);
        Assert.NotNull(result.EmailError);
        Assert.Contains("correo", result.EmailError, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("abc123456")]
    [InlineData("91234567a")]
    [InlineData("1234567")]
    [InlineData("+56 9 1234")]
    [InlineData("1234567890123456")]
    [InlineData("   ")]
    [Trait("Requisito", "RF-2")]
    [Trait("Regla", "RN-05")]
    [Trait("Criterio", "CA-13")]
    public void RN05_ContactForm_TelefonoInvalido_RechazaConErrorEnEspanol(string invalidPhone)
    {
        var form = CreateValidForm();
        form.Phone = invalidPhone;

        var result = form.Validate();

        Assert.False(result.IsValid);
        Assert.NotNull(result.PhoneError);
        Assert.Contains("teléfono", result.PhoneError, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("91234567")]
    [InlineData("+56 (9) 8765-4321")]
    [InlineData("569123456789012")]
    [Trait("Requisito", "RF-2")]
    [Trait("Regla", "RN-05")]
    [Trait("Criterio", "CA-13")]
    public void RN05_ContactForm_TelefonoEnRangoValido_Acepta(string validPhone)
    {
        var form = CreateValidForm();
        form.Phone = validPhone;

        var result = form.Validate();

        Assert.True(result.IsValid);
        Assert.Null(result.PhoneError);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("Reclamo")]
    [InlineData("consulta general")]
    [Trait("Requisito", "RF-2")]
    [Trait("Regla", "RN-05")]
    [Trait("Criterio", "CA-13")]
    public void RN05_ContactForm_MotivoInvalido_RechazaConErrorEnEspanol(string invalidSubject)
    {
        var form = CreateValidForm();
        form.Subject = invalidSubject;

        var result = form.Validate();

        Assert.False(result.IsValid);
        Assert.NotNull(result.SubjectError);
        Assert.Contains("motivo", result.SubjectError, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    [Trait("Requisito", "RF-2")]
    [Trait("Regla", "RN-05")]
    [Trait("Criterio", "CA-13")]
    public void RN05_ContactForm_MotivosPermitidos_TodosSonValidos()
    {
        Assert.Equal(
            [
                ContactSubjects.General,
                ContactSubjects.SpecialOrder,
                ContactSubjects.Wholesale
            ],
            ContactSubjects.All);

        foreach (var subject in ContactSubjects.All)
        {
            var form = CreateValidForm();
            form.Subject = subject;
            var result = form.Validate();
            Assert.True(result.IsValid);
            Assert.Null(result.SubjectError);
        }
    }

    [Fact]
    [Trait("Requisito", "RF-2")]
    [Trait("Regla", "RN-05")]
    [Trait("Criterio", "CA-13")]
    public void RN05_ContactForm_LongitudesMaximasExcedidas_RechazaCadaCampo()
    {
        var form = new ContactForm
        {
            Name = new string('a', ContactForm.MaxNameLength + 1),
            Email = new string('a', ContactForm.MaxEmailLength - 4) + "@b.cl",
            Phone = "(" + new string(' ', ContactForm.MaxPhoneLength - 10) + "912345678)",
            Subject = ContactSubjects.Wholesale,
            Message = new string('m', ContactForm.MaxMessageLength + 1)
        };

        var result = form.Validate();

        Assert.False(result.IsValid);
        Assert.NotNull(result.NameError);
        Assert.NotNull(result.EmailError);
        Assert.NotNull(result.PhoneError);
        Assert.NotNull(result.MessageError);
    }

    [Fact]
    [Trait("Requisito", "RF-2")]
    [Trait("Regla", "RN-05")]
    [Trait("Criterio", "CA-13")]
    public void RN05_ContactForm_LongitudesEnLimiteExacto_Acepta()
    {
        var form = new ContactForm
        {
            Name = new string('a', ContactForm.MaxNameLength),
            Email = new string('a', ContactForm.MaxEmailLength - 5) + "@b.cl",
            Phone = "(" + new string(' ', ContactForm.MaxPhoneLength - 11) + "912345678)",
            Subject = ContactSubjects.General,
            Message = new string('m', ContactForm.MaxMessageLength)
        };

        var result = form.Validate();

        Assert.True(result.IsValid);
    }

    [Fact]
    [Trait("Requisito", "RF-3")]
    [Trait("Regla", "RN-05")]
    public void RN05_ContactForm_BotFieldConTexto_ActivaTrampaAntispam()
    {
        var cleanForm = CreateValidForm();
        Assert.False(cleanForm.IsSpamTrapTriggered);

        var botForm = CreateValidForm();
        botForm.BotField = "https://spam.example";

        Assert.True(botForm.IsSpamTrapTriggered);
    }

    [Theory]
    [InlineData("@musgovivo.cl", "https://www.instagram.com/musgovivo.cl/")]
    [InlineData("  @musgovivo.cl  ", "https://www.instagram.com/musgovivo.cl/")]
    [InlineData("musgovivo.cl", "https://www.instagram.com/musgovivo.cl/")]
    [InlineData("@@vivero.santiago", "https://www.instagram.com/vivero.santiago/")]
    //INI SPEC-009
    [InlineData("@elwndelostutores", "https://www.instagram.com/elwndelostutores/")]
    [InlineData("   ", "https://www.instagram.com/elwndelostutores/")]
    [InlineData("@", "https://www.instagram.com/elwndelostutores/")]
    //FIN SPEC-009
    [Trait("Requisito", "RF-5")]
    [Trait("Regla", "RN-05")]
    [Trait("Criterio", "CA-14")]
    public void RN05_SiteConfig_GetInstagramUrl_NormalizaHandleCorrectamente(string handle, string expectedUrl)
    {
        var config = new SiteConfig { InstagramHandle = handle };

        var url = config.GetInstagramUrl();

        Assert.Equal(expectedUrl, url);
    }

    [Fact]
    [Trait("Requisito", "RF-5")]
    [Trait("Regla", "RN-05")]
    [Trait("Criterio", "CA-14")]
    public void RN05_SiteConfig_GetDirectWhatsAppUrl_ExtraeSoloDigitos()
    {
        var config = new SiteConfig { WhatsAppNumber = "+56 9 1234-5678" };

        var url = config.GetDirectWhatsAppUrl();

        Assert.Equal("https://wa.me/56912345678", url);
    }

    [Fact]
    [Trait("Requisito", "RF-4")]
    [Trait("Regla", "RN-05")]
    [Trait("Criterio", "CA-13")]
    public void RN05_WhatsAppContact_BuildFallbackUrl_CodificaCaracteresEspecialesYContieneTodosLosCampos()
    {
        var form = new ContactForm
        {
            Name = "  Ana Ñancupil & Cía  ",
            Email = "  ana+vivero@jardin.cl  ",
            Phone = "  +56 9 8765 4321  ",
            Subject = ContactSubjects.Wholesale,
            Message = "  ¿Tienen #10 tutores? Precio + envío en Ñuñoa & Providencia.  "
        };
        var config = new SiteConfig
        {
            BrandName = "Musgo Vivo",
            WhatsAppNumber = "+56 9 0000 0000"
        };

        var url = WhatsAppContactBuilder.BuildFallbackUrl(form, config);

        const string prefix = "https://wa.me/56900000000?text=";
        Assert.StartsWith(prefix, url, StringComparison.Ordinal);

        var encodedText = url[prefix.Length..];
        Assert.DoesNotContain("&", encodedText, StringComparison.Ordinal);
        Assert.DoesNotContain("?", encodedText, StringComparison.Ordinal);
        Assert.DoesNotContain("#", encodedText, StringComparison.Ordinal);
        Assert.DoesNotContain("+", encodedText, StringComparison.Ordinal);
        Assert.DoesNotContain(" ", encodedText, StringComparison.Ordinal);

        var decoded = Uri.UnescapeDataString(encodedText);
        Assert.Contains("Musgo Vivo", decoded, StringComparison.Ordinal);
        Assert.Contains("Motivo: Compra mayorista viveros", decoded, StringComparison.Ordinal);
        Assert.Contains("Nombre: Ana Ñancupil & Cía", decoded, StringComparison.Ordinal);
        Assert.Contains("Email: ana+vivero@jardin.cl", decoded, StringComparison.Ordinal);
        Assert.Contains("Teléfono: +56 9 8765 4321", decoded, StringComparison.Ordinal);
        Assert.Contains("Mensaje: ¿Tienen #10 tutores? Precio + envío en Ñuñoa & Providencia.", decoded, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Requisito", "RF-4")]
    [Trait("Regla", "RN-05")]
    public void RN05_WhatsAppContact_BuildFallbackUrl_NumeroWhatsAppSinDigitos_LanzaExcepcion()
    {
        var form = CreateValidForm();
        var invalidConfig = new SiteConfig { WhatsAppNumber = "---" };

        Assert.Throws<ArgumentException>(() => WhatsAppContactBuilder.BuildFallbackUrl(form, invalidConfig));
    }
}
//FIN SPEC-004
