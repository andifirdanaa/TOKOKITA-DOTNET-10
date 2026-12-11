using System.ComponentModel.DataAnnotations;

namespace TokoKita.Core.DTOs;

public class ProductRequest
{
    [Required(ErrorMessage = "Nama produk wajib diisi.")]
    [StringLength(100,
        ErrorMessage = "Nama maksimal 100 karakter.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kategori wajib diisi.")]
    [RegularExpression(
        "^(Elektronik|Fashion|Makanan|Promo)$",
        ErrorMessage = "Kategori produk tidak valid."
    )]
    public string Category { get; set; } = string.Empty;

    [Required(ErrorMessage = "Harga wajib diisi.")]
    [Range(typeof(decimal), "1", "1000000000",
        ErrorMessage = "Harga produk tidak valid.")]
    public decimal? Price { get; set; }

    [Required(ErrorMessage = "Stok wajib diisi.")]
    [Range(0, 1000000,
        ErrorMessage = "Stok produk tidak valid.")]
    public int? Stock { get; set; }
}