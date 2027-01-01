using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopMaster.Api.Common;
using ShopMaster.Application.Common.Exceptions;
using ShopMaster.Application.DTOs.Products;
using ShopMaster.Application.Services.Products;

namespace ShopMaster.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController(IProductService productService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<ProductResponseDTO>>>> GetAll()
        {
            var products = await productService.GetAllAsync();

            return Ok(ApiResponse<List<ProductResponseDTO>>.Success(products));
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ApiResponse<ProductResponseDTO>>> GetById(Guid id)
        {
            var product = await productService.GetByIdAsync(id)
                ?? throw new NotFoundException("Product not found.");

            return Ok(ApiResponse<ProductResponseDTO>.Success(product));
        }

        [HttpGet("slug/{slug}")]
        public async Task<ActionResult<ApiResponse<ProductResponseDTO>>> GetBySlug(string slug)
        {
            var product = await productService.GetBySlugAsync(slug)
                ?? throw new NotFoundException("Product not found.");

            return Ok(ApiResponse<ProductResponseDTO>.Success(product));
        }

        [HttpGet("category/{categoryId:guid}")]
        public async Task<ActionResult<ApiResponse<List<ProductResponseDTO>>>> GetByCategoryId(Guid categoryId)
        {
            var products = await productService.GetByCategoryIdAsync(categoryId);

            return Ok(ApiResponse<List<ProductResponseDTO>>.Success(products));
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<ApiResponse<ProductResponseDTO>>> Create(CreateProductRequestDTO dto)
        {
            var product = await productService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = product.Id },
                ApiResponse<ProductResponseDTO>.Success(product, "Product created successfully."));
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:guid}")]
        public async Task<ActionResult<ApiResponse<ProductResponseDTO>>> Update(Guid id, UpdateProductRequestDTO dto)
        {
            var product = await productService.UpdateAsync(id, dto);

            return Ok(ApiResponse<ProductResponseDTO>.Success(product, "Product updated successfully."));
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<ApiResponse<object?>>> Delete(Guid id)
        {
            await productService.DeleteAsync(id);

            return Ok(ApiResponse<object?>.Success(null, "Product deleted successfully."));
        }
    }
}
