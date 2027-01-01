using System;
using ShopMaster.Application.DTOs.Category;

namespace ShopMaster.Application.Services.Category;

public interface ICategoryService
{
    Task<CategoryResponseDTO> CreateAsync(CreateCategoryRequestDTO createCategoryRequestDTO);

    Task<CategoryResponseDTO> UpdateAsync(Guid id, UpdateCategoryRequestDTO updateCategoryRequestDTO);

    Task DeleteAsync(Guid id);

    Task<List<CategoryResponseDTO>> GetAllAsync();

    Task<CategoryResponseDTO?> GetByIdAsync(Guid id);

    Task<CategoryResponseDTO?> GetBySlugAsync(string slug);
}
