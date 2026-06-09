using TrueShop.Api.Domain.Entities;

namespace TrueShop.Api.Features.Orders;

internal static class OrderQueries
{
    /// <summary>Proyección reutilizable de Order a OrderResponse.</summary>
    public static IQueryable<OrderResponse> ToResponse(this IQueryable<Order> query) =>
        query.Select(o => new OrderResponse(
            o.Id,
            o.Status.ToString(),
            o.Total,
            o.CreatedAt,
            o.ShippingFullName,
            o.ShippingAddressLine,
            o.ShippingCity,
            o.ShippingState,
            o.ShippingZipCode,
            o.ShippingPhone,
            o.Items.Select(i => new OrderItemResponse(
                i.ProductVariantId, i.ProductName, i.Size, i.Color, i.UnitPrice, i.Quantity, i.LineTotal)).ToList()));
}
