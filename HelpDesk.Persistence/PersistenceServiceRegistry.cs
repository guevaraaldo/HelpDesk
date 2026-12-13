using HelpDesk.Application.Contracts.Persistence;
using HelpDesk.Application.Contracts.Repositories;
using HelpDesk.Persistence.Repositories;
using HelpDesk.Persistence.WorkUnits;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HelpDesk.Persistence;

public static class PersistenceServiceRegistry
{
    public static IServiceCollection AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<HelpDeskDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("name=HelpDeskConnectionString")));

        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
