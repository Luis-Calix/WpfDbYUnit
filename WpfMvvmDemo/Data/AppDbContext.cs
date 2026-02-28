using Microsoft.EntityFrameworkCore;
using WpfMvvmDemo.Models;

namespace WpfMvvmDemo.Data;

/// <summary>
/// DbContext de la aplicación. Se puede usar directamente en ViewModels
/// o a través del patrón Repository + Unit of Work.
/// </summary>
public class AppDbContext : DbContext
{
    public DbSet<Product> Products => Set<Product>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=products.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(e =>
        {
            e.HasKey(p => p.Id);
            e.Property(p => p.Name).IsRequired().HasMaxLength(200);
            e.Property(p => p.Price).HasColumnType("decimal(18,2)");

            // Seed data
            e.HasData(
                new Product { Id = 1, Name = "Laptop",      Price = 999.99m,  Stock = 10, Category = "Electronics" },
                new Product { Id = 2, Name = "Mouse",       Price = 29.99m,   Stock = 50, Category = "Electronics" },
                new Product { Id = 3, Name = "Desk Chair",  Price = 299.00m,  Stock = 5,  Category = "Furniture"   },
                new Product { Id = 4, Name = "Notebook",    Price = 4.99m,    Stock = 100,Category = "Stationery"  }
            );
        });
    }
}
