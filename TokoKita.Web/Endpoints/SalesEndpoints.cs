using Microsoft.EntityFrameworkCore;
using TokoKita.Infrastructure.Data;

namespace TokoKita.Web.Endpoints;

public static class SalesEndpoints
{
    public static IEndpointRouteBuilder MapSalesEndpoints(
        this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/dashboard/sales", async (
            TokoDb db,
            CancellationToken cancellationToken) =>
        {
            var orders = await db.Orders
                .AsNoTracking()
                .Include(x => x.Items)
                .ToListAsync(cancellationToken);

            return Results.Ok(new
            {
                totalOrders = orders.Count,

                totalRevenue = orders.Sum(x => x.Total),

                totalSold = orders
                    .SelectMany(x => x.Items)
                    .Sum(x => x.Quantity),

                totalDiscount = orders
                    .SelectMany(x => x.Items)
                    .Sum(x => x.Discount)
            });
        })
        .WithTags("Dashboard")
        .RequireAuthorization("ApiUser");

        app.MapGet("/api/products/best-sellers", async (
            TokoDb db,
            CancellationToken cancellationToken) =>
        {
            var items = await db.OrderItems
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            var products = items
                .GroupBy(x => x.ProductId)
                .Select(group => new
                {
                    productId = group.Key,

                    productName = group
                        .OrderByDescending(x => x.Id)
                        .First()
                        .ProductName,

                    totalSold = group.Sum(x => x.Quantity),

                    totalRevenue = group.Sum(x => x.Subtotal)
                })
                .OrderByDescending(x => x.totalSold)
                .ThenBy(x => x.productId)
                .Take(5)
                .ToList();

            return Results.Ok(products);
        })
        .WithTags("Dashboard")
        .RequireAuthorization("ApiUser");

        return app;
    }
}