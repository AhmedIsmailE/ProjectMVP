using Project.Domain.Enums;
using Project.Domain.Entities;

namespace Project.Domain.Entities;

public class ProcessingJobModel
{
    public int Id { get; set; }

    public int VideoId { get; set; }

    public VideoModel? Video { get; set; }

    public ProcessingJobStatus Status { get; set; } = ProcessingJobStatus.Pending;

    public int ProgressPercentage { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public DateTimeOffset? StartedAt { get; set; }

    public DateTimeOffset? CompletedAt { get; set; }

    public string? ErrorMessage { get; set; }

    public ICollection<EventModel> Events { get; set; }
        = new List<EventModel>();

    public ICollection<ObservationModel> Observations { get; set; }
        = new List<ObservationModel>();
}
