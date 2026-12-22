
using Project.Application.DTOs.Observations;
using Project.Application.DTOs.VlmAnalyses;

namespace Project.Application.Interfaces.Services;

public interface IAnalysisResultsService
{
    Task<IReadOnlyList<ObservationDto>> GetObservationsByVideoIdAsync(
        int videoId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<VlmAnalysisDto>> GetVlmAnalysesByVideoIdAsync(
        int videoId,
        CancellationToken cancellationToken = default);
}
