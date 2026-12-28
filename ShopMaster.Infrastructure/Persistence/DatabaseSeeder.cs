using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ShopMaster.Domain.Entities;

namespace ShopMaster.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        if (!await context.Roles.AnyAsync(r => r.Name == "Admin"))
            context.Roles.Add(new Role { Name = "Admin" });

        if (!await context.Roles.AnyAsync(r => r.Name == "User"))
            context.Roles.Add(new Role { Name = "User" });

        await context.SaveChangesAsync();
    }
}
