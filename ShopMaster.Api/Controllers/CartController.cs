using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopMaster.Api.Common;
using ShopMaster.Application.Common.Exceptions;
using ShopMaster.Application.DTOs.Carts;
using ShopMaster.Application.Services.Cart;

namespace ShopMaster.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CartController(ICartService cartService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<ApiResponse<CartResponseDto>>> Get()
        {
            var cart = await cartService.GetByUserIdAsync(GetUserId())
                ?? throw new NotFoundException("Cart not found.");

            return Ok(ApiResponse<CartResponseDto>.Success(cart));
        }

        [HttpPost("items")]
        public async Task<ActionResult<ApiResponse<CartResponseDto>>> AddItem(AddCartItemRequestDTO dto)
        {
            var cart = await cartService.AddItemAsync(GetUserId(), dto);

            return Ok(ApiResponse<CartResponseDto>.Success(cart, "Item added to cart successfully."));
        }

        [HttpPut("items/{productId:guid}")]
        public async Task<ActionResult<ApiResponse<CartResponseDto>>> UpdateItemQuantity(
            Guid productId,
            UpdateCartItemRequestDTO dto)
        {
            var cart = await cartService.UpdateItemQuantityAsync(GetUserId(), productId, dto);

            return Ok(ApiResponse<CartResponseDto>.Success(cart, "Cart item quantity updated successfully."));
        }

        [HttpDelete("items/{productId:guid}")]
        public async Task<ActionResult<ApiResponse<CartResponseDto>>> RemoveItem(Guid productId)
        {
            var cart = await cartService.RemoveItemAsync(GetUserId(), productId);

            return Ok(ApiResponse<CartResponseDto>.Success(cart, "Item removed from cart successfully."));
        }

        private Guid GetUserId()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userIdClaim is null || !Guid.TryParse(userIdClaim, out var userId))
            {
                throw new UnauthorizedException("User identity is missing or invalid.");
            }

            return userId;
        }
    }
}
