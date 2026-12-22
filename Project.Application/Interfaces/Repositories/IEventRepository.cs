
using Project.Domain.Entities;

namespace Project.Application.Interfaces.Repositories;

public interface IEventRepository
{
    Task<EventModel?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EventModel>> GetByVideoIdAsync(
        int videoId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EventModel>> GetByProcessingJobIdAsync(
        int processingJobId,
        CancellationToken cancellationToken = default);

    Task AddRangeAsync(
        IEnumerable<EventModel> events,
        CancellationToken cancellationToken = default);
}
