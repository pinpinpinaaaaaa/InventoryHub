using System.Net;
using System.Net.Http.Json;
using ClientApp.Models;

namespace ClientApp.Services;

public class ProductService
{
    private const string ProductsUrl = "api/productlist";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(1);

    private readonly HttpClient _http;
    private IReadOnlyList<Product>? _products;
    private IReadOnlyList<Category>? _categories;
    private DateTime _cachedAt;

    public ProductService(HttpClient http) => _http = http;

    public async Task<IReadOnlyList<Product>> GetProductsAsync(bool forceRefresh = false, CancellationToken cancellationToken = default)
    {
        if (!forceRefresh && _products is not null && DateTime.UtcNow - _cachedAt < CacheDuration)
        {
            return _products;
        }

        _products = await _http.GetFromJsonAsync<List<Product>>(ProductsUrl, cancellationToken) ?? [];
        _cachedAt = DateTime.UtcNow;
        return _products;
    }

    public async Task<IReadOnlyList<Category>> GetCategoriesAsync(CancellationToken cancellationToken = default) =>
        _categories ??= await _http.GetFromJsonAsync<List<Category>>("api/categories", cancellationToken) ?? [];

    public Task<ApiResult> CreateAsync(ProductInput input) =>
        SendAsync(() => _http.PostAsJsonAsync(ProductsUrl, input));

    public Task<ApiResult> UpdateAsync(int id, ProductInput input) =>
        SendAsync(() => _http.PutAsJsonAsync($"{ProductsUrl}/{id}", input));

    public Task<ApiResult> DeleteAsync(int id) =>
        SendAsync(() => _http.DeleteAsync($"{ProductsUrl}/{id}"));

    private async Task<ApiResult> SendAsync(Func<Task<HttpResponseMessage>> request)
    {
        try
        {
            using var response = await request();
            if (response.IsSuccessStatusCode)
            {
                _products = null;
                return ApiResult.Ok();
            }

            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                var problem = await response.Content.ReadFromJsonAsync<ValidationProblem>();
                var message = problem?.Errors?.Values.SelectMany(v => v).FirstOrDefault();
                return ApiResult.Fail(message ?? "The server rejected the data.");
            }

            return response.StatusCode == HttpStatusCode.NotFound
                ? ApiResult.Fail("This product no longer exists. Refresh the list and try again.")
                : ApiResult.Fail($"The server returned an error ({(int)response.StatusCode}).");
        }
        catch (HttpRequestException)
        {
            return ApiResult.Fail("Could not reach the server. Make sure ServerApp is running.");
        }
        catch (TaskCanceledException)
        {
            return ApiResult.Fail("The server took too long to respond.");
        }
    }

    private sealed record ValidationProblem(Dictionary<string, string[]>? Errors);
}
