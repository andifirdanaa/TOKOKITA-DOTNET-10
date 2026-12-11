using TokoKita.Core.Models;

namespace TokoKita.Core.Repositories;

public interface IProductRepo
{
    List<Product> GetAll();

    Product? GetById(int id);

    void Add(Product product);

    bool Update(Product product);

    bool Delete(int id);
}