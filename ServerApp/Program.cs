using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.Extensions.Caching.Memory;
using ServerApp.Models;

var builder = WebApplication.CreateBuilder(args);

var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>() ?? [];

builder.Services.AddCors(options =>
{
    options.AddPolicy("ClientApp", policy => policy
        .WithOrigins(allowedOrigins)
        .WithMethods("GET")
        .AllowAnyHeader());
});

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

app.MapGet("/api/productlist", (IMemoryCache cache, HttpContext context) =>
{
    var products = cache.GetOrCreate(ProductCacheKey, entry =>
    {
        entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
        return LoadProducts();
    });

    context.Response.Headers.CacheControl = "public, max-age=60";
    return Results.Ok(products);
});

app.Run();

static IReadOnlyList<Product> LoadProducts() =>
[
    new(1, "Laptop", 1200.50m, 25, new Category(101, "Electronics")),
    new(2, "Headphones", 50.00m, 100, new Category(102, "Accessories")),
    new(3, "Office Chair", 189.99m, 12, new Category(103, "Furniture")),
    new(4, "Wireless Mouse", 24.90m, 0, new Category(102, "Accessories"))
];
