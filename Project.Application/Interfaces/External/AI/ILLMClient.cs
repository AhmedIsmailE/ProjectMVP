using Project.Application.DTOs.LLM;

namespace Project.Application.Interfaces.External.AI;

public interface ILLMClient
{
    Task<LLMChatResponseDto> SendChatRequestAsync(
        LLMChatRequestDto request,
        CancellationToken cancellationToken = default);
}