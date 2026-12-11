namespace TokoKita.Playground.Models;

public class Order
{
    private const decimal PromoDiscountRate = 0.10m;

    public int Id { get; set; }

    public List<Product> Products { get; set; } = new();

    public void AddProduct(Product product)
    {
        Products.Add(product);
    }

    public decimal CalculateSubtotal()
    {
        return Products.Sum(product => product.Price);
    }

    public decimal CalculateDiscount()
    {
        return Products
            .Where(product => product.Category.Name == "Promo")
            .Sum(product => product.Price * PromoDiscountRate);
    }

    public decimal CalculateTotal()
    {
        return CalculateSubtotal() - CalculateDiscount();
    }
}