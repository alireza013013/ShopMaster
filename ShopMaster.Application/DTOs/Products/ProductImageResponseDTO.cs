using System;

namespace ShopMaster.Application.DTOs.Products;

public class ProductImageResponseDTO
{
    public Guid Id { get; set; }

    public string Url { get; set; } = string.Empty;

    public string? AltText { get; set; }

    public int SortOrder { get; set; }

    public bool IsPrimary { get; set; }
}
