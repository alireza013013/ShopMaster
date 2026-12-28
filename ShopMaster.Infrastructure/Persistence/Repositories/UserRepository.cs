using System;
using Microsoft.EntityFrameworkCore;
using ShopMaster.Application.Repositories;
using ShopMaster.Domain.Entities;

namespace ShopMaster.Infrastructure.Persistence.Repositories;

public class UserRepository(AppDbContext context) : IUserRepository
{
    public async Task<User> AddAsync(User user)
    {
        await context.Users.AddAsync(user);
        await context.SaveChangesAsync();
        return user;
    }

    public async Task<List<User>> GetAllAsync()
    {
        var result = await context.Users.ToListAsync();
        return result;
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        var result = await context.Users
                                  .Include(u => u.UserRoles)
                                  .ThenInclude(ur => ur.Role)
                                  .FirstOrDefaultAsync(user => user.Email == email);
        return result;
    }

    public async Task<User?> GetByIdAsync(Guid id)
    {
        var result = await context.Users
                                  .Include(u => u.UserRoles)
                                  .ThenInclude(ur => ur.Role)
                                  .FirstOrDefaultAsync(u => u.Id == id);
        return result;
    }
}
