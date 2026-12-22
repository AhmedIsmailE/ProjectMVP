
using Microsoft.AspNetCore.Mvc;
using Project.Application.DTOs.ProcessingJobs;
using Project.Application.Interfaces.Services;

namespace Project.API.Controllers;

[ApiController]
[Route("api/processing-jobs")]
public class ProcessingJobsController : ControllerBase
{
    private readonly IProcessingJobService _processingJobService;

    public ProcessingJobsController(
        IProcessingJobService processingJobService)
    {
        _processingJobService = processingJobService;
    }

    [HttpPost]
    public async Task<IActionResult> Start(
        StartProcessingJobRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var job = await _processingJobService.CreateAsync(
                    request,
                    cancellationToken);

            return AcceptedAtAction(
                    nameof(GetById),
                    new { id = job.Id },
                    job);
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(new { message = exception.Message });
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new { message = exception.Message });
        }
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var job = await _processingJobService.GetByIdAsync(
            id,
            cancellationToken);

        return job is null ? NotFound() : Ok(job);
    }

    [HttpGet("video/{videoId:int}")]
    public async Task<IActionResult> GetByVideoId(
        int videoId,
        CancellationToken cancellationToken)
    {
        var jobs = await _processingJobService.GetByVideoIdAsync(
            videoId,
            cancellationToken);

        return Ok(jobs);
    }
}
