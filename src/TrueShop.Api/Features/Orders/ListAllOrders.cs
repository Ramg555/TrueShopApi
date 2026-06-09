using Microsoft.EntityFrameworkCore;
using TrueShop.Api.Common;
using TrueShop.Api.Database;
using TrueShop.Api.Domain.Enums;

namespace TrueShop.Api.Features.Orders;

public sealed class ListAllOrders : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/orders/all", Handle)
           .WithTags("Orders")
           .WithSummary("Lista todos los pedidos, con filtro opcional por estado (solo Admin).")
           .RequireAuthorization("AdminOnly");

    private static async Task<IResult> Handle(TrueShopDbContext db, string? status)
    {
        var query = db.Orders.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<OrderStatus>(status, true, out var parsed))
            query = query.Where(o => o.Status == parsed);

        var orders = await query
            .OrderByDescending(o => o.CreatedAt)
            .ToResponse()
            .ToListAsync();

        return Results.Ok(orders);
    }
}
