using BikeShop.API.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BikeShop.API.Infrastructure.Persistence;

public class BikeShopDbContext : DbContext
{
    public BikeShopDbContext(DbContextOptions<BikeShopDbContext> options) : base(options) { }

    public DbSet<Bike> Bikes => Set<Bike>();
    public DbSet<Favourite> Favourites => Set<Favourite>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Bike>(b =>
        {
            b.HasKey(x => x.Id);
            b.HasIndex(x => x.Ref).IsUnique();
            b.Property(x => x.Ref).IsRequired().HasMaxLength(36);
            b.Property(x => x.Manufacturer).IsRequired().HasMaxLength(100);
            b.Property(x => x.Model).IsRequired().HasMaxLength(100);
            b.Property(x => x.Category).IsRequired().HasMaxLength(100);
            b.Property(x => x.Price).HasColumnType("decimal(10,2)");
            b.Property(x => x.Colour).IsRequired().HasMaxLength(50);
            b.Property(x => x.WeightKg).HasColumnType("decimal(6,2)");
            b.Property(x => x.ImgUrl).HasMaxLength(500);
        });

        modelBuilder.Entity<Favourite>(f =>
        {
            f.HasKey(x => x.Id);
            f.HasIndex(x => new { x.UserId, x.BikeRef }).IsUnique();
            f.Property(x => x.UserId).IsRequired().HasMaxLength(100);
            f.Property(x => x.BikeRef).IsRequired().HasMaxLength(36);
            f.HasOne(x => x.Bike).WithMany().HasForeignKey(x => x.BikeRef).HasPrincipalKey(b => b.Ref);
        });
    }
}
