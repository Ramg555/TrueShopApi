using Microsoft.EntityFrameworkCore;
using TrueShop.Api.Common;
using TrueShop.Api.Database;
using TrueShop.Api.Domain.Enums;

namespace TrueShop.Api.Features.Orders;

public sealed class UpdateOrderStatus : IEndpoint
{
    public record Request(string Status);

    public void Map(IEndpointRouteBuilder app) =>
        app.MapPut("/orders/{id:int}/status", Handle)
           .WithTags("Orders")
           .WithSummary("Cambia el estado de un pedido (solo Admin).")
           .RequireAuthorization("AdminOnly");

    private static async Task<IResult> Handle(int id, Request request, TrueShopDbContext db)
    {
        if (!Enum.TryParse<OrderStatus>(request.Status, true, out var status))
            return Results.Problem(
                title: "Estado inválido",
                detail: "Valores válidos: Pending, Paid, Shipped, Delivered, Cancelled.",
                statusCode: 400);

        var order = await db.Orders.FirstOrDefaultAsync(o => o.Id == id);
        if (order is null)
            return Results.Problem(title: "Pedido no encontrado", detail: $"No existe un pedido con id {id}.", statusCode: 404);

        order.Status = status;
        await db.SaveChangesAsync();

        var response = await db.Orders.AsNoTracking().Where(o => o.Id == id).ToResponse().FirstAsync();
        return Results.Ok(response);
    }
}
