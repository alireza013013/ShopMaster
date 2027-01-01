using System;
using ShopMaster.Application.DTOs.Products;

namespace ShopMaster.Application.Services.Products;

public interface IProductService
{
    Task<ProductResponseDTO> CreateAsync(CreateProductRequestDTO dto);

    Task<ProductResponseDTO> UpdateAsync(Guid id, UpdateProductRequestDTO dto);

    Task DeleteAsync(Guid id);

    Task<List<ProductResponseDTO>> GetAllAsync();

    Task<ProductResponseDTO?> GetByIdAsync(Guid id);

    Task<ProductResponseDTO?> GetBySlugAsync(string slug);

    Task<List<ProductResponseDTO>> GetByCategoryIdAsync(Guid categoryId);
}
