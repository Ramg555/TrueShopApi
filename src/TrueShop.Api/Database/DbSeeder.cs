using Microsoft.EntityFrameworkCore;
using TrueShop.Api.Common;
using TrueShop.Api.Domain.Entities;

namespace TrueShop.Api.Database;

public static class DbSeeder
{
    private static readonly string[] Sizes = ["S", "M", "L", "XL"];

    public static async Task SeedAsync(TrueShopDbContext db)
    {
        if (await db.Users.AnyAsync() || await db.Products.AnyAsync())
            return;

        var now = DateTime.UtcNow;

        // ── Usuarios de prueba ──
        var admin = new User
        {
            Email = "admin@trueshop.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
            FullName = "Administrador TrueShop",
            Role = "Admin",
            CreatedAt = now
        };
        var customer = new User
        {
            Email = "cliente@trueshop.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Cliente123!"),
            FullName = "Juan Cliente",
            Role = "Customer",
            CreatedAt = now
        };
        db.Users.AddRange(admin, customer);

        // ── Categorías ──
        var casual = new Category { Name = "Casual", Slug = "casual", Description = "Camisas casuales para el día a día" };
        var formal = new Category { Name = "Formal", Slug = "formal", Description = "Camisas de vestir para ocasiones especiales" };
        var polos = new Category { Name = "Polos", Slug = "polos", Description = "Playeras tipo polo" };
        var tshirts = new Category { Name = "Playeras", Slug = "playeras", Description = "Playeras de algodón" };
        db.Categories.AddRange(casual, formal, polos, tshirts);

        // ── Productos con variantes (talla x color) ──
        var products = new List<Product>
        {
            MakeProduct("Camisa Casual Oxford Azul", "Camisa Oxford de manga larga, corte regular.", 549.00m, "UrbanFit", "100% Algodón", "https://picsum.photos/seed/oxford/600/600", casual,
                [("Azul", [10, 15, 12, 8]), ("Blanco", [6, 9, 7, 5])], now),
            MakeProduct("Camisa de Lino Beige", "Camisa de lino fresca, ideal para clima cálido.", 629.00m, "Costera", "100% Lino", "https://picsum.photos/seed/lino/600/600", casual,
                [("Beige", [8, 10, 6, 4])], now),
            MakeProduct("Camisa Formal Blanca Slim", "Camisa de vestir slim fit, cuello italiano.", 749.00m, "Ejecutivo", "Algodón/Poliéster", "https://picsum.photos/seed/formal/600/600", formal,
                [("Blanco", [12, 18, 14, 9]), ("Celeste", [5, 7, 6, 3])], now),
            MakeProduct("Camisa Formal Negra", "Camisa de vestir negra, perfecta para eventos.", 799.00m, "Ejecutivo", "100% Algodón", "https://picsum.photos/seed/negra/600/600", formal,
                [("Negro", [7, 11, 9, 5])], now),
            MakeProduct("Polo Clásico Marino", "Polo de piqué con logo bordado.", 399.00m, "SportLux", "Piqué de Algodón", "https://picsum.photos/seed/polo/600/600", polos,
                [("Marino", [14, 20, 16, 10]), ("Rojo", [8, 12, 10, 6]), ("Verde", [4, 6, 5, 2])], now),
            MakeProduct("Polo Rayas Gris", "Polo casual de rayas, algodón suave.", 449.00m, "SportLux", "100% Algodón", "https://picsum.photos/seed/polorayas/600/600", polos,
                [("Gris", [9, 13, 11, 7])], now),
            MakeProduct("Playera Básica Blanca", "Playera cuello redondo, básica esencial.", 199.00m, "Basics", "100% Algodón", "https://picsum.photos/seed/playera/600/600", tshirts,
                [("Blanco", [20, 25, 22, 15]), ("Negro", [18, 22, 20, 14])], now),
            MakeProduct("Playera Estampada Urban", "Playera con estampado urbano exclusivo.", 279.00m, "Basics", "100% Algodón", "https://picsum.photos/seed/estampada/600/600", tshirts,
                [("Negro", [10, 14, 12, 8]), ("Mostaza", [5, 8, 6, 3])], now),
        };

        db.Products.AddRange(products);
        await db.SaveChangesAsync();
    }

    private static Product MakeProduct(
        string name, string description, decimal price, string brand, string material, string imageUrl,
        Category category, (string Color, int[] Stock)[] colorStocks, DateTime now)
    {
        var slug = Slug.Create(name);
        var variants = new List<ProductVariant>();
        var idx = 0;

        foreach (var (color, stock) in colorStocks)
        {
            for (var i = 0; i < Sizes.Length; i++)
            {
                idx++;
                variants.Add(new ProductVariant
                {
                    Size = Sizes[i],
                    Color = color,
                    StockQuantity = stock[i],
                    Sku = $"{slug}-{Sizes[i]}-{Slug.Create(color)}-{idx}"
                });
            }
        }

        return new Product
        {
            Name = name,
            Slug = slug,
            Description = description,
            Price = price,
            Brand = brand,
            Material = material,
            ImageUrl = imageUrl,
            IsActive = true,
            Category = category,
            CreatedAt = now,
            UpdatedAt = now,
            Variants = variants
        };
    }
}
