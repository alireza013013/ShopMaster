using System;
using ShopMaster.Domain.Entities;

namespace ShopMaster.Application.Repositories;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync();

    Task<Product?> GetByIdAsync(Guid id);

    Task<Product?> GetBySlugAsync(string slug);

    Task<Product> AddAsync(Product product);

    Task<Product> UpdateAsync(Product product);

    Task DeleteAsync(Product product);

    Task<List<Product>> GetByCategoryIdAsync(Guid categoryId);
}
