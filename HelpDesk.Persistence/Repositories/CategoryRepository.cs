using HelpDesk.Application.Contracts.Repositories;
using HelpDesk.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Persistence.Repositories;

public class CategoryRepository: ICategoryRepository
{
    private readonly HelpDeskDbContext _context;

    public CategoryRepository(HelpDeskDbContext context)
    {
        _context = context;
    }

    public async Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await _context.Categories.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Category>> GetAllAsync(bool onlyActive = true, CancellationToken cancellationToken = default)
    {
        var query = _context.Categories.AsNoTracking();
        if (onlyActive)
            query = query.Where(c => c.IsActive);

        return await query.OrderBy(c => c.Name).ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default)
        => await _context.Categories.AnyAsync(
            c => c.Name == name && (!excludeId.HasValue || c.Id != excludeId.Value),
            cancellationToken);

    public async Task AddAsync(Category category, CancellationToken cancellationToken = default)
        => await _context.Categories.AddAsync(category, cancellationToken);
}
