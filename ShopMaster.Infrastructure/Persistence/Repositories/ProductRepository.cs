using System;
using Microsoft.EntityFrameworkCore;
using ShopMaster.Application.Repositories;
using ShopMaster.Domain.Entities;

namespace ShopMaster.Infrastructure.Persistence.Repositories;

public class ProductRepository(AppDbContext context) : IProductRepository
{
    async Task<List<Product>> IProductRepository.GetAllAsync()
    {
        var result = await context.Products.ToListAsync();
        return result;
    }

    async Task<Product?> IProductRepository.GetByIdAsync(Guid id)
    {
        var result = await context.Products.FindAsync(id);
        return result;
    }
}
