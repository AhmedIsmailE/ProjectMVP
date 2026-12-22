
namespace Project.Application.DTOs.Observations;

public sealed record ObservationDto(
    int Id,
    int VideoId,
    int ProcessingJobId,
    int FrameId,
    double TimestampSeconds,
    string ObservationType,
    int? TrackId,
    string RawPayloadJson
);
