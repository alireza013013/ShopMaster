using System;
using ShopMaster.Domain.Entities;

namespace ShopMaster.Application.Repositories;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetByIdAsync(Guid id);

    Task<RefreshToken?> GetByTokenHashAsync(string hashToken);

    Task<List<RefreshToken>> GetByUserIdAsync(Guid userId);

    Task<RefreshToken> AddAsync(RefreshToken refreshToken);

    Task<RefreshToken> UpdateAsync(RefreshToken refreshToken);
}
