using System;
using ShopMaster.Domain.Entities;

namespace ShopMaster.Application.Services.Auth;

public class JwtService : IJwtService
{
    public string GenerateAccessToken(User User)
    {
        throw new NotImplementedException();
    }

    public string GenerateRefreshToken()
    {
        throw new NotImplementedException();
    }

    public string HashRefreshToken(string RefreshToken)
    {
        throw new NotImplementedException();
    }
}
