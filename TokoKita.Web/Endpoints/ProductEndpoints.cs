
using System.ComponentModel.DataAnnotations;
using TokoKita.Core.DTOs;
using TokoKita.Core.Services;

namespace TokoKita.Web.Endpoints;

public static class ProductEndpoints
{
    public static IEndpointRouteBuilder MapProductEndpoints(
        this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/products")
            .WithTags("Products");

        // =====================================
        // GET ALL PRODUCTS
        // =====================================

        group.MapGet("/", (IProductService service) =>
        {
            return Results.Ok(service.GetAll());
        })
        .WithName("GetProducts")
        .Produces<List<ProductResponse>>(200);

        // =====================================
        // GET PRODUCT BY ID
        // =====================================

        group.MapGet("/{id:int}", (
            int id,
            IProductService service) =>
        {
            var product = service.GetById(id);

            return product is null
                ? Results.NotFound()
                : Results.Ok(product);
        })
        .WithName("GetProductById")
        .Produces<ProductResponse>(200)
        .Produces(404);

        // =====================================
        // CREATE PRODUCT
        // =====================================

        group.MapPost("/", (
            ProductRequest request,
            IProductService service) =>
        {
            var errors = ValidateRequest(request);

            if (errors.Count > 0)
            {
                return Results.ValidationProblem(errors);
            }

            var product = service.Create(request);

            return Results.Created(
                $"/api/products/{product.Id}",
                product
            );
        })
        .WithName("CreateProduct")
        .Produces<ProductResponse>(201)
        .ProducesValidationProblem(400);

        // =====================================
        // UPDATE PRODUCT
        // =====================================

        group.MapPut("/{id:int}", (
            int id,
            ProductRequest request,
            IProductService service) =>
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

            return Results.NoContent();
        })
        .WithName("UpdateProduct")
        .Produces(204)
        .ProducesValidationProblem(400)
        .Produces(404);

        // =====================================
        // DELETE PRODUCT
        // =====================================

        group.MapDelete("/{id:int}", (
            int id,
            IProductService service) =>
        {
            if (!service.Delete(id))
            {
                return Results.NotFound();
            }

            return Results.NoContent();
        })
        .WithName("DeleteProduct")
        .Produces(204)
        .Produces(404);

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
