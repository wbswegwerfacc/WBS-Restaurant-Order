using Microsoft.EntityFrameworkCore;
using RestaurantApi.Models;

namespace RestaurantApi.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<MenuItem> MenuItems => Set<MenuItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MenuItem>(entity =>
        {
            entity.HasKey(m => m.Id);
            entity.Property(m => m.Name).IsRequired().HasMaxLength(100);
            entity.Property(m => m.Description).HasMaxLength(300);
            entity.Property(m => m.Category).IsRequired().HasMaxLength(50);
            // HasConversion<double>() erlaubt numerische Vergleiche (minPrice/maxPrice) und SUM() in SQLite
            entity.Property(m => m.Price).HasPrecision(10, 2).HasConversion<double>();
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(o => o.Id);
            // SQLite kennt kein natives DateTimeOffset -> Speicherung als sortierbare UTC-Ticks
            entity.Property(o => o.CreatedAt)
                .HasConversion(v => v.UtcTicks, v => new DateTimeOffset(v, TimeSpan.Zero));
            entity.Property(o => o.TotalAmount).HasPrecision(10, 2).HasConversion<double>();
            // Löscht eine Bestellung alle zugehörigen Bestellpositionen automatisch mit (Cascade)
            entity.HasMany(o => o.Items)
                .WithOne(i => i.Order)
                .HasForeignKey(i => i.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(i => i.Id);
            entity.Property(i => i.UnitPrice).HasPrecision(10, 2).HasConversion<double>();
            entity.Property(i => i.LineTotal).HasPrecision(10, 2).HasConversion<double>();
            // Verhindert das Löschen eines Menü-Artikels, solange alte Bestellungen darauf verweisen (Restrict)
            entity.HasOne(i => i.MenuItem)
                .WithMany()
                .HasForeignKey(i => i.MenuItemId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
