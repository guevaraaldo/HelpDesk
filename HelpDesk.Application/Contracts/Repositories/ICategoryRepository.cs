using HelpDesk.Domain.Entities;

namespace HelpDesk.Application.Contracts.Repositories;

public interface ICategoryRepository
{
    Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Category>> GetAllAsync(bool onlyActive = true, CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);
    Task AddAsync(Category category, Guid? excludeId = null, CancellationToken cancellationToken = default);
}
