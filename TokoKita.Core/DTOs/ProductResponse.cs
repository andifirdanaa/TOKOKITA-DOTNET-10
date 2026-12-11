namespace TokoKita.Core.DTOs;

public record ProductResponse(
    int Id,
    string Name,
    string Category,
    decimal Price,
    int Stock
);