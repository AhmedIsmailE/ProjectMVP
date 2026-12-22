
using Project.Application.DTOs.AI;
using Project.Application.DTOs.VlmAnalyses;

namespace Project.Application.Interfaces.Services;

public interface IAIResultHandlingService
{
    Task HandlePerceptionResultAsync(
        PerceptionResultRequest request,
        CancellationToken cancellationToken = default);

    Task<VlmAnalysisDto> HandleVlmResultAsync(
        VlmResultRequest request,
        CancellationToken cancellationToken = default);
}
