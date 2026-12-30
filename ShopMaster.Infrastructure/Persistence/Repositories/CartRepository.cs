using System;
using Microsoft.EntityFrameworkCore;
using ShopMaster.Application.DTOs.Carts;
using ShopMaster.Application.Repositories;
using ShopMaster.Domain.Entities;

namespace ShopMaster.Infrastructure.Persistence.Repositories;

public class CartRepository(AppDbContext context) : ICartRepository
{
    public async Task<CartDto?> GetByIdAsync(Guid id)
    {
        return await context.Carts
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new CartDto
            {
                Id = c.Id,
                Items = c.Items.Select(i => new CartItemDto
                {
                    ProductId = i.ProductId,
                    ProductName = i.Product.Name,
                    UnitPrice = i.Product.DiscountPrice ?? i.Product.Price,
                    Quantity = i.Quantity
                }).ToList()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<CartDto?> GetByUserIdAsync(Guid userId)
    {
        return await context.Carts
            .AsNoTracking()
            .Where(c => c.UserId == userId)
            .Select(c => new CartDto
            {
                Id = c.Id,
                Items = c.Items.Select(i => new CartItemDto
                {
                    ProductId = i.ProductId,
                    ProductName = i.Product.Name,
                    UnitPrice = i.Product.DiscountPrice ?? i.Product.Price,
                    Quantity = i.Quantity
                }).ToList()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<Cart> AddAsync(Cart cart)
    {
        await context.Carts.AddAsync(cart);
        await context.SaveChangesAsync();
        return cart;
    }

    public async Task<Cart> UpdateAsync(Cart cart)
    {
        context.Entry(cart).State = EntityState.Modified;
        await context.SaveChangesAsync();
        return cart;
    }
}
