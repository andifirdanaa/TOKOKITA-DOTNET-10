using Microsoft.AspNetCore.Identity;

namespace TokoKita.Infrastructure.Identity;

public static class IdentitySeeder
{
    public static async Task SeedAsync(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        string adminPassword,
        string staffPassword)
    {
        string[] roles =
        {
            "Admin",
            "Staff"
        };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(
                    new IdentityRole(role)
                );

                EnsureSuccess(result);
            }
        }

        await CreateUserAsync(
            userManager,
            "admin@tokokita.test",
            "Administrator",
            adminPassword,
            "Admin"
        );

        await CreateUserAsync(
            userManager,
            "staff@tokokita.test",
            "Staff TokoKita",
            staffPassword,
            "Staff"
        );
    }

    private static async Task CreateUserAsync(
        UserManager<ApplicationUser> userManager,
        string email,
        string fullName,
        string password,
        string role)
    {
        var user = await userManager.FindByEmailAsync(email);

        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = fullName,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(
                user,
                password
            );

            EnsureSuccess(result);
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            var result = await userManager.AddToRoleAsync(
                user,
                role
            );

            EnsureSuccess(result);
        }
    }

    private static void EnsureSuccess(
        IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join(
                    "; ",
                    result.Errors.Select(x => x.Description)
                )
            );
        }
    }
}