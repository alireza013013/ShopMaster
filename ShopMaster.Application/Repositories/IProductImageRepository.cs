using System;
using ShopMaster.Domain.Entities;

namespace ShopMaster.Application.Repositories;

public interface IProductImageRepository
{
    Task<ProductImage?> GetByIdAsync(Guid id);

    Task<List<ProductImage>> GetByProductIdAsync(Guid productId);

    Task<ProductImage> AddAsync(ProductImage image);

    Task<ProductImage> UpdateAsync(ProductImage image);

    Task DeleteAsync(ProductImage image);
}
