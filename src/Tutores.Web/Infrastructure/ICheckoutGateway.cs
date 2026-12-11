//INI SPEC-003
using Tutores.Domain.Checkout;
using Tutores.Domain.Configuration;
using Tutores.Domain.Entities;

namespace Tutores.Web.Infrastructure;

public sealed record CheckoutDispatchResult(
    bool IsSuccess,
    string? WhatsAppUrl,
    bool WasPopupBlocked,
    IReadOnlyList<string> Errors)
{
    public static CheckoutDispatchResult Success(string whatsAppUrl, bool wasPopupBlocked) =>
        new(true, whatsAppUrl, wasPopupBlocked, []);

    public static CheckoutDispatchResult Failure(IReadOnlyList<string> errors) =>
        new(false, null, false, errors);
}

/// <summary>
/// Contrato desacoplado de envío de pedido: WhatsApp en V1 y pasarela/API en V2.
/// </summary>
public interface ICheckoutGateway
{
    Task<CheckoutDispatchResult> SubmitOrderAsync(
        Cart cart,
        IReadOnlyDictionary<string, Product> catalog,
        CheckoutForm form,
        SiteConfig config);
}
//FIN SPEC-003
