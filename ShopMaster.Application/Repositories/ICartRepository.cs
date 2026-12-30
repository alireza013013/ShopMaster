using System;
using ShopMaster.Application.DTOs.Carts;
using ShopMaster.Domain.Entities;

namespace ShopMaster.Application.Repositories;

public interface ICartRepository
{
    Task<CartDto?> GetByIdAsync(Guid id);

    Task<CartDto?> GetByUserIdAsync(Guid userId);

    Task<Cart> AddAsync(Cart cart);

    Task<Cart> UpdateAsync(Cart cart);
}
