using Legarum.Domain.Enums;

namespace Legarum.Domain.Entities;

public class RiskItem
{
    public Guid Id { get; private set; }
    public Guid DocumentAnalysisId { get; private set; }
    public RiskType Type { get; private set; }
    public RiskSeverity Severity { get; private set; }
    public string Title { get; private set; }
    public string Description { get; private set; }
    public string? ReferencedText { get; private set; }
    public int? PageNumber { get; private set; }
    public int? SectionNumber { get; private set; }
    
    // Navigation
    public DocumentAnalysis DocumentAnalysis { get; private set; } = null!;

    protected RiskItem() { }

    public RiskItem(Guid documentAnalysisId, RiskType type, RiskSeverity severity, string title, string description, string? referencedText = null)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Risk title is required", nameof(title));
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Risk description is required", nameof(description));

        Id = Guid.NewGuid();
        DocumentAnalysisId = documentAnalysisId;
        Type = type;
        Severity = severity;
        Title = title;
        Description = description;
        ReferencedText = referencedText;
    }

    public void SetLocation(int? pageNumber, int? sectionNumber)
    {
        PageNumber = pageNumber;
        SectionNumber = sectionNumber;
    }
}