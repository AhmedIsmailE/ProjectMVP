using Project.Application.DTOs.ProcessingJobs;
using Project.Application.DTOs.Videos;
using Project.Application.Interfaces.External;
using Project.Application.Interfaces.Repositories;
using Project.Application.Interfaces.Services;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Entities;

namespace Project.Application.Services.Videos;

public class VideoService : IVideoService
{
    private readonly IVideoRepository _videoRepository;
    private readonly IVideoStorageService _videoStorageService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IProcessingJobService _processingJobService;

    public VideoService(
    IVideoRepository videoRepository,
    IVideoStorageService videoStorageService,
    IUnitOfWork unitOfWork,
    IProcessingJobService processingJobService)
    {
        _videoRepository = videoRepository;
        _videoStorageService = videoStorageService;
        _unitOfWork = unitOfWork;
        _processingJobService = processingJobService;
    }

    public async Task<VideoDto> UploadAsync(
        Stream fileStream,
        string originalFileName,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        var videoInfo = await _videoStorageService.SaveAsync(
            fileStream,
            originalFileName,
            contentType,
            cancellationToken);

        var video = new VideoModel
        {
            OriginalFileName = videoInfo.OriginalFileName,
            StoredFileName = videoInfo.StoredFileName,
            RelativePath = videoInfo.RelativePath,
            ContentType = videoInfo.ContentType,
            SizeBytes = videoInfo.SizeBytes,
            UploadedAt = DateTimeOffset.UtcNow
        };

        await _videoRepository.AddAsync(
            video,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(
    cancellationToken);

        await _processingJobService.CreateAsync(
            new StartProcessingJobRequest(video.Id),
            cancellationToken);

        return MapToDto(video);
    }

    public async Task<VideoDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var video = await _videoRepository.GetByIdAsync(
            id,
            cancellationToken);

        return video is null ? null : MapToDto(video);
    }

    public async Task<IReadOnlyList<VideoDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var videos = await _videoRepository.GetAllAsync(
            cancellationToken);

        return videos.Select(MapToDto).ToList();
    }

    private static VideoDto MapToDto(VideoModel video)
    {
        return new VideoDto(
            video.Id,
            video.OriginalFileName,
            video.ContentType,
            video.SizeBytes,
            video.DurationSeconds,
            video.UploadedAt
        );
    }
}
