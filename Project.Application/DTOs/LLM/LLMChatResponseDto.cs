namespace Project.Application.DTOs.LLM;

public sealed record LLMChatResponseDto(
    string Answer,
    IReadOnlyList<LLMEvidenceDto> References
);

public sealed record LLMEvidenceDto(
    string Type,
    string Url,
    int? EventId,
    string? CameraId,
    int? FrameId,
    double? TimestampSeconds
);