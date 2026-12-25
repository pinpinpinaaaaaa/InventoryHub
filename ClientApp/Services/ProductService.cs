using System.Net.Http.Json;
using ClientApp.Models;

namespace ClientApp.Services;

public class ProductService
{
    private readonly HttpClient _http;
    private IReadOnlyList<Product>? _cache;
    private DateTime _cachedAt;
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(1);

    public ProductService(HttpClient http) => _http = http;

    public async Task<IReadOnlyList<Product>> GetProductsAsync(bool forceRefresh = false, CancellationToken cancellationToken = default)
    {
        if (!forceRefresh && _cache is not null && DateTime.UtcNow - _cachedAt < CacheDuration)
        {
            return _cache;
        }

        var products = await _http.GetFromJsonAsync<List<Product>>("api/productlist", cancellationToken)
            ?? [];

        _cache = products;
        _cachedAt = DateTime.UtcNow;
        return _cache;
    }
}
