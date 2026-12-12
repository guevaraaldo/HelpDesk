using HelpDesk.Application.Utilities.Mediator;

namespace HelpDesk.Application.UseCases.Categories.Commands.UpdateCategory;

public class UpdateCategoryCommand: IRequest
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public required string Description { get; init; }
}
