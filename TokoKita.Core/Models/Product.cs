using System.ComponentModel.DataAnnotations;

namespace TokoKita.Core.Models;

public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nama produk wajib diisi.")]
    [StringLength(100,
        ErrorMessage = "Nama maksimal 100 karakter.")]
    [Display(Name = "Nama Produk")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kategori wajib diisi.")]
    [StringLength(50)]
    [Display(Name = "Kategori")]
    public string Category { get; set; } = string.Empty;

    [Range(typeof(decimal), "1", "1000000000",
        ErrorMessage = "Harga harus antara Rp1 dan Rp1 miliar.")]
    [Display(Name = "Harga")]
    public decimal Price { get; set; }

    [Range(0, 1000000,
        ErrorMessage = "Stok harus antara 0 dan 1.000.000.")]
    [Display(Name = "Stok")]
    public int Stock { get; set; }
}