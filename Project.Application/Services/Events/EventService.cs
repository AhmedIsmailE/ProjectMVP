
using Project.Application.DTOs.Events;
using Project.Application.Interfaces.Repositories;
using Project.Application.Interfaces.Services;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Entities;

namespace Project.Application.Services.Events;

public class EventService : IEventService
{
    private readonly IEventRepository _eventRepository;
    private readonly IUnitOfWork _unitOfWork;

    public EventService(
        IEventRepository eventRepository,
        IUnitOfWork unitOfWork)
    {
        _eventRepository = eventRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<EventDto>> RegisterRangeAsync(
        IReadOnlyCollection<RegisterEventRequest> requests,
        CancellationToken cancellationToken = default)
    {
        if (requests.Count == 0)
        {
            return Array.Empty<EventDto>();
        }

        foreach (var request in requests)
        {
            if (request.VideoId <= 0)
            {
                throw new ArgumentException(
                    "Video ID must be greater than zero.");
            }

            if (request.ProcessingJobId <= 0)
            {
                throw new ArgumentException(
                    "Processing job ID must be greater than zero.");
            }

            if (string.IsNullOrWhiteSpace(request.EventType))
            {
                throw new ArgumentException(
                    "Event type cannot be empty.");
            }

            if (string.IsNullOrWhiteSpace(request.ModuleName))
            {
                throw new ArgumentException(
                    "Module name cannot be empty.");
            }

            if (request.TimestampSeconds < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(requests),
                    "Timestamp cannot be negative.");
            }
        }

        var events = requests.Select(request => new EventModel
        {
            VideoId = request.VideoId,
            ProcessingJobId = request.ProcessingJobId,
            EventType = request.EventType,
            ModuleName = request.ModuleName,
            ExternalEventId = request.ExternalEventId,
            IncidentId = request.IncidentId,
            EventStage = request.EventStage,
            CameraId = request.CameraId,
            FrameId = request.FrameId,
            TimestampSeconds = request.TimestampSeconds,
            OccurredAt = request.OccurredAt,
            Priority = request.Priority,
            Description = request.Description,
            RawPayloadJson = request.RawPayloadJson
        }).ToList();

        await _eventRepository.AddRangeAsync(
            events,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return events.Select(MapToDto).ToList();
    }

    public async Task<EventDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var eventModel = await _eventRepository.GetByIdAsync(
            id,
            cancellationToken);

        return eventModel is null
            ? null
            : MapToDto(eventModel);
    }

    public async Task<IReadOnlyList<EventDto>> GetByVideoIdAsync(
        int videoId,
        CancellationToken cancellationToken = default)
    {
        var events = await _eventRepository.GetByVideoIdAsync(
            videoId,
            cancellationToken);

        return events.Select(MapToDto).ToList();
    }

    public async Task<IReadOnlyList<EventDto>>
        GetByProcessingJobIdAsync(
            int processingJobId,
            CancellationToken cancellationToken = default)
    {
        var events =
            await _eventRepository.GetByProcessingJobIdAsync(
                processingJobId,
                cancellationToken);

        return events.Select(MapToDto).ToList();
    }

    private static EventDto MapToDto(EventModel eventModel)
    {
        return new EventDto(
            eventModel.Id,
            eventModel.VideoId,
            eventModel.ProcessingJobId,
            eventModel.EventType,
            eventModel.ModuleName,
            eventModel.ExternalEventId,
            eventModel.IncidentId,
            eventModel.EventStage,
            eventModel.CameraId,
            eventModel.FrameId,
            eventModel.TimestampSeconds,
            eventModel.OccurredAt,
            eventModel.Priority,
            eventModel.Description
        );
    }
}
