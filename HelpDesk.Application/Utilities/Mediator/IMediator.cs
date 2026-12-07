namespace HelpDesk.Application.Utilities.Mediator;

public interface IMediator
{
    Task<TResponse> Send<TResponse>(IRequest<TResponse> response);
    Task Send(IRequest request);
}
