using Microsoft.Extensions.Options;
using TaskManagement.Application.Abstractions.Storage;

namespace TaskManagement.Infrastructure.Storage;

public class LocalDiskFileStorageService : IFileStorageService
{
    private readonly string _basePath;

    public LocalDiskFileStorageService(IOptions<FileStorageSettings> settings)
    {
        _basePath = Path.IsPathRooted(settings.Value.BasePath)
            ? settings.Value.BasePath
            : Path.Combine(AppContext.BaseDirectory, settings.Value.BasePath);

        Directory.CreateDirectory(_basePath);
    }

    public async Task<string> SaveAsync(Stream content, string fileName, CancellationToken cancellationToken = default)
    {
        var extension = Path.GetExtension(fileName);
        var storedName = $"{Guid.NewGuid():N}{extension}";
        var fullPath = Path.Combine(_basePath, storedName);

        await using var fileStream = new FileStream(fullPath, FileMode.Create, FileAccess.Write, FileShare.None);
        await content.CopyToAsync(fileStream, cancellationToken);

        return storedName;
    }

    public Task<Stream> GetAsync(string path, CancellationToken cancellationToken = default)
    {
        var fullPath = ResolvePath(path);

        if (!File.Exists(fullPath))
            throw new KeyNotFoundException("Archivo no encontrado.");

        return Task.FromResult<Stream>(new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read));
    }

    public Task DeleteAsync(string path, CancellationToken cancellationToken = default)
    {
        var fullPath = ResolvePath(path);

        if (File.Exists(fullPath))
            File.Delete(fullPath);

        return Task.CompletedTask;
    }

    public Task<bool> ExistsAsync(string path, CancellationToken cancellationToken = default)
        => Task.FromResult(File.Exists(ResolvePath(path)));

    private string ResolvePath(string path)
    {
        var fullPath = Path.GetFullPath(Path.Combine(_basePath, path));
        var normalizedBase = Path.GetFullPath(_basePath + Path.DirectorySeparatorChar);

        if (!fullPath.StartsWith(normalizedBase, StringComparison.OrdinalIgnoreCase))
            throw new UnauthorizedAccessException("Ruta de archivo inválida.");

        return fullPath;
    }
}
