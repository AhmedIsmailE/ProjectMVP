using Project.Application.DTOs.ProcessingJobs;
using Project.Domain.Enums;

namespace Project.Application.Interfaces.Services;

public interface IProcessingJobService
{
    Task<ProcessingJobDto> CreateAsync(
        StartProcessingJobRequest request,
        CancellationToken cancellationToken = default);

    Task<ProcessingJobDto> ProcessAsync(
        int jobId,
        CancellationToken cancellationToken = default);

    // Kept temporarily for compatibility with the existing controller.
    Task<ProcessingJobDto> StartAsync(
        StartProcessingJobRequest request,
        CancellationToken cancellationToken = default);

    Task<ProcessingJobDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ProcessingJobDto>> GetByVideoIdAsync(
        int videoId,
        CancellationToken cancellationToken = default);

    Task<ProcessingJobDto> UpdateStatusAsync(
        int id,
        ProcessingJobStatus status,
        int progressPercentage,
        string? errorMessage = null,
        CancellationToken cancellationToken = default);
}