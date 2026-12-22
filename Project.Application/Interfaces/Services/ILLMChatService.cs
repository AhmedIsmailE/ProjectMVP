using Project.Application.DTOs.LLM;

namespace Project.Application.Interfaces.Services;

public interface ILLMChatService
{
    Task<LLMChatResponseDto> SendMessageAsync(
        LLMChatRequestDto request,
        CancellationToken cancellationToken = default);
}