using Microsoft.EntityFrameworkCore;
using EcommercApi.Models;

namespace EcommercApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Canon Camera EOS 2000, Black 10x zoom", Price = 998.00m, OriginalPrice = 1128.00m, ImageUrl = "https://via.placeholder.com/300x300?text=Canon+Camera", Description = "Lorem ipsum dolor sit amet, consectetur adipiscing elit.", Category = "Electronics", Stock = 50, Rating = 7.5, Orders = 154, FreeShipping = true, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Product { Id = 2, Name = "GoPro HERO6 4K Action Camera - Black", Price = 998.00m, OriginalPrice = 1128.00m, ImageUrl = "https://via.placeholder.com/300x300?text=GoPro", Description = "Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris.", Category = "Electronics", Stock = 30, Rating = 7.5, Orders = 154, FreeShipping = true, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Product { Id = 3, Name = "Apple MacBook Pro 16 inch", Price = 1299.00m, OriginalPrice = 1499.00m, ImageUrl = "https://via.placeholder.com/300x300?text=MacBook", Description = "Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris.", Category = "Electronics", Stock = 20, Rating = 9.0, Orders = 200, FreeShipping = true, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Product { Id = 4, Name = "Samsung Galaxy S21 Ultra", Price = 799.00m, OriginalPrice = 999.00m, ImageUrl = "https://via.placeholder.com/300x300?text=Samsung", Description = "Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris.", Category = "Smartphones", Stock = 100, Rating = 8.5, Orders = 320, FreeShipping = true, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Product { Id = 5, Name = "Apple Watch Series 7", Price = 399.00m, OriginalPrice = 499.00m, ImageUrl = "https://via.placeholder.com/300x300?text=Apple+Watch", Description = "Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris.", Category = "Mobile accessory", Stock = 75, Rating = 8.0, Orders = 180, FreeShipping = true, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Product { Id = 6, Name = "Sony WH-1000XM4 Headphones", Price = 299.00m, OriginalPrice = 349.00m, ImageUrl = "https://via.placeholder.com/300x300?text=Sony+Headphones", Description = "Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris.", Category = "Mobile accessory", Stock = 60, Rating = 9.5, Orders = 250, FreeShipping = true, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Name = "Admin",
                    Email = "admin@shop.com",
                    PasswordHash = "$2a$11$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi",
                    Role = "admin",
                    CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                }
            );
        }
    }
}