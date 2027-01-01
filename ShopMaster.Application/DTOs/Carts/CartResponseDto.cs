using System;

namespace ShopMaster.Application.DTOs.Carts;

public class CartResponseDto
{
    public Guid Id { get; set; }

    public List<CartItemDto> Items { get; set; } = new();

    public int TotalItems { get; set; }   
    
    public decimal TotalPrice { get; set; } 
}
