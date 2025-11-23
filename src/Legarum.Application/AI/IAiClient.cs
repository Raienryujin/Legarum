using Legarum.Application.AI.DTOs;

namespace Legarum.Application.AI;

public interface IAiClient
{
    Task<SummaryResult> SummarizeAsync(string text, CancellationToken cancellationToken = default);
    Task<RiskAnalysisResult> AnalyzeRisksAsync(string text, CancellationToken cancellationToken = default);
    Task<ObligationExtractionResult> ExtractObligationsAsync(string text, CancellationToken cancellationToken = default);
    
    // For chunked processing of large documents
    Task<SummaryResult> SummarizeChunksAsync(IEnumerable<DocumentChunk> chunks, CancellationToken cancellationToken = default);
    Task<RiskAnalysisResult> AnalyzeRisksChunksAsync(IEnumerable<DocumentChunk> chunks, CancellationToken cancellationToken = default);
}