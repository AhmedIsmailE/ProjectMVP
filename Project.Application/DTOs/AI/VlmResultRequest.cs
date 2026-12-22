
namespace Project.Application.DTOs.AI;

public sealed record VlmResultRequest(
    int EventId,
    string? Description,
    string? SegmentsJson,
    string? ChunksJson,
    string? ModelVersion,
    string? RawResponseJson
);
