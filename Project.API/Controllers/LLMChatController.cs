using Microsoft.AspNetCore.Mvc;
using Project.Application.DTOs.LLM;
using Project.Application.Interfaces.Services;

namespace Project.API.Controllers;

[ApiController]
[Route("api/llm/chat")]
public class LLMChatController : ControllerBase
{
    private readonly ILLMChatService _chatService;

    public LLMChatController(ILLMChatService chatService)
    {
        _chatService = chatService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(LLMChatResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<LLMChatResponseDto>> SendMessage(
        [FromBody] LLMChatRequestDto request,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await _chatService.SendMessageAsync(
                request,
                cancellationToken);

            return Ok(response);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}