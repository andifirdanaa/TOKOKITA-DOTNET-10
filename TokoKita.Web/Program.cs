
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.RateLimiting;

using System.Threading.RateLimiting;

using Scalar.AspNetCore;

using TokoKita.Core.Repositories;
using TokoKita.Core.Services;

using TokoKita.Infrastructure.Data;
using TokoKita.Infrastructure.Repositories;
using TokoKita.Infrastructure.Identity;

using TokoKita.Web.Endpoints;
using TokoKita.Web.Services;


var builder = WebApplication.CreateBuilder(args);

// =====================================
// MVC
// =====================================

builder.Services.AddControllersWithViews();

// =====================================
// SQLITE
// =====================================

var connectionString = builder.Configuration
    .GetConnectionString("TokoDb")
    ?? throw new InvalidOperationException(
        "Connection string TokoDb tidak ditemukan."
    );

var sqliteConnection = new SqliteConnectionStringBuilder(
    connectionString
);

if (!Path.IsPathRooted(sqliteConnection.DataSource))
{
    sqliteConnection.DataSource = Path.Combine(
        builder.Environment.ContentRootPath,
        sqliteConnection.DataSource
    );
}

builder.Services.AddDbContext<TokoDb>(options =>
{
    options.UseSqlite(sqliteConnection.ToString());
});

// =====================================
// REPOSITORY & SERVICE
// =====================================

builder.Services.AddScoped<
    IProductRepo,
    EfProductRepo
>();

builder.Services.AddScoped<
    IProductService,
    ProductService
>();

builder.Services.AddScoped<
    IOrderRepo,
    EfOrderRepo
>();

builder.Services.AddScoped<
    IOrderService,
    OrderService
>();

builder.Services.AddScoped<
    IPricingService,
    PricingService
>();

builder.Services.AddScoped<JwtTokenService>();

// =====================================
// ASP.NET CORE IDENTITY
// =====================================

builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>(
        options =>
        {
            options.User.RequireUniqueEmail = true;

            options.SignIn.RequireConfirmedAccount = false;

            options.Password.RequiredLength = 12;

            options.Password.RequireDigit = true;

            options.Password.RequireUppercase = true;

            options.Password.RequireLowercase = true;

            options.Password.RequireNonAlphanumeric = true;

            options.Lockout.AllowedForNewUsers = true;

            options.Lockout.MaxFailedAccessAttempts = 5;

            options.Lockout.DefaultLockoutTimeSpan =
                TimeSpan.FromMinutes(5);
        })
    .AddEntityFrameworkStores<TokoDb>()
    .AddDefaultTokenProviders();

// =====================================
// COOKIE AUTHENTICATION
// =====================================

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";

    options.AccessDeniedPath = "/Account/AccessDenied";

    options.Cookie.Name = "TokoKita.Auth";

    options.Cookie.HttpOnly = true;

    options.Cookie.SecurePolicy =
        CookieSecurePolicy.Always;

    options.Cookie.SameSite = SameSiteMode.Lax;

    options.ExpireTimeSpan = TimeSpan.FromHours(8);

    options.SlidingExpiration = true;
});

// =====================================
// JWT AUTHENTICATION
// =====================================

var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException(
        "JWT Key belum tersedia."
    );

var signingKey = Convert.FromBase64String(jwtKey);

if (signingKey.Length < 32)
{
    throw new InvalidOperationException(
        "JWT Key minimal 32 byte."
    );
}

builder.Services.AddAuthentication()
    .AddJwtBearer(
        JwtBearerDefaults.AuthenticationScheme,
        options =>
        {
            options.MapInboundClaims = false;

            options.TokenValidationParameters =
                new TokenValidationParameters
                {
                    ValidateIssuer = true,

                    ValidIssuer =
                        builder.Configuration["Jwt:Issuer"],

                    ValidateAudience = true,

                    ValidAudience =
                        builder.Configuration["Jwt:Audience"],

                    ValidateLifetime = true,

                    ValidateIssuerSigningKey = true,

                    IssuerSigningKey =
                        new SymmetricSecurityKey(signingKey),

                    ValidAlgorithms = new[]
                    {
                        SecurityAlgorithms.HmacSha256
                    },

                    NameClaimType = "name",

                    RoleClaimType = "role",

                    ClockSkew = TimeSpan.FromSeconds(30)
                };
        });

// =====================================
// AUTHORIZATION POLICIES
// =====================================

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("ApiUser", policy =>
    {
        policy.AddAuthenticationSchemes(
            JwtBearerDefaults.AuthenticationScheme
        );

        policy.RequireAuthenticatedUser();

        policy.RequireRole("Admin", "Staff");
    });

    options.AddPolicy("AdminOnly", policy =>
    {
        policy.AddAuthenticationSchemes(
            JwtBearerDefaults.AuthenticationScheme
        );

        policy.RequireAuthenticatedUser();

        policy.RequireRole("Admin");
    });

    // Semua halaman membutuhkan login,
    // kecuali yang memiliki AllowAnonymous.

    options.FallbackPolicy =
        new AuthorizationPolicyBuilder(
            IdentityConstants.ApplicationScheme
        )
        .RequireAuthenticatedUser()
        .Build();
});

// =====================================
// RATE LIMITER
// =====================================

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = 429;

    options.AddPolicy("LoginLimit", context =>
    {
        var ip = context.Connection
            .RemoteIpAddress?.ToString() ?? "unknown";

        return RateLimitPartition.GetFixedWindowLimiter(
            ip,
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 20,

                Window = TimeSpan.FromMinutes(1),

                QueueLimit = 0,

                AutoReplenishment = true
            }
        );
    });
});

// =====================================
// OPENAPI
// =====================================

builder.Services.AddOpenApi();

builder.Services.AddHybridCache(options =>
{
    options.MaximumPayloadBytes = 1024 * 1024;
    options.MaximumKeyLength = 256;
});

var app = builder.Build();

// =====================================
// ENVIRONMENT
// =====================================

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();

    app.MapScalarApiReference().AllowAnonymous();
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

app.UseRateLimiter();

app.UseAuthentication();

app.UseAuthorization();

// Asset login harus dapat diakses
// walaupun pengguna belum login.

app.MapStaticAssets().AllowAnonymous();

// =====================================
// API ENDPOINTS
// =====================================

app.MapAuthEndpoints();

app.MapProductEndpoints();

app.MapOrderEndpoints();

app.MapCategoryEndpoints();

app.MapSalesEndpoints();

// =====================================
// MVC ROUTING
// =====================================

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
)
.WithStaticAssets();

// =====================================
// SEED USER - DEVELOPMENT ONLY
// =====================================

if (app.Environment.IsDevelopment() &&
    app.Configuration.GetValue<bool>("SeedUsers:Enabled"))
{
    using var scope = app.Services.CreateScope();

    var userManager = scope.ServiceProvider
        .GetRequiredService<UserManager<ApplicationUser>>();

    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();

    var adminPassword =
        app.Configuration["SeedUsers:AdminPassword"]
        ?? throw new InvalidOperationException(
            "Admin password belum tersedia."
        );

    var staffPassword =
        app.Configuration["SeedUsers:StaffPassword"]
        ?? throw new InvalidOperationException(
            "Staff password belum tersedia."
        );

    await IdentitySeeder.SeedAsync(
        userManager,
        roleManager,
        adminPassword,
        staffPassword
    );
}

app.Run();

public partial class Program
{
}