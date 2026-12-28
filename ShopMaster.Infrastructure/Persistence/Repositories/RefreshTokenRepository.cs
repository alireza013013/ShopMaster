using System;
using Microsoft.EntityFrameworkCore;
using ShopMaster.Application.Repositories;
using ShopMaster.Domain.Entities;

namespace ShopMaster.Infrastructure.Persistence.Repositories;

public class RefreshTokenRepository(AppDbContext context) : IRefreshTokenRepository
{
    public async Task<RefreshToken> AddAsync(RefreshToken refreshToken)
    {
        await context.RefreshTokens.AddAsync(refreshToken);
        await context.SaveChangesAsync();
        return refreshToken;
    }

    public async Task<RefreshToken?> GetByIdAsync(Guid id)
    {
        var result = await context.RefreshTokens.FindAsync(id);
        return result;
    }

    public async Task<RefreshToken?> GetByTokenHashAsync(string hashToken)
    {
        var result = await context.RefreshTokens
        .Include(r => r.User)
            .ThenInclude(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
        .FirstOrDefaultAsync(r => r.TokenHash == hashToken);
        return result;
    }

    public async Task<List<RefreshToken>> GetByUserIdAsync(Guid userId)
    {
        var result = await context.RefreshTokens.Where(r => r.UserId == userId).ToListAsync();
        return result;
    }

    public async Task<RefreshToken> UpdateAsync(RefreshToken refreshToken)
    {
        context.RefreshTokens.Update(refreshToken);
        await context.SaveChangesAsync();
        return refreshToken;
    }
}
