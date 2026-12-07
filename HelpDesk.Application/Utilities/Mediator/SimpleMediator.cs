using FluentValidation;
using FluentValidation.Results;
using HelpDesk.Application.Exceptions;

namespace HelpDesk.Application.Utilities.Mediator;

public class SimpleMediator : IMediator
{
    private readonly IServiceProvider _serviceProvider;

    public SimpleMediator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request)
    {
        await RealizeValidation(request);

        var useCaseType = typeof(IRequestHandler<,>).MakeGenericType(request.GetType(), typeof(TResponse));

        var useCase = _serviceProvider.GetService(useCaseType);

        if (useCase is null)
        {
            throw new MediatorException($"No se encontró un handler para {request.GetType().Name}");
        }

        var method = useCaseType.GetMethod("Handle");
        return await (Task<TResponse>)method.Invoke(useCase, new object[] { request })!;
    }

    public async Task Send(IRequest request)
    {
        await RealizeValidation(request);

        var useCaseType = typeof(IRequestHandler<>).MakeGenericType(request.GetType());

        var useCase = _serviceProvider.GetService(useCaseType);

        if (useCase is null)
        {
            throw new MediatorException($"No se encontró un handler para {request.GetType().Name}");
        }

        var method = useCaseType.GetMethod("Handle");
        await (Task)method.Invoke(useCase, new object[] { request })!;
    }

    private async Task RealizeValidation(object request)
    {
        var validatorType = typeof(IValidator<>).MakeGenericType(request.GetType());
        var validator = _serviceProvider.GetService(validatorType);

        if (validator is not null)
        {
            //var validateMethod = validatorType.GetMethod("ValidateAsync");
            var validateMethod = validatorType.GetMethod("ValidateAsync", new[] { request.GetType(), typeof(CancellationToken) });
            var validateTask = (Task)validateMethod!.Invoke(validator, new object[] { request, CancellationToken.None })!;

            await validateTask.ConfigureAwait(false);

            var result = validateTask.GetType().GetProperty("Result");
            var validationResult = (ValidationResult)result!.GetValue(validateTask)!;

            if (!validationResult.IsValid)
            {
                throw new ValidationException2(validationResult);
            }
        }
    }
}
