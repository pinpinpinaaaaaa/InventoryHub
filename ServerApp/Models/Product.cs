using System.ComponentModel.DataAnnotations;

namespace ServerApp.Models;

public record Category(int Id, string Name);

public record Product(int Id, string Name, decimal Price, int Stock, Category Category);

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
}
