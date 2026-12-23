using FoodOrderingPlatform.Domain.Entities;
using FoodOrderingPlatform.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FoodOrderingPlatform.Infrastructure.Data.Configurations;

public class FileManagerConfiguration : IEntityTypeConfiguration<FileManager>
{
    public void Configure(EntityTypeBuilder<FileManager> builder)
    {
        builder.ToTable("FileManagers");

        builder.Property(f => f.FileName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(f => f.OriginalFileName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(f => f.ContentType)
            .IsRequired()
            .HasMaxLength(100);

        // فایلهای چندمنظوره (EntityType/EntityId)؛ ارتباط فقط برای EntityType.Product
        builder.HasOne<Product>()
            .WithMany(p => p.Files)
            .HasForeignKey(f => f.EntityId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        builder.HasIndex(f => new { f.EntityType, f.EntityId });
    }
}
