using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShopMaster.Application.DTOs.Auth;
using ShopMaster.Application.Services.Auth;

namespace ShopMaster.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        [HttpPost("register")]   
        public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto registerDto)
        {
            try
            {
               var response = await authService.Register(registerDto);
               return Ok(response);
            }
            catch (System.Exception)
            {
                
                return NotFound();
            }
        }

        [HttpPost("login")]   
        public async Task<ActionResult<AuthResponseDto>> Login(LoginDto loginDto)
        {
            try
            {
               var response = await authService.Login(loginDto);
               return Ok(response);
            }
            catch (System.Exception)
            {
                
                return NotFound();
            }
        }

        [HttpPost("refresh-token")]   
        public async Task<ActionResult<AuthResponseDto>> RefreshToken(RefreshTokenRequestDto refreshTokenRequestDto)
        {
            try
            {
               var response = await authService.HandleRefreshToken(refreshTokenRequestDto);
               return Ok(response);
            }
            catch (System.Exception)
            {
                
                return NotFound();
            }
        }

        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userIdClaim is null || !Guid.TryParse(userIdClaim, out var userId))
                return Unauthorized();

            await authService.Logout(userId);

            return NoContent();
        }
    }
}
