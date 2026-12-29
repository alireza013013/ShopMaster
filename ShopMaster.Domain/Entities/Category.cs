using System;
using System.ComponentModel.DataAnnotations;
using ShopMaster.Domain.Base;

namespace ShopMaster.Domain.Entities;

public class Category : BaseEntity
{
    [MaxLength(100)]
    public required string Name { get; set; }

    [MaxLength(150)]
    public required string Slug { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public List<Product> Products { get; set; } = new();
}
