using System.Collections.Concurrent;
using ServerApp.Models;

namespace ServerApp.Services;

public class ProductStore
{
    private readonly ConcurrentDictionary<int, Product> _products = new();
    private int _nextId;

    public IReadOnlyList<Category> Categories { get; } =
    [
        new(101, "Electronics"),
        new(102, "Accessories"),
        new(103, "Furniture"),
        new(104, "Office Supplies")
    ];

    public ProductStore()
    {
        Seed("Laptop", 1200.50m, 25, 101);
        Seed("Headphones", 50.00m, 100, 102);
        Seed("Office Chair", 189.99m, 12, 103);
        Seed("Wireless Mouse", 24.90m, 0, 102);
        Seed("27\" Monitor", 329.00m, 4, 101);
        Seed("Standing Desk", 459.00m, 7, 103);
        Seed("Notebook Pack", 8.75m, 240, 104);
        Seed("USB-C Hub", 39.99m, 3, 102);
    }

    public IReadOnlyList<Product> GetAll() => _products.Values.OrderBy(p => p.Id).ToList();

    public Product? Get(int id) => _products.TryGetValue(id, out var product) ? product : null;

    public Category? FindCategory(int id) => Categories.FirstOrDefault(c => c.Id == id);

    public Product Add(ProductInput input, Category category)
    {
        var product = new Product(Interlocked.Increment(ref _nextId), input.Name!.Trim(), input.Price, input.Stock, category);
        _products[product.Id] = product;
        return product;
    }

    public Product? Update(int id, ProductInput input, Category category)
    {
        if (!_products.ContainsKey(id))
        {
            return null;
        }

        var product = new Product(id, input.Name!.Trim(), input.Price, input.Stock, category);
        _products[id] = product;
        return product;
    }

    public bool Delete(int id) => _products.TryRemove(id, out _);

    private void Seed(string name, decimal price, int stock, int categoryId) =>
        Add(new ProductInput { Name = name, Price = price, Stock = stock, CategoryId = categoryId }, FindCategory(categoryId)!);
}
