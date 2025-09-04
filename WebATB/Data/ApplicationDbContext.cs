using Microsoft.EntityFrameworkCore;
using WebATB.Data.Entities;

namespace WebATB.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<CategoryEntity> Categories { get; set; }
    public DbSet<ProductEntity> Products { get; set; }
    public DbSet<ProductImageEntity> ProductImages { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed Categories
        modelBuilder.Entity<CategoryEntity>().HasData(

            new CategoryEntity { Id = 1, Name = "Електроніка", Image = "electronics.jpg" },
            new CategoryEntity { Id = 2, Name = "Одяг", Image = "clothing.jpg" },
            new CategoryEntity { Id = 3, Name = "Продукти харчування", Image = "food.jpg" }
        );

        // Seed  Products
        modelBuilder.Entity<ProductEntity>().HasData(

            new ProductEntity { Id = 1, Name = "Смартфон", Description = "Сучасний смартфон", Price = 599.99m, CategoryId = 1 },
            new ProductEntity { Id = 2, Name = "Футболка", Description = "Бавовняна футболка", Price = 19.99m, CategoryId = 2 },
            new ProductEntity { Id = 3, Name = "Шоколад", Description = "Молочний шоколад", Price = 2.99m, CategoryId = 3 }
        );

        // Seed  ProductImages
        modelBuilder.Entity<ProductImageEntity>().HasData(

            new ProductImageEntity { Id = 1, ImagePath = "smartphone1.jpg", ProductId = 1 },
            new ProductImageEntity { Id = 2, ImagePath = "smartphone2.jpg", ProductId = 1 },
            new ProductImageEntity { Id = 3, ImagePath = "tshirt1.jpg", ProductId = 2 },
            new ProductImageEntity { Id = 4, ImagePath = "chocolate1.jpg", ProductId = 3 }
        );
    }
}
