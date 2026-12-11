using TokoKita.Core.DTOs;

namespace TokoKita.Core.Services;

public interface IOrderService
{
    Task<List<OrderResponse>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<OrderResponse?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<OrderResponse> CheckoutAsync(
        OrderRequest request,
        CancellationToken cancellationToken = default);
}