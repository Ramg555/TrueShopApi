using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TrueShop.Api.Common;
using TrueShop.Api.Database;

namespace TrueShop.Api.Features.Orders;

public sealed class GetOrder : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/orders/{id:int}", Handle)
           .WithTags("Orders")
           .WithSummary("Obtiene un pedido. El cliente solo ve los suyos; el Admin ve cualquiera.")
           .RequireAuthorization();

    private static async Task<IResult> Handle(int id, ClaimsPrincipal user, TrueShopDbContext db)
    {
        var query = db.Orders.AsNoTracking().Where(o => o.Id == id);

        if (!user.IsInRole("Admin"))
        {
            var userId = user.GetUserId();
            query = query.Where(o => o.UserId == userId);
        }

        var order = await query.ToResponse().FirstOrDefaultAsync();

        return order is null
            ? Results.Problem(title: "Pedido no encontrado", detail: $"No existe un pedido accesible con id {id}.", statusCode: 404)
            : Results.Ok(order);
    }
}
