
using Microsoft.EntityFrameworkCore;
using TokoKita.Core.Models;

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using TokoKita.Infrastructure.Identity;

namespace TokoKita.Infrastructure.Data;

public class TokoDb : IdentityDbContext<ApplicationUser>
{
     public TokoDb(DbContextOptions<TokoDb> options)
        : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<Order> Orders => Set<Order>();

    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureCategory(modelBuilder);
        ConfigureProduct(modelBuilder);
        ConfigureOrder(modelBuilder);
        ConfigureOrderItem(modelBuilder);

        SeedData(modelBuilder);
    }

    // =====================================
    // CATEGORY CONFIGURATION
    // =====================================

    private static void ConfigureCategory(
        ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasIndex(x => x.Name)
                .IsUnique();
        });
    }

    // =====================================
    // PRODUCT CONFIGURATION
    // =====================================

    private static void ConfigureProduct(
        ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(x => x.Price)
                .HasPrecision(18, 2);

            entity.HasOne(x => x.CategoryEntity)
                .WithMany(x => x.Products)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    // =====================================
    // ORDER CONFIGURATION
    // =====================================

    private static void ConfigureOrder(
        ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Total)
                .HasPrecision(18, 2);
        });
    }

    // =====================================
    // ORDER ITEM CONFIGURATION
    // =====================================

    private static void ConfigureOrderItem(
        ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.UnitPrice)
                .HasPrecision(18, 2);

            entity.Property(x => x.Discount)
                .HasPrecision(18, 2);

            entity.HasOne(x => x.Order)
                .WithMany(x => x.Items)
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Product)
                .WithMany(x => x.OrderItems)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    // =====================================
    // INITIAL DATA SEEDING
    // =====================================

    private static void SeedData(
        ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().HasData(
            new { Id = 1, Name = "Elektronik" },
            new { Id = 2, Name = "Fashion" },
            new { Id = 3, Name = "Makanan" },
            new { Id = 4, Name = "Promo" }
        );

        modelBuilder.Entity<Product>().HasData(
            new
            {
                Id = 1,
                Name = "Laptop",
                CategoryId = 1,
                Price = 7500000m,
                Stock = 10
            },
            new
            {
                Id = 2,
                Name = "Mouse",
                CategoryId = 4,
                Price = 150000m,
                Stock = 50
            },
            new
            {
                Id = 3,
                Name = "Keyboard",
                CategoryId = 1,
                Price = 350000m,
                Stock = 30
            },
            new
            {
                Id = 4,
                Name = "Headset",
                CategoryId = 4,
                Price = 250000m,
                Stock = 40
            },
            new
            {
                Id = 5,
                Name = "Kaos",
                CategoryId = 2,
                Price = 100000m,
                Stock = 100
            },
            new
            {
                Id = 6,
                Name = "Celana",
                CategoryId = 2,
                Price = 200000m,
                Stock = 80
            },
            new
            {
                Id = 7,
                Name = "Kopi",
                CategoryId = 3,
                Price = 50000m,
                Stock = 150
            },
            new
            {
                Id = 8,
                Name = "Susu",
                CategoryId = 3,
                Price = 25000m,
                Stock = 200
            },
            new
            {
                Id = 9,
                Name = "Sepatu",
                CategoryId = 4,
                Price = 450000m,
                Stock = 30
            },
            new
            {
                Id = 10,
                Name = "Powerbank",
                CategoryId = 1,
                Price = 300000m,
                Stock = 25
            }
        );
    }
}
