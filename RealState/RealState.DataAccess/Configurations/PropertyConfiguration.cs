using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RealState.Common.Entities;

namespace RealState.DataAccess.Configurations;

public class PropertyConfiguration : IEntityTypeConfiguration<PropertyEntity>
{
    public void Configure(EntityTypeBuilder<PropertyEntity> builder)
    {
        builder.ToTable("Property");

        builder.HasKey(x => x.IdProperty);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Address)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.CodeInternal)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(x => x.CodeInternal).IsUnique();

        builder.Property(x => x.Price)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.Description)
            .HasMaxLength(500);

        builder.Property(x => x.Area)
            .HasPrecision(18, 2);

        builder.Property(x => x.Status)
            .IsRequired()
            .HasMaxLength(1);

        builder.Property(x => x.CreatedBy).HasMaxLength(200);
        builder.Property(x => x.ModifiedBy).HasMaxLength(200);

        // FK Owner
        builder.HasOne(x => x.Owner)
            .WithMany(o => o.Properties)
            .HasForeignKey(x => x.IdOwner)
            .OnDelete(DeleteBehavior.Restrict);

        // Relación 1:N Property a Images
        builder.HasMany(x => x.Images)
            .WithOne(i => i.Property)
            .HasForeignKey(i => i.IdProperty)
            .OnDelete(DeleteBehavior.Cascade);

        // Relación 1:N Property a Traces
        builder.HasMany(x => x.Traces)
            .WithOne(t => t.Property)
            .HasForeignKey(t => t.IdProperty)
            .OnDelete(DeleteBehavior.Cascade);
    }
}