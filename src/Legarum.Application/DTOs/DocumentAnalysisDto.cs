using Legarum.Domain.Enums;

namespace Legarum.Application.DTOs;

public record DocumentAnalysisDto
{
    public Guid Id { get; init; }
    public string Summary { get; init; } = string.Empty;
    public decimal OverallRiskScore { get; init; }
    public DateTime AnalyzedAt { get; init; }
    public List<RiskItemDto> Risks { get; init; } = new();
    public List<ObligationItemDto> Obligations { get; init; } = new();
}

public record RiskItemDto
{
    public Guid Id { get; init; }
    public RiskType Type { get; init; }
    public RiskSeverity Severity { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string? ReferencedText { get; init; }
    public int? PageNumber { get; init; }
    public int? SectionNumber { get; init; }
}

public record ObligationItemDto
{
    public Guid Id { get; init; }
    public string Type { get; init; } = string.Empty;
    public string Party { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public bool IsMandatory { get; init; }
    public string? Deadline { get; init; }
    public string? ReferencedText { get; init; }
}