using FoodOrderingPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FoodOrderingPlatform.Infrastructure.Data.Configurations;

public class CartItemOptionConfiguration : IEntityTypeConfiguration<CartItemOption>
{
    public void Configure(EntityTypeBuilder<CartItemOption> builder)
    {
        builder.ToTable("CartItemOptions");

        builder.Property(o => o.ExtraPrice)
            .HasPrecision(18, 2);

        builder.HasOne(o => o.CartItem)
            .WithMany(i => i.Options)
            .HasForeignKey(o => o.CartItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(o => o.ProductOption)
            .WithMany(po => po.CartItemOptions)
            .HasForeignKey(o => o.ProductOptionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(o => o.CartItemId);
    }
}
