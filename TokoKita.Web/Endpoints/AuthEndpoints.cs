using Microsoft.AspNetCore.Identity;
using TokoKita.Infrastructure.Identity;
using TokoKita.Web.Models;
using TokoKita.Web.Services;

namespace TokoKita.Web.Endpoints;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(
        this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth")
            .WithTags("Authentication");

        group.MapPost("/login", async (
            LoginRequest request,
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            JwtTokenService tokenService,
            HttpContext context) =>
        {
            context.Response.Headers.CacheControl =
                "no-store";

            if (string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return Results.BadRequest(new
                {
                    message = "Email dan password wajib diisi."
                });
            }

            var user = await userManager.FindByEmailAsync(
                request.Email
            );

            if (user is null)
            {
                return Results.Unauthorized();
            }

            var result = await signInManager
                .CheckPasswordSignInAsync(
                    user,
                    request.Password,
                    lockoutOnFailure: true
                );

            if (!result.Succeeded)
            {
                return Results.Unauthorized();
            }

            var token = await tokenService.GenerateAsync(user);

            return Results.Ok(token);
        })
        .AllowAnonymous()
        .RequireRateLimiting("LoginLimit")
        .WithName("ApiLogin")
        .Produces(200)
        .Produces(400)
        .Produces(401)
        .Produces(429);

        group.MapGet("/me", (HttpContext context) =>
        {
            return Results.Ok(new
            {
                id = context.User.FindFirst("sub")?.Value,

                name = context.User.Identity?.Name,

                email = context.User.FindFirst("email")?.Value,

                roles = context.User
                    .FindAll("role")
                    .Select(x => x.Value)
                    .ToList()
            });
        })
        .RequireAuthorization("ApiUser")
        .WithName("GetCurrentUser");

        return app;
    }
}