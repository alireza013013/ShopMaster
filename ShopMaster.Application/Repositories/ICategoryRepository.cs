using System;
using ShopMaster.Domain.Entities;

namespace ShopMaster.Application.Repositories;

public interface ICategoryRepository
{
    Task<List<Category>> GetAllAsync();

    Task<Category?> GetByIdAsync(Guid id);

    Task<Category?> GetBySlugAsync(string slug);

    Task<bool> HasProductsAsync(Guid categoryId);

    Task<Category> AddAsync(Category category);

    Task<Category> UpdateAsync(Category category);

    Task DeleteAsync(Category category);
}
