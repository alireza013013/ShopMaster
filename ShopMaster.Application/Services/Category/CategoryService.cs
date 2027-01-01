using System;
using ShopMaster.Application.Common.Exceptions;
using ShopMaster.Application.DTOs.Category;
using ShopMaster.Application.Repositories;
using ShopMaster.Domain.Entities;

namespace ShopMaster.Application.Services.Category;

public class CategoryService(ICategoryRepository categoryRepository) : ICategoryService
{
    public async Task<CategoryResponseDTO> CreateAsync(CreateCategoryRequestDTO createCategoryRequestDTO)
    {
        var slug = NormalizeSlug(createCategoryRequestDTO.Slug);

        var existingCategory = await categoryRepository.GetBySlugAsync(slug);
        if (existingCategory is not null)
        {
            throw new ConflictException("A category with this slug already exists.");
        }

        var category = new Domain.Entities.Category
        {
            Name = createCategoryRequestDTO.Name.Trim(),
            Slug = slug,
            Description = createCategoryRequestDTO.Description,
            IsActive = createCategoryRequestDTO.IsActive
        };

        await categoryRepository.AddAsync(category);

        return MapToResponse(category);
    }

    public async Task<CategoryResponseDTO> UpdateAsync(Guid id, UpdateCategoryRequestDTO updateCategoryRequestDTO)
    {
        var category = await categoryRepository.GetByIdAsync(id);
        if (category is null)
        {
            throw new NotFoundException("Category not found.");
        }

        var slug = NormalizeSlug(updateCategoryRequestDTO.Slug);

        var existingCategory = await categoryRepository.GetBySlugAsync(slug);
        if (existingCategory is not null && existingCategory.Id != id)
        {
            throw new ConflictException("A category with this slug already exists.");
        }

        category.Name = updateCategoryRequestDTO.Name.Trim();
        category.Slug = slug;
        category.Description = updateCategoryRequestDTO.Description;
        category.IsActive = updateCategoryRequestDTO.IsActive;

        await categoryRepository.UpdateAsync(category);

        return MapToResponse(category);
    }

    public async Task DeleteAsync(Guid id)
    {
        var category = await categoryRepository.GetByIdAsync(id);
        if (category is null)
        {
            throw new NotFoundException("Category not found.");
        }

        if (await categoryRepository.HasProductsAsync(id))
        {
            throw new ConflictException("This category has products and cannot be deleted.");
        }

        await categoryRepository.DeleteAsync(category);
    }

    public async Task<List<CategoryResponseDTO>> GetAllAsync()
    {
        var categories = await categoryRepository.GetAllAsync();

        return categories
            .OrderBy(c => c.Name)
            .Select(MapToResponse)
            .ToList();
    }

    public async Task<CategoryResponseDTO?> GetByIdAsync(Guid id)
    {
        var category = await categoryRepository.GetByIdAsync(id);

        return category is null ? null : MapToResponse(category);
    }

    public async Task<CategoryResponseDTO?> GetBySlugAsync(string slug)
    {
        var category = await categoryRepository.GetBySlugAsync(NormalizeSlug(slug));

        return category is null ? null : MapToResponse(category);
    }

    private static string NormalizeSlug(string slug)
    {
        return slug.Trim().ToLowerInvariant();
    }

    private static CategoryResponseDTO MapToResponse(Domain.Entities.Category category)
    {
        return new CategoryResponseDTO
        {
            Id = category.Id,
            Name = category.Name,
            Slug = category.Slug,
            Description = category.Description,
            IsActive = category.IsActive,
            CreatedAt = category.CreatedAt
        };
    }
}
