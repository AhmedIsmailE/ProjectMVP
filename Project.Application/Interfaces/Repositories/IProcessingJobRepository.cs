using Project.Domain.Entities;

namespace Project.Application.Interfaces.Repositories;

public interface IProcessingJobRepository
{
    Task<ProcessingJobModel?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ProcessingJobModel>> GetByVideoIdAsync(
        int videoId,
        CancellationToken cancellationToken = default);

    Task<ProcessingJobModel?> GetNextPendingAsync(
        CancellationToken cancellationToken = default);

    Task AddAsync(
        ProcessingJobModel job,
        CancellationToken cancellationToken = default);
}