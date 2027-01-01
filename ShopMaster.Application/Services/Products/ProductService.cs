using System;
using ShopMaster.Application.Common.Exceptions;
using ShopMaster.Application.Common.Storage;
using ShopMaster.Application.DTOs.Products;
using ShopMaster.Application.Repositories;
using ShopMaster.Domain.Entities;

namespace ShopMaster.Application.Services.Products;

public class ProductService(
    IProductRepository productRepository,
    ICategoryRepository categoryRepository,
    IFileStorageService fileStorageService) : IProductService
{
    public async Task<ProductResponseDTO> CreateAsync(CreateProductRequestDTO dto)
    {
        var slug = NormalizeSlug(dto.Slug);

        var existingProduct = await productRepository.GetBySlugAsync(slug);
        if (existingProduct is not null)
        {
            throw new ConflictException("A product with this slug already exists.");
        }

        await EnsureCategoryExistsAsync(dto.CategoryId);

        if (dto.DiscountPrice is not null && dto.DiscountPrice >= dto.Price)
        {
            throw new BadRequestException("Discount price must be less than the price.");
        }

        var newProduct = new Product
        {
            Name = dto.Name.Trim(),
            Slug = slug,
            Description = dto.Description,
            Price = dto.Price,
            DiscountPrice = dto.DiscountPrice,
            Stock = dto.Stock,
            IsActive = dto.IsActive,
            CategoryId = dto.CategoryId
        };

        await productRepository.AddAsync(newProduct);

        return MapToResponse(newProduct);
    }

    public async Task<ProductResponseDTO> UpdateAsync(Guid id, UpdateProductRequestDTO dto)
    {
        var product = await productRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("Product not found.");

        var slug = NormalizeSlug(dto.Slug);

        var existingProduct = await productRepository.GetBySlugAsync(slug);
        if (existingProduct is not null && existingProduct.Id != id)
        {
            throw new ConflictException("A product with this slug already exists.");
        }

        await EnsureCategoryExistsAsync(dto.CategoryId);

        if (dto.DiscountPrice is not null && dto.DiscountPrice >= dto.Price)
        {
            throw new BadRequestException("Discount price must be less than the price.");
        }

        product.Name = dto.Name.Trim();
        product.Slug = slug;
        product.Description = dto.Description;
        product.Price = dto.Price;
        product.DiscountPrice = dto.DiscountPrice;
        product.Stock = dto.Stock;
        product.IsActive = dto.IsActive;
        product.CategoryId = dto.CategoryId;

        await productRepository.UpdateAsync(product);

        return MapToResponse(product);
    }

    public async Task DeleteAsync(Guid id)
    {
        var product = await productRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("Product not found.");

        var imageStorageKeys = product.Images.Select(i => i.StorageKey).ToList();

        await productRepository.DeleteAsync(product);

        foreach (var storageKey in imageStorageKeys)
        {
            await fileStorageService.DeleteAsync(storageKey);
        }
    }

    public async Task<List<ProductResponseDTO>> GetAllAsync()
    {
        var products = await productRepository.GetAllAsync();

        return products.Select(MapToResponse).ToList();
    }

    public async Task<ProductResponseDTO?> GetByIdAsync(Guid id)
    {
        var product = await productRepository.GetByIdAsync(id);

        return product is null ? null : MapToResponse(product);
    }

    public async Task<ProductResponseDTO?> GetBySlugAsync(string slug)
    {
        var product = await productRepository.GetBySlugAsync(NormalizeSlug(slug));

        return product is null ? null : MapToResponse(product);
    }

    public async Task<List<ProductResponseDTO>> GetByCategoryIdAsync(Guid categoryId)
    {
        await EnsureCategoryExistsAsync(categoryId);

        var products = await productRepository.GetByCategoryIdAsync(categoryId);

        return products.Select(MapToResponse).ToList();
    }

    private async Task EnsureCategoryExistsAsync(Guid categoryId)
    {
        var category = await categoryRepository.GetByIdAsync(categoryId);
        if (category is null)
        {
            throw new NotFoundException("Category not found.");
        }
    }

    private static string NormalizeSlug(string slug)
    {
        return slug.Trim().ToLowerInvariant();
    }

    private ProductResponseDTO MapToResponse(Product product)
    {
        return new ProductResponseDTO
        {
            Id = product.Id,
            Name = product.Name,
            Slug = product.Slug,
            Description = product.Description,
            Price = product.Price,
            DiscountPrice = product.DiscountPrice,
            Stock = product.Stock,
            IsActive = product.IsActive,
            CategoryId = product.CategoryId,
            CreatedAt = product.CreatedAt,
            Images = product.Images
                .OrderBy(i => i.SortOrder)
                .Select(i => new ProductImageResponseDTO
                {
                    Id = i.Id,
                    Url = fileStorageService.GetUrl(i.StorageKey),
                    AltText = i.AltText,
                    SortOrder = i.SortOrder,
                    IsPrimary = i.IsPrimary
                })
                .ToList()
        };
    }
}
