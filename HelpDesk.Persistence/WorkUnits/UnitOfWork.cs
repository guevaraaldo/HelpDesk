using HelpDesk.Application.Contracts.Persistence;

namespace HelpDesk.Persistence.WorkUnits;

public class UnitOfWork: IUnitOfWork
{
    private readonly HelpDeskDbContext _context;

    public UnitOfWork(HelpDeskDbContext context)
    {
        _context = context;
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _context.SaveChangesAsync(cancellationToken);
}
