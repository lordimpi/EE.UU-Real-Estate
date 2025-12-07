using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RealState.Common.Entities;

namespace RealState.DataAccess.Configurations;

public class PropertyImageConfiguration : IEntityTypeConfiguration<PropertyImageEntity>
{
    public void Configure(EntityTypeBuilder<PropertyImageEntity> builder)
    {
        builder.ToTable("PropertyImage");

        builder.HasKey(x => x.IdPropertyImage);

        builder.Property(x => x.File)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(x => x.Enabled)
            .IsRequired();

        builder.Property(x => x.Order)
            .HasDefaultValue(1);

        builder.Property(x => x.Status)
            .HasMaxLength(1)
            .IsRequired();

        // Auditoría
        builder.Property(x => x.CreatedBy).HasMaxLength(200);
        builder.Property(x => x.ModifiedBy).HasMaxLength(200);

        builder.HasOne(x => x.Property)
            .WithMany(p => p.Images)
            .HasForeignKey(x => x.IdProperty)
            .OnDelete(DeleteBehavior.Cascade);
    }
}