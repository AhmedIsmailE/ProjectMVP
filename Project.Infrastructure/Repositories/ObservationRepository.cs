
using Microsoft.EntityFrameworkCore;
using Project.Application.Interfaces.Repositories;
using Project.Domain.Entities;
using Project.Infrastructure.Persistence;

namespace Project.Infrastructure.Repositories;

public class ObservationRepository : IObservationRepository
{
    private readonly ProjectDbContext _context;

    public ObservationRepository(ProjectDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<ObservationModel>> GetByProcessingJobIdAsync(
        int processingJobId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Observations
            .AsNoTracking()
            .Where(o => o.ProcessingJobId == processingJobId)
            .OrderBy(o => o.FrameId)
            .ThenBy(o => o.TimestampSeconds)
            .ToListAsync(cancellationToken);
    }

    public async Task AddRangeAsync(
        IEnumerable<ObservationModel> observations,
        CancellationToken cancellationToken = default)
    {
        await _context.Observations.AddRangeAsync(observations, cancellationToken);
    }
}
