//INI SPEC-001
namespace Tutores.Domain.Entities;

public sealed record CartItem(string ProductId, int Quantity);

public sealed record CartOperationResult(bool IsSuccess, string? ErrorMessage = null)
{
    public static CartOperationResult Success() => new(true);
    public static CartOperationResult Failure(string errorMessage) => new(false, errorMessage);
}

public sealed class Cart
{
    public const int MaxQuantityPerItem = 99;

    private readonly List<CartItem> _items = [];

    public IReadOnlyList<CartItem> Items => _items;

    public CartOperationResult AddItem(string productId, int quantity, IReadOnlyDictionary<string, Product> catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);

        if (quantity < 1)
        {
            return CartOperationResult.Failure("La cantidad debe ser un entero mayor o igual a 1.");
        }

        if (!TryResolveProduct(productId, catalog, out var product))
        {
            return CartOperationResult.Failure("El producto seleccionado no existe en el catálogo.");
        }

        var existingIndex = FindItemIndex(product.Id);
        if (existingIndex >= 0)
        {
            var accumulated = Math.Min((long)_items[existingIndex].Quantity + quantity, MaxQuantityPerItem);
            _items[existingIndex] = _items[existingIndex] with { Quantity = (int)accumulated };
        }
        else
        {
            _items.Add(new CartItem(product.Id, Math.Min(quantity, MaxQuantityPerItem)));
        }

        return CartOperationResult.Success();
    }

    public CartOperationResult UpdateQuantity(string productId, int quantity, IReadOnlyDictionary<string, Product> catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);

        if (quantity < 1)
        {
            RemoveItem(productId);
            return CartOperationResult.Success();
        }

        if (!TryResolveProduct(productId, catalog, out var product))
        {
            return CartOperationResult.Failure("El producto seleccionado no existe en el catálogo.");
        }

        var clampedQuantity = Math.Min(quantity, MaxQuantityPerItem);
        var existingIndex = FindItemIndex(product.Id);
        if (existingIndex >= 0)
        {
            _items[existingIndex] = _items[existingIndex] with { Quantity = clampedQuantity };
        }
        else
        {
            _items.Add(new CartItem(product.Id, clampedQuantity));
        }

        return CartOperationResult.Success();
    }

    public bool RemoveItem(string productId)
    {
        if (string.IsNullOrWhiteSpace(productId))
        {
            return false;
        }

        var existingIndex = FindItemIndex(productId.Trim());
        if (existingIndex < 0)
        {
            return false;
        }

        _items.RemoveAt(existingIndex);
        return true;
    }

    public void Clear() => _items.Clear();

    public static Cart Sanitize(IEnumerable<CartItem>? rawItems, IReadOnlyDictionary<string, Product> catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);

        var cart = new Cart();
        if (rawItems is null)
        {
            return cart;
        }

        foreach (var item in rawItems)
        {
            if (item is null || string.IsNullOrWhiteSpace(item.ProductId) || item.Quantity < 1)
            {
                continue;
            }

            cart.AddItem(item.ProductId, item.Quantity, catalog);
        }

        return cart;
    }

    public int GetTotalUnits()
    {
        var total = 0;
        foreach (var item in _items)
        {
            total = checked(total + item.Quantity);
        }

        return total;
    }

    public long CalculateTotalClp(IReadOnlyDictionary<string, Product> catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);

        long total = 0;
        foreach (var item in _items)
        {
            if (catalog.TryGetValue(item.ProductId, out var product) && product is not null)
            {
                checked
                {
                    total += (long)product.PriceClp * item.Quantity;
                }
            }
        }

        return total;
    }

    private int FindItemIndex(string productId) =>
        _items.FindIndex(item => string.Equals(item.ProductId, productId, StringComparison.OrdinalIgnoreCase));

    private static bool TryResolveProduct(
        string productId,
        IReadOnlyDictionary<string, Product> catalog,
        out Product product)
    {
        if (string.IsNullOrWhiteSpace(productId))
        {
            product = null!;
            return false;
        }

        if (catalog.TryGetValue(productId.Trim(), out var resolved) && resolved is not null)
        {
            product = resolved;
            return true;
        }

        product = null!;
        return false;
    }
}
//FIN SPEC-001
