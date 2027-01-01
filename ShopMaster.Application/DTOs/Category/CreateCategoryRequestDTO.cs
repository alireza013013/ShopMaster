using System.ComponentModel.DataAnnotations;

namespace ShopMaster.Application.DTOs.Category;

public class CreateCategoryRequestDTO
{
    [Required]
    [MaxLength(100)]
    public required string Name { get; set; }

    [Required]
    [MaxLength(150)]
    public required string Slug { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}
