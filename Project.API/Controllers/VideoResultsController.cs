
using Microsoft.AspNetCore.Mvc;
using Project.Application.Interfaces.Services;
using Project.Application.Services.Videos;

namespace Project.API.Controllers;

[ApiController]
[Route("api/videos/{videoId:int}")]
public class VideoResultsController : ControllerBase
{
    private readonly IEventService _eventService;
    private readonly IAnalysisResultsService _resultsService;

    public VideoResultsController(
        IEventService eventService,
        IAnalysisResultsService resultsService)
    {
        _eventService = eventService;
        _resultsService = resultsService;
    }

    [HttpGet("events")]
    public async Task<IActionResult> GetEvents(
        int videoId,
        CancellationToken cancellationToken)
    {
        var events = await _eventService.GetByVideoIdAsync(
            videoId,
            cancellationToken);

        return Ok(events);
    }

    [HttpGet("observations")]
    public async Task<IActionResult> GetObservations(
        int videoId,
        CancellationToken cancellationToken)
    {
        var observations =
            await _resultsService.GetObservationsByVideoIdAsync(
                videoId,
                cancellationToken);

        return Ok(observations);
    }

    [HttpGet("vlm-analyses")]
    public async Task<IActionResult> GetVlmAnalyses(
        int videoId,
        CancellationToken cancellationToken)
    {
        var analyses =
            await _resultsService.GetVlmAnalysesByVideoIdAsync(
                videoId,
                cancellationToken);

        return Ok(analyses);
    }
    
}
