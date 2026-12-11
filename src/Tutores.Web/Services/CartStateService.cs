//INI SPEC-003
using Tutores.Domain.Entities;
using Tutores.Web.Infrastructure;

namespace Tutores.Web.Services;

public sealed class CartStateService
{
    private readonly ICartStorage _storage;
    private Task? _initializationTask;

    public CartStateService(ICartStorage storage)
    {
        _storage = storage;
    }

    public Cart Cart { get; private set; } = new();

    public IReadOnlyDictionary<string, Product> CatalogById { get; private set; } =
        new Dictionary<string, Product>(StringComparer.OrdinalIgnoreCase);

    public int TotalUnits => Cart.GetTotalUnits();

    public long TotalClp => Cart.CalculateTotalClp(CatalogById);

    public bool IsLoaded { get; private set; }

    public event Action? OnChange;

    public event Action? OnOpenCartRequested;

    public async Task EnsureInitializedAsync(CatalogService catalogService)
    {
        ArgumentNullException.ThrowIfNull(catalogService);

        if (IsLoaded)
        {
            return;
        }

        if (_initializationTask is not null)
        {
            await _initializationTask;
            return;
        }

        _initializationTask = InitializeCoreAsync(catalogService);
        try
        {
            await _initializationTask;
        }
        finally
        {
            _initializationTask = null;
        }
    }

    public async Task<CartOperationResult> AddItemAsync(string productId, int quantity)
    {
        var result = Cart.AddItem(productId, quantity, CatalogById);
        if (result.IsSuccess)
        {
            await _storage.SaveAsync(Cart.Items);
            NotifyStateChanged();
        }

        return result;
    }

    public async Task<CartOperationResult> UpdateQuantityAsync(string productId, int quantity)
    {
        var result = Cart.UpdateQuantity(productId, quantity, CatalogById);
        if (result.IsSuccess)
        {
            await _storage.SaveAsync(Cart.Items);
            NotifyStateChanged();
        }

        return result;
    }

    public async Task<bool> RemoveItemAsync(string productId)
    {
        var removed = Cart.RemoveItem(productId);
        if (removed)
        {
            await _storage.SaveAsync(Cart.Items);
            NotifyStateChanged();
        }

        return removed;
    }

    public async Task ClearAsync()
    {
        Cart.Clear();
        await _storage.SaveAsync(Cart.Items);
        NotifyStateChanged();
    }

    public void RequestOpenCart() => OnOpenCartRequested?.Invoke();

    private async Task InitializeCoreAsync(CatalogService catalogService)
    {
        var catalogResult = await catalogService.GetCatalogAsync();
        if (!catalogResult.IsSuccess || catalogResult.Products.Count == 0)
        {
            // RF-5: si falla el catálogo, no se sobrescribe ni borra el carrito almacenado.
            return;
        }

        var catalogMap = new Dictionary<string, Product>(StringComparer.OrdinalIgnoreCase);
        foreach (var product in catalogResult.Products)
        {
            if (product is not null && !string.IsNullOrWhiteSpace(product.Id))
            {
                catalogMap[product.Id.Trim()] = product;
            }
        }

        CatalogById = catalogMap;

        var storageResult = await _storage.LoadAsync();
        switch (storageResult.Status)
        {
            case CartStorageStatus.MalformedJson:
                Cart = new Cart();
                await _storage.SaveAsync(Cart.Items);
                break;

            case CartStorageStatus.Success:
                var sanitized = Cart.Sanitize(storageResult.Items, catalogMap);
                var hadChanges = HasSanitizedChanges(storageResult.Items, sanitized.Items);
                Cart = sanitized;
                if (hadChanges)
                {
                    await _storage.SaveAsync(Cart.Items);
                }
                break;

            default:
                Cart = new Cart();
                break;
        }

        IsLoaded = true;
        NotifyStateChanged();
    }

    private static bool HasSanitizedChanges(
        IReadOnlyList<CartItem> rawItems,
        IReadOnlyList<CartItem> sanitizedItems)
    {
        if (rawItems.Count != sanitizedItems.Count)
        {
            return true;
        }

        for (var i = 0; i < rawItems.Count; i++)
        {
            var raw = rawItems[i];
            var clean = sanitizedItems[i];
            if (raw is null ||
                !string.Equals(raw.ProductId, clean.ProductId, StringComparison.Ordinal) ||
                raw.Quantity != clean.Quantity)
            {
                return true;
            }
        }

        return false;
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}
//FIN SPEC-003
