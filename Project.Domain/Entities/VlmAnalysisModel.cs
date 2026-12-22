
using Project.Domain.Entities;
using Project.Domain.Enums;

namespace Project.Domain.Entities;

public class VlmAnalysisModel
{
    public int Id { get; set; }

    public int EventId { get; set; }

    public VlmAnalysisStatus Status { get; set; } = VlmAnalysisStatus.Pending;

    public string? Description { get; set; }

    // Preserve the VLM segments and chunks.
    public string? SegmentsJson { get; set; }

    public string? ChunksJson { get; set; }

    public string? ModelVersion { get; set; }

    public string? RawResponseJson { get; set; }

    public DateTimeOffset? ProcessedAt { get; set; }

    public EventModel? Event { get; set; }
}
