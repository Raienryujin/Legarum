using Legarum.Application.AI;
using Legarum.Application.AI.DTOs;
using Legarum.Domain.Enums;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Legarum.Infrastructure.Services;

public class DummyAiClient : IAiClient
{
    private readonly Random _random = new();
    
    // Keywords that trigger specific risk types
    private readonly Dictionary<RiskType, string[]> _riskKeywords = new()
    {
        [RiskType.DataSharing] = new[] { "share", "third party", "partners", "data", "information", "transfer", "disclosure" },
        [RiskType.AutoRenewal] = new[] { "automatic", "renewal", "renew", "subscription", "billing period", "recurring" },
        [RiskType.Arbitration] = new[] { "arbitration", "binding", "dispute", "resolve", "mediation", "court", "jury" },
        [RiskType.Termination] = new[] { "terminate", "cancel", "end", "discontinue", "suspend", "termination" },
        [RiskType.UnilateralChange] = new[] { "modify", "change", "update", "alter", "amend", "discretion", "without notice" },
        [RiskType.LimitationOfLiability] = new[] { "liability", "damages", "limitation", "disclaim", "responsible", "loss" },
        [RiskType.Confidentiality] = new[] { "confidential", "proprietary", "secret", "non-disclosure", "privacy" },
        [RiskType.Indemnification] = new[] { "indemnify", "hold harmless", "defend", "reimburse", "compensate" }
    };

    public async Task<SummaryResult> SummarizeAsync(string text, CancellationToken cancellationToken = default)
    {
        await Task.Delay(_random.Next(100, 500), cancellationToken); // Simulate processing time
        
        var sentences = ExtractSentences(text);
        var wordCount = text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
        
        // Generate key points based on text analysis
        var keyPoints = new List<string>();
        
        if (ContainsKeywords(text, "agreement", "terms", "service"))
            keyPoints.Add("Document establishes terms of service or agreement between parties");
        
        if (ContainsKeywords(text, "data", "privacy", "information", "collect"))
            keyPoints.Add("Contains provisions regarding data collection and privacy");
        
        if (ContainsKeywords(text, "payment", "fee", "charge", "billing"))
            keyPoints.Add("Includes payment terms and billing information");
        
        if (ContainsKeywords(text, "terminate", "cancel", "end"))
            keyPoints.Add("Specifies termination and cancellation procedures");
        
        if (ContainsKeywords(text, "liability", "damages", "responsible"))
            keyPoints.Add("Defines liability limitations and responsibilities");
        
        if (keyPoints.Count == 0)
            keyPoints.Add("Document contains standard contractual provisions");
        
        var summary = GenerateSummary(text, sentences);
        
        return new SummaryResult
        {
            Summary = summary,
            KeyPoints = keyPoints,
            WordCount = wordCount
        };
    }

    public async Task<RiskAnalysisResult> AnalyzeRisksAsync(string text, CancellationToken cancellationToken = default)
    {
        await Task.Delay(_random.Next(200, 700), cancellationToken); // Simulate processing time
        
        var risks = new List<RiskInfo>();
        var textLower = text.ToLower();
        
        // Analyze text for each risk type
        foreach (var (riskType, keywords) in _riskKeywords)
        {
            var matches = keywords.Where(k => textLower.Contains(k.ToLower())).ToList();
            
            if (matches.Any())
            {
                var severity = DetermineSeverity(matches.Count, riskType);
                var riskInfo = GenerateRiskInfo(riskType, severity, text, matches);
                risks.Add(riskInfo);
            }
        }
        
        // Calculate overall risk score
        decimal overallScore = 0;
        if (risks.Any())
        {
            var severityScores = risks.Select(r => r.Severity switch
            {
                RiskSeverity.Low => 25m,
                RiskSeverity.Medium => 50m,
                RiskSeverity.High => 75m,
                RiskSeverity.Critical => 100m,
                _ => 0m
            });
            overallScore = Math.Min(100, severityScores.Average() * 1.2m); // Slightly amplify for effect
        }
        
        var assessment = GenerateRiskAssessment(risks, overallScore);
        
        return new RiskAnalysisResult
        {
            Risks = risks,
            OverallRiskScore = overallScore,
            RiskAssessment = assessment
        };
    }

