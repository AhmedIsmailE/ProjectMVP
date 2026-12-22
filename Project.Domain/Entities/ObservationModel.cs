
using Project.Domain.Entities;

namespace Project.Domain.Entities;

public class ObservationModel
{
    public int Id { get; set; }

    public int VideoId { get; set; }

    public int ProcessingJobId { get; set; }

    public int FrameId { get; set; }

    public double TimestampSeconds { get; set; }

    public string ObservationType { get; set; } = string.Empty;
    public VideoModel? Video { get; set; }
    public int? TrackId { get; set; }

    // Original detection/observation data.
    public string RawPayloadJson { get; set; } = "{}";

    public ProcessingJobModel? ProcessingJob { get; set; }
}
