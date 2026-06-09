using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TrueShop.Api.Domain.Entities;

namespace TrueShop.Api.Database.Configurations;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable("OrderItems");
        builder.HasKey(oi => oi.Id);

        builder.Property(oi => oi.UnitPrice).HasPrecision(10, 2);
        builder.Property(oi => oi.LineTotal).HasPrecision(10, 2);
        builder.Property(oi => oi.ProductName).HasMaxLength(150);
        builder.Property(oi => oi.Size).HasMaxLength(20);
        builder.Property(oi => oi.Color).HasMaxLength(50);

        builder.HasOne(oi => oi.Order)
            .WithMany(o => o.Items)
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
