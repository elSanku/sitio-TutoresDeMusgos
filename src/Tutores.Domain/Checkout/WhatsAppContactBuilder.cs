//INI SPEC-004
using System.Text;
using Tutores.Domain.Configuration;

namespace Tutores.Domain.Checkout;

public static class WhatsAppContactBuilder
{
    public static string BuildFallbackUrl(ContactForm form, SiteConfig config)
    {
        ArgumentNullException.ThrowIfNull(form);
        ArgumentNullException.ThrowIfNull(config);

        var destinationDigits = SiteConfig.ExtractDigits(config.WhatsAppNumber);
        if (string.IsNullOrEmpty(destinationDigits))
        {
            throw new ArgumentException("El número de WhatsApp de destino no es válido.", nameof(config));
        }

        var normalized = form.Normalize();
        var brandName = string.IsNullOrWhiteSpace(config.BrandName)
            //INI SPEC-009
            ? SiteConfig.DefaultBrandName
            //FIN SPEC-009
            : config.BrandName.Trim();

        var builder = new StringBuilder();
        builder.Append("Hola ").Append(brandName).Append(", te escribo desde el formulario de contacto:\n\n");
        builder.Append("Motivo: ").Append(normalized.Subject).Append('\n');
        builder.Append("Nombre: ").Append(normalized.Name).Append('\n');
        builder.Append("Email: ").Append(normalized.Email).Append('\n');
        builder.Append("Teléfono: ").Append(normalized.Phone).Append('\n');
        builder.Append("Mensaje: ").Append(normalized.Message);

        return $"https://wa.me/{destinationDigits}?text={Uri.EscapeDataString(builder.ToString())}";
    }
}
//FIN SPEC-004
