using System;
using ShopMaster.Application.DTOs.Carts;

namespace ShopMaster.Application.Services.Cart;

public interface ICartService
{
    Task<CartResponseDto?> GetByUserIdAsync(Guid userId);

    Task<CartResponseDto> AddItemAsync(Guid userId, AddCartItemRequestDTO dto);

    Task<CartResponseDto> UpdateItemQuantityAsync(Guid userId, Guid productId, UpdateCartItemRequestDTO dto);

    Task<CartResponseDto> RemoveItemAsync(Guid userId, Guid productId);

}
