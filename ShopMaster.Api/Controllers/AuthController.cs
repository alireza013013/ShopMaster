using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopMaster.Api.Common;
using ShopMaster.Application.DTOs.Auth;
using ShopMaster.Application.Services.Auth;

namespace ShopMaster.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Register(RegisterDto registerDto)
        {
            var response = await authService.Register(registerDto);
            return Ok(ApiResponse<AuthResponseDto>.Success(response));
        }

        [HttpPost("login")]
        public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Login(LoginDto loginDto)
        {
            var response = await authService.Login(loginDto);
            return Ok(ApiResponse<AuthResponseDto>.Success(response));
        }

        [HttpPost("refresh-token")]
        public async Task<ActionResult<ApiResponse<AuthResponseDto>>> RefreshToken(RefreshTokenRequestDto refreshTokenRequestDto)
        {
            var response = await authService.HandleRefreshToken(refreshTokenRequestDto);
            return Ok(ApiResponse<AuthResponseDto>.Success(response));
        }

        [Authorize]
        [HttpPost("logout")]
        public async Task<ActionResult<ApiResponse<object?>>> Logout()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userIdClaim is null || !Guid.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized(ApiResponse<object?>.Fail(
                    "User identity is missing or invalid.",
                    new[] { new ApiError { Code = "Unauthorized", Message = "User identity is missing or invalid." } }));
            }

            await authService.Logout(userId);

            return Ok(ApiResponse<object?>.Success(null, "Logged out successfully."));
        }
    }
}
