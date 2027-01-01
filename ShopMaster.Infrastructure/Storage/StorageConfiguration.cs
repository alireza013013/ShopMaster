using System;
using System.IO;
using Microsoft.Extensions.Configuration;

namespace ShopMaster.Infrastructure.Storage;

public static class StorageConfiguration
{
    public static string GetRootPath(IConfiguration configuration, string contentRootPath)
    {
        var rootPath = configuration["Storage:RootPath"] ?? "Storage";
        return Path.IsPathRooted(rootPath)
            ? Path.GetFullPath(rootPath)
            : Path.GetFullPath(Path.Combine(contentRootPath, rootPath));
    }

    public static string GetRequestPath(IConfiguration configuration)
    {
        var requestPath = configuration["Storage:RequestPath"] ?? "/uploads";
        if (!requestPath.StartsWith('/'))
        {
            requestPath = "/" + requestPath;
        }

        return requestPath.TrimEnd('/');
    }
}
