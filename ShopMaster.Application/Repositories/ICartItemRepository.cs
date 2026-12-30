using System;
using ShopMaster.Domain.Entities;

namespace ShopMaster.Application.Repositories;

public interface ICartItemRepository
{
    Task<CartItem?> GetByIdAsync(Guid id);

    Task<CartItem?> GetByCartIdAndProductIdAsync(Guid cartId, Guid productId);

    Task<CartItem> AddAsync(CartItem cartItem);

    Task<CartItem> UpdateAsync(CartItem cartItem);

    Task DeleteAsync(CartItem cartItem);
}
