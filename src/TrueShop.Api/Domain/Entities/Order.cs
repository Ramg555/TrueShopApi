using TrueShop.Api.Domain.Enums;

namespace TrueShop.Api.Domain.Entities;

public class Order
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    // Datos de envío (capturados al momento de la compra)
    public string ShippingFullName { get; set; } = string.Empty;
    public string ShippingAddressLine { get; set; } = string.Empty;
    public string ShippingCity { get; set; } = string.Empty;
    public string ShippingState { get; set; } = string.Empty;
    public string ShippingZipCode { get; set; } = string.Empty;
    public string ShippingPhone { get; set; } = string.Empty;

    public decimal Total { get; set; }

    public ICollection<OrderItem> Items { get; set; } = [];

    public DateTime CreatedAt { get; set; }
}
