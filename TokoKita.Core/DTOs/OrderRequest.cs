using System.ComponentModel.DataAnnotations;

namespace TokoKita.Core.DTOs;

public class OrderRequest
{
    [Required(ErrorMessage = "Item wajib diisi.")]
    [MinLength(1,
        ErrorMessage = "Minimal satu produk.")]
    [MaxLength(100,
        ErrorMessage = "Maksimal 100 item.")]
    public List<OrderItemRequest> Items { get; set; }
        = new();
}