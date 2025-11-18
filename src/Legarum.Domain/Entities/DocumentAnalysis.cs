namespace Legarum.Domain.Entities;

public class DocumentAnalysis
{
    public Guid Id { get; private set; }
    public Guid DocumentId { get; private set; }
    public string Summary { get; private set; }
    public decimal OverallRiskScore { get; private set; }
    public DateTime AnalyzedAt { get; private set; }
    public string? AnalysisMetadata { get; private set; } // JSON for storing additional data
    
    // Navigation
    public Document Document { get; private set; } = null!;
    public List<RiskItem> Risks { get; private set; }
    public List<ObligationItem> Obligations { get; private set; }

    protected DocumentAnalysis() 
    { 
        Risks = new List<RiskItem>();
        Obligations = new List<ObligationItem>();
    }

    public DocumentAnalysis(Guid documentId, string summary, decimal overallRiskScore)
    {
        if (string.IsNullOrWhiteSpace(summary))
            throw new ArgumentException("Summary is required", nameof(summary));
        if (overallRiskScore < 0 || overallRiskScore > 100)
            throw new ArgumentException("Risk score must be between 0 and 100", nameof(overallRiskScore));

        Id = Guid.NewGuid();
        DocumentId = documentId;
        Summary = summary;
        OverallRiskScore = overallRiskScore;
        AnalyzedAt = DateTime.UtcNow;
        Risks = new List<RiskItem>();
        Obligations = new List<ObligationItem>();
    }

    public void AddRisk(RiskItem risk)
    {
        if (risk == null) throw new ArgumentNullException(nameof(risk));
        Risks.Add(risk);
    }

    public void AddObligation(ObligationItem obligation)
    {
        if (obligation == null) throw new ArgumentNullException(nameof(obligation));
        Obligations.Add(obligation);
    }

    public void RecalculateRiskScore()
    {
        if (!Risks.Any())
        {
            OverallRiskScore = 0;
            return;
        }

        // Simple calculation: average of risk severities weighted by count
        var severityWeights = new Dictionary<Enums.RiskSeverity, decimal>
        {
            { Enums.RiskSeverity.Low, 25 },
            { Enums.RiskSeverity.Medium, 50 },
            { Enums.RiskSeverity.High, 75 },
            { Enums.RiskSeverity.Critical, 100 }
        };

        var totalWeight = Risks.Sum(r => severityWeights[r.Severity]);
        OverallRiskScore = Math.Min(100, totalWeight / Risks.Count);
    }
}