//INI SPEC-002
using System.Net.Http.Json;
using System.Text.Json;
using Tutores.Domain.Entities;

namespace Tutores.Web.Services;

public sealed record CatalogLoadResult(
    bool IsSuccess,
    IReadOnlyList<Product> Products,
    string? ErrorMessage)
{
    public static CatalogLoadResult Success(IReadOnlyList<Product> products) =>
        new(true, products, null);

    public static CatalogLoadResult Failure(string errorMessage) =>
        new(false, [], errorMessage);
}

public sealed class CatalogService
{
    private const string CatalogPath = "data/products.json";
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _httpClient;
    //INI SPEC-003
    private CatalogLoadResult? _cachedSuccess;
    //FIN SPEC-003

    public CatalogService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    //INI SPEC-003
    public async Task<CatalogLoadResult> GetCatalogAsync(CancellationToken cancellationToken = default, bool forceRefresh = false)
    {
        if (!forceRefresh && _cachedSuccess is { IsSuccess: true })
        {
            return _cachedSuccess;
        }
    //FIN SPEC-003
        try
        {
            using var response = await _httpClient.GetAsync(CatalogPath, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return CatalogLoadResult.Failure(
                    "No pudimos cargar el catálogo en este momento. Puedes revisar las medidas directamente en la sección de productos.");
            }

            var products = await response.Content.ReadFromJsonAsync<List<Product>>(JsonOptions, cancellationToken);
            var validationErrors = CatalogValidator.Validate(products);
            if (validationErrors.Count > 0 || products is null)
            {
                return CatalogLoadResult.Failure(
                    "El catálogo no está disponible temporalmente por un problema de validación. Visita la sección de productos para continuar.");
            }

            //INI SPEC-003
            _cachedSuccess = CatalogLoadResult.Success(products);
            return _cachedSuccess;
            //FIN SPEC-003
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            return CatalogLoadResult.Failure(
                "La carga del catálogo fue cancelada. Intenta recargar la página o ir a la sección de productos.");
        }
        catch (HttpRequestException)
        {
            return CatalogLoadResult.Failure(
                "No fue posible conectar para obtener los precios actualizados. Revisa el catálogo completo en la sección de productos.");
        }
        catch (JsonException)
        {
            return CatalogLoadResult.Failure(
                "Los datos del catálogo presentan un formato inválido en este momento. Puedes continuar hacia la sección de productos.");
        }
        catch (NotSupportedException)
        {
            return CatalogLoadResult.Failure(
                "No pudimos interpretar los datos del catálogo. Puedes continuar hacia la sección de productos.");
        }
        catch (Exception)
        {
            return CatalogLoadResult.Failure(
                "Ocurrió un inconveniente al cargar las medidas del catálogo. Visita la sección de productos para revisar la disponibilidad.");
        }
    }
}
//FIN SPEC-002
