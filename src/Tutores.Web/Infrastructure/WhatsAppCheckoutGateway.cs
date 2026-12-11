//INI SPEC-003
using Microsoft.JSInterop;
using Tutores.Domain.Checkout;
using Tutores.Domain.Configuration;
using Tutores.Domain.Entities;

namespace Tutores.Web.Infrastructure;

public sealed class WhatsAppCheckoutGateway : ICheckoutGateway, IAsyncDisposable
{
    internal const string ModulePath = "./js/cartInterop.js";
    internal const string OpenWhatsAppMethod = "openWhatsApp";

    private readonly IJSRuntime _jsRuntime;
    private IJSObjectReference? _module;

    public WhatsAppCheckoutGateway(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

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

        var opened = false;
        try
        {
            var module = await GetModuleAsync();
            opened = await module.InvokeAsync<bool>(OpenWhatsAppMethod, quote.Url);
        }
        catch (Exception ex) when (ex is JSException or InvalidOperationException or OperationCanceledException)
        {
            opened = false;
        }

        return CheckoutDispatchResult.Success(quote.Url, wasPopupBlocked: !opened);
    }

    private async ValueTask<IJSObjectReference> GetModuleAsync()
        => _module ??= await _jsRuntime.InvokeAsync<IJSObjectReference>("import", ModulePath);

    public async ValueTask DisposeAsync()
    {
        try
        {
            if (_module is not null)
            {
                await _module.DisposeAsync();
            }
        }
        catch (Exception ex) when (ex is JSDisconnectedException or JSException or InvalidOperationException)
        {
            // El runtime JS ya no está disponible durante la liberación.
        }
    }
}
//FIN SPEC-003
