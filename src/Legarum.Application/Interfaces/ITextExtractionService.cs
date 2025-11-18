namespace Legarum.Application.Interfaces;

public interface ITextExtractionService
{
    Task<string> ExtractTextAsync(Stream fileStream, string fileType, CancellationToken cancellationToken = default);
    Task<string> ExtractTextFromPathAsync(string filePath, string fileType, CancellationToken cancellationToken = default);
    bool IsFileTypeSupported(string fileType);
}