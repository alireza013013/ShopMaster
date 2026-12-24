using System;
using ShopMaster.Domain.Entities;

namespace ShopMaster.Application.Repositories;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync();

    Task<Product?> GetByIdAsync(Guid id);
}
