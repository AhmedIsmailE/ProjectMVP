
using Project.Application.DTOs.Observations;
using Project.Application.DTOs.VlmAnalyses;
using Project.Application.Interfaces.Repositories;
using Project.Application.Interfaces.Services;

namespace Project.Application.Services.AI;

public class AnalysisResultsService : IAnalysisResultsService
{
    private readonly IProcessingJobRepository _jobRepository;
    private readonly IObservationRepository _observationRepository;
    private readonly IEventRepository _eventRepository;
    private readonly IVlmAnalysisRepository _vlmAnalysisRepository;

    public AnalysisResultsService(
        IProcessingJobRepository jobRepository,
        IObservationRepository observationRepository,
        IEventRepository eventRepository,
        IVlmAnalysisRepository vlmAnalysisRepository)
    {
        _jobRepository = jobRepository;
        _observationRepository = observationRepository;
        _eventRepository = eventRepository;
        _vlmAnalysisRepository = vlmAnalysisRepository;
    }

    public async Task<IReadOnlyList<ObservationDto>>
        GetObservationsByVideoIdAsync(
            int videoId,
            CancellationToken cancellationToken = default)
    {
        var jobs = await _jobRepository.GetByVideoIdAsync(
            videoId,
            cancellationToken);

        var observations = new List<ObservationDto>();

        foreach (var job in jobs)
        {
            var jobObservations =
                await _observationRepository.GetByProcessingJobIdAsync(
                    job.Id,
                    cancellationToken);

            observations.AddRange(jobObservations.Select(item =>
                new ObservationDto(
                    item.Id,
                    item.VideoId,
                    item.ProcessingJobId,
                    item.FrameId,
                    item.TimestampSeconds,
                    item.ObservationType,
                    item.TrackId,
                    item.RawPayloadJson)));
        }

        return observations;
    }

    public async Task<IReadOnlyList<VlmAnalysisDto>>
        GetVlmAnalysesByVideoIdAsync(
            int videoId,
            CancellationToken cancellationToken = default)
    {
        var events = await _eventRepository.GetByVideoIdAsync(
            videoId,
            cancellationToken);

        var analyses = new List<VlmAnalysisDto>();

        foreach (var detectedEvent in events)
        {
            var analysis =
                await _vlmAnalysisRepository.GetByEventIdAsync(
                    detectedEvent.Id,
                    cancellationToken);

            if (analysis is null)
                continue;

            analyses.Add(new VlmAnalysisDto(
                analysis.Id,
                analysis.EventId,
                analysis.Status,
                analysis.Description,
                analysis.SegmentsJson,
                analysis.ChunksJson,
                analysis.ModelVersion,
                analysis.ProcessedAt));
        }

        return analyses;
    }
}
