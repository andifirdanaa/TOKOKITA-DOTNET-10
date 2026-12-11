
using Scalar.AspNetCore;
using TokoKita.Core.Repositories;
using TokoKita.Core.Services;
using TokoKita.Web.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// =====================================
// MVC
// =====================================

builder.Services.AddControllersWithViews();

// =====================================
// DEPENDENCY INJECTION
// =====================================

builder.Services.AddSingleton<
    IProductRepo,
    InMemoryProductRepo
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
// MINIMAL API ENDPOINTS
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
