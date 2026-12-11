namespace TokoKita.Core.DTOs;

public record OrderResponse(
    int Id,
    DateTime OrderDate,
    int TotalQuantity,
    decimal Subtotal,
    decimal Discount,
    decimal Total,
    List<OrderItemResponse> Items
);