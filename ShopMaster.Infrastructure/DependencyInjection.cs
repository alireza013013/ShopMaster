using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ShopMaster.Application.Common.Storage;
using ShopMaster.Application.Repositories;
using ShopMaster.Infrastructure.Persistence;
using ShopMaster.Infrastructure.Persistence.Repositories;
using ShopMaster.Infrastructure.Storage;

namespace ShopMaster.Infrastructure;

public static class DependencyInjection
{
     public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        string contentRootPath)
    {
        services.AddSingleton<IFileStorageService>(_ =>
        {
            var rootPath = StorageConfiguration.GetRootPath(configuration, contentRootPath);
            var requestPath = StorageConfiguration.GetRequestPath(configuration);
            return new LocalFileStorageService(rootPath, requestPath);
        });

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")
            )
        );

        services.AddScoped<IProductRepository, ProductRepository>();

        services.AddScoped<IProductImageRepository, ProductImageRepository>();

        services.AddScoped<IUserRepository, UserRepository>();

        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();

        services.AddScoped<IRoleRepository, RoleRepository>();

        services.AddScoped<ICategoryRepository, CategoryRepository>();

        services.AddScoped<ICartRepository, CartRepository>();

        services.AddScoped<ICartItemRepository, CartItemRepository>();

        return services;
    }
}
