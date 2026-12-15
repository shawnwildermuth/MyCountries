using Microsoft.EntityFrameworkCore;

namespace MyCountries.Web.Data;

public class MyCountriesContext(DbContextOptions<MyCountriesContext> options) : DbContext(options)
{
  public DbSet<Visit> Visits => Set<Visit>();
  public DbSet<ShareLink> ShareLinks => Set<ShareLink>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.Entity<Visit>(e =>
    {
      e.HasKey(v => v.Id);
      e.Property(v => v.Country).IsRequired().HasMaxLength(128);
      e.Property(v => v.City).IsRequired().HasMaxLength(128);
      e.Property(v => v.Notes).HasMaxLength(1024);
      e.Property(v => v.OwnerId).IsRequired().HasMaxLength(128);
      e.HasIndex(v => v.OwnerId);
    });

    modelBuilder.Entity<ShareLink>(e =>
    {
      e.HasKey(s => s.OwnerId);
      e.Property(s => s.OwnerId).HasMaxLength(128);
      e.HasIndex(s => s.ShareId).IsUnique();
    });

    base.OnModelCreating(modelBuilder);
  }
}
