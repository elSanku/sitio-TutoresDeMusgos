//INI SPEC-001
using System.Text;
using Tutores.Domain.Configuration;
using Tutores.Domain.Entities;
using Tutores.Domain.Formatting;

namespace Tutores.Domain.Checkout;

public sealed record WhatsAppQuoteResult(
    bool IsSuccess,
    string? Url,
    string? Message,
    IReadOnlyList<string> Errors)
{
    public static WhatsAppQuoteResult Success(string url, string message) =>
        new(true, url, message, []);

    public static WhatsAppQuoteResult Failure(IReadOnlyList<string> errors) =>
        new(false, null, null, errors);
}

public static class WhatsAppQuoteBuilder
{
    public static WhatsAppQuoteResult BuildQuote(
        Cart cart,
        IReadOnlyDictionary<string, Product> catalog,
        CheckoutForm form,
        SiteConfig config)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(config);

        var errors = new List<string>();
        var validLines = ResolveValidLines(cart, catalog);

        if (validLines.Count == 0)
        {
            errors.Add("El carrito debe tener al menos un producto válido para cotizar.");
        }

        var normalizedForm = (form ?? new CheckoutForm()).Normalize();
        errors.AddRange(normalizedForm.Validate());

        var destinationDigits = ExtractDigits(config.WhatsAppNumber);
        if (string.IsNullOrEmpty(destinationDigits))
        {
            errors.Add("El número de WhatsApp de destino no es válido.");
        }

        if (errors.Count > 0)
        {
            return WhatsAppQuoteResult.Failure(errors);
        }

        var brandName = string.IsNullOrWhiteSpace(config.BrandName)
            ? "Musgo Vivo"
            : config.BrandName.Trim();

        long totalClp = 0;
        var builder = new StringBuilder();
        builder.Append("Hola ").Append(brandName).Append(", quiero cotizar el siguiente pedido:\n\n");
        builder.Append("Detalle del pedido:\n");

        foreach (var (product, quantity) in validLines)
        {
            long subtotalClp = checked((long)product.PriceClp * quantity);
            totalClp = checked(totalClp + subtotalClp);

            builder.Append("- ")
                .Append(quantity)
                .Append(" x ")
                .Append(product.Name)
                .Append(": ")
                .Append(ClpFormatter.Format(subtotalClp))
                .Append('\n');
        }

        builder.Append("\nTotal: ").Append(ClpFormatter.Format(totalClp)).Append("\n\n");
        builder.Append("Datos de entrega:\n");
        builder.Append("Nombre: ").Append(normalizedForm.CustomerName).Append('\n');
        builder.Append("Comuna: ").Append(normalizedForm.Commune).Append('\n');
        builder.Append("Teléfono: ").Append(normalizedForm.Phone);

        if (!string.IsNullOrEmpty(normalizedForm.Notes))
        {
            builder.Append("\nNotas: ").Append(normalizedForm.Notes);
        }

        var message = builder.ToString();
        var url = $"https://wa.me/{destinationDigits}?text={Uri.EscapeDataString(message)}";

        return WhatsAppQuoteResult.Success(url, message);
    }

    private static List<(Product Product, int Quantity)> ResolveValidLines(
        Cart? cart,
        IReadOnlyDictionary<string, Product> catalog)
    {
        var lines = new List<(Product, int)>();
        if (cart is null)
        {
            return lines;
        }

        foreach (var item in cart.Items)
        {
            if (item is null || string.IsNullOrWhiteSpace(item.ProductId) || item.Quantity < 1)
            {
                continue;
            }

            if (catalog.TryGetValue(item.ProductId.Trim(), out var product) &&
                product is not null &&
                product.PriceClp > 0)
            {
                lines.Add((product, item.Quantity));
            }
        }

        return lines;
    }

    private static string ExtractDigits(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var builder = new StringBuilder(value.Length);
        foreach (var ch in value)
        {
            if (char.IsDigit(ch))
            {
                builder.Append(ch);
            }
        }

        return builder.ToString();
    }
}
//FIN SPEC-001
