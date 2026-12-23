//INI SPEC-009
using Microsoft.JSInterop;

namespace Tutores.Web.Infrastructure;

public sealed class CartJsInterop : IAsyncDisposable
{
    private const string ModulePath = "./js/cartInterop.js";

    private readonly IJSRuntime _jsRuntime;
    private IJSObjectReference? _module;

    public CartJsInterop(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public async Task<string?> GetCartJsonAsync()
    {
        var module = await GetModuleAsync();
        return await module.InvokeAsync<string?>("getCart");
    }

    public Task<bool> SetCartJsonAsync(string json)
        => TryInvokeAsync<bool>("setCart", fallback: false, json);

    public Task<bool> OpenWhatsAppAsync(string url)
        => TryInvokeAsync<bool>("openWhatsApp", fallback: false, url);

    public Task ScrollToProductAsync(string slug)
        => TryInvokeVoidAsync("scrollToProduct", slug);

    public Task<bool> IsDesktopAsync()
        => TryInvokeAsync<bool>("isDesktop", fallback: false);

    public Task FocusCartPanelAsync(string panelId)
        => TryInvokeVoidAsync("focusCartPanel", panelId);

    public Task SetBodyScrollLockedAsync(bool locked)
        => TryInvokeVoidAsync("setBodyScrollLocked", locked);

    public Task ActivateDrawerFocusAsync<T>(string drawerId, DotNetObjectReference<T>? dotNetRef) where T : class
        => TryInvokeVoidAsync("activateDrawerFocus", drawerId, dotNetRef);

    public Task DeactivateDrawerFocusAsync(string? triggerId)
        => TryInvokeVoidAsync("deactivateDrawerFocus", triggerId);

    private async Task<TResult> TryInvokeAsync<TResult>(string identifier, TResult fallback, params object?[] args)
    {
        try
        {
            var module = await GetModuleAsync();
            return await module.InvokeAsync<TResult>(identifier, args);
        }
        catch (Exception ex) when (ex is JSException or InvalidOperationException or OperationCanceledException or JSDisconnectedException)
        {
            return fallback;
        }
    }

    private async Task TryInvokeVoidAsync(string identifier, params object?[] args)
    {
        try
        {
            var module = await GetModuleAsync();
            await module.InvokeVoidAsync(identifier, args);
        }
        catch (Exception ex) when (ex is JSException or InvalidOperationException or OperationCanceledException or JSDisconnectedException)
        {
            // Degradación segura si el runtime JS no está disponible o el circuito fue liberado.
        }
    }

    private async ValueTask<IJSObjectReference> GetModuleAsync()
        => _module ??= await _jsRuntime.InvokeAsync<IJSObjectReference>("import", ModulePath);

    public async ValueTask DisposeAsync()
    {
        if (_module is null)
        {
            return;
        }

        try
        {
            await _module.DisposeAsync();
        }
        catch (Exception ex) when (ex is JSDisconnectedException or JSException or InvalidOperationException or ObjectDisposedException)
        {
            // El runtime JS ya no está disponible durante la liberación.
        }
    }
}
//FIN SPEC-009
