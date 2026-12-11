//INI SPEC-003
using Tutores.Domain.Entities;

namespace Tutores.Web.Infrastructure;

public enum CartStorageStatus
{
    Success,
    Empty,
    MalformedJson,
    StorageUnavailable
}

public sealed record CartLoadStorageResult(
    CartStorageStatus Status,
    IReadOnlyList<CartItem> Items)
{
    public static CartLoadStorageResult Success(IReadOnlyList<CartItem> items) =>
        new(CartStorageStatus.Success, items);

    public static CartLoadStorageResult Empty() =>
        new(CartStorageStatus.Empty, []);

    public static CartLoadStorageResult MalformedJson() =>
        new(CartStorageStatus.MalformedJson, []);

    public static CartLoadStorageResult StorageUnavailable() =>
        new(CartStorageStatus.StorageUnavailable, []);
}

/// <summary>
/// Contrato de persistencia de ítems del carrito desacoplado de la implementación de navegador (V1) o API (V2).
/// </summary>
public interface ICartStorage
{
    Task<CartLoadStorageResult> LoadAsync();
    Task SaveAsync(IReadOnlyList<CartItem> items);
}
//FIN SPEC-003
