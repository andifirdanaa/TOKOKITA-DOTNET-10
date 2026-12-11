
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using Scalar.AspNetCore;

using TokoKita.Core.Repositories;
using TokoKita.Core.Services;

using TokoKita.Infrastructure.Data;
using TokoKita.Infrastructure.Repositories;

using TokoKita.Web.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// =====================================
// MVC
// =====================================

builder.Services.AddControllersWithViews();

// =====================================
// DATABASE CONNECTION
// =====================================

var connectionString = builder.Configuration
    .GetConnectionString("TokoDb")
    ?? throw new InvalidOperationException(
        "Connection string TokoDb tidak ditemukan."
    );

var sqliteConnection = new SqliteConnectionStringBuilder(
    connectionString
);

// Gunakan lokasi file database yang konsisten
if (!Path.IsPathRooted(sqliteConnection.DataSource))
{
    sqliteConnection.DataSource = Path.Combine(
        builder.Environment.ContentRootPath,
        sqliteConnection.DataSource
    );
}

// =====================================
// ENTITY FRAMEWORK CORE
// =====================================

builder.Services.AddDbContext<TokoDb>(options =>
{
    options.UseSqlite(sqliteConnection.ToString());
});

// =====================================
// DEPENDENCY INJECTION
// =====================================

builder.Services.AddScoped<
    IProductRepo,
    EfProductRepo
>();

builder.Services.AddScoped<
    IProductService,
    ProductService
>();

// =====================================
// OPENAPI
// =====================================

builder.Services.AddOpenApi();

var app = builder.Build();

// =====================================
// ENVIRONMENT
// =====================================

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.MapScalarApiReference();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// =====================================
// MIDDLEWARE
// =====================================

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

// =====================================
// MINIMAL API
// =====================================

app.MapProductEndpoints();

// =====================================
// MVC ROUTING
// =====================================

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
)
.WithStaticAssets();

app.Run();
