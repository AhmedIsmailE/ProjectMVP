
using Project.Domain.Enums;

namespace Project.Application.DTOs.VlmAnalyses;

public sealed record VlmAnalysisDto(
    int Id,
    int EventId,
    VlmAnalysisStatus Status,
    string? Description,
    string? SegmentsJson,
    string? ChunksJson,
    string? ModelVersion,
    DateTimeOffset? ProcessedAt
);
