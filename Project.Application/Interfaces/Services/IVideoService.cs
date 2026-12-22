
using Project.Application.DTOs.Videos;

namespace Project.Application.Interfaces.Services;

public interface IVideoService
{
    Task<VideoDto> UploadAsync(
        Stream fileStream,
        string originalFileName,
        string contentType,
        CancellationToken cancellationToken = default);

    Task<VideoDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<VideoDto>> GetAllAsync(
        CancellationToken cancellationToken = default);
}
