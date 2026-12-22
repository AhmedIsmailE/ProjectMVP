
using Project.Application.Interfaces.External;

namespace Project.Infrastructure.Storage;

public class VideoStorageService : IVideoStorageService
{
    private readonly string _storagePath;

    public VideoStorageService()
    {
        _storagePath = Path.Combine(
            AppContext.BaseDirectory,
            "Uploads",
            "Videos");

        Directory.CreateDirectory(_storagePath);
    }

    public async Task<VideoStorageInfo> SaveAsync(
        Stream fileStream,
        string originalFileName,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        var safeOriginalName = Path.GetFileName(originalFileName);

        var extension = Path.GetExtension(safeOriginalName);

        var storedFileName = $"{Guid.NewGuid()}{extension}";

        var filePath = Path.Combine(
            _storagePath,
            storedFileName);

        await using (var outputStream = new FileStream(
            filePath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            81920,
            FileOptions.Asynchronous))
        {
            await fileStream.CopyToAsync(
                outputStream,
                cancellationToken);
        }

        var fileInfo = new FileInfo(filePath);

        return new VideoStorageInfo(
            safeOriginalName,
            storedFileName,
            storedFileName,
            contentType,
            fileInfo.Length);
    }

    public Task<VideoStorageInfo?> GetVideoInfoAsync(
        string relativePath,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var filePath = Path.GetFullPath(
            Path.Combine(_storagePath, relativePath));

        var rootPath = Path.GetFullPath(_storagePath)
            .TrimEnd(Path.DirectorySeparatorChar)
            + Path.DirectorySeparatorChar;

        if (!filePath.StartsWith(
            rootPath,
            StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult<VideoStorageInfo?>(null);
        }

        if (!File.Exists(filePath))
        {
            return Task.FromResult<VideoStorageInfo?>(null);
        }

        var fileInfo = new FileInfo(filePath);

        var result = new VideoStorageInfo(
            fileInfo.Name,
            fileInfo.Name,
            relativePath,
            "application/octet-stream",
            fileInfo.Length);

        return Task.FromResult<VideoStorageInfo?>(result);
    }
}
