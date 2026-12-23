//INI SPEC-003
//INI SPEC-009: using Microsoft.JSInterop movido a CartJsInterop.
//FIN SPEC-009
using Tutores.Domain.Checkout;
using Tutores.Domain.Configuration;
using Tutores.Domain.Entities;

namespace Tutores.Web.Infrastructure;

//INI SPEC-009
public sealed class WhatsAppCheckoutGateway : ICheckoutGateway
{
    private readonly CartJsInterop _cartInterop;

    public WhatsAppCheckoutGateway(CartJsInterop cartInterop)
    {
        _cartInterop = cartInterop;
    }
//FIN SPEC-009

    public async Task<CheckoutDispatchResult> SubmitOrderAsync(
        Cart cart,
        IReadOnlyDictionary<string, Product> catalog,
        CheckoutForm form,
        SiteConfig config)
    {
        var quote = WhatsAppQuoteBuilder.BuildQuote(cart, catalog, form, config);
        if (!quote.IsSuccess || string.IsNullOrWhiteSpace(quote.Url))
        {
            return CheckoutDispatchResult.Failure(quote.Errors);
        }

        //INI SPEC-009
        var opened = await _cartInterop.OpenWhatsAppAsync(quote.Url);
        //FIN SPEC-009

        return CheckoutDispatchResult.Success(quote.Url, wasPopupBlocked: !opened);
    }

    //INI SPEC-009: Carga y liberación de ./js/cartInterop.js centralizadas en CartJsInterop.
    //FIN SPEC-009
}
//FIN SPEC-003
