using Microsoft.EntityFrameworkCore;
using TrueShop.Api.Common;
using TrueShop.Api.Database;

namespace TrueShop.Api.Features.Products;

public sealed class DeleteProduct : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapDelete("/products/{id:int}", Handle)
           .WithTags("Products")
           .WithSummary("Elimina un producto y sus variantes (solo Admin).")
           .RequireAuthorization("AdminOnly");

    private static async Task<IResult> Handle(int id, TrueShopDbContext db)
    {
        var product = await db.Products.Include(p => p.Variants).FirstOrDefaultAsync(p => p.Id == id);
        if (product is null)
            return Results.Problem(title: "Producto no encontrado", detail: $"No existe un producto con id {id}.", statusCode: 404);

        // Quita primero los ítems de carrito que apunten a sus variantes (FK Restrict).
        var variantIds = product.Variants.Select(v => v.Id).ToList();
        var cartItems = await db.CartItems.Where(ci => variantIds.Contains(ci.ProductVariantId)).ToListAsync();
        db.CartItems.RemoveRange(cartItems);

        db.Products.Remove(product); // las variantes se borran en cascada
        await db.SaveChangesAsync();
        return Results.NoContent();
    }
}
