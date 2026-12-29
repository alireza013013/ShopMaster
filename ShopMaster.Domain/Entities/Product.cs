using System;
using System.ComponentModel.DataAnnotations;
using ShopMaster.Domain.Base;

namespace ShopMaster.Domain.Entities;

public class Product : BaseEntity
{
    [MaxLength(200)]
    public required string Name { get; set; }

    [MaxLength(200)]
    public required string Slug { get; set; }

    [MaxLength(1000)]
    public string? Description { get; set; }

    public decimal Price { get; set; }

    public decimal? DiscountPrice { get; set; }

    public int Stock { get; set; }

    public bool IsActive { get; set; } = true;

    public Guid CategoryId { get; set; }

    public Category Category { get; set; } = null!;

    public List<ProductImage> Images { get; set; } = new();

    public List<CartItem> CartItems { get; set; } = new();
}
