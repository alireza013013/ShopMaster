using System;

namespace ShopMaster.Application.DTOs.Carts;

public class CartDto
{
    public Guid Id { get; set; }

    public List<CartItemDto> Items { get; set; } = new();
}
