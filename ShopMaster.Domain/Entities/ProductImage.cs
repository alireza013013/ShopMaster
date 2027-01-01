using System;
using System.ComponentModel.DataAnnotations;
using ShopMaster.Domain.Base;

namespace ShopMaster.Domain.Entities;

public class ProductImage : BaseEntity
{
    public Guid ProductId { get; set; }

    public Product Product { get; set; } = null!;

    [MaxLength(500)]
    public required string StorageKey { get; set; }

    [MaxLength(100)]
    public required string ContentType { get; set; }

    [MaxLength(200)]
    public string? AltText { get; set; }

    public int SortOrder { get; set; }

    public bool IsPrimary { get; set; }
}
