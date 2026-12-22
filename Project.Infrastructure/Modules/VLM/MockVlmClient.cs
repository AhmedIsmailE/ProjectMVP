
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Project.Application.DTOs.AI;
using Project.Application.DTOs.VlmAnalyses;
using Project.Application.Interfaces.External.AI;
using Project.Application.Interfaces.Services;

namespace Project.Infrastructure.Modules.VLM;

public class MockVlmClient : IVlmClient
{
    private readonly ILogger<MockVlmClient> _logger;
    private readonly IAIResultHandlingService _resultHandler;

    public MockVlmClient(
        ILogger<MockVlmClient> logger,
        IAIResultHandlingService resultHandler)
    {
        _logger = logger;
        _resultHandler = resultHandler;
    }

    public async Task StartAnalysisAsync(
        VlmAnalysisRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Mock VLM started analysis for Event {EventId}",
            request.EventId);

        await Task.Delay(1500, cancellationToken);

        var description =
            $"Mock VLM analysis: A {request.EventType} incident " +
            $"was detected around {request.TimestampSeconds ?? 0:F1} seconds. " +
            "The video segment contains visual evidence relevant to this event.";

        var result = new VlmResultRequest(
            EventId: request.EventId,
            Description: description,
            SegmentsJson: JsonSerializer.Serialize(new
            {
                startSeconds = request.ClipStartSeconds,
                endSeconds = request.ClipEndSeconds,
                summary = "Mock video segment containing the detected incident."
            }),
            ChunksJson: JsonSerializer.Serialize(new[]
            {
                new
                {
                    timestampSeconds = request.TimestampSeconds ?? 0,
                    description = description
                }
            }),
            ModelVersion: "Mock-VLM-1.0",
            RawResponseJson: JsonSerializer.Serialize(new
            {
                model = "Mock-VLM-1.0",
                eventType = request.EventType,
                confidence = 0.95
            })
        );

        await _resultHandler.HandleVlmResultAsync(
            result,
            cancellationToken);

        _logger.LogInformation(
            "Mock VLM completed analysis for Event {EventId}",
            request.EventId);
    }
}
