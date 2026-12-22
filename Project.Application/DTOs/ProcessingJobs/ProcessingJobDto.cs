
using Project.Domain.Enums;

namespace Project.Application.DTOs.ProcessingJobs;

public sealed record ProcessingJobDto(
    int Id,
    int VideoId,
    ProcessingJobStatus Status,
    int ProgressPercentage,
    DateTimeOffset CreatedAt,
    DateTimeOffset? StartedAt,
    DateTimeOffset? CompletedAt,
    string? ErrorMessage
);
