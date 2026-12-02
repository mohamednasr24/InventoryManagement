using InventoryManagement.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace InventoryManagement.Data
{
    public class InventoryContext : DbContext
    {
        public InventoryContext(DbContextOptions<InventoryContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Product> Products { get; set; }

        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData(
                new Category
                {
                    CategoryId = 1,
                    Name = "Electronics",
                    Description = "Electronic products"
                },
                new Category
                {
                    CategoryId = 2,
                    Name = "Clothing",
                    Description = "Clothes and fashion products"
                },
                new Category
                {
                    CategoryId = 3,
                    Name = "Books",
                    Description = "Books and educational materials"
                }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    ProductId = 1,
                    Title = "Laptop",
                    Price = 25000,
                    Description = "High performance laptop",
                    Quantity = 10,
                    ImagePath = "",
                    CategoryId = 1
                },
                new Product
                {
                    ProductId = 2,
                    Title = "Smart Phone",
                    Price = 15000,
                    Description = "Modern smart phone",
                    Quantity = 5,
                    ImagePath = "",
                    CategoryId = 1
                },
                new Product
                {
                    ProductId = 3,
                    Title = "T-Shirt",
                    Price = 500,
                    Description = "Cotton T-Shirt",
                    Quantity = 25,
                    ImagePath = "",
                    CategoryId = 2
                },
                new Product
                {
                    ProductId = 4,
                    Title = "C# Book",
                    Price = 800,
                    Description = "C# programming book",
                    Quantity = 3,
                    ImagePath = "",
                    CategoryId = 3
                }
            );
        }
    }
}