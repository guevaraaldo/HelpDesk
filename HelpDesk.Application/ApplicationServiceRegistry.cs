using FluentValidation;
using HelpDesk.Application.Utilities.Mediator;
using Microsoft.Extensions.DependencyInjection;

namespace HelpDesk.Application;

public static class ApplicationServiceRegistry
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddTransient<IMediator, SimpleMediator>();

        // Registra todas las implementaciones de IRequestHandler desde el ensamblado que contiene IMediator.
        services.Scan(scan =>
            scan.FromAssembliesOf(typeof(IMediator))
            .AddClasses(c => c.AssignableTo(typeof(IRequestHandler<>)))
            .AsImplementedInterfaces()
            .WithScopedLifetime()
            .AddClasses(c => c.AssignableTo(typeof(IRequestHandler<,>)))
            .AsImplementedInterfaces()
            .WithScopedLifetime()
            .AddClasses(c => c.AssignableTo(typeof(IValidator<>)))
            .AsImplementedInterfaces()
            .WithScopedLifetime()
            );
        return services;
    }
}
