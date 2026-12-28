using System;
using ShopMaster.Application.DTOs.Auth;
using ShopMaster.Domain.Entities;

namespace ShopMaster.Application.Services.Auth;

public interface IAuthService
{
    public Task<AuthResponseDto> Register(RegisterDto registerDto);

    public Task<AuthResponseDto> Login(LoginDto loginDto);

    public Task<AuthResponseDto> HandleRefreshToken(RefreshTokenRequestDto refreshTokenRequestDto);

    public Task Logout(Guid userId);
}