    public async Task<ObligationExtractionResult> ExtractObligationsAsync(string text, CancellationToken cancellationToken = default)
    {
        await Task.Delay(_random.Next(150, 600), cancellationToken); // Simulate processing time
        
        var obligations = new List<ObligationInfo>();
        var rights = new List<RightInfo>();
        
        // Extract obligations based on keywords
        if (ContainsKeywords(text, "must", "shall", "required", "obligation"))
        {
            obligations.Add(new ObligationInfo
            {
                Party = "User",
                Description = "Must comply with all terms and conditions outlined in the agreement",
                IsMandatory = true,
                ConfidenceScore = 0.85
            });
        }
        
        if (ContainsKeywords(text, "payment", "pay", "fee"))
        {
            obligations.Add(new ObligationInfo
            {
                Party = "User",
                Description = "Required to make timely payments for services",
                IsMandatory = true,
                Deadline = "Within 30 days of invoice",
                ConfidenceScore = 0.90
            });
        }
        
        if (ContainsKeywords(text, "confidential", "not disclose"))
        {
            obligations.Add(new ObligationInfo
            {
                Party = "Both parties",
                Description = "Maintain confidentiality of proprietary information",
                IsMandatory = true,
                ConfidenceScore = 0.88
            });
        }
        
        // Extract rights based on keywords
        if (ContainsKeywords(text, "may", "can", "entitled", "right"))
        {
            rights.Add(new RightInfo
            {
                Party = "User",
                Description = "May access and use the service according to the agreement",
                ConfidenceScore = 0.82
            });
        }
        
        if (ContainsKeywords(text, "terminate", "cancel"))
        {
            rights.Add(new RightInfo
            {
                Party = "User",
                Description = "Right to terminate the agreement with proper notice",
                ConfidenceScore = 0.79
            });
        }
        
        if (ContainsKeywords(text, "modify", "update", "change"))
        {
            rights.Add(new RightInfo
            {
                Party = "Service Provider",
                Description = "Reserved right to modify terms with notice to users",
                ConfidenceScore = 0.85
            });
        }
        
        return new ObligationExtractionResult
        {
            Obligations = obligations,
            Rights = rights,
            TotalObligations = obligations.Count,
            TotalRights = rights.Count
        };
    }

    public async Task<SummaryResult> SummarizeChunksAsync(IEnumerable<DocumentChunk> chunks, CancellationToken cancellationToken = default)
    {
        var fullText = string.Join(" ", chunks.Select(c => c.Text));
        return await SummarizeAsync(fullText, cancellationToken);
    }

    public async Task<RiskAnalysisResult> AnalyzeRisksChunksAsync(IEnumerable<DocumentChunk> chunks, CancellationToken cancellationToken = default)
    {
        var fullText = string.Join(" ", chunks.Select(c => c.Text));
        return await AnalyzeRisksAsync(fullText, cancellationToken);
    }

    // Helper methods
    private bool ContainsKeywords(string text, params string[] keywords)
    {
        var textLower = text.ToLower();
        return keywords.Any(k => textLower.Contains(k.ToLower()));
    }

    private List<string> ExtractSentences(string text)
    {
        var sentences = Regex.Split(text, @"(?<=[.!?])\s+")
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .ToList();
        return sentences;
    }

    private string GenerateSummary(string text, List<string> sentences)
    {
        var preview = sentences.Take(2).Any() 
            ? string.Join(" ", sentences.Take(2)) 
            : text.Substring(0, Math.Min(200, text.Length));
        
        var docType = "legal document";
        if (ContainsKeywords(text, "terms", "service")) docType = "terms of service agreement";
        if (ContainsKeywords(text, "privacy", "data protection")) docType = "privacy policy";
        if (ContainsKeywords(text, "employment", "employee")) docType = "employment contract";
        if (ContainsKeywords(text, "license", "software")) docType = "software license agreement";
        
        return $"This {docType} outlines the relationship between the parties involved. {preview}... " +
               $"The document contains {sentences.Count} main provisions covering various aspects of the agreement.";
    }

