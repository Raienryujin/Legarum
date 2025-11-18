using Legarum.Domain.Enums;

namespace Legarum.Application.DTOs;

public record DocumentDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string FileName { get; init; } = string.Empty;
    public string FileType { get; init; } = string.Empty;
    public long FileSizeBytes { get; init; }
    public DocumentStatus Status { get; init; }
    public DateTime UploadedAt { get; init; }
    public DateTime? AnalyzedAt { get; init; }
    public decimal? RiskScore { get; init; }
}

public record DocumentListDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public DocumentStatus Status { get; init; }
    public DateTime UploadedAt { get; init; }
    public decimal? RiskScore { get; init; }
    public string FileType { get; init; } = string.Empty;
    public long FileSizeBytes { get; init; }
}

public record DocumentDetailDto : DocumentDto
{
    public DocumentAnalysisDto? Analysis { get; init; }
}