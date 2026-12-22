
namespace Project.Application.Interfaces.External.AI;

public interface IPerceptionClient
{
    Task StartProcessingAsync(
        PerceptionProcessingRequest request,
        CancellationToken cancellationToken = default);
}

public sealed record PerceptionProcessingRequest(
    int ProcessingJobId,
    int VideoId,
    string RelativePath
);
