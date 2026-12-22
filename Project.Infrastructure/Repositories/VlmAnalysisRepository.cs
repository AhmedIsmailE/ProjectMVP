
using Microsoft.EntityFrameworkCore;
using Project.Application.Interfaces.Repositories;
using Project.Domain.Entities;
using Project.Infrastructure.Persistence;

namespace Project.Infrastructure.Repositories;

public class VlmAnalysisRepository : IVlmAnalysisRepository
{
    private readonly ProjectDbContext _context;

    public VlmAnalysisRepository(ProjectDbContext context)
    {
        _context = context;
    }

    public async Task<VlmAnalysisModel?> GetByEventIdAsync(
        int eventId,
        CancellationToken cancellationToken = default)
    {
        return await _context.VlmAnalyses
            .FirstOrDefaultAsync(a => a.EventId == eventId, cancellationToken);
    }

    public async Task AddAsync(
        VlmAnalysisModel analysis,
        CancellationToken cancellationToken = default)
    {
        await _context.VlmAnalyses.AddAsync(analysis, cancellationToken);
    }
}
