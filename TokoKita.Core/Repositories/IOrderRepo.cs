using TokoKita.Core.Models;

namespace TokoKita.Core.Repositories;

public interface IOrderRepo
{
    Task<List<Order>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<Order?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<Order> ExecuteCheckoutAsync(
        Func<List<Product>, Order> buildOrder,
        IReadOnlyCollection<int> productIds,
        CancellationToken cancellationToken = default);
}