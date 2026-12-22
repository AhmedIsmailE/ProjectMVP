using Project.Application.DTOs.LLM;
using Project.Application.Interfaces.External.AI;
using Project.Application.Interfaces.Repositories;

namespace Project.Infrastructure.Modules.LLM;

public class MockLLMClient : ILLMClient
{
    private readonly IEventRepository _eventRepository;

    public MockLLMClient(IEventRepository eventRepository)
    {
        _eventRepository = eventRepository;
    }

    public async Task<LLMChatResponseDto> SendChatRequestAsync(
        LLMChatRequestDto request,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (request.VideoId <= 0)
            throw new ArgumentException("Invalid Video ID.");

        if (string.IsNullOrWhiteSpace(request.Question))
            throw new ArgumentException("Question cannot be empty.");

        var events = await _eventRepository.GetByVideoIdAsync(
            request.VideoId,
            cancellationToken);

        // Apply the optional camera filter.
        var filteredEvents = events
            .Where(e =>
                string.IsNullOrWhiteSpace(request.CameraId) ||
                string.Equals(
                    e.CameraId,
                    request.CameraId,
                    StringComparison.OrdinalIgnoreCase))
            // Apply the optional start timestamp.
            .Where(e =>
                !request.FromTimestampSeconds.HasValue ||
                (e.TimestampSeconds.HasValue &&
                 e.TimestampSeconds.Value >= request.FromTimestampSeconds.Value))
            // Apply the optional end timestamp.
            .Where(e =>
                !request.ToTimestampSeconds.HasValue ||
                (e.TimestampSeconds.HasValue &&
                 e.TimestampSeconds.Value <= request.ToTimestampSeconds.Value))
            .OrderBy(e => e.TimestampSeconds ?? double.MaxValue)
            .ToList();

        if (filteredEvents.Count == 0)
        {
            return new LLMChatResponseDto(
                Answer:
                    "[MOCK LLM]\n" +
                    "I couldn't find any recorded events matching your video, " +
                    "camera, and timestamp filters.",
                References: Array.Empty<LLMEvidenceDto>()
            );
        }

        var eventDescriptions = filteredEvents
            .Select(e =>
                string.IsNullOrWhiteSpace(e.Description)
                    ? e.EventType
                    : $"{e.EventType}: {e.Description}")
            .Distinct()
            .Take(10)
            .ToList();

        var answer =
            $"[MOCK LLM]\n" +
            $"I found {filteredEvents.Count} recorded event(s) matching your request.\n\n" +
            "Here is a summary of the detected events:\n" +
            string.Join("\n", eventDescriptions.Select(d => $"- {d}"));

        var references = filteredEvents
            .Take(10)
            .Select(e => new LLMEvidenceDto(
                Type: "event",
                Url: string.Empty,
                EventId: e.Id,
                CameraId: e.CameraId,
                FrameId: e.FrameId,
                TimestampSeconds: e.TimestampSeconds
            ))
            .ToList();

        return new LLMChatResponseDto(answer, references);
    }
}