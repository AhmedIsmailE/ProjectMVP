
using Project.Application.DTOs.Events;
using Project.Domain.Enums;

namespace Project.Application.DTOs.AI;

public sealed record PerceptionResultRequest(
    int ProcessingJobId,
    ProcessingJobStatus Status,
    int ProgressPercentage,
    IReadOnlyList<RegisterEventRequest> Events,
    IReadOnlyList<RegisterObservationRequest> Observations
);
