using TokoKita.Core.Models;
using TokoKita.Core.Services;

namespace TokoKita.Core.Tests;

public class PricingServiceTests
{
    private readonly PricingService _service = new();

    [Fact]
    public void Calculate_PromoProduct_Applies10PercentDiscount()
    {
        // Arrange
        var product = new Product
        {
            Id = 1,
            Name = "Mouse",
            Price = 150000m,
            Category = "Promo"
        };

        // Act
        var result = _service.Calculate(product, 2);

        // Assert
        Assert.Equal(150000m, result.UnitPrice);
        Assert.Equal(2, result.Quantity);
        Assert.Equal(300000m, result.Subtotal);
        Assert.Equal(30000m, result.Discount);
        Assert.Equal(270000m, result.Total);
        Assert.True(result.IsPromo);
    }

    [Fact]
    public void Calculate_NonPromoProduct_NoDiscount()
    {
        // Arrange
        var product = new Product
        {
            Id = 2,
            Name = "Laptop",
            Price = 7500000m,
            Category = "Elektronik"
        };

        // Act
        var result = _service.Calculate(product, 1);

        // Assert
        Assert.Equal(7500000m, result.UnitPrice);
        Assert.Equal(1, result.Quantity);
        Assert.Equal(7500000m, result.Subtotal);
        Assert.Equal(0m, result.Discount);
        Assert.Equal(7500000m, result.Total);
        Assert.False(result.IsPromo);
    }

    [Fact]
    public void Calculate_InvalidQuantity_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var product = new Product
        {
            Id = 3,
            Name = "Keyboard",
            Price = 350000m,
            Category = "Elektronik"
        };

        // Act + Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => _service.Calculate(product, 0)
        );
    }
}