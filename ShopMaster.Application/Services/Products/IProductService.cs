using System;
using ShopMaster.Domain.Entities;

namespace ShopMaster.Application.Services.Products;

public interface IProductService
{
    Task<List<Product>> GetAllAsync();

    Task<Product?> GetByIdAsync(Guid id);
}
