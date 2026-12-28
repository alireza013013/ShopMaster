using System;
using ShopMaster.Domain.Entities;

namespace ShopMaster.Application.Repositories;

public interface IRoleRepository
{
    Task<List<Role>> GetAllAsync();

    Task<Role?> GetByIdAsync(Guid id);

    Task<Role?> GetByNameAsync(string name);

    Task<Role> AddAsync(Role role);
}
