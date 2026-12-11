
using Microsoft.EntityFrameworkCore;
using TokoKita.Core.Models;
using TokoKita.Core.Repositories;
using TokoKita.Infrastructure.Data;

namespace TokoKita.Infrastructure.Repositories;

public class EfProductRepo : IProductRepo
{
    private readonly TokoDb _db;

    public EfProductRepo(TokoDb db)
    {
        _db = db;
    }

    // =====================================
    // GET ALL PRODUCTS
    // =====================================

    public List<Product> GetAll()
    {
        var products = _db.Products
            .AsNoTracking()
            .Include(x => x.CategoryEntity)
            .OrderBy(x => x.Id)
            .ToList();

        foreach (var product in products)
        {
            MapCategoryName(product);
        }

        return products;
    }

    // =====================================
    // GET PRODUCT BY ID
    // =====================================

    public Product? GetById(int id)
    {
        var product = _db.Products
            .AsNoTracking()
            .Include(x => x.CategoryEntity)
            .FirstOrDefault(x => x.Id == id);

        if (product is not null)
        {
            MapCategoryName(product);
        }

        return product;
    }

    // =====================================
    // CREATE PRODUCT
    // =====================================

    public void Add(Product product)
    {
        var category = FindCategory(product.Category);

        product.Id = 0;
        product.CategoryId = category.Id;
        product.CategoryEntity = null;

        _db.Products.Add(product);

        _db.SaveChanges();
    }

    // =====================================
    // UPDATE PRODUCT
    // =====================================

    public bool Update(Product product)
    {
        var existing = _db.Products
            .FirstOrDefault(x => x.Id == product.Id);

        if (existing is null)
        {
            return false;
        }

        var category = FindCategory(product.Category);

        existing.Name = product.Name;
        existing.CategoryId = category.Id;
        existing.Price = product.Price;
        existing.Stock = product.Stock;

        _db.SaveChanges();

        return true;
    }

    // =====================================
    // DELETE PRODUCT
    // =====================================

    public bool Delete(int id)
    {
        var product = _db.Products.Find(id);

        if (product is null)
        {
            return false;
        }

        if (_db.OrderItems.Any(x => x.ProductId == id))
        {
            throw new InvalidOperationException(
                "Produk sudah digunakan dalam transaksi."
            );
        }

        _db.Products.Remove(product);

        _db.SaveChanges();

        return true;
    }

    // =====================================
    // FIND CATEGORY
    // =====================================

    private Category FindCategory(string name)
    {
        var category = _db.Categories
            .AsNoTracking()
            .FirstOrDefault(x => x.Name == name);

        return category
            ?? throw new InvalidOperationException(
                $"Kategori '{name}' tidak ditemukan."
            );
    }

    // =====================================
    // COMPATIBILITY WITH EXISTING SERVICE
    // =====================================

    private static void MapCategoryName(Product product)
    {
        product.Category =
            product.CategoryEntity?.Name
            ?? string.Empty;
    }
}
