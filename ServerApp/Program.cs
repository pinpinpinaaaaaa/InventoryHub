using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.Extensions.Caching.Memory;
using ServerApp.Models;
using ServerApp.Services;

var builder = WebApplication.CreateBuilder(args);

var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>() ?? [];

builder.Services.AddCors(options =>
{
    options.AddPolicy("ClientApp", policy => policy
        .WithOrigins(allowedOrigins)
        .WithMethods("GET", "POST", "PUT", "DELETE")
        .AllowAnyHeader());
});

builder.Services.AddSingleton<ProductStore>();
builder.Services.AddMemoryCache();
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<BrotliCompressionProvider>();
    options.Providers.Add<GzipCompressionProvider>();
});

var app = builder.Build();

app.UseResponseCompression();
app.UseCors("ClientApp");

const string ProductCacheKey = "productlist";

var products = app.MapGroup("/api/productlist");

products.MapGet("/", (ProductStore store, IMemoryCache cache) =>
{
    var list = cache.GetOrCreate(ProductCacheKey, entry =>
    {
        entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
        return store.GetAll();
    });

    return Results.Ok(list);
});

products.MapGet("/{id:int}", (int id, ProductStore store) =>
    store.Get(id) is { } product
        ? Results.Ok(product)
        : Results.NotFound(new { message = $"Product {id} was not found." }));

products.MapPost("/", (ProductInput input, ProductStore store, IMemoryCache cache) =>
{
    if (Validate(input, store) is { } errors)
    {
        return Results.ValidationProblem(errors);
    }

    var product = store.Add(input, store.FindCategory(input.CategoryId)!);
    cache.Remove(ProductCacheKey);
    return Results.Created($"/api/productlist/{product.Id}", product);
});

products.MapPut("/{id:int}", (int id, ProductInput input, ProductStore store, IMemoryCache cache) =>
{
    if (Validate(input, store) is { } errors)
    {
        return Results.ValidationProblem(errors);
    }

    var product = store.Update(id, input, store.FindCategory(input.CategoryId)!);
    if (product is null)
    {
        return Results.NotFound(new { message = $"Product {id} was not found." });
    }

    cache.Remove(ProductCacheKey);
    return Results.Ok(product);
});

products.MapDelete("/{id:int}", (int id, ProductStore store, IMemoryCache cache) =>
{
    if (!store.Delete(id))
    {
        return Results.NotFound(new { message = $"Product {id} was not found." });
    }

    cache.Remove(ProductCacheKey);
    return Results.NoContent();
});

app.MapGet("/api/categories", (ProductStore store) => Results.Ok(store.Categories));

app.Run();

static Dictionary<string, string[]>? Validate(ProductInput input, ProductStore store)
{
    var results = new List<ValidationResult>();
    Validator.TryValidateObject(input, new ValidationContext(input), results, validateAllProperties: true);

    var errors = results
        .SelectMany(r => r.MemberNames.DefaultIfEmpty(string.Empty), (r, member) => new { member, r.ErrorMessage })
        .GroupBy(x => x.member)
        .ToDictionary(g => g.Key, g => g.Select(x => x.ErrorMessage ?? "Invalid value.").ToArray());

    if (input.CategoryId > 0 && store.FindCategory(input.CategoryId) is null)
    {
        errors[nameof(ProductInput.CategoryId)] = ["The selected category does not exist."];
    }

    return errors.Count == 0 ? null : errors;
}
