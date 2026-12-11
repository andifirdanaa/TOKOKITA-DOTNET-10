using TokoKita.Core.DTOs;
using TokoKita.Core.Models;
using TokoKita.Core.Repositories;

namespace TokoKita.Core.Services;

public class ProductService : IProductService
{
    private readonly IProductRepo _repo;

    public ProductService(IProductRepo repo)
    {
        _repo = repo;
    }

    public List<ProductResponse> GetAll()
    {
        return _repo.GetAll()
            .Select(ToResponse)
            .ToList();
    }

    public ProductResponse? GetById(int id)
    {
        var product = _repo.GetById(id);

        return product is null
            ? null
            : ToResponse(product);
    }

    public ProductResponse Create(ProductRequest request)
    {
        var product = new Product
        {
            Name = request.Name.Trim(),
            Category = request.Category,
            Price = request.Price
                ?? throw new ArgumentException("Harga wajib diisi."),
            Stock = request.Stock
                ?? throw new ArgumentException("Stok wajib diisi.")
        };

        _repo.Add(product);

        return ToResponse(product);
    }

    public bool Update(int id, ProductRequest request)
    {
        var product = _repo.GetById(id);

        if (product is null)
        {
            return false;
        }

        product.Name = request.Name.Trim();
        product.Category = request.Category;
        product.Price = request.Price
            ?? throw new ArgumentException("Harga wajib diisi.");
        product.Stock = request.Stock
            ?? throw new ArgumentException("Stok wajib diisi.");

        return _repo.Update(product);
    }

    public bool Delete(int id)
    {
        return _repo.Delete(id);
    }

    private static ProductResponse ToResponse(Product product)
    {
        return new ProductResponse(
            product.Id,
            product.Name,
            product.Category,
            product.Price,
            product.Stock
        );
    }
}