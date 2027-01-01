using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShopMaster.Api.Common;
using ShopMaster.Application.Common.Exceptions;
using ShopMaster.Application.DTOs.Products;
using ShopMaster.Application.Services.Products;

namespace ShopMaster.Api.Controllers
{
    [Route("api/products/{productId:guid}/images")]
    [ApiController]
    public class ProductImagesController(IProductImageService productImageService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<ProductImageResponseDTO>>>> GetByProductId(Guid productId)
        {
            var images = await productImageService.GetByProductIdAsync(productId);

            return Ok(ApiResponse<List<ProductImageResponseDTO>>.Success(images));
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<ApiResponse<ProductImageResponseDTO>>> Upload(
            Guid productId,
            IFormFile file,
            [FromForm] string? altText,
            [FromForm] bool isPrimary = false,
            CancellationToken cancellationToken = default)
        {
            if (file is null || file.Length == 0)
            {
                throw new BadRequestException("File is required.");
            }

            await using var stream = file.OpenReadStream();

            var dto = new CreateProductImageRequestDTO
            {
                Content = stream,
                FileSize = file.Length,
                AltText = altText,
                IsPrimary = isPrimary
            };

            var image = await productImageService.AddAsync(productId, dto, cancellationToken);

            return Ok(ApiResponse<ProductImageResponseDTO>.Success(image));
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{imageId:guid}")]
        public async Task<ActionResult<ApiResponse<ProductImageResponseDTO>>> Update(
            Guid productId,
            Guid imageId,
            UpdateProductImageRequestDTO dto)
        {
            var image = await productImageService.UpdateAsync(productId, imageId, dto);

            return Ok(ApiResponse<ProductImageResponseDTO>.Success(image));
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{imageId:guid}/primary")]
        public async Task<ActionResult<ApiResponse<object?>>> SetPrimary(Guid productId, Guid imageId)
        {
            await productImageService.SetPrimaryAsync(productId, imageId);

            return Ok(ApiResponse<object?>.Success(null, "Primary image updated successfully."));
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{imageId:guid}")]
        public async Task<ActionResult<ApiResponse<object?>>> Delete(Guid productId, Guid imageId)
        {
            await productImageService.DeleteAsync(productId, imageId);

            return Ok(ApiResponse<object?>.Success(null, "Image deleted successfully."));
        }
    }
}
