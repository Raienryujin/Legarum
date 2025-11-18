namespace Legarum.Application.Interfaces;

public interface IDocumentStorage
{
    Task<string> SaveFileAsync(Stream fileStream, string fileName, string documentId, CancellationToken cancellationToken = default);
    Task<Stream> GetFileAsync(string filePath, CancellationToken cancellationToken = default);
    Task DeleteFileAsync(string filePath, CancellationToken cancellationToken = default);
    Task<bool> FileExistsAsync(string filePath, CancellationToken cancellationToken = default);
}