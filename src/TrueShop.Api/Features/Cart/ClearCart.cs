using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TrueShop.Api.Common;
using TrueShop.Api.Database;

namespace TrueShop.Api.Features.Cart;

public sealed class ClearCart : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapDelete("/cart", Handle)
           .WithTags("Cart")
           .WithSummary("Vacía por completo el carrito del usuario.")
           .RequireAuthorization();

    private static async Task<IResult> Handle(ClaimsPrincipal user, TrueShopDbContext db)
    {
        var cart = await CartHelper.GetOrCreateCartAsync(db, user.GetUserId());
        var items = await db.CartItems.Where(ci => ci.CartId == cart.Id).ToListAsync();

        db.CartItems.RemoveRange(items);
        cart.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        return Results.NoContent();
    }
}
