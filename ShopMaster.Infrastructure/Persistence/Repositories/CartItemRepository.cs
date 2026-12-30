using System;
using Microsoft.EntityFrameworkCore;
using ShopMaster.Application.Repositories;
using ShopMaster.Domain.Entities;

namespace ShopMaster.Infrastructure.Persistence.Repositories;

public class CartItemRepository(AppDbContext context) : ICartItemRepository
{
    public async Task<CartItem?> GetByIdAsync(Guid id)
    {
        return await context.CartItems
            .AsNoTracking()
            .Include(i => i.Product)
            .FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task<CartItem?> GetByCartIdAndProductIdAsync(Guid cartId, Guid productId)
    {
        return await context.CartItems
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.CartId == cartId && i.ProductId == productId);
    }

    public async Task<CartItem> AddAsync(CartItem cartItem)
    {
        await context.CartItems.AddAsync(cartItem);
        await context.SaveChangesAsync();
        return cartItem;
    }

    public async Task<CartItem> UpdateAsync(CartItem cartItem)
    {
        context.Entry(cartItem).State = EntityState.Modified;
        await context.SaveChangesAsync();
        return cartItem;
    }

    public async Task DeleteAsync(CartItem cartItem)
    {
        context.CartItems.Remove(cartItem);
        await context.SaveChangesAsync();
    }
}
