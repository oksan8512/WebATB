using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebATB.Data.Entities;

[Table("tblProducts")]
public class ProductEntity
{
    [Key]
    public int Id { get; set; }

    [Required, StringLength(255)]
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    [Required]
    public decimal Price { get; set; }

    [ForeignKey(nameof(Category))]
    public int CategoryId { get; set; }

    public CategoryEntity? Category { get; set; }

    [InverseProperty(nameof(ProductImageEntity.Product))]
    public List<ProductImageEntity> Images { get; set; } = new();
}

[Table("tblProductImages")]
public class ProductImageEntity
{
    [Key]
    public int Id { get; set; }

    [Required, StringLength(200)]
    public string ImagePath { get; set; } = string.Empty;

    [ForeignKey(nameof(Product))]
    public int ProductId { get; set; }

    public ProductEntity? Product { get; set; }
}
