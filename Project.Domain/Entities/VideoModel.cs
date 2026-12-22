
using Project.Domain.Entities;

namespace Project.Domain.Entities;

public class VideoModel
{
    public int Id { get; set; }

    public string OriginalFileName { get; set; } = string.Empty;

    public string StoredFileName { get; set; } = string.Empty;

    // Relative path inside our configured video storage directory.
    public string RelativePath { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public long SizeBytes { get; set; }

    public double? DurationSeconds { get; set; }

    public DateTimeOffset UploadedAt { get; set; } = DateTimeOffset.UtcNow;

    public ICollection<ProcessingJobModel> ProcessingJobs { get; set; }
        = new List<ProcessingJobModel>();
}
