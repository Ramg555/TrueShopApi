using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TrueShop.Api.Common;
using TrueShop.Api.Database;

namespace TrueShop.Api.Features.Cart;

public sealed class RemoveCartItem : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapDelete("/cart/items/{itemId:int}", Handle)
           .WithTags("Cart")
           .WithSummary("Elimina un ítem del carrito.")
           .RequireAuthorization();

    private static async Task<IResult> Handle(int itemId, ClaimsPrincipal user, TrueShopDbContext db)
    {
        var cart = await CartHelper.GetOrCreateCartAsync(db, user.GetUserId());
        var item = await db.CartItems.FirstOrDefaultAsync(ci => ci.Id == itemId && ci.CartId == cart.Id);

        if (item is null)
            return Results.Problem(title: "Ítem no encontrado", detail: "Ese ítem no está en tu carrito.", statusCode: 404);

        db.CartItems.Remove(item);
        cart.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        return Results.Ok(await CartHelper.BuildResponseAsync(db, cart.Id));
    }
}
