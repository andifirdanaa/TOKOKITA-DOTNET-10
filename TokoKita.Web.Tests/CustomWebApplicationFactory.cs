
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using TokoKita.Infrastructure.Data;

namespace TokoKita.Web.Tests;

public class CustomWebApplicationFactory
    : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection =
        new("Data Source=:memory:");

    protected override void ConfigureWebHost(
        IWebHostBuilder builder)
    {
        // =====================================
        // TESTING ENVIRONMENT
        // =====================================

        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            // =================================
            // REMOVE EXISTING DATABASE CONFIG
            // =================================

            services.RemoveAll<
                IDbContextOptionsConfiguration<TokoDb>>();

            services.RemoveAll<
                DbContextOptions<TokoDb>>();

            services.RemoveAll<TokoDb>();

            // =================================
            // SQLITE IN-MEMORY DATABASE
            // =================================

            _connection.Open();

            services.AddDbContext<TokoDb>(options =>
            {
                options.UseSqlite(_connection);
            });

            // =================================
            // AUTHORIZATION FOR TESTING ONLY
            // =================================

            services.AddAuthorization(options =>
            {
                options.AddPolicy("ApiUser", policy =>
                {
                    policy.RequireAssertion(_ => true);
                });

                options.AddPolicy("AdminOnly", policy =>
                {
                    policy.RequireAssertion(_ => true);
                });

                options.FallbackPolicy = null;
            });
        });
    }

    // =========================================
    // INITIALIZE TEST DATABASE
    // =========================================

    public void InitializeDatabase()
    {
        using var scope = Services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<TokoDb>();

        db.Database.EnsureCreated();
    }

    // =========================================
    // DISPOSE CONNECTION
    // =========================================

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing)
        {
            _connection.Dispose();
        }
    }
}