    private RiskSeverity DetermineSeverity(int matchCount, RiskType riskType)
    {
        // Some risk types are inherently more severe
        var baseSeverity = riskType switch
        {
            RiskType.Arbitration => RiskSeverity.High,
            RiskType.UnilateralChange => RiskSeverity.High,
            RiskType.DataSharing => RiskSeverity.Medium,
            RiskType.AutoRenewal => RiskSeverity.Medium,
            _ => RiskSeverity.Low
        };
        
        // Increase severity based on number of keyword matches
        if (matchCount >= 3)
        {
            return baseSeverity switch
            {
                RiskSeverity.Low => RiskSeverity.Medium,
                RiskSeverity.Medium => RiskSeverity.High,
                RiskSeverity.High => RiskSeverity.Critical,
                _ => baseSeverity
            };
        }
        
        return baseSeverity;
    }

    private RiskInfo GenerateRiskInfo(RiskType type, RiskSeverity severity, string text, List<string> matches)
    {
        var descriptions = new Dictionary<RiskType, string>
        {
            [RiskType.DataSharing] = "Your data may be shared with third parties without explicit consent for each instance",
            [RiskType.AutoRenewal] = "Subscription automatically renews and charges will occur unless cancelled in advance",
            [RiskType.Arbitration] = "Disputes must be resolved through binding arbitration, waiving right to jury trial",
            [RiskType.Termination] = "Service provider can terminate access with minimal notice period",
            [RiskType.UnilateralChange] = "Terms can be modified at any time without requiring explicit user agreement",
            [RiskType.LimitationOfLiability] = "Provider's liability is limited even in cases of negligence or service failure",
            [RiskType.Confidentiality] = "Strict confidentiality requirements that may limit business operations",
            [RiskType.Indemnification] = "User must indemnify provider against claims, potentially including provider's own negligence"
        };
        
        // Find a snippet containing one of the matched keywords
        string? referencedText = null;
        var sentences = ExtractSentences(text);
        foreach (var sentence in sentences)
        {
            if (matches.Any(m => sentence.ToLower().Contains(m.ToLower())))
            {
                referencedText = sentence.Length > 200 
                    ? sentence.Substring(0, 197) + "..." 
                    : sentence;
                break;
            }
        }
        
        return new RiskInfo
        {
            Type = type,
            Severity = severity,
            Title = $"{type} Risk Detected",
            Description = descriptions.GetValueOrDefault(type, "Potential risk identified in document terms"),
            ReferencedText = referencedText,
            ConfidenceScore = 0.75 + (_random.NextDouble() * 0.2) // 0.75 to 0.95
        };
    }

    private string GenerateRiskAssessment(List<RiskInfo> risks, decimal overallScore)
    {
        if (!risks.Any())
            return "No significant risks identified. This document appears to have standard terms with minimal risk factors.";
        
        var criticalCount = risks.Count(r => r.Severity == RiskSeverity.Critical);
        var highCount = risks.Count(r => r.Severity == RiskSeverity.High);
        
        var level = overallScore switch
        {
            <= 25 => "low",
            <= 50 => "moderate",
            <= 75 => "elevated",
            _ => "high"
        };
        
        var assessment = $"This document presents {level} risk with {risks.Count} identified risk factors. ";
        
        if (criticalCount > 0)
            assessment += $"There are {criticalCount} critical risk(s) requiring immediate attention. ";
        
        if (highCount > 0)
            assessment += $"Found {highCount} high-severity risk(s) that should be carefully reviewed. ";
        
        assessment += "Legal consultation is recommended before accepting these terms.";
        
        return assessment;
    }
}