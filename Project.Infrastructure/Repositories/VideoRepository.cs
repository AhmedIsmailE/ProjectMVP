
using Microsoft.EntityFrameworkCore;
using Project.Application.Interfaces.Repositories;
using Project.Domain.Entities;
using Project.Infrastructure.Persistence;

namespace Project.Infrastructure.Repositories;

public class VideoRepository : IVideoRepository
{
    private readonly ProjectDbContext _context;

    public VideoRepository(ProjectDbContext context)
    {
        _context = context;
    }

    public async Task<VideoModel?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Videos
            .FirstOrDefaultAsync(v => v.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<VideoModel>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Videos
            .AsNoTracking()
            .OrderByDescending(v => v.UploadedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        VideoModel video,
        CancellationToken cancellationToken = default)
    {
        await _context.Videos.AddAsync(video, cancellationToken);
    }

    public async Task<bool> ExistsAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Videos
            .AnyAsync(v => v.Id == id, cancellationToken);
    }
}
