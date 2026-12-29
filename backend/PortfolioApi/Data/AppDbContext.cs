using Microsoft.EntityFrameworkCore;
using PortfolioApi.Models;

namespace PortfolioApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Enquiry> Enquiries => Set<Enquiry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Enquiry>(entity =>
        {
            entity.ToTable("Enquiries");
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Company).HasMaxLength(200);
            entity.Property(e => e.Role).HasMaxLength(200);
            entity.Property(e => e.Type).HasMaxLength(20).IsRequired();
            entity.Property(e => e.Subject).HasMaxLength(200);
            entity.Property(e => e.Message).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(20).HasDefaultValue("New");
            entity.Property(e => e.EmailNotificationStatus).HasMaxLength(20).HasDefaultValue("Pending");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");

            // Newest-first listing and status filtering.
            entity.HasIndex(e => e.CreatedAt).HasDatabaseName("IX_Enquiries_CreatedAt");
            entity.HasIndex(e => new { e.Status, e.CreatedAt }).HasDatabaseName("IX_Enquiries_Status");
        });
    }
}
