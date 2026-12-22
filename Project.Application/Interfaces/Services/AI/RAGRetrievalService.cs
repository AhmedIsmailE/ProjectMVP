using Project.Application.DTOs.Events;
using Project.Application.DTOs.RAG;
using Project.Application.Interfaces.Repositories;
using Project.Application.Interfaces.Services;

namespace Project.Application.Services.AI;

public class RAGRetrievalService : IRAGRetrievalService
{
    private readonly IEventRepository _eventRepository;
    private readonly IAnalysisResultsService _analysisResultsService;

    public RAGRetrievalService(
        IEventRepository eventRepository,
        IAnalysisResultsService analysisResultsService)
    {
        _eventRepository = eventRepository;
        _analysisResultsService = analysisResultsService;
    }

    public async Task<RAGContextDto> GetContextByVideoIdAsync(
        int videoId,
        CancellationToken cancellationToken = default)
    {
        if (videoId <= 0)
        {
            throw new ArgumentException(
                "Video ID must be greater than zero.",
                nameof(videoId));
        }

        // Retrieve detected events.
        var detectedEvents = await _eventRepository.GetByVideoIdAsync(
            videoId,
            cancellationToken);

        var eventDtos = detectedEvents.Select(item =>
            new EventDto(
                item.Id,
                item.VideoId,
                item.ProcessingJobId,
                item.EventType,
                item.ModuleName,
                item.ExternalEventId,
                item.IncidentId,
                item.EventStage,
                item.CameraId,
                item.FrameId,
                item.TimestampSeconds,
                item.OccurredAt,
                item.Priority,
                item.Description
            )).ToList();

        // Retrieve observations.
        var observations =
            await _analysisResultsService.GetObservationsByVideoIdAsync(
                videoId,
                cancellationToken);

        // Retrieve VLM analyses.
        var vlmAnalyses =
            await _analysisResultsService.GetVlmAnalysesByVideoIdAsync(
                videoId,
                cancellationToken);

        // Combine everything into one context.
        return new RAGContextDto(
            videoId,
            eventDtos,
            observations,
            vlmAnalyses
        );
    }
}