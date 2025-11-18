using Legarum.Application.DTOs;
using Legarum.Application.Interfaces;
using Legarum.Domain.Entities;

namespace Legarum.Application.Commands;

// Rest of the file remains the same...
public record UploadDocumentCommand
{
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public Stream FileStream { get; init; } = Stream.Null;
    public string FileName { get; init; } = string.Empty;
    public string ContentType { get; init; } = string.Empty;
    public long FileSizeBytes { get; init; }
    public Guid? UserId { get; init; }
}

public interface IUploadDocumentHandler
{
    Task<DocumentDto> HandleAsync(UploadDocumentCommand command, CancellationToken cancellationToken = default);
}

public class UploadDocumentHandler : IUploadDocumentHandler
{
    private readonly IDocumentRepository _documentRepository;
    private readonly IDocumentStorage _documentStorage;
    private readonly IUnitOfWork _unitOfWork;

    public UploadDocumentHandler(
        IDocumentRepository documentRepository,
        IDocumentStorage documentStorage,
        IUnitOfWork unitOfWork)
    {
        _documentRepository = documentRepository;
        _documentStorage = documentStorage;
        _unitOfWork = unitOfWork;
    }

    public async Task<DocumentDto> HandleAsync(UploadDocumentCommand command, CancellationToken cancellationToken = default)
    {
        // Validate command
        if (string.IsNullOrWhiteSpace(command.Title))
            throw new ArgumentException("Document title is required");
        if (command.FileStream == null || command.FileStream == Stream.Null)
            throw new ArgumentException("File stream is required");
        if (command.FileSizeBytes <= 0)
            throw new ArgumentException("Invalid file size");

        // Create document entity
        var documentId = Guid.NewGuid();
        
        // Save file to storage
        var storagePath = await _documentStorage.SaveFileAsync(
            command.FileStream, 
            command.FileName, 
            documentId.ToString(),
            cancellationToken);

        // Create document
        var document = new Document(
            command.Title,
            command.FileName,
            command.ContentType,
            command.FileSizeBytes,
            storagePath,
            command.Description,
            command.UserId
        );

        // Save to database
        await _documentRepository.CreateAsync(document, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Return DTO
        return new DocumentDto
        {
            Id = document.Id,
            Title = document.Title,
            Description = document.Description,
            FileName = document.FileName,
            FileType = document.FileType,
            FileSizeBytes = document.FileSizeBytes,
            Status = document.Status,
            UploadedAt = document.UploadedAt,
            AnalyzedAt = document.AnalyzedAt
        };
    }
}