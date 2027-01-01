using System;
using System.ComponentModel.DataAnnotations;

namespace ShopMaster.Application.DTOs.Carts;

public class AddCartItemRequestDTO
{
    [Required]
    public Guid ProductId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; } = 1;
}
