using HelpDesk.Application.Contracts.Persistence;
using HelpDesk.Application.Contracts.Repositories;
using HelpDesk.Application.Utilities.Mediator;
using HelpDesk.Domain.Entities;
using HelpDesk.Domain.Exceptions;

namespace HelpDesk.Application.UseCases.Categories.Commands.CreateCategory;

public class CreateCategoryUseCase : IRequestHandler<CreateCategoryCommand, Guid>
{
    private readonly ICategoryRepository categoryRepository;
    private readonly IUnitOfWork unitOfWork;

    public CreateCategoryUseCase(ICategoryRepository categoryRepository, IUnitOfWork unitOfWork)
    {
        this.categoryRepository = categoryRepository;
        this.unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateCategoryCommand request, CancellationToken cancellationToken = default)
    {
        var name = request.Name?.Trim() ?? string.Empty;
        var description = request.Description?.Trim() ?? string.Empty;

        if (await categoryRepository.ExistsByNameAsync(name, cancellationToken))
            throw new BusinessRuleException($"Ya existe una categoría llamada '{name}'.");

        var category = new Category(name, description);

        await categoryRepository.AddAsync(category, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return category.Id;

    }
}
