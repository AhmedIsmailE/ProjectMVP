
using Microsoft.AspNetCore.Mvc;
using Project.Application.Interfaces.Services;

namespace Project.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VideosController : ControllerBase
{
    private readonly IVideoService _videoService;

    public VideosController(IVideoService videoService)
    {
        _videoService = videoService;
    }

    [HttpPost("upload")]
    [RequestSizeLimit(500_000_000)]
    [RequestFormLimits(MultipartBodyLengthLimit = 500_000_000)]
    public async Task<IActionResult> Upload(
        IFormFile file,
        CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("Please select a video file.");
        }

        var allowedExtensions = new[]
        {
            ".mp4", ".avi", ".mov", ".mkv"
        };

        var extension = Path.GetExtension(file.FileName);

        if (!allowedExtensions.Contains(
            extension,
            StringComparer.OrdinalIgnoreCase))
        {
            return BadRequest("Unsupported video format.");
        }

        await using var stream = file.OpenReadStream();

        var video = await _videoService.UploadAsync(
            stream,
            file.FileName,
            file.ContentType,
            cancellationToken);

        return Ok(video);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var videos = await _videoService.GetAllAsync(
            cancellationToken);

        return Ok(videos);
    }
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
    int id,
    CancellationToken cancellationToken)
    {
        var video = await _videoService.GetByIdAsync(
            id,
            cancellationToken);

        return video is null ? NotFound() : Ok(video);
    }
}
