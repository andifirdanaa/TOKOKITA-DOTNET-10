namespace TokoKita.Core.Models;

public class Order
{
    public int Id { get; set; }

    public DateTime OrderDate { get; set; }
        = DateTime.UtcNow;

    public decimal Total { get; set; }

    public ICollection<OrderItem> Items { get; set; }
        = new List<OrderItem>();
}