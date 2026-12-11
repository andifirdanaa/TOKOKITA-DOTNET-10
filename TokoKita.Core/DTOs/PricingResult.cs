namespace TokoKita.Core.DTOs;

public record PricingResult(
    decimal UnitPrice,
    int Quantity,
    decimal Subtotal,
    decimal Discount,
    decimal Total,
    bool IsPromo
);