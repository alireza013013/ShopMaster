using System;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using ShopMaster.Application.Common.Exceptions;
using ShopMaster.Application.DTOs.Auth;
using ShopMaster.Application.Repositories;
using ShopMaster.Domain.Entities;

namespace ShopMaster.Application.Services.Auth;

public class AuthService(IConfiguration configuration, IUserRepository userRepository,IRefreshTokenRepository refreshTokenRepository,IRoleRepository roleRepository , IPasswordHasher<User> passwordHasher, IJwtService jwtService) : IAuthService
{
    public async Task<AuthResponseDto> HandleRefreshToken(RefreshTokenRequestDto refreshTokenRequestDto)
    {
        var hashedRefreshToken = jwtService.HashRefreshToken(refreshTokenRequestDto.RefreshToken);
        var refreshToken = await refreshTokenRepository.GetByTokenHashAsync(hashedRefreshToken);
        if(refreshToken == null)
        {
            throw new UnauthorizedException("The refresh token is invalid.");
        }

        if (!refreshToken.IsActive)
        {
            throw new UnauthorizedException("The refresh token has expired or has been revoked.");
        }

        var response = await CreateAuthResponseAsync(refreshToken.User);
        var hashNewRefreshToken = jwtService.HashRefreshToken(response.RefreshToken);
        refreshToken.ReplacedByTokenHash = hashNewRefreshToken;
        refreshToken.RevokedAt = DateTime.UtcNow;
        await refreshTokenRepository.UpdateAsync(refreshToken);
        return response;
    }

    private async Task<AuthResponseDto> CreateAuthResponseAsync(User user)
    {
        var token = jwtService.GenerateAccessToken(user);
        var refreshToken = jwtService.GenerateRefreshToken();

        var expiryRefreshTokenDays = int.Parse(configuration["Jwt:RefreshTokenDays"] ?? "7");
        RefreshToken refresh = new RefreshToken()
        {
            TokenHash = jwtService.HashRefreshToken(refreshToken),
            UserId = user.Id,
            User = user,
            ExpiresAt = DateTime.UtcNow.AddDays(expiryRefreshTokenDays)
        };
        await refreshTokenRepository.AddAsync(refresh);

        var expiryTokenMinutes = int.Parse(configuration["Jwt:AccessTokenMinutes"] ?? "5");
        AuthResponseDto authResponseDto = new AuthResponseDto()
        {
            AccessToken = token,
            RefreshToken = refreshToken,
            ExpiresIn = expiryTokenMinutes * 60 * 1000
        };
        return authResponseDto;
    }

    public async Task<AuthResponseDto> Login(LoginDto loginDto)
    {
        var normalizeEmail = loginDto.Email.Trim().ToLowerInvariant();
        var user = await userRepository.GetByEmailAsync(normalizeEmail);
        if(user == null)
        {
            throw new UnauthorizedException("The email or password is incorrect.");
        }
        var resultCheckPassword = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, loginDto.Password);
      
        if (resultCheckPassword == PasswordVerificationResult.Failed)
        {
          throw new UnauthorizedException("The email or password is incorrect.");
        }
        
        var response = await CreateAuthResponseAsync(user);
        return response;
    }

    public async Task Logout(Guid userId)
    {
        var refreshTokens = await refreshTokenRepository.GetByUserIdAsync(userId);

        foreach (var refreshToken in refreshTokens.Where(t => t.RevokedAt == null))
        {
            refreshToken.RevokedAt = DateTime.UtcNow;
            await refreshTokenRepository.UpdateAsync(refreshToken);
        }
    }

    public async Task<AuthResponseDto> Register(RegisterDto registerDto)
    {
        var normalizeEmail = registerDto.Email.Trim().ToLowerInvariant();
        var result = await userRepository.GetByEmailAsync(normalizeEmail);
        if(result != null)
        {
            throw new ConflictException("A user with this email already exists.");
        }
        var role = await roleRepository.GetByNameAsync("User")
                   ?? throw new InvalidOperationException("The default role 'User' is not configured.");

        User user = new User()
        {
            Email = normalizeEmail,
            FullName = registerDto.FullName,
            PasswordHash = "",
        };
        user.PasswordHash = passwordHasher.HashPassword(user, registerDto.Password);
        user.UserRoles.Add(new UserRole
        {
           Role = role
        });
        await userRepository.AddAsync(user);

        var response = await CreateAuthResponseAsync(user);
        return response;
    }
}
