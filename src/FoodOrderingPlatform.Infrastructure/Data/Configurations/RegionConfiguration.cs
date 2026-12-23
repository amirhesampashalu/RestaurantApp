using FoodOrderingPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FoodOrderingPlatform.Infrastructure.Data.Configurations;

public class RegionConfiguration : IEntityTypeConfiguration<Region>
{
    public void Configure(EntityTypeBuilder<Region> builder)
    {
        builder.ToTable("Regions");

        builder.Property(r => r.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(r => r.DeliveryPrice)
            .HasPrecision(18, 2);

        builder.HasOne(r => r.City)
            .WithMany(c => c.Regions)
            .HasForeignKey(r => r.CityId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(r => r.CityId);
    }
}
