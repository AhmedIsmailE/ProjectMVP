
namespace Project.Application.DTOs.Videos;

public sealed record VideoDto(
    int Id,
    string OriginalFileName,
    string ContentType,
    long SizeBytes,
    double? DurationSeconds,
    DateTimeOffset UploadedAt
);
