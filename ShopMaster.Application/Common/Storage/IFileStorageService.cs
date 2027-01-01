using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace ShopMaster.Application.Common.Storage;

public interface IFileStorageService
{
    Task<string> SaveAsync(Stream content, string folder, string extension, CancellationToken cancellationToken = default);

    Task DeleteAsync(string storageKey, CancellationToken cancellationToken = default);

    string GetUrl(string storageKey);
}
