using System.ComponentModel.DataAnnotations;

namespace TokoKita.Core.DTOs;

public class OrderItemRequest
{
    [Range(1, int.MaxValue,
        ErrorMessage = "Produk tidak valid.")]
    public int ProductId { get; set; }

    [Range(1, 1000000,
        ErrorMessage = "Quantity tidak valid.")]
    public int Quantity { get; set; }
}