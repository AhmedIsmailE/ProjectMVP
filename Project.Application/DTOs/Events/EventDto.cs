
using Project.Domain.Enums;

namespace Project.Application.DTOs.Events;

public sealed record EventDto(
    int Id,
    int VideoId,
    int ProcessingJobId,
    string EventType,
    string ModuleName,
    string? ExternalEventId,
    string? IncidentId,
    string? EventStage,
    string? CameraId,
    int? FrameId,
    double? TimestampSeconds,
    DateTimeOffset OccurredAt,
    EventPriority Priority,
    string? Description
);
