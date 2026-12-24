
using ClaimStatusTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClaimStatusTracker.Infrastructure.Persistence;

public class ClaimDbContext : DbContext
{
    public ClaimDbContext(
        DbContextOptions<ClaimDbContext> options)
        : base(options)
    {
    }

    public DbSet<Claim> Claims => Set<Claim>();

    public DbSet<ClaimStatusHistory> ClaimStatusHistories
        => Set<ClaimStatusHistory>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Claim table configuration
        modelBuilder.Entity<Claim>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.HasIndex(x => x.ClaimNumber)
                .IsUnique();

            entity.Property(x => x.ClaimNumber)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(x => x.CustomerName)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(x => x.CurrentStatus)
                .HasConversion<string>();
            
            entity.Property(x => x.Version)
    .IsConcurrencyToken();
        });

        // Claim status history table configuration
        modelBuilder.Entity<ClaimStatusHistory>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.PreviousStatus)
                .HasConversion<string>();

            entity.Property(x => x.NewStatus)
                .HasConversion<string>();

            entity.Property(x => x.ChangedBy)
                .IsRequired()
                .HasMaxLength(100);

            entity.HasOne<Claim>()
                .WithMany()
                .HasForeignKey(x => x.ClaimId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
