using System.Net.Http.Json;
using Project.Application.DTOs.LLM;
using Project.Application.Interfaces.External.AI;
using Microsoft.Extensions.Configuration;

namespace Project.Infrastructure.Modules.LLM;

public class LLMClient : ILLMClient
{
    private readonly HttpClient _httpClient;
    private readonly string _chatEndpoint;

    public LLMClient(
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _httpClient = httpClient;

        _chatEndpoint =
            configuration["LLM:ChatEndpoint"]
            ?? "api/chat";
    }

    public async Task<LLMChatResponseDto> SendChatRequestAsync(
        LLMChatRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.PostAsJsonAsync(
            _chatEndpoint,
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<LLMChatResponseDto>(
                cancellationToken: cancellationToken);

        return result ?? throw new InvalidOperationException(
            "LLM module returned an empty response.");
    }
}