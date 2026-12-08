using HelpDesk.Application.Utilities.Mediator;

namespace HelpDesk.Application.UseCases.Categories.Commands.CreateCategory;

public class CreateCategoryCommand: IRequest<Guid>
{
    public required string Name { get; init; }
    public required string Description { get; init; }
}
