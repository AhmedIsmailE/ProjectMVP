namespace Project.Application.DTOs.LLM;

public sealed record LLMChatRequestDto(
    int VideoId,
    string Question,
    string InputType,
    string? ImageBase64,
    string? ImageContentType,
    string? CameraId = null,
    double? FromTimestampSeconds = null,
    double? ToTimestampSeconds = null
);