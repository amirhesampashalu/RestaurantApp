using FoodOrderingPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FoodOrderingPlatform.Infrastructure.Data.Configurations;

public class OrderItemOptionConfiguration : IEntityTypeConfiguration<OrderItemOption>
{
    public void Configure(EntityTypeBuilder<OrderItemOption> builder)
    {
        builder.ToTable("OrderItemOptions");

        builder.Property(o => o.OptionName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(o => o.ExtraPrice)
            .HasPrecision(18, 2);

        builder.HasOne(o => o.OrderItem)
            .WithMany(i => i.Options)
            .HasForeignKey(o => o.OrderItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(o => o.ProductOption)
            .WithMany(po => po.OrderItemOptions)
            .HasForeignKey(o => o.ProductOptionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(o => o.OrderItemId);
    }
}
