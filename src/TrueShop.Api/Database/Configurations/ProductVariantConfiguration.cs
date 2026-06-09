using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TrueShop.Api.Domain.Entities;

namespace TrueShop.Api.Database.Configurations;

public class ProductVariantConfiguration : IEntityTypeConfiguration<ProductVariant>
{
    public void Configure(EntityTypeBuilder<ProductVariant> builder)
    {
        builder.ToTable("ProductVariants");
        builder.HasKey(v => v.Id);

        builder.HasIndex(v => v.Sku).IsUnique();

        builder.Property(v => v.Size).IsRequired().HasMaxLength(20);
        builder.Property(v => v.Color).IsRequired().HasMaxLength(50);
        builder.Property(v => v.Sku).IsRequired().HasMaxLength(80);

        builder.HasOne(v => v.Product)
            .WithMany(p => p.Variants)
            .HasForeignKey(v => v.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
