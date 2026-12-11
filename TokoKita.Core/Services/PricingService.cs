using TokoKita.Core.DTOs;
using TokoKita.Core.Models;

namespace TokoKita.Core.Services;

public class PricingService : IPricingService
{
    private const decimal PromoRate = 0.10m;

    public PricingResult Calculate(Product product, int quantity)
    {
        ArgumentNullException.ThrowIfNull(product);

        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "Quantity harus lebih dari 0."
            );
        }

        var categoryName =
            product.CategoryEntity?.Name ??
            product.Category ??
            string.Empty;

        var isPromo = string.Equals(
            categoryName,
            "Promo",
            StringComparison.OrdinalIgnoreCase
        );

        var subtotal = product.Price * quantity;

        var discount = isPromo
            ? Math.Round(
                subtotal * PromoRate,
                2,
                MidpointRounding.AwayFromZero
            )
            : 0m;

        var total = subtotal - discount;

        return new PricingResult(
            product.Price,
            quantity,
            subtotal,
            discount,
            total,
            isPromo
        );
    }
}