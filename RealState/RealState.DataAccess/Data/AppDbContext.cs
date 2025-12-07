using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RealState.Common.Entities;

namespace RealState.DataAccess.Data;

public class AppDbContext : IdentityDbContext<OwnerEntity>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<PropertyEntity> Properties { get; set; }
    public DbSet<PropertyImageEntity> PropertyImages { get; set; }
    public DbSet<PropertyTraceEntity> PropertyTraces { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        Cfg(modelBuilder);
    }

    private void Cfg(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        modelBuilder.Entity<RefreshToken>()
            .HasOne(rt => rt.User)
            .WithMany()
            .HasForeignKey(rt => rt.UserId);

    }
}
