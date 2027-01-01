using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ShopMaster.Domain.Entities;

namespace ShopMaster.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

        var adminRole = await context.Roles.FirstOrDefaultAsync(r => r.Name == "Admin");
        if (adminRole is null)
        {
            adminRole = new Role { Name = "Admin" };
            context.Roles.Add(adminRole);
        }

        if (!await context.Roles.AnyAsync(r => r.Name == "User"))
        {
            context.Roles.Add(new Role { Name = "User" });
        }

        await context.SaveChangesAsync();

        var email = configuration["SuperAdmin:Email"]?.Trim().ToLowerInvariant();
        var password = configuration["SuperAdmin:Password"];

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        var fullName = configuration["SuperAdmin:FullName"] ?? "Super Admin";

        var superAdmin = await context.Users
            .Include(u => u.UserRoles)
            .FirstOrDefaultAsync(u => u.Email == email);

        if (superAdmin is null)
        {
            superAdmin = new User
            {
                Email = email,
                FullName = fullName,
                PasswordHash = ""
            };

            superAdmin.PasswordHash = passwordHasher.HashPassword(superAdmin, password);
            superAdmin.UserRoles.Add(new UserRole { RoleId = adminRole.Id });

            context.Users.Add(superAdmin);
            await context.SaveChangesAsync();
        }
        else if (!superAdmin.UserRoles.Any(ur => ur.RoleId == adminRole.Id))
        {
            superAdmin.UserRoles.Add(new UserRole { UserId = superAdmin.Id, RoleId = adminRole.Id });
            await context.SaveChangesAsync();
        }
    }
}
