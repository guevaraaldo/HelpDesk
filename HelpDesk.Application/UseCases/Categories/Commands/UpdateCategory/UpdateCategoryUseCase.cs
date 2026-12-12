using HelpDesk.Application.Contracts.Persistence;
using HelpDesk.Application.Contracts.Repositories;
using HelpDesk.Application.Exceptions;
using HelpDesk.Application.Utilities.Mediator;
using HelpDesk.Domain.Exceptions;

namespace HelpDesk.Application.UseCases.Categories.Commands.UpdateCategory
{
    public class UpdateCategoryUseCase : IRequestHandler<UpdateCategoryCommand>
    {
        private readonly ICategoryRepository categoryRepository;
        private readonly IUnitOfWork unitOfWork;

        public UpdateCategoryUseCase(ICategoryRepository categoryRepository, IUnitOfWork unitOfWork)
        {
            this.categoryRepository = categoryRepository;
            this.unitOfWork = unitOfWork;
        }

        public async Task Handle(UpdateCategoryCommand request, CancellationToken cancellationToken = default)
        {
            var category = await categoryRepository.GetByIdAsync(request.Id, cancellationToken)
           ?? throw new NotFoundException($"No se encontró la categoría con ID '{request.Id}'.");

            var name = request.Name?.Trim() ?? string.Empty;
            var description = request.Description?.Trim() ?? string.Empty;

            if (await categoryRepository.ExistsByNameAsync(name, request.Id, cancellationToken))
                throw new BusinessRuleException($"Ya existe otra categoría llamada '{name}'.");

            category.UpdateName(name);
            category.UpdateDescription(description);

            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
