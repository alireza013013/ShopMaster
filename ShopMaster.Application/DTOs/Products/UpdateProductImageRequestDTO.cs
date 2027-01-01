using System.ComponentModel.DataAnnotations;

namespace ShopMaster.Application.DTOs.Products;

public class UpdateProductImageRequestDTO
{
    [MaxLength(200)]
    public string? AltText { get; set; }
}
