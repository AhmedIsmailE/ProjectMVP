
using Project.Domain.Entities;

namespace Project.Application.Interfaces.Repositories;

public interface IVideoRepository
{
    Task<VideoModel?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<VideoModel>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task AddAsync(
        VideoModel video,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(
        int id,
        CancellationToken cancellationToken = default);
}
