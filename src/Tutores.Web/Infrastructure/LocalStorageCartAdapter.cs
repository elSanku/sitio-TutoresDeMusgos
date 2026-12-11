//INI SPEC-003
using System.Text.Json;
using Microsoft.JSInterop;
using Tutores.Domain.Entities;

namespace Tutores.Web.Infrastructure;

public sealed class LocalStorageCartAdapter : ICartStorage, IAsyncDisposable
{
    internal const string ModulePath = "./js/cartInterop.js";
    internal const string GetCartMethod = "getCart";
    internal const string SetCartMethod = "setCart";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly IJSRuntime _jsRuntime;
    private IJSObjectReference? _module;

    public LocalStorageCartAdapter(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public async Task<CartLoadStorageResult> LoadAsync()
    {
        try
        {
            var module = await GetModuleAsync();
            var rawJson = await module.InvokeAsync<string?>(GetCartMethod);

            if (string.IsNullOrWhiteSpace(rawJson))
            {
                return CartLoadStorageResult.Empty();
            }

            try
            {
                var items = JsonSerializer.Deserialize<List<CartItem>>(rawJson, JsonOptions);
                return items is null
                    ? CartLoadStorageResult.MalformedJson()
                    : CartLoadStorageResult.Success(items);
            }
            catch (JsonException)
            {
                return CartLoadStorageResult.MalformedJson();
            }
        }
        catch (Exception ex) when (ex is JSException or InvalidOperationException or OperationCanceledException)
        {
            return CartLoadStorageResult.StorageUnavailable();
        }
    }

    public async Task SaveAsync(IReadOnlyList<CartItem> items)
    {
        try
        {
            var payload = items ?? [];
            var json = JsonSerializer.Serialize(payload, JsonOptions);
            var module = await GetModuleAsync();
            _ = await module.InvokeAsync<bool>(SetCartMethod, json);
        }
        catch (Exception ex) when (ex is JSException or InvalidOperationException or JsonException or OperationCanceledException)
        {
            // Almacenamiento bloqueado o entorno sin JS: la sesión continúa en memoria sin interrupción.
        }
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
