
using Microsoft.EntityFrameworkCore;
using Project.Application.Interfaces.Repositories;
using Project.Domain.Entities;
using Project.Infrastructure.Persistence;

namespace Project.Infrastructure.Repositories;

public class EventRepository : IEventRepository
{
    private readonly ProjectDbContext _context;

    public EventRepository(ProjectDbContext context)
    {
        _context = context;
    }

    public async Task<EventModel?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Events
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<EventModel>> GetByVideoIdAsync(
        int videoId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Events
            .AsNoTracking()
            .Where(e => e.VideoId == videoId)
            .OrderBy(e => e.TimestampSeconds)
            .ThenBy(e => e.OccurredAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<EventModel>> GetByProcessingJobIdAsync(
        int processingJobId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Events
            .AsNoTracking()
            .Where(e => e.ProcessingJobId == processingJobId)
            .OrderBy(e => e.TimestampSeconds)
            .ThenBy(e => e.OccurredAt)
            .ToListAsync(cancellationToken);
    }

    public async Task AddRangeAsync(
        IEnumerable<EventModel> events,
        CancellationToken cancellationToken = default)
    {
        await _context.Events.AddRangeAsync(events, cancellationToken);
    }
}
