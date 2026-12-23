using FoodOrderingPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FoodOrderingPlatform.Infrastructure.Data.Configurations;

public class CouponConfiguration : IEntityTypeConfiguration<Coupon>
{
    public void Configure(EntityTypeBuilder<Coupon> builder)
    {
        builder.ToTable("Coupons");

        builder.Property(c => c.Code)
            .IsRequired()
            .HasMaxLength(50);

        // کد تخفیف یکتا
        builder.HasIndex(c => c.Code)
            .IsUnique();

        builder.Property(c => c.DiscountValue)
            .HasPrecision(18, 2);

        builder.HasIndex(c => c.IsActive);
    }
}
