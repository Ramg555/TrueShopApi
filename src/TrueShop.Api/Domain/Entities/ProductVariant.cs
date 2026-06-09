namespace TrueShop.Api.Domain.Entities;

/// <summary>Combinación concreta de talla y color de un producto, con su propio stock.</summary>
public class ProductVariant
{
    public int Id { get; set; }

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public string Size { get; set; } = string.Empty;   // S, M, L, XL...
    public string Color { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public int StockQuantity { get; set; }
}
