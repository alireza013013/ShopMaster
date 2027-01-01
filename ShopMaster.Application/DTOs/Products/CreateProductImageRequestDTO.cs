using System.ComponentModel.DataAnnotations;
using System.IO;

namespace ShopMaster.Application.DTOs.Products;

public class CreateProductImageRequestDTO
{
    public required Stream Content { get; set; }

    public long FileSize { get; set; }

    [MaxLength(200)]
    public string? AltText { get; set; }

    public bool IsPrimary { get; set; }
}
