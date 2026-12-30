using System;
using Microsoft.EntityFrameworkCore;
using ShopMaster.Application.Repositories;
using ShopMaster.Domain.Entities;

namespace ShopMaster.Infrastructure.Persistence.Repositories;

public class ProductImageRepository(AppDbContext context) : IProductImageRepository
{
    public async Task<ProductImage?> GetByIdAsync(Guid id)
    {
        return await context.ProductImages
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task<List<ProductImage>> GetByProductIdAsync(Guid productId)
    {
        return await context.ProductImages
            .AsNoTracking()
            .Where(i => i.ProductId == productId)
            .OrderBy(i => i.SortOrder)
            .ToListAsync();
    }

    public async Task<ProductImage> AddAsync(ProductImage image)
    {
        await context.ProductImages.AddAsync(image);
        await context.SaveChangesAsync();
        return image;
    }

    public async Task<ProductImage> UpdateAsync(ProductImage image)
    {
        context.Entry(image).State = EntityState.Modified;
        await context.SaveChangesAsync();
        return image;
    }

    public async Task DeleteAsync(ProductImage image)
    {
        context.ProductImages.Remove(image);
        await context.SaveChangesAsync();
    }
}
