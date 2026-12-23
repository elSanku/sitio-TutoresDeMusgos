//INI SPEC-003
using System.Text.Json;
using Microsoft.JSInterop;
using Tutores.Domain.Entities;

namespace Tutores.Web.Infrastructure;

//INI SPEC-009
public sealed class LocalStorageCartAdapter : ICartStorage
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly CartJsInterop _cartInterop;

    public LocalStorageCartAdapter(CartJsInterop cartInterop)
    {
        _cartInterop = cartInterop;
    }

    public async Task<CartLoadStorageResult> LoadAsync()
    {
        try
        {
            var rawJson = await _cartInterop.GetCartJsonAsync();
//FIN SPEC-009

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
            //INI SPEC-009
            _ = await _cartInterop.SetCartJsonAsync(json);
            //FIN SPEC-009
        }
        catch (Exception ex) when (ex is JSException or InvalidOperationException or JsonException or OperationCanceledException)
        {
            // Almacenamiento bloqueado o entorno sin JS: la sesión continúa en memoria sin interrupción.
        }
    }

    //INI SPEC-009: Carga y liberación de ./js/cartInterop.js centralizadas en CartJsInterop.
    //FIN SPEC-009
}
//FIN SPEC-003
