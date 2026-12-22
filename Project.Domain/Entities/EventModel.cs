using Project.Domain.Enums;
using Project.Domain.Entities;

namespace Project.Domain.Entities;

public class EventModel
{
    public int Id { get; set; }

    public int VideoId { get; set; }

    public int ProcessingJobId { get; set; }

    public string EventType { get; set; } = string.Empty;

    public string ModuleName { get; set; } = string.Empty;

    public string? ExternalEventId { get; set; }

    // Particularly useful for AOD lifecycle updates.
    public string? IncidentId { get; set; }

    public string? EventStage { get; set; }

    public string? CameraId { get; set; }

    public int? FrameId { get; set; }
    public VideoModel? Video { get; set; }
    public double? TimestampSeconds { get; set; }

    public DateTimeOffset OccurredAt { get; set; }

    public EventPriority Priority { get; set; } = EventPriority.Normal;

    public string? Description { get; set; }

    // Preserve the original AI module response.
    public string RawPayloadJson { get; set; } = "{}";

    public ProcessingJobModel? ProcessingJob { get; set; }

    public VlmAnalysisModel? VlmAnalysis { get; set; }
}
