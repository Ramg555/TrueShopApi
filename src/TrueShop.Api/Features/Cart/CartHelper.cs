using Microsoft.EntityFrameworkCore;
using TrueShop.Api.Database;
using CartEntity = TrueShop.Api.Domain.Entities.Cart;

namespace TrueShop.Api.Features.Cart;

internal static class CartHelper
{
    /// <summary>Devuelve el carrito del usuario, creándolo si aún no existe.</summary>
    public static async Task<CartEntity> GetOrCreateCartAsync(TrueShopDbContext db, int userId)
    {
        var cart = await db.Carts.FirstOrDefaultAsync(c => c.UserId == userId);
        if (cart is null)
        {
            cart = new CartEntity { UserId = userId, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
            db.Carts.Add(cart);
            await db.SaveChangesAsync();
        }
        return cart;
    }

    /// <summary>Construye la respuesta del carrito con precios y stock vigentes.</summary>
    public static async Task<CartResponse> BuildResponseAsync(TrueShopDbContext db, int cartId)
    {
        var items = await db.CartItems.AsNoTracking()
            .Where(ci => ci.CartId == cartId)
            .OrderBy(ci => ci.Id)
            .Select(ci => new CartItemResponse(
                ci.Id,
                ci.ProductVariantId,
                ci.ProductVariant.ProductId,
                ci.ProductVariant.Product.Name,
                ci.ProductVariant.Size,
                ci.ProductVariant.Color,
                ci.ProductVariant.Product.ImageUrl,
                ci.ProductVariant.Product.Price,
                ci.Quantity,
                ci.ProductVariant.StockQuantity,
                ci.ProductVariant.Product.Price * ci.Quantity))
            .ToListAsync();

        return new CartResponse(cartId, items, items.Sum(i => i.Quantity), items.Sum(i => i.LineTotal));
    }
}
