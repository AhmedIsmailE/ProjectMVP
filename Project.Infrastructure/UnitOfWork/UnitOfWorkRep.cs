
using Project.Application.Interfaces.UnitOfWork;
using Project.Infrastructure.Persistence;

namespace Project.Infrastructure.UnitOfWork;

public class UnitOfWorkRep : IUnitOfWork
{
    private readonly ProjectDbContext _context;

    public UnitOfWorkRep(ProjectDbContext context)
    {
        _context = context;
    }

    public Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
