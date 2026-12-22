
using Project.Domain.Entities;

namespace Project.Application.Interfaces.Repositories;

public interface IObservationRepository
{
    Task<IReadOnlyList<ObservationModel>> GetByProcessingJobIdAsync(
        int processingJobId,
        CancellationToken cancellationToken = default);

    Task AddRangeAsync(
        IEnumerable<ObservationModel> observations,
        CancellationToken cancellationToken = default);
}
