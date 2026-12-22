
namespace Project.Application.DTOs.AI;

public sealed record RegisterObservationRequest(
    int FrameId,
    double TimestampSeconds,
    string ObservationType,
    int? TrackId,
    string RawPayloadJson
);
