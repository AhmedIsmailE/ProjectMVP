
namespace Project.Application.Interfaces.External;

public interface IVideoStorageService
{
    Task<VideoStorageInfo> SaveAsync(
        Stream fileStream,
        string originalFileName,
        string contentType,
        CancellationToken cancellationToken = default);

    Task<VideoStorageInfo?> GetVideoInfoAsync(
        string relativePath,
        CancellationToken cancellationToken = default);
}

public sealed record VideoStorageInfo(
    string OriginalFileName,
    string StoredFileName,
    string RelativePath,
    string ContentType,
    long SizeBytes
);
