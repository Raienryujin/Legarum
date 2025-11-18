using Legarum.Application.DTOs;
using Legarum.Application.Interfaces;

namespace Legarum.Application.Queries;

public record GetDocumentQuery
{
    public Guid DocumentId { get; init; }
    public bool IncludeAnalysis { get; init; } = false;
}

public interface IGetDocumentHandler
{
    Task<DocumentDetailDto?> HandleAsync(GetDocumentQuery query, CancellationToken cancellationToken = default);
}

public class GetDocumentHandler : IGetDocumentHandler
{
    private readonly IDocumentRepository _documentRepository;

    public GetDocumentHandler(IDocumentRepository documentRepository)
    {
        _documentRepository = documentRepository;
    }

    public async Task<DocumentDetailDto?> HandleAsync(GetDocumentQuery query, CancellationToken cancellationToken = default)
    {
        var document = query.IncludeAnalysis 
            ? await _documentRepository.GetByIdWithAnalysisAsync(query.DocumentId, cancellationToken)
            : await _documentRepository.GetByIdAsync(query.DocumentId, cancellationToken);

        if (document == null)
            return null;

        var dto = new DocumentDetailDto
        {
            Id = document.Id,
            Title = document.Title,
            Description = document.Description,
            FileName = document.FileName,
            FileType = document.FileType,
            FileSizeBytes = document.FileSizeBytes,
            Status = document.Status,
            UploadedAt = document.UploadedAt,
            AnalyzedAt = document.AnalyzedAt,
            RiskScore = document.Analysis?.OverallRiskScore
        };

        if (document.Analysis != null && query.IncludeAnalysis)
        {
            dto = dto with
            {
                Analysis = new DocumentAnalysisDto
                {
                    Id = document.Analysis.Id,
                    Summary = document.Analysis.Summary,
                    OverallRiskScore = document.Analysis.OverallRiskScore,
                    AnalyzedAt = document.Analysis.AnalyzedAt,
                    Risks = document.Analysis.Risks.Select(r => new RiskItemDto
                    {
                        Id = r.Id,
                        Type = r.Type,
                        Severity = r.Severity,
                        Title = r.Title,
                        Description = r.Description,
                        ReferencedText = r.ReferencedText,
                        PageNumber = r.PageNumber,
                        SectionNumber = r.SectionNumber
                    }).ToList(),
                    Obligations = document.Analysis.Obligations.Select(o => new ObligationItemDto
                    {
                        Id = o.Id,
                        Type = o.Type,
                        Party = o.Party,
                        Description = o.Description,
                        IsMandatory = o.IsMandatory,
                        Deadline = o.Deadline,
                        ReferencedText = o.ReferencedText
                    }).ToList()
                }
            };
        }

        return dto;
    }
}