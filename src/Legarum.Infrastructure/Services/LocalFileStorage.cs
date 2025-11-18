using Legarum.Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Legarum.Infrastructure.Services;

public class LocalFileStorage : IDocumentStorage
{
    private readonly string _basePath;

    public LocalFileStorage(IConfiguration configuration)
    {
        _basePath = configuration["Storage:BasePath"] ?? Path.Combine(Directory.GetCurrentDirectory(), "storage");
        
        // Ensure base directory exists
        if (!Directory.Exists(_basePath))
        {
            Directory.CreateDirectory(_basePath);
        }
    }

    public async Task<string> SaveFileAsync(Stream fileStream, string fileName, string documentId, CancellationToken cancellationToken = default)
    {
        // Create directory structure: storage/documents/{documentId}/
        var documentDirectory = Path.Combine(_basePath, "documents", documentId);
        
        if (!Directory.Exists(documentDirectory))
        {
            Directory.CreateDirectory(documentDirectory);
        }

        // Clean the filename to avoid path issues
        var cleanFileName = Path.GetFileName(fileName);
        var filePath = Path.Combine(documentDirectory, cleanFileName);
        
        // Save the file
        using (var fileStreamOutput = new FileStream(filePath, FileMode.Create, FileAccess.Write))
        {
            await fileStream.CopyToAsync(fileStreamOutput, cancellationToken);
        }

        // Return relative path for storage in database
        return Path.Combine("documents", documentId, cleanFileName).Replace('\\', '/');
    }

    public async Task<Stream> GetFileAsync(string filePath, CancellationToken cancellationToken = default)
    {
        var fullPath = Path.Combine(_basePath, filePath);
        
        if (!File.Exists(fullPath))
        {
            throw new FileNotFoundException($"File not found: {filePath}");
        }

        var memoryStream = new MemoryStream();
        using (var fileStream = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
        {
            await fileStream.CopyToAsync(memoryStream, cancellationToken);
        }
        
        memoryStream.Position = 0;
        return memoryStream;
    }

    public async Task DeleteFileAsync(string filePath, CancellationToken cancellationToken = default)
    {
        var fullPath = Path.Combine(_basePath, filePath);
        
        if (File.Exists(fullPath))
        {
            await Task.Run(() => File.Delete(fullPath), cancellationToken);
        }
        
        // Clean up empty directories
        var directory = Path.GetDirectoryName(fullPath);
        if (Directory.Exists(directory) && !Directory.EnumerateFileSystemEntries(directory).Any())
        {
            Directory.Delete(directory);
        }
    }

    public async Task<bool> FileExistsAsync(string filePath, CancellationToken cancellationToken = default)
    {
        var fullPath = Path.Combine(_basePath, filePath);
        return await Task.FromResult(File.Exists(fullPath));
    }
}