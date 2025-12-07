using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RealState.Common.Entities;

namespace RealState.DataAccess.Configurations;

public class PropertyTraceConfiguration : IEntityTypeConfiguration<PropertyTraceEntity>
{
    public void Configure(EntityTypeBuilder<PropertyTraceEntity> builder)
    {
        builder.ToTable("PropertyTrace");

        builder.HasKey(x => x.IdPropertyTrace);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Value)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.Tax)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.Notes)
            .HasMaxLength(500);

        builder.Property(x => x.Status)
            .HasMaxLength(1)
            .IsRequired();

        // Auditoría
        builder.Property(x => x.CreatedBy).HasMaxLength(200);
        builder.Property(x => x.ModifiedBy).HasMaxLength(200);

        builder.HasOne(x => x.Property)
            .WithMany(p => p.Traces)
            .HasForeignKey(x => x.IdProperty)
            .OnDelete(DeleteBehavior.Cascade);
    }
}