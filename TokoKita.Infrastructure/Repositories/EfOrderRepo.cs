using Microsoft.EntityFrameworkCore;
using TokoKita.Core.Models;
using TokoKita.Core.Repositories;
using TokoKita.Infrastructure.Data;

namespace TokoKita.Infrastructure.Repositories;

public class EfOrderRepo : IOrderRepo
{
    private readonly TokoDb _db;

    public EfOrderRepo(TokoDb db)
    {
        _db = db;
    }

    public async Task<List<Order>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _db.Orders
            .AsNoTracking()
            .Include(x => x.Items)
            .OrderByDescending(x => x.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Order?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await _db.Orders
            .AsNoTracking()
            .Include(x => x.Items)
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken
            );
    }

    public async Task<Order> ExecuteCheckoutAsync(
        Func<List<Product>, Order> buildOrder,
        IReadOnlyCollection<int> productIds,
        CancellationToken cancellationToken = default)
    {
        await using var transaction =
            await _db.Database.BeginTransactionAsync(
                cancellationToken
            );

        try
        {
            // Ambil produk beserta kategori
            // menggunakan tracking EF Core.

            var products = await _db.Products
                .Include(x => x.CategoryEntity)
                .Where(x => productIds.Contains(x.Id))
                .ToListAsync(cancellationToken);

            // Jalankan business logic dari Service.

            var order = buildOrder(products);

            // Simpan Order, OrderItems, dan perubahan stok.

            _db.Orders.Add(order);

            await _db.SaveChangesAsync(
                cancellationToken
            );

            await transaction.CommitAsync(
                cancellationToken
            );

            return order;
        }
        catch
        {
            await transaction.RollbackAsync(
                CancellationToken.None
            );

            _db.ChangeTracker.Clear();

            throw;
        }
    }
}