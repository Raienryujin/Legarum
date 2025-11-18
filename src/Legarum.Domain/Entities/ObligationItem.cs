namespace Legarum.Domain.Entities;

public class ObligationItem
{
    public Guid Id { get; private set; }
    public Guid DocumentAnalysisId { get; private set; }
    public string Type { get; private set; } // "Obligation" or "Right"
    public string Party { get; private set; } // Who has this obligation/right
    public string Description { get; private set; }
    public string? ReferencedText { get; private set; }
    public bool IsMandatory { get; private set; }
    public string? Deadline { get; private set; } // Could be a specific date or description like "within 30 days"
    
    // Navigation
    public DocumentAnalysis DocumentAnalysis { get; private set; } = null!;

    protected ObligationItem() { }

    public ObligationItem(Guid documentAnalysisId, string type, string party, string description, bool isMandatory = true, string? referencedText = null, string? deadline = null)
    {
        if (string.IsNullOrWhiteSpace(type))
            throw new ArgumentException("Type is required", nameof(type));
        if (string.IsNullOrWhiteSpace(party))
            throw new ArgumentException("Party is required", nameof(party));
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description is required", nameof(description));

        Id = Guid.NewGuid();
        DocumentAnalysisId = documentAnalysisId;
        Type = type;
        Party = party;
        Description = description;
        IsMandatory = isMandatory;
        ReferencedText = referencedText;
        Deadline = deadline;
    }
}