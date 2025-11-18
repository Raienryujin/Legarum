using Legarum.Application.DTOs;
using Legarum.Application.Interfaces;

namespace Legarum.Application.Queries;

public record ListDocumentsQuery
{
    public Guid? UserId { get; init; }
    public int? Limit { get; init; }
    public int? Offset { get; init; }
}

public interface IListDocumentsHandler
{
    Task<IEnumerable<DocumentListDto>> HandleAsync(ListDocumentsQuery query, CancellationToken cancellationToken = default);
}

public class ListDocumentsHandler : IListDocumentsHandler
{
    private readonly IDocumentRepository _documentRepository;

    public ListDocumentsHandler(IDocumentRepository documentRepository)
    {
        _documentRepository = documentRepository;
    }

    public async Task<IEnumerable<DocumentListDto>> HandleAsync(ListDocumentsQuery query, CancellationToken cancellationToken = default)
    {
        var documents = query.UserId.HasValue
            ? await _documentRepository.GetByUserIdAsync(query.UserId.Value, cancellationToken)
            : await _documentRepository.GetAllAsync(cancellationToken);

        var dtos = documents.Select(d => new DocumentListDto
        {
            Id = d.Id,
            Title = d.Title,
            Status = d.Status,
            UploadedAt = d.UploadedAt,
            RiskScore = d.Analysis?.OverallRiskScore,
            FileType = d.FileType,
            FileSizeBytes = d.FileSizeBytes
        });

        // Apply pagination if specified
        if (query.Offset.HasValue)
            dtos = dtos.Skip(query.Offset.Value);
        
        if (query.Limit.HasValue)
            dtos = dtos.Take(query.Limit.Value);

        return dtos.ToList();
    }
}