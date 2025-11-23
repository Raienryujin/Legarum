using Legarum.Domain.Enums;

namespace Legarum.Application.AI.DTOs;

public record SummaryResult
{
    public string Summary { get; init; } = string.Empty;
    public List<string> KeyPoints { get; init; } = new();
    public int WordCount { get; init; }
}

public record RiskAnalysisResult
{
    public List<RiskInfo> Risks { get; init; } = new();
    public decimal OverallRiskScore { get; init; }
    public string RiskAssessment { get; init; } = string.Empty;
}

public record RiskInfo
{
    public RiskType Type { get; init; }
    public RiskSeverity Severity { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string? ReferencedText { get; init; }
    public double ConfidenceScore { get; init; }
}

public record ObligationExtractionResult
{
    public List<ObligationInfo> Obligations { get; init; } = new();
    public List<RightInfo> Rights { get; init; } = new();
    public int TotalObligations { get; init; }
    public int TotalRights { get; init; }
}

public record ObligationInfo
{
    public string Party { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public bool IsMandatory { get; init; }
    public string? Deadline { get; init; }
    public string? ReferencedText { get; init; }
    public double ConfidenceScore { get; init; }
}

public record RightInfo
{
    public string Party { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string? ReferencedText { get; init; }
    public double ConfidenceScore { get; init; }
}

public record DocumentChunk
{
    public string Text { get; init; } = string.Empty;
    public int StartIndex { get; init; }
    public int EndIndex { get; init; }
    public int ChunkNumber { get; init; }
    public int TotalChunks { get; init; }
}