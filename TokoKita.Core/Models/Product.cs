using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TokoKita.Core.Models;

public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nama produk wajib diisi.")]
    [StringLength(100)]
    [Display(Name = "Nama Produk")]
    public string Name { get; set; } = string.Empty;

    // FOREIGN KEY
    public int CategoryId { get; set; }

    // NAVIGATION PROPERTY
    public Category? CategoryEntity { get; set; }

    // KOMPATIBILITAS DENGAN LAB 04
    [NotMapped]
    [Required(ErrorMessage = "Kategori wajib diisi.")]
    [StringLength(50)]
    public string Category { get; set; } = string.Empty;

    [Range(typeof(decimal), "1", "1000000000",
        ErrorMessage = "Harga produk tidak valid.")]
    [Display(Name = "Harga")]
    public decimal Price { get; set; }

    [Range(0, 1000000,
        ErrorMessage = "Stok produk tidak valid.")]
    [Display(Name = "Stok")]
    public int Stock { get; set; }

    public ICollection<OrderItem> OrderItems { get; set; }
        = new List<OrderItem>();
}