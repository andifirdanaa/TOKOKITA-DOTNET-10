using TokoKita.Core.Models;

namespace TokoKita.Core.Repositories;

public class InMemoryProductRepo : IProductRepo
{
    private readonly object _lock = new();

    private readonly List<Product> _products = new()
    {
        new Product
        {
            Id = 1,
            Name = "Laptop",
            Category = "Elektronik",
            Price = 7500000m,
            Stock = 10
        },
        new Product
        {
            Id = 2,
            Name = "Mouse",
            Category = "Promo",
            Price = 150000m,
            Stock = 50
        },
        new Product
        {
            Id = 3,
            Name = "Keyboard",
            Category = "Elektronik",
            Price = 350000m,
            Stock = 30
        },
        new Product
        {
            Id = 4,
            Name = "Headset",
            Category = "Promo",
            Price = 250000m,
            Stock = 40
        },
        new Product
        {
            Id = 5,
            Name = "Kaos",
            Category = "Fashion",
            Price = 100000m,
            Stock = 100
        }
    };

    private int _nextId = 6;

    public List<Product> GetAll()
    {
        lock (_lock)
        {
            return _products
                .Select(Clone)
                .ToList();
        }
    }

    public Product? GetById(int id)
    {
        lock (_lock)
        {
            var product = _products
                .FirstOrDefault(p => p.Id == id);

            return product is null
                ? null
                : Clone(product);
        }
    }

    public void Add(Product product)
    {
        lock (_lock)
        {
            product.Id = _nextId++;
            _products.Add(Clone(product));
        }
    }

    public bool Update(Product product)
    {
        lock (_lock)
        {
            var index = _products.FindIndex(
                p => p.Id == product.Id
            );

            if (index == -1)
            {
                return false;
            }

            _products[index] = Clone(product);

            return true;
        }
    }

    public bool Delete(int id)
    {
        lock (_lock)
        {
            var product = _products
                .FirstOrDefault(p => p.Id == id);

            if (product is null)
            {
                return false;
            }

            return _products.Remove(product);
        }
    }

    private static Product Clone(Product product)
    {
        return new Product
        {
            Id = product.Id,
            Name = product.Name,
            Category = product.Category,
            Price = product.Price,
            Stock = product.Stock
        };
    }
}