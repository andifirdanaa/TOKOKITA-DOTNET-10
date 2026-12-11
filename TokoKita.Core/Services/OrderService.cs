
using TokoKita.Core.DTOs;
using TokoKita.Core.Models;
using TokoKita.Core.Repositories;
using TokoKita.Core.Exceptions;

namespace TokoKita.Core.Services;

public class OrderService : IOrderService
{
    
    private const decimal PromoRate = 0.10m;

    private readonly IOrderRepo _repo;

    private readonly IPricingService _pricingService;

    public OrderService(
        IOrderRepo repo,
        IPricingService pricingService)
    {
        _repo = repo;
        _pricingService = pricingService;
    }

    public async Task<List<OrderResponse>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var orders = await _repo.GetAllAsync(
            cancellationToken
        );

        return orders.Select(ToResponse).ToList();
    }

    public async Task<OrderResponse?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var order = await _repo.GetByIdAsync(
            id,
            cancellationToken
        );

        return order is null
            ? null
            : ToResponse(order);
    }

    public async Task<OrderResponse> CheckoutAsync(
        OrderRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.Items is null ||
            request.Items.Count == 0 ||
            request.Items.Count > 100)
        {
            throw new OrderException(
                "INVALID_ORDER",
                "Order harus memiliki 1 sampai 100 item."
            );
        }

        if (request.Items.Any(x =>
            x is null ||
            x.ProductId <= 0 ||
            x.Quantity <= 0 ||
            x.Quantity > 1000000))
        {
            throw new OrderException(
                "INVALID_ORDER",
                "Product ID atau quantity tidak valid."
            );
        }

        // Gabungkan produk yang sama.

        var requestedItems = request.Items
            .GroupBy(x => x.ProductId)
            .Select(group => new
            {
                ProductId = group.Key,
                Quantity = group.Sum(x => x.Quantity)
            })
            .ToList();

        var productIds = requestedItems
            .Select(x => x.ProductId)
            .ToList();

        var order = await _repo.ExecuteCheckoutAsync(
            products =>
            {
                var productMap = products
                    .ToDictionary(x => x.Id);

                var newOrder = new Order
                {
                    OrderDate = DateTime.UtcNow
                };

                foreach (var item in requestedItems)
                {
                    // Validasi keberadaan produk.

                    if (!productMap.TryGetValue(
                        item.ProductId,
                        out var product))
                    {
                        throw new OrderException(
                            "PRODUCT_NOT_FOUND",
                            $"Produk ID {item.ProductId} tidak ditemukan."
                        );
                    }

                    // Validasi stok.

                    if (product.Stock < item.Quantity)
                    {
                        throw new OrderException(
                            "INSUFFICIENT_STOCK",
                            $"Stok {product.Name} tidak mencukupi. " +
                            $"Stok tersedia: {product.Stock}."
                        );
                    }

                    // Harga berdasarkan database.

                    var pricing = _pricingService.Calculate(
                        product,
                        item.Quantity
                    );

                    // decimal subtotal =
                    //     product.Price * item.Quantity;

                    // bool isPromo =
                    //     string.Equals(
                    //         product.CategoryEntity?.Name,
                    //         "Promo",
                    //         StringComparison.OrdinalIgnoreCase
                    //     );

                    // decimal discount = isPromo
                    //     ? Math.Round(
                    //         subtotal * PromoRate,
                    //         2,
                    //         MidpointRounding.AwayFromZero
                    //     )
                    //     : 0m;

                    // Buat snapshot transaksi.

                    var orderItem = new OrderItem
                    {
                        ProductId = product.Id,
                        ProductName = product.Name,
                        Quantity = item.Quantity,
                        UnitPrice = pricing.UnitPrice,
                        Discount = pricing.Discount
                    };

                    // var orderItem = new OrderItem
                    // {
                    //     ProductId = product.Id,
                    //     ProductName = product.Name,
                    //     Quantity = item.Quantity,
                    //     UnitPrice = product.Price,
                    //     Discount = discount
                    // };

                    newOrder.Items.Add(orderItem);

                    // Kurangi stok produk.

                    product.Stock -= item.Quantity;
                }

                // Hitung total pembayaran.

                newOrder.Total = newOrder.Items.Sum(
                    x => x.Subtotal
                );

                return newOrder;
            },
            productIds,
            cancellationToken
        );

        return ToResponse(order);
    }

    private static OrderResponse ToResponse(Order order)
    {
        var items = order.Items
            .Select(item => new OrderItemResponse(
                item.ProductId,
                item.ProductName,
                item.Quantity,
                item.UnitPrice,
                item.Discount,
                item.Subtotal
            ))
            .ToList();

        var subtotal = order.Items.Sum(
            x => x.UnitPrice * x.Quantity
        );

        var discount = order.Items.Sum(
            x => x.Discount
        );

        return new OrderResponse(
            order.Id,
            order.OrderDate,
            order.Items.Sum(x => x.Quantity),
            subtotal,
            discount,
            order.Total,
            items
        );
    }
}
