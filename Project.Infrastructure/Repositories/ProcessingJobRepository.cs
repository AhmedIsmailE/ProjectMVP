
using Microsoft.EntityFrameworkCore;
using Project.Application.Interfaces.Repositories;
using Project.Domain.Entities;
using Project.Domain.Enums;
using Project.Infrastructure.Persistence;

namespace Project.Infrastructure.Repositories;

public class ProcessingJobRepository : IProcessingJobRepository
{
    private readonly ProjectDbContext _context;

    public ProcessingJobRepository(ProjectDbContext context)
    {
        _context = context;
    }

    public async Task<ProcessingJobModel?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await _context.ProcessingJobs
            .FirstOrDefaultAsync(j => j.Id == id, cancellationToken);
    }
    public async Task<ProcessingJobModel?> GetNextPendingAsync(
    CancellationToken cancellationToken = default)
    {
        return await _context.ProcessingJobs
            .Where(j => j.Status == ProcessingJobStatus.Pending)
            .OrderBy(j => j.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }
    public async Task<IReadOnlyList<ProcessingJobModel>> GetByVideoIdAsync(
        int videoId,
        CancellationToken cancellationToken = default)
    {
        return await _context.ProcessingJobs
            .AsNoTracking()
            .Where(j => j.VideoId == videoId)
            .OrderByDescending(j => j.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        ProcessingJobModel job,
        CancellationToken cancellationToken = default)
    {
        await _context.ProcessingJobs.AddAsync(job, cancellationToken);
    }
}
