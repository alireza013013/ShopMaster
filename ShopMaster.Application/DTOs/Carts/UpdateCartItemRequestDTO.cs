using System;
using System.ComponentModel.DataAnnotations;

namespace ShopMaster.Application.DTOs.Carts;

public class UpdateCartItemRequestDTO
{
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}
