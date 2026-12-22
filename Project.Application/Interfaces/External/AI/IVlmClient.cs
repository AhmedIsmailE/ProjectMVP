
namespace Project.Application.Interfaces.External.AI;

public interface IVlmClient
{
    Task StartAnalysisAsync(
        VlmAnalysisRequest request,
        CancellationToken cancellationToken = default);
}

public sealed record VlmAnalysisRequest(
    int EventId,
    int VideoId,
    string RelativePath,
    string EventType,
    double? TimestampSeconds,
    double ClipStartSeconds,
    double ClipEndSeconds
);
