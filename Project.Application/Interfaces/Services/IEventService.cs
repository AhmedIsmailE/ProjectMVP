
using Project.Application.DTOs.Events;

namespace Project.Application.Interfaces.Services;

public interface IEventService
{
    Task<IReadOnlyList<EventDto>> RegisterRangeAsync(
        IReadOnlyCollection<RegisterEventRequest> requests,
        CancellationToken cancellationToken = default);

    Task<EventDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EventDto>> GetByVideoIdAsync(
        int videoId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EventDto>> GetByProcessingJobIdAsync(
        int processingJobId,
        CancellationToken cancellationToken = default);
}
