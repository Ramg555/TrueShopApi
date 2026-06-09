using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TrueShop.Api.Common;
using TrueShop.Api.Database;

namespace TrueShop.Api.Features.Orders;

public sealed class ListMyOrders : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/orders", Handle)
           .WithTags("Orders")
           .WithSummary("Lista los pedidos del usuario autenticado.")
           .RequireAuthorization();

    private static async Task<IResult> Handle(ClaimsPrincipal user, TrueShopDbContext db)
    {
        var userId = user.GetUserId();
        var orders = await db.Orders.AsNoTracking()
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .ToResponse()
            .ToListAsync();

        return Results.Ok(orders);
    }
}
