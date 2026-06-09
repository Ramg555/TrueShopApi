using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TrueShop.Api.Common;
using TrueShop.Api.Database;

namespace TrueShop.Api.Features.Cart;

public sealed class UpdateCartItem : IEndpoint
{
    public record Request(int Quantity);

    public void Map(IEndpointRouteBuilder app) =>
        app.MapPut("/cart/items/{itemId:int}", Handle)
           .WithTags("Cart")
           .WithSummary("Cambia la cantidad de un ítem del carrito (0 o menos lo elimina).")
           .RequireAuthorization();

    private static async Task<IResult> Handle(int itemId, Request request, ClaimsPrincipal user, TrueShopDbContext db)
    {
        var cart = await CartHelper.GetOrCreateCartAsync(db, user.GetUserId());
        var item = await db.CartItems
            .Include(ci => ci.ProductVariant)
            .FirstOrDefaultAsync(ci => ci.Id == itemId && ci.CartId == cart.Id);

        if (item is null)
            return Results.Problem(title: "Ítem no encontrado", detail: "Ese ítem no está en tu carrito.", statusCode: 404);

        if (request.Quantity < 1)
        {
            db.CartItems.Remove(item);
        }
        else
        {
            if (request.Quantity > item.ProductVariant.StockQuantity)
                return Results.Problem(title: "Stock insuficiente", detail: $"Solo hay {item.ProductVariant.StockQuantity} unidades disponibles.", statusCode: 409);
            item.Quantity = request.Quantity;
        }

        cart.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        return Results.Ok(await CartHelper.BuildResponseAsync(db, cart.Id));
    }
}
