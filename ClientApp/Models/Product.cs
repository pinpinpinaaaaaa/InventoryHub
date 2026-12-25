namespace ClientApp.Models;

public record Category(int Id, string Name);

public record Product(int Id, string Name, decimal Price, int Stock, Category? Category);
