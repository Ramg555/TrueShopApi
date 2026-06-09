using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TrueShop.Api.Common;
using TrueShop.Api.Database;
using TrueShop.Api.Domain.Entities;
using TrueShop.Api.Domain.Enums;

namespace TrueShop.Api.Features.Orders;

public sealed class CreateOrder : IEndpoint
{
    public record Request(
        string ShippingFullName,
        string ShippingAddressLine,
        string ShippingCity,
        string ShippingState,
        string ShippingZipCode,
        string ShippingPhone);

    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/orders", Handle)
           .WithTags("Orders")
           .WithSummary("Crea un pedido (checkout) a partir del carrito actual.")
           .RequireAuthorization();

    private static async Task<IResult> Handle(Request request, ClaimsPrincipal user, TrueShopDbContext db)
    {
        if (string.IsNullOrWhiteSpace(request.ShippingFullName)
            || string.IsNullOrWhiteSpace(request.ShippingAddressLine)
            || string.IsNullOrWhiteSpace(request.ShippingCity)
            || string.IsNullOrWhiteSpace(request.ShippingZipCode))
            return Results.Problem(title: "Datos de envío incompletos", detail: "Nombre, dirección, ciudad y código postal son obligatorios.", statusCode: 400);

        var userId = user.GetUserId();
        var cart = await db.Carts.FirstOrDefaultAsync(c => c.UserId == userId);

        var items = cart is null
            ? []
            : await db.CartItems
                .Include(ci => ci.ProductVariant).ThenInclude(v => v.Product)
                .Where(ci => ci.CartId == cart.Id)
                .ToListAsync();

        if (items.Count == 0)
            return Results.Problem(title: "Carrito vacío", detail: "No puedes crear un pedido con el carrito vacío.", statusCode: 400);

        // Valida stock antes de comprometer el pedido.
        foreach (var item in items)
        {
            if (item.Quantity > item.ProductVariant.StockQuantity)
                return Results.Problem(
                    title: "Stock insuficiente",
                    detail: $"'{item.ProductVariant.Product.Name}' ({item.ProductVariant.Size}/{item.ProductVariant.Color}) solo tiene {item.ProductVariant.StockQuantity} unidades.",
                    statusCode: 409);
        }

        var order = new Order
        {
            UserId = userId,
            Status = OrderStatus.Pending,
            ShippingFullName = request.ShippingFullName.Trim(),
            ShippingAddressLine = request.ShippingAddressLine.Trim(),
            ShippingCity = request.ShippingCity.Trim(),
            ShippingState = request.ShippingState?.Trim() ?? string.Empty,
            ShippingZipCode = request.ShippingZipCode.Trim(),
            ShippingPhone = request.ShippingPhone?.Trim() ?? string.Empty,
            CreatedAt = DateTime.UtcNow,
            Items = items.Select(i => new OrderItem
            {
                ProductVariantId = i.ProductVariantId,
                ProductName = i.ProductVariant.Product.Name,
                Size = i.ProductVariant.Size,
                Color = i.ProductVariant.Color,
                UnitPrice = i.ProductVariant.Product.Price,
                Quantity = i.Quantity,
                LineTotal = i.ProductVariant.Product.Price * i.Quantity
            }).ToList()
        };
        order.Total = order.Items.Sum(i => i.LineTotal);

        // Descuenta stock y vacía el carrito.
        foreach (var item in items)
            item.ProductVariant.StockQuantity -= item.Quantity;

        db.Orders.Add(order);
        db.CartItems.RemoveRange(items);
        await db.SaveChangesAsync();

        var response = await db.Orders.AsNoTracking().Where(o => o.Id == order.Id).ToResponse().FirstAsync();
        return Results.Created($"/api/orders/{order.Id}", response);
    }
}
