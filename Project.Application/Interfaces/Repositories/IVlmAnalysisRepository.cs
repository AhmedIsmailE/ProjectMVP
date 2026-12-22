
using Project.Domain.Entities;

namespace Project.Application.Interfaces.Repositories;

public interface IVlmAnalysisRepository
{
    Task<VlmAnalysisModel?> GetByEventIdAsync(
        int eventId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        VlmAnalysisModel analysis,
        CancellationToken cancellationToken = default);
}
