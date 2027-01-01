using System;
using Microsoft.EntityFrameworkCore;
using ShopMaster.Application.Repositories;
using ShopMaster.Domain.Entities;

namespace ShopMaster.Infrastructure.Persistence.Repositories;

public class ProductRepository(AppDbContext context) : IProductRepository
{
    public async Task<List<Product>> GetAllAsync()
    {
        return await context.Products
            .Include(p => p.Images)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(Guid id)
    {
        return await context.Products
            .Include(p => p.Images)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Product?> GetBySlugAsync(string slug)
    {
        return await context.Products
            .Include(p => p.Images)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Slug == slug);
    }

    public async Task<Product> AddAsync(Product product)
    {
        await context.Products.AddAsync(product);
        await context.SaveChangesAsync();
        return product;
    }

    public async Task<Product> UpdateAsync(Product product)
    {
        context.Entry(product).State = EntityState.Modified;
        await context.SaveChangesAsync();
        return product;
    }

    public async Task DeleteAsync(Product product) {
        context.Products.Remove(product);
        await context.SaveChangesAsync();
    }

    public async Task<List<Product>> GetByCategoryIdAsync(Guid categoryId)
    {
          return await context.Products
            .Include(p => p.Images)
            .AsNoTracking()
            .Where(p => p.CategoryId == categoryId)
            .ToListAsync();
    }
}
