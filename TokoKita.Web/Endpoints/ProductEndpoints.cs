
using System.ComponentModel.DataAnnotations;
using TokoKita.Core.DTOs;
using TokoKita.Core.Services;

using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;

using Microsoft.Extensions.Caching.Hybrid;

namespace TokoKita.Web.Endpoints;

public static class ProductEndpoints
{
    public static IEndpointRouteBuilder MapProductEndpoints(
        this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/products")
        .WithTags("Products")
        .RequireAuthorization("ApiUser");

        // =====================================
        // GET ALL PRODUCTS
        // =====================================

        group.MapGet("/", async (
            IProductService service,
            HybridCache cache,
            CancellationToken cancellationToken) =>
        {
            var products = await cache.GetOrCreateAsync(
                "products:all",
                async cancel =>
                {
                    var data = service.GetAll();
                    return await Task.FromResult(data);
                },
                tags: new[] { "products" },
                cancellationToken: cancellationToken
            );

            return Results.Ok(products);
        })
        .WithName("GetProducts")
        .Produces<List<ProductResponse>>(200)
        .Produces(401)
        .Produces(403);

        // =====================================
        // GET PRODUCT BY ID
        // =====================================

        group.MapGet("/{id:int}", async (
            int id,
            IProductService service,
            HybridCache cache,
            CancellationToken cancellationToken) =>
        {
            var product = await cache.GetOrCreateAsync(
                $"products:{id}",
                async cancel =>
                {
                    var data = service.GetById(id);
                    return await Task.FromResult(data);
                },
                tags: new[] { "products" },
                cancellationToken: cancellationToken
            );

            return product is null
                ? Results.NotFound()
                : Results.Ok(product);
        })
        .WithName("GetProductById")
        .Produces<ProductResponse>(200)
        .Produces(401)
        .Produces(403)
        .Produces(404);
        // =====================================
        // CREATE PRODUCT
        // =====================================

        group.MapPost("/", async (
            ProductRequest request,
            IProductService service,
            HybridCache cache,
            CancellationToken cancellationToken) =>
        {
            var errors = ValidateRequest(request);

            if (errors.Count > 0)
            {
                return Results.ValidationProblem(errors);
            }

            var product = service.Create(request);

            await cache.RemoveByTagAsync("products", cancellationToken);

            return Results.Created(
                $"/api/products/{product.Id}",
                product
            );
        })
        .WithName("CreateProduct")
        .RequireAuthorization("AdminOnly")
        .Produces<ProductResponse>(201)
        .ProducesValidationProblem(400);

        // =====================================
        // UPDATE PRODUCT
        // =====================================

        group.MapPut("/{id:int}", async (
            int id,
            ProductRequest request,
            IProductService service,
            HybridCache cache,
            CancellationToken cancellationToken) =>
        {
            var errors = ValidateRequest(request);

            if (errors.Count > 0)
            {
                return Results.ValidationProblem(errors);
            }

            if (!service.Update(id, request))
            {
                return Results.NotFound();
            }

            await cache.RemoveByTagAsync("products", cancellationToken);

            return Results.NoContent();
        })
        .WithName("UpdateProduct")
        .RequireAuthorization("AdminOnly")
        .Produces(204)
        .ProducesValidationProblem(400)
        .Produces(404);

        // =====================================
        // DELETE PRODUCT
        // =====================================

        group.MapDelete("/{id:int}", async (
            int id,
            IProductService service,
            HybridCache cache,
            CancellationToken cancellationToken) =>
        {
            try
            {
                if (!service.Delete(id))
                {
                    return Results.NotFound();
                }

                await cache.RemoveByTagAsync("products", cancellationToken);

                return Results.NoContent();
            }
            catch (InvalidOperationException ex)
                when (ex.Message ==
                    "Produk sudah digunakan dalam transaksi.")
            {
                return Results.Conflict(new
                {
                    detail = ex.Message
                });
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqliteException
                {
                    SqliteExtendedErrorCode: 787
                })
            {
                return Results.Conflict(new
                {
                    detail =
                        "Produk masih digunakan dalam transaksi."
                });
            }
        })
        .WithName("DeleteProduct")
        .RequireAuthorization("AdminOnly")
        .Produces(204)
        .Produces(404)
        .Produces(409);

        return app;
    }

    // =====================================
    // REQUEST VALIDATION
    // =====================================

    private static Dictionary<string, string[]> ValidateRequest(
        ProductRequest request)
    {
        var context = new ValidationContext(request);

        var results = new List<ValidationResult>();

        Validator.TryValidateObject(
            request,
            context,
            results,
            validateAllProperties: true
        );

        return results
            .SelectMany(result =>
                result.MemberNames
                    .DefaultIfEmpty("Request")
                    .Select(member => new
                    {
                        Member = member,
                        Error = result.ErrorMessage
                            ?? "Input tidak valid."
                    })
            )
            .GroupBy(item => item.Member)
            .ToDictionary(
                group => group.Key,
                group => group
                    .Select(item => item.Error)
                    .ToArray()
            );
    }
}
