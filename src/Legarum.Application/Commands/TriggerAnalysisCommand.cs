namespace Legarum.Application.Commands;

public record TriggerAnalysisCommand
{
    public Guid DocumentId { get; init; }
}

public interface ITriggerAnalysisHandler
{
    Task<bool> HandleAsync(TriggerAnalysisCommand command, CancellationToken cancellationToken = default);
}

// We'll implement this handler in Phase 7 when we have the analysis pipeline
public class TriggerAnalysisHandler : ITriggerAnalysisHandler
{
    public Task<bool> HandleAsync(TriggerAnalysisCommand command, CancellationToken cancellationToken = default)
    {
        // Placeholder - will be implemented when we have the analysis pipeline
        throw new NotImplementedException("Analysis pipeline not yet implemented");
    }
}