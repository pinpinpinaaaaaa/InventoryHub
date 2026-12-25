using System.ComponentModel.DataAnnotations;

namespace ClientApp.Models;

public record Category(int Id, string Name);

public record Product(int Id, string Name, decimal Price, int Stock, Category? Category);

public class ProductInput
{
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Name must be 2 to 80 characters.")]
    public string? Name { get; set; }

    [Range(0.01, 1_000_000, ErrorMessage = "Price must be between 0.01 and 1,000,000.")]
    public decimal Price { get; set; }

    [Range(0, 100_000, ErrorMessage = "Stock must be between 0 and 100,000.")]
    public int Stock { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please choose a category.")]
    public int CategoryId { get; set; }

    public static ProductInput From(Product product) => new()
    {
        Name = product.Name,
        Price = product.Price,
        Stock = product.Stock,
        CategoryId = product.Category?.Id ?? 0
    };
}

public record ApiResult(bool Success, string? Error = null)
{
    public static ApiResult Ok() => new(true);
    public static ApiResult Fail(string error) => new(false, error);
}
