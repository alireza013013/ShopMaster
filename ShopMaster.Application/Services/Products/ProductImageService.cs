using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using ShopMaster.Application.Common.Exceptions;
using ShopMaster.Application.Common.Storage;
using ShopMaster.Application.DTOs.Products;
using ShopMaster.Application.Repositories;
using ShopMaster.Domain.Entities;

namespace ShopMaster.Application.Services.Products;

public class ProductImageService(
    IProductImageRepository productImageRepository,
    IProductRepository productRepository,
    IFileStorageService fileStorageService) : IProductImageService
{
    private const long MaxFileSizeBytes = 5 * 1024 * 1024;
    private const string ProductsFolder = "products";

    public async Task<List<ProductImageResponseDTO>> GetByProductIdAsync(Guid productId)
    {
        var product = await productRepository.GetByIdAsync(productId)
            ?? throw new NotFoundException("Product not found.");

        var images = await productImageRepository.GetByProductIdAsync(productId);

        return images.Select(MapToResponse).ToList();
    }

    public async Task<ProductImageResponseDTO> AddAsync(Guid productId, CreateProductImageRequestDTO dto, CancellationToken cancellationToken = default)
    {
        var product = await productRepository.GetByIdAsync(productId)
            ?? throw new NotFoundException("Product not found.");

        if (dto.Content is null)
        {
            throw new BadRequestException("File is required.");
        }

        if (dto.FileSize <= 0 || dto.FileSize > MaxFileSizeBytes)
        {
            throw new BadRequestException("File size must be between 1 byte and 5 MB.");
        }

        var altText = NormalizeAltText(dto.AltText);

        var stream = dto.Content;
        MemoryStream? bufferedStream = null;

        try
        {
            if (!stream.CanSeek)
            {
                bufferedStream = new MemoryStream();
                await stream.CopyToAsync(bufferedStream, cancellationToken);
                bufferedStream.Position = 0;
                stream = bufferedStream;
            }

            var extension = await DetectExtensionAsync(stream, cancellationToken)
                ?? throw new BadRequestException("Only JPEG, PNG and WebP images are allowed.");

            var existingImages = await productImageRepository.GetByProductIdAsync(productId);
            var sortOrder = existingImages.Count == 0 ? 1 : existingImages.Max(i => i.SortOrder) + 1;
            var isPrimary = dto.IsPrimary || existingImages.Count == 0;

            var storageKey = await fileStorageService.SaveAsync(stream, ProductsFolder, extension, cancellationToken);

            var image = new ProductImage
            {
                ProductId = productId,
                StorageKey = storageKey,
                ContentType = GetContentType(extension),
                AltText = altText,
                SortOrder = sortOrder,
                IsPrimary = isPrimary
            };

            try
            {
                await productImageRepository.AddAsync(image);
            }
            catch
            {
                await fileStorageService.DeleteAsync(storageKey, CancellationToken.None);
                throw;
            }

            if (isPrimary)
            {
                foreach (var existingImage in existingImages.Where(i => i.IsPrimary))
                {
                    existingImage.IsPrimary = false;
                    await productImageRepository.UpdateAsync(existingImage);
                }
            }

            return MapToResponse(image);
        }
        finally
        {
            if (bufferedStream is not null)
            {
                await bufferedStream.DisposeAsync();
            }
        }
    }

    public async Task<ProductImageResponseDTO> UpdateAsync(Guid productId, Guid imageId, UpdateProductImageRequestDTO dto)
    {
        var image = await GetImageForProductAsync(productId, imageId);

        image.AltText = NormalizeAltText(dto.AltText);
        await productImageRepository.UpdateAsync(image);

        return MapToResponse(image);
    }

    public async Task DeleteAsync(Guid productId, Guid imageId)
    {
        var image = await GetImageForProductAsync(productId, imageId);
        var wasPrimary = image.IsPrimary;

        await productImageRepository.DeleteAsync(image);
        await fileStorageService.DeleteAsync(image.StorageKey);

        if (wasPrimary)
        {
            var remainingImages = await productImageRepository.GetByProductIdAsync(productId);
            var newPrimary = remainingImages.OrderBy(i => i.SortOrder).FirstOrDefault();
            if (newPrimary is not null)
            {
                newPrimary.IsPrimary = true;
                await productImageRepository.UpdateAsync(newPrimary);
            }
        }
    }

    public async Task SetPrimaryAsync(Guid productId, Guid imageId)
    {
        await GetImageForProductAsync(productId, imageId);

        var images = await productImageRepository.GetByProductIdAsync(productId);

        foreach (var image in images)
        {
            var shouldBePrimary = image.Id == imageId;
            if (image.IsPrimary != shouldBePrimary)
            {
                image.IsPrimary = shouldBePrimary;
                await productImageRepository.UpdateAsync(image);
            }
        }
    }

    private async Task<ProductImage> GetImageForProductAsync(Guid productId, Guid imageId)
    {
        var image = await productImageRepository.GetByIdAsync(imageId);
        if (image is null || image.ProductId != productId)
        {
            throw new NotFoundException("Product image not found.");
        }

        return image;
    }

    private ProductImageResponseDTO MapToResponse(ProductImage image)
    {
        return new ProductImageResponseDTO
        {
            Id = image.Id,
            Url = fileStorageService.GetUrl(image.StorageKey),
            AltText = image.AltText,
            SortOrder = image.SortOrder,
            IsPrimary = image.IsPrimary
        };
    }

    private static string? NormalizeAltText(string? altText)
    {
        if (string.IsNullOrWhiteSpace(altText))
        {
            return null;
        }

        var trimmed = altText.Trim();
        if (trimmed.Length > 200)
        {
            throw new BadRequestException("Alt text must be at most 200 characters.");
        }

        return trimmed;
    }

    private static async Task<string?> DetectExtensionAsync(Stream stream, CancellationToken cancellationToken)
    {
        stream.Position = 0;
        var header = new byte[12];
        var totalRead = 0;

        while (totalRead < header.Length)
        {
            var read = await stream.ReadAsync(header.AsMemory(totalRead, header.Length - totalRead), cancellationToken);
            if (read == 0)
            {
                break;
            }

            totalRead += read;
        }

        stream.Position = 0;

        if (totalRead >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF)
        {
            return ".jpg";
        }

        if (totalRead >= 8 &&
            header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47 &&
            header[4] == 0x0D && header[5] == 0x0A && header[6] == 0x1A && header[7] == 0x0A)
        {
            return ".png";
        }

        if (totalRead >= 12 &&
            header[0] == (byte)'R' && header[1] == (byte)'I' && header[2] == (byte)'F' && header[3] == (byte)'F' &&
            header[8] == (byte)'W' && header[9] == (byte)'E' && header[10] == (byte)'B' && header[11] == (byte)'P')
        {
            return ".webp";
        }

        return null;
    }

    private static string GetContentType(string extension)
    {
        return extension switch
        {
            ".jpg" => "image/jpeg",
            ".png" => "image/png",
            ".webp" => "image/webp",
            _ => "application/octet-stream"
        };
    }
}
