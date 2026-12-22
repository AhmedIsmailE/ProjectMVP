using Project.Application.DTOs.LLM;
using Project.Application.Interfaces.External.AI;
using Project.Application.Interfaces.Repositories;
using Project.Application.Interfaces.Services;

namespace Project.Application.Services.AI;

public class LLMChatService : ILLMChatService
{
    private readonly ILLMClient _llmClient;
    private readonly IVideoRepository _videoRepository;

    public LLMChatService(
        ILLMClient llmClient,
        IVideoRepository videoRepository)
    {
        _llmClient = llmClient;
        _videoRepository = videoRepository;
    }

    public async Task<LLMChatResponseDto> SendMessageAsync(
        LLMChatRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        if (request.VideoId <= 0)
            throw new ArgumentException("Invalid Video ID.");

        if (string.IsNullOrWhiteSpace(request.Question))
            throw new ArgumentException("Question cannot be empty.");

        if (string.IsNullOrWhiteSpace(request.InputType))
            throw new ArgumentException("Input type cannot be empty.");

        if (request.FromTimestampSeconds < 0 ||
            request.ToTimestampSeconds < 0)
        {
            throw new ArgumentException("Timestamps cannot be negative.");
        }

        if (request.FromTimestampSeconds.HasValue &&
            request.ToTimestampSeconds.HasValue &&
            request.FromTimestampSeconds > request.ToTimestampSeconds)
        {
            throw new ArgumentException(
                "Start timestamp cannot be greater than end timestamp.");
        }

        if (request.ImageBase64 is not null &&
            string.IsNullOrWhiteSpace(request.ImageContentType))
        {
            throw new ArgumentException(
                "Image content type is required when an image is provided.");
        }

        if (request.ImageBase64 is null &&
            !string.IsNullOrWhiteSpace(request.ImageContentType))
        {
            throw new ArgumentException(
                "Image content type was provided without an image.");
        }

        var videoExists = await _videoRepository.ExistsAsync(
            request.VideoId,
            cancellationToken);

        if (!videoExists)
            throw new ArgumentException(
                $"Video with ID {request.VideoId} does not exist.");

        return await _llmClient.SendChatRequestAsync(
            request,
            cancellationToken);
    }
}