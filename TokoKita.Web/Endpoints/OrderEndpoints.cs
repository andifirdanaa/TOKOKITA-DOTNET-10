
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TokoKita.Core.DTOs;
using TokoKita.Core.Services;
using TokoKita.Core.Exceptions;

namespace TokoKita.Web.Endpoints;

public static class OrderEndpoints
{
    public static IEndpointRouteBuilder MapOrderEndpoints(
        this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/orders")
        .WithTags("Orders")
        .RequireAuthorization("ApiUser");

        // GET ALL

        group.MapGet("/", async (
            IOrderService service,
            CancellationToken cancellationToken) =>
        {
            var orders = await service.GetAllAsync(
                cancellationToken
            );

            return Results.Ok(orders);
        })
        .WithName("GetOrders")
        .Produces<List<OrderResponse>>(200);

        // GET DETAIL

        group.MapGet("/{id:int}", async (
            int id,
            IOrderService service,
            CancellationToken cancellationToken) =>
        {
            var order = await service.GetByIdAsync(
                id,
                cancellationToken
            );

            return order is null
                ? Results.NotFound()
                : Results.Ok(order);
        })
        .WithName("GetOrderById")
        .Produces<OrderResponse>(200)
        .Produces(404);

        // CHECKOUT

        group.MapPost("/", async (
            OrderRequest request,
            IOrderService service,
            CancellationToken cancellationToken) =>
        {
            try
            {
                var order = await service.CheckoutAsync(
                    request,
                    cancellationToken
                );

                return Results.Created(
                    $"/api/orders/{order.Id}",
                    order
                );
            }
            catch (OrderException ex)
            {
                int status = ex.Code switch
                {
                    "PRODUCT_NOT_FOUND" => 404,
                    "INSUFFICIENT_STOCK" => 409,
                    _ => 400
                };

                return Results.Problem(
                    title: ex.Code,
                    detail: ex.Message,
                    statusCode: status
                );
            }
            catch (DbUpdateConcurrencyException)
            {
                return Results.Problem(
                    detail: "Data produk berubah. " +
                            "Silakan muat ulang katalog.",
                    statusCode: 409
                );
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqliteException
                {
                    SqliteErrorCode: 5 or 6
                })
            {
                return Results.Problem(
                    detail: "Database sedang digunakan. " +
                            "Silakan coba kembali.",
                    statusCode: 503
                );
            }
            catch (SqliteException ex)
                when (ex.SqliteErrorCode is 5 or 6)
            {
                return Results.Problem(
                    detail: "Database sedang digunakan. " +
                            "Silakan coba kembali.",
                    statusCode: 503
                );
            }
        })
        .WithName("CheckoutOrder")
        .RequireAuthorization("AdminOnly")
        .Produces<OrderResponse>(201)
        .ProducesProblem(400)
        .ProducesProblem(404)
        .ProducesProblem(409)
        .ProducesProblem(503);

        // INVOICE

        group.MapGet("/{id:int}/invoice", async (
            int id,
            IOrderService service,
            CancellationToken cancellationToken) =>
        {
            var order = await service.GetByIdAsync(
                id,
                cancellationToken
            );

            return order is null
                ? Results.NotFound()
                : Results.Ok(order);
        })
        .WithName("GetOrderInvoice")
        .Produces<OrderResponse>(200)
        .Produces(404);

        return app;
    }
}
