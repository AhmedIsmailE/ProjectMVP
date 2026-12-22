using Project.Application.DTOs.ProcessingJobs;
using Project.Application.Interfaces.External.AI;
using Project.Application.Interfaces.Repositories;
using Project.Application.Interfaces.Services;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Entities;
using Project.Domain.Enums;

namespace Project.Application.Services.ProcessingJobs;

public class ProcessingJobService : IProcessingJobService
{
    private readonly IProcessingJobRepository _processingJobRepository;
    private readonly IVideoRepository _videoRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPerceptionClient _perceptionClient;

    public ProcessingJobService(
        IProcessingJobRepository processingJobRepository,
        IVideoRepository videoRepository,
        IUnitOfWork unitOfWork,
        IPerceptionClient perceptionClient)
    {
        _processingJobRepository = processingJobRepository;
        _videoRepository = videoRepository;
        _unitOfWork = unitOfWork;
        _perceptionClient = perceptionClient;
    }

    public async Task<ProcessingJobDto> CreateAsync(
        StartProcessingJobRequest request,
        CancellationToken cancellationToken = default)
    {
        var video = await _videoRepository.GetByIdAsync(
            request.VideoId,
            cancellationToken);

        if (video is null)
        {
            throw new KeyNotFoundException(
                $"Video with ID {request.VideoId} was not found.");
        }

        var existingJobs =
            await _processingJobRepository.GetByVideoIdAsync(
                request.VideoId,
                cancellationToken);

        var hasActiveJob = existingJobs.Any(job =>
            job.Status == ProcessingJobStatus.Pending ||
            job.Status == ProcessingJobStatus.Processing);

        if (hasActiveJob)
        {
            throw new InvalidOperationException(
                "This video already has an active processing job.");
        }

        var job = new ProcessingJobModel
        {
            VideoId = video.Id,
            Status = ProcessingJobStatus.Pending,
            ProgressPercentage = 0,
            CreatedAt = DateTimeOffset.UtcNow
        };

        await _processingJobRepository.AddAsync(
            job,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(job);
    }

    public async Task<ProcessingJobDto> ProcessAsync(
        int jobId,
        CancellationToken cancellationToken = default)
    {
        var job = await _processingJobRepository.GetByIdAsync(
            jobId,
            cancellationToken);

        if (job is null)
        {
            throw new KeyNotFoundException(
                $"Processing job with ID {jobId} was not found.");
        }

        if (job.Status != ProcessingJobStatus.Pending)
        {
            throw new InvalidOperationException(
                $"Processing job {jobId} cannot be started because its status is {job.Status}.");
        }

        var video = await _videoRepository.GetByIdAsync(
            job.VideoId,
            cancellationToken);

        if (video is null)
        {
            throw new KeyNotFoundException(
                $"Video with ID {job.VideoId} was not found.");
        }

        try
        {
            job.Status = ProcessingJobStatus.Processing;
            job.StartedAt = DateTimeOffset.UtcNow;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await _perceptionClient.StartProcessingAsync(
                new PerceptionProcessingRequest(
                    job.Id,
                    video.Id,
                    video.RelativePath),
                cancellationToken);
        }
        catch (Exception exception)
        {
            job.Status = ProcessingJobStatus.Failed;
            job.CompletedAt = DateTimeOffset.UtcNow;
            job.ErrorMessage = exception.Message;

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return MapToDto(job);
    }

    public async Task<ProcessingJobDto> StartAsync(
        StartProcessingJobRequest request,
        CancellationToken cancellationToken = default)
    {
        var job = await CreateAsync(request, cancellationToken);

        return await ProcessAsync(job.Id, cancellationToken);
    }

    public async Task<ProcessingJobDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var job = await _processingJobRepository.GetByIdAsync(
            id,
            cancellationToken);

        return job is null ? null : MapToDto(job);
    }

    public async Task<IReadOnlyList<ProcessingJobDto>> GetByVideoIdAsync(
        int videoId,
        CancellationToken cancellationToken = default)
    {
        var jobs = await _processingJobRepository.GetByVideoIdAsync(
            videoId,
            cancellationToken);

        return jobs.Select(MapToDto).ToList();
    }

    public async Task<ProcessingJobDto> UpdateStatusAsync(
        int id,
        ProcessingJobStatus status,
        int progressPercentage,
        string? errorMessage = null,
        CancellationToken cancellationToken = default)
    {
        if (progressPercentage < 0 || progressPercentage > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(progressPercentage),
                "Progress must be between 0 and 100.");
        }

        var job = await _processingJobRepository.GetByIdAsync(
            id,
            cancellationToken);

        if (job is null)
        {
            throw new KeyNotFoundException(
                $"Processing job with ID {id} was not found.");
        }

        var isTerminal =
            job.Status == ProcessingJobStatus.Completed ||
            job.Status == ProcessingJobStatus.PartiallyCompleted ||
            job.Status == ProcessingJobStatus.Failed;

        if (isTerminal)
        {
            throw new InvalidOperationException(
                "A completed or failed job cannot be updated.");
        }

        var isValidTransition =
            job.Status == status ||
            (job.Status == ProcessingJobStatus.Pending &&
             (status == ProcessingJobStatus.Processing ||
              status == ProcessingJobStatus.Failed)) ||
            (job.Status == ProcessingJobStatus.Processing &&
             (status == ProcessingJobStatus.Completed ||
              status == ProcessingJobStatus.PartiallyCompleted ||
              status == ProcessingJobStatus.Failed));

        if (!isValidTransition)
        {
            throw new InvalidOperationException(
                $"Invalid job status transition: {job.Status} -> {status}.");
        }

        job.Status = status;
        job.ProgressPercentage = progressPercentage;

        if (status == ProcessingJobStatus.Processing &&
            job.StartedAt is null)
        {
            job.StartedAt = DateTimeOffset.UtcNow;
        }

        if (status == ProcessingJobStatus.Completed ||
            status == ProcessingJobStatus.PartiallyCompleted)
        {
            job.ProgressPercentage = 100;
            job.CompletedAt = DateTimeOffset.UtcNow;
            job.ErrorMessage = null;
        }

        if (status == ProcessingJobStatus.Failed)
        {
            job.CompletedAt = DateTimeOffset.UtcNow;
            job.ErrorMessage = errorMessage;
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(job);
    }

    private static ProcessingJobDto MapToDto(
        ProcessingJobModel job)
    {
        return new ProcessingJobDto(
            job.Id,
            job.VideoId,
            job.Status,
            job.ProgressPercentage,
            job.CreatedAt,
            job.StartedAt,
            job.CompletedAt,
            job.ErrorMessage);
    }
}