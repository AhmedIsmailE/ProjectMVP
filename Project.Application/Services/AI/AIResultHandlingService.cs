
using Project.Application.DTOs.AI;
using Project.Application.DTOs.VlmAnalyses;
using Project.Application.Interfaces.Repositories;
using Project.Application.Interfaces.Services;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Entities;
using Project.Domain.Enums;

namespace Project.Application.Services.AI;

public class AIResultHandlingService : IAIResultHandlingService
{
    private readonly IEventRepository _eventRepository;
    private readonly IObservationRepository _observationRepository;
    private readonly IVlmAnalysisRepository _vlmAnalysisRepository;
    private readonly IProcessingJobRepository _processingJobRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AIResultHandlingService(
        IEventRepository eventRepository,
        IObservationRepository observationRepository,
        IVlmAnalysisRepository vlmAnalysisRepository,
        IProcessingJobRepository processingJobRepository,
        IUnitOfWork unitOfWork)
    {
        _eventRepository = eventRepository;
        _observationRepository = observationRepository;
        _vlmAnalysisRepository = vlmAnalysisRepository;
        _processingJobRepository = processingJobRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task HandlePerceptionResultAsync(
        PerceptionResultRequest request,
        CancellationToken cancellationToken = default)
    {
        var job = await _processingJobRepository.GetByIdAsync(
            request.ProcessingJobId,
            cancellationToken);

        if (job is null)
        {
            throw new KeyNotFoundException(
                $"Processing job {request.ProcessingJobId} was not found.");
        }

        var events = request.Events.Select(item => new EventModel
        {
            VideoId = item.VideoId,
            ProcessingJobId = item.ProcessingJobId,
            EventType = item.EventType,
            ModuleName = item.ModuleName,
            ExternalEventId = item.ExternalEventId,
            IncidentId = item.IncidentId,
            EventStage = item.EventStage,
            CameraId = item.CameraId,
            FrameId = item.FrameId,
            TimestampSeconds = item.TimestampSeconds,
            OccurredAt = item.OccurredAt,
            Priority = item.Priority,
            Description = item.Description,
            RawPayloadJson = item.RawPayloadJson
        }).ToList();

        var observations = request.Observations.Select(item =>
            new ObservationModel
            {
                VideoId = job.VideoId,
                ProcessingJobId = request.ProcessingJobId,
                FrameId = item.FrameId,
                TimestampSeconds = item.TimestampSeconds,
                ObservationType = item.ObservationType,
                TrackId = item.TrackId,
                RawPayloadJson = item.RawPayloadJson
            }).ToList();

        if (events.Count > 0)
        {
            await _eventRepository.AddRangeAsync(
                events,
                cancellationToken);
        }

        if (observations.Count > 0)
        {
            await _observationRepository.AddRangeAsync(
                observations,
                cancellationToken);
        }

        job.Status = request.Status;
        job.ProgressPercentage = request.ProgressPercentage;

        if (request.Status == ProcessingJobStatus.Completed ||
            request.Status == ProcessingJobStatus.PartiallyCompleted ||
            request.Status == ProcessingJobStatus.Failed)
        {
            job.CompletedAt = DateTimeOffset.UtcNow;
        }

        if (request.Status == ProcessingJobStatus.Completed ||
            request.Status == ProcessingJobStatus.PartiallyCompleted)
        {
            job.ProgressPercentage = 100;
            job.ErrorMessage = null;
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<VlmAnalysisDto> HandleVlmResultAsync(
        VlmResultRequest request,
        CancellationToken cancellationToken = default)
    {
        var existingAnalysis = await _vlmAnalysisRepository.GetByEventIdAsync(
            request.EventId,
            cancellationToken);

        if (existingAnalysis is not null)
        {
            throw new InvalidOperationException(
                $"A VLM analysis already exists for event {request.EventId}.");
        }

        var analysis = new VlmAnalysisModel
        {
            EventId = request.EventId,
            Status = VlmAnalysisStatus.Completed,
            Description = request.Description,
            SegmentsJson = request.SegmentsJson,
            ChunksJson = request.ChunksJson,
            ModelVersion = request.ModelVersion,
            RawResponseJson = request.RawResponseJson,
            ProcessedAt = DateTimeOffset.UtcNow
        };

        await _vlmAnalysisRepository.AddAsync(
            analysis,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new VlmAnalysisDto(
            analysis.Id,
            analysis.EventId,
            analysis.Status,
            analysis.Description,
            analysis.SegmentsJson,
            analysis.ChunksJson,
            analysis.ModelVersion,
            analysis.ProcessedAt);
    }
}
