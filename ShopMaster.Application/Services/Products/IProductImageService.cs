using System;
using System.Threading;
using System.Threading.Tasks;
using ShopMaster.Application.DTOs.Products;

namespace ShopMaster.Application.Services.Products;

public interface IProductImageService
{
    Task<List<ProductImageResponseDTO>> GetByProductIdAsync(Guid productId);

    Task<ProductImageResponseDTO> AddAsync(Guid productId, CreateProductImageRequestDTO dto, CancellationToken cancellationToken = default);

    Task<ProductImageResponseDTO> UpdateAsync(Guid productId, Guid imageId, UpdateProductImageRequestDTO dto);

    Task DeleteAsync(Guid productId, Guid imageId);

    Task SetPrimaryAsync(Guid productId, Guid imageId);
}
