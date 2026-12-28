using System;
using Microsoft.EntityFrameworkCore;
using ShopMaster.Application.Repositories;
using ShopMaster.Domain.Entities;

namespace ShopMaster.Infrastructure.Persistence.Repositories;

public class RoleRepository(AppDbContext context) : IRoleRepository
{
    public async Task<Role> AddAsync(Role role)
    {
        await context.Roles.AddAsync(role);
        await context.SaveChangesAsync();
        return role;
    }

    public async Task<List<Role>> GetAllAsync()
    {
        var result = await context.Roles.ToListAsync();
        return result;
    }

    public async Task<Role?> GetByIdAsync(Guid id)
    {
        var result = await context.Roles.FindAsync(id);
        return result;
    }

    public async Task<Role?> GetByNameAsync(string name)
    {
        var result = await context.Roles.FirstOrDefaultAsync(r => r.Name == name);
        return result;
    }
}
