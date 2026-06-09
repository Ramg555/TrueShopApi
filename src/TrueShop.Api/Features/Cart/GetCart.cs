using System.Security.Claims;
using TrueShop.Api.Common;
using TrueShop.Api.Database;

namespace TrueShop.Api.Features.Cart;

public sealed class GetCart : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/cart", Handle)
           .WithTags("Cart")
           .WithSummary("Obtiene el carrito del usuario autenticado.")
           .RequireAuthorization();

    private static async Task<IResult> Handle(ClaimsPrincipal user, TrueShopDbContext db)
    {
        var cart = await CartHelper.GetOrCreateCartAsync(db, user.GetUserId());
        return Results.Ok(await CartHelper.BuildResponseAsync(db, cart.Id));
    }
}
