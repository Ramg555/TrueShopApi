using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TrueShop.Api.Common;
using TrueShop.Api.Database;
using TrueShop.Api.Domain.Entities;

namespace TrueShop.Api.Features.Cart;

public sealed class AddCartItem : IEndpoint
{
    public record Request(int ProductVariantId, int Quantity);

    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/cart/items", Handle)
           .WithTags("Cart")
           .WithSummary("Agrega una variante (talla/color) al carrito.")
           .RequireAuthorization();

    private static async Task<IResult> Handle(Request request, ClaimsPrincipal user, TrueShopDbContext db)
    {
        if (request.Quantity < 1)
            return Results.Problem(title: "Cantidad inválida", detail: "La cantidad debe ser al menos 1.", statusCode: 400);

        var variant = await db.ProductVariants.FirstOrDefaultAsync(v => v.Id == request.ProductVariantId);
        if (variant is null)
            return Results.Problem(title: "Variante no encontrada", detail: "La talla/color seleccionado no existe.", statusCode: 404);

        var cart = await CartHelper.GetOrCreateCartAsync(db, user.GetUserId());
        var item = await db.CartItems.FirstOrDefaultAsync(ci => ci.CartId == cart.Id && ci.ProductVariantId == variant.Id);
        var desiredQty = (item?.Quantity ?? 0) + request.Quantity;

        if (desiredQty > variant.StockQuantity)
            return Results.Problem(title: "Stock insuficiente", detail: $"Solo hay {variant.StockQuantity} unidades disponibles.", statusCode: 409);

        if (item is null)
            db.CartItems.Add(new CartItem { CartId = cart.Id, ProductVariantId = variant.Id, Quantity = request.Quantity });
        else
            item.Quantity = desiredQty;

        cart.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        return Results.Ok(await CartHelper.BuildResponseAsync(db, cart.Id));
    }
}
