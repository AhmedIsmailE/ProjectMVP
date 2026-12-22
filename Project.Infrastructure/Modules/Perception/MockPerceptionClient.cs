
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Project.Application.DTOs.AI;
using Project.Application.DTOs.Events;
using Project.Application.Interfaces.External.AI;
using Project.Application.Interfaces.Repositories;
using Project.Application.Interfaces.Services;
using Project.Domain.Enums;

namespace Project.Infrastructure.Modules.Perception;

public class MockPerceptionClient : IPerceptionClient
{
    private readonly ILogger<MockPerceptionClient> _logger;
    private readonly IAIResultHandlingService _resultHandler;
    private readonly IEventRepository _eventRepository;
    private readonly IVlmClient _vlmClient;

    public MockPerceptionClient(
    ILogger<MockPerceptionClient> logger,
    IAIResultHandlingService resultHandler,
    IEventRepository eventRepository,
    IVlmClient vlmClient)
    {
        _logger = logger;
        _resultHandler = resultHandler;
        _eventRepository = eventRepository;
        _vlmClient = vlmClient;
    }

    public async Task StartProcessingAsync(
        PerceptionProcessingRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Mock Perception started Job {JobId}",
            request.ProcessingJobId);

        await Task.Delay(2000, cancellationToken);

        var observations = new List<RegisterObservationRequest>
        {
            new(
                1,
                1.5,
                "person_detected",
                1,
                JsonSerializer.Serialize(new
                {
                    confidence = 0.96,
                    boundingBox = new[] { 120, 80, 240, 420 }
                })
            ),
            new(
                2,
                3.0,
                "person_moving",
                1,
                JsonSerializer.Serialize(new
                {
                    confidence = 0.91,
                    movement = "walking"
                })
            )
        };


        var events = new List<RegisterEventRequest>
        {
            // Perception
            new(
                request.VideoId,
                request.ProcessingJobId,
                "loitering",
                "Perception",
                "MOCK-LOITERING-001",
                "MOCK-INCIDENT-001",
                "warning",
                "CAM-01",
                2,
                3.0,
                DateTimeOffset.UtcNow,
                EventPriority.Medium,
                "Mock loitering event detected.",
                JsonSerializer.Serialize(new
                {
                    confidence = 0.88,
                    trackId = 1,
                    durationSeconds = 3
                })
            ),

            // Fight Detection
            new(
                request.VideoId,
                request.ProcessingJobId,
                "fight",
                "FightDetection",
                "MOCK-FIGHT-001",
                "MOCK-INCIDENT-002",
                "alarm",
                "CAM-01",
                10,
                8.5,
                DateTimeOffset.UtcNow,
                EventPriority.High,
                "Mock fight detected between two people.",
                JsonSerializer.Serialize(new
                {
                    confidence = 0.94,
                    involvedTracks = new[] { 1, 2 }
                })
            ),

            // Fall Detection
            new(
                request.VideoId,
                request.ProcessingJobId,
                "fall",
                "FallDetection",
                "MOCK-FALL-001",
                "MOCK-INCIDENT-003",
                "alarm",
                "CAM-01",
                15,
                12.0,
                DateTimeOffset.UtcNow,
                EventPriority.High,
                "Mock person fall detected.",
                JsonSerializer.Serialize(new
                {
                    confidence = 0.97,
                    trackId = 1
                })
            ),

            // Intrusion Detection
            new(
                request.VideoId,
                request.ProcessingJobId,
                "intrusion",
                "IntrusionDetection",
                "MOCK-INTRUSION-001",
                "MOCK-INCIDENT-004",
                "alarm",
                "CAM-02",
                20,
                16.0,
                DateTimeOffset.UtcNow,
                EventPriority.High,
                "Mock restricted-zone intrusion detected.",
                JsonSerializer.Serialize(new
                {
                    confidence = 0.91,
                    trackId = 3,
                    zoneId = "RESTRICTED-ZONE-01"
                })
            ),

            // Abandoned Object Detection
            new(
                request.VideoId,
                request.ProcessingJobId,
                "abandoned_object",
                "AOD",
                "MOCK-AOD-001",
                "MOCK-INCIDENT-005",
                "warning",
                "CAM-02",
                25,
                20.0,
                DateTimeOffset.UtcNow,
                EventPriority.Medium,
                "Mock abandoned object detected.",
                JsonSerializer.Serialize(new
                {
                    confidence = 0.89,
                    objectId = 7,
                    trackId = 3,
                    status = "unattended"
                })
            )
        };


        var result = new PerceptionResultRequest(
            request.ProcessingJobId,
            ProcessingJobStatus.Completed,
            100,
            events,
            observations);

        await _resultHandler.HandlePerceptionResultAsync(
            result,
            cancellationToken);
        // Retrieve persisted events so we have their database IDs.
        var savedEvents =
            await _eventRepository.GetByProcessingJobIdAsync(
                request.ProcessingJobId,
                cancellationToken);

        // Only send high-priority events to VLM.
        var importantEvents = savedEvents.Where(
            e => e.Priority == EventPriority.High);

        foreach (var detectedEvent in importantEvents)
        {
            var timestamp = detectedEvent.TimestampSeconds ?? 0;

            try
            {
                await _vlmClient.StartAnalysisAsync(
                    new VlmAnalysisRequest(
                        EventId: detectedEvent.Id,
                        VideoId: detectedEvent.VideoId,
                        RelativePath: request.RelativePath,
                        EventType: detectedEvent.EventType,
                        TimestampSeconds: detectedEvent.TimestampSeconds,
                        ClipStartSeconds: Math.Max(0, timestamp - 5),
                        ClipEndSeconds: timestamp + 5
                    ),
                    cancellationToken);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception exception)
            {
                // A VLM failure should not invalidate successful Perception results.
                _logger.LogError(
                    exception,
                    "Mock VLM failed for Event {EventId}",
                    detectedEvent.Id);
            }
        }

        _logger.LogInformation(
            "Mock Perception completed Job {JobId}",
            request.ProcessingJobId);
    }
}
