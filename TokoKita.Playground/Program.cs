
using System.Globalization;
using TokoKita.Playground.Models;
using TokoKita.Playground.Data;

// Menggunakan format angka Indonesia
CultureInfo.CurrentCulture = new CultureInfo("id-ID");

// ======================================
// 1. SEED PRODUCT
// ======================================

var products = ProductSeeder.Seed();

Console.WriteLine("========================================");
Console.WriteLine("          TOKOKITA PLAYGROUND");
Console.WriteLine("========================================");

Console.WriteLine("\nDAFTAR PRODUK");
Console.WriteLine("----------------------------------------");

foreach (var product in products)
{
    Console.WriteLine(
        $"{product.Id,2}. {product.Name,-12} " +
        $"Rp {product.Price,12:N0}"
    );
}

// ======================================
// 2. CREATE ORDER
// ======================================

var order = new Order
{
    Id = 1
};

order.AddProduct(products.First(p => p.Id == 1));
order.AddProduct(products.First(p => p.Id == 2));
order.AddProduct(products.First(p => p.Id == 4));

// ======================================
// 3. ORDER DETAIL
// ======================================

Console.WriteLine("\nDETAIL ORDER");
Console.WriteLine("----------------------------------------");

Console.WriteLine($"Order ID : {order.Id}");

foreach (var product in order.Products)
{
    Console.WriteLine(
        $"{product.Name,-15} " +
        $"Rp {product.Price,12:N0}"
    );

    if (product.Category.Name == "Promo")
    {
        Console.WriteLine("  Diskon Promo 10%");
    }
}

Console.WriteLine("----------------------------------------");

Console.WriteLine(
    $"Subtotal     : Rp {order.CalculateSubtotal():N0}"
);

Console.WriteLine(
    $"Diskon       : Rp {order.CalculateDiscount():N0}"
);

Console.WriteLine(
    $"Total Bayar  : Rp {order.CalculateTotal():N0}"
);

// ======================================
// 4. TOP 5 BEST SELLING PRODUCT
// ======================================

var topProducts = products
    .OrderByDescending(product => product.Sold)
    .Take(5)
    .ToList();

Console.WriteLine("\nTOP 5 PRODUK TERLARIS");
Console.WriteLine("----------------------------------------");

int rank = 1;

foreach (var product in topProducts)
{
    Console.WriteLine(
        $"{rank}. {product.Name,-12} " +
        $"{product.Sold} unit"
    );

    rank++;
}

Console.WriteLine("========================================");
Console.WriteLine("      TERIMA KASIH - TOKOKITA");
Console.WriteLine("========================================");
