using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopMaster.Api.Common;
using ShopMaster.Application.Common.Exceptions;
using ShopMaster.Application.DTOs.Category;
using ShopMaster.Application.Services.Category;

namespace ShopMaster.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController(ICategoryService categoryService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<CategoryResponseDTO>>>> GetAll()
        {
            var categories = await categoryService.GetAllAsync();

            return Ok(ApiResponse<List<CategoryResponseDTO>>.Success(categories));
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ApiResponse<CategoryResponseDTO>>> GetById(Guid id)
        {
            var category = await categoryService.GetByIdAsync(id)
                ?? throw new NotFoundException("Category not found.");

            return Ok(ApiResponse<CategoryResponseDTO>.Success(category));
        }

        [HttpGet("slug/{slug}")]
        public async Task<ActionResult<ApiResponse<CategoryResponseDTO>>> GetBySlug(string slug)
        {
            var category = await categoryService.GetBySlugAsync(slug)
                ?? throw new NotFoundException("Category not found.");

            return Ok(ApiResponse<CategoryResponseDTO>.Success(category));
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<ApiResponse<CategoryResponseDTO>>> Create(CreateCategoryRequestDTO dto)
        {
            var category = await categoryService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = category.Id },
                ApiResponse<CategoryResponseDTO>.Success(category, "Category created successfully."));
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:guid}")]
        public async Task<ActionResult<ApiResponse<CategoryResponseDTO>>> Update(Guid id, UpdateCategoryRequestDTO dto)
        {
            var category = await categoryService.UpdateAsync(id, dto);

            return Ok(ApiResponse<CategoryResponseDTO>.Success(category, "Category updated successfully."));
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<ApiResponse<object?>>> Delete(Guid id)
        {
            await categoryService.DeleteAsync(id);

            return Ok(ApiResponse<object?>.Success(null, "Category deleted successfully."));
        }
    }
}
