using System;

namespace ShopMaster.Application.DTOs.Products;

public class ProductResponseDTO
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public decimal? DiscountPrice { get; set; }

    public int Stock { get; set; }

    public bool IsActive { get; set; }

    public Guid CategoryId { get; set; }

    public DateTime CreatedAt { get; set; }

    public List<ProductImageResponseDTO> Images { get; set; } = new();
}
