using TokoKita.Core.DTOs;

namespace TokoKita.Core.Services;

public interface IProductService
{
    List<ProductResponse> GetAll();

    ProductResponse? GetById(int id);

    ProductResponse Create(ProductRequest request);

    bool Update(int id, ProductRequest request);

    bool Delete(int id);
}