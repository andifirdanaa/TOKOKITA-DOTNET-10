using Microsoft.EntityFrameworkCore;
using TokoKita.Infrastructure.Data;

namespace TokoKita.Web.Endpoints;

public static class CategoryEndpoints
{
    public static IEndpointRouteBuilder MapCategoryEndpoints(
        this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/categories")
        .WithTags("Categories")
        .RequireAuthorization("ApiUser");

        group.MapGet("/", async (
            TokoDb db,
            CancellationToken cancellationToken) =>
        {
            var categories = await db.Categories
                .AsNoTracking()
                .OrderBy(x => x.Id)
                .Select(x => new
                {
                    x.Id,
                    x.Name
                })
                .ToListAsync(cancellationToken);

            return Results.Ok(categories);
        })
        .WithName("GetCategories");

        return app;
    }
}