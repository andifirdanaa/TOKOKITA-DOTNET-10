using TokoKita.Playground.Models;

namespace TokoKita.Playground.Data;

public static class ProductSeeder
{
    public static List<Product> Seed()
    {
        var electronics = new Category(1, "Elektronik");
        var fashion = new Category(2, "Fashion");
        var food = new Category(3, "Makanan");
        var promo = new Category(4, "Promo");

        return new List<Product>
        {
            new(1, "Laptop", 7500000m, electronics, 10, 15),
            new(2, "Mouse", 150000m, promo, 50, 85),
            new(3, "Keyboard", 350000m, electronics, 30, 65),
            new(4, "Headset", 250000m, promo, 40, 75),
            new(5, "Kaos", 100000m, fashion, 100, 95),
            new(6, "Celana", 200000m, fashion, 80, 45),
            new(7, "Kopi", 50000m, food, 150, 120),
            new(8, "Susu", 25000m, food, 200, 150),
            new(9, "Sepatu", 450000m, promo, 30, 55),
            new(10, "Powerbank", 300000m, electronics, 25, 40)
        };
    }
}