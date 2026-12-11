namespace TokoKita.Playground.Models;

public record Product(
    int Id,
    string Name,
    decimal Price,
    Category Category,
    int Stock,
    int Sold
);