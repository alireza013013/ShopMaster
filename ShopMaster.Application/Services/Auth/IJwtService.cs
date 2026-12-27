using System;
using ShopMaster.Domain.Entities;

namespace ShopMaster.Application.Services.Auth;

public interface IJwtService
{
    public string GenerateAccessToken(User User);

    public string GenerateRefreshToken();

    public string HashRefreshToken(string RefreshToken);
}
