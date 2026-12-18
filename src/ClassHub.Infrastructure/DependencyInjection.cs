
using ClassHub.Application.Interfaces.Repositories;
using ClassHub.Infrastructure.Persistence.Repositories;
using Microsoft.Extensions.DependencyInjection;
using ClassHub.Application.Interfaces.Services;
using ClassHub.Infrastructure.Services;

namespace ClassHub.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services)
    {
        services.AddScoped<
            IMunicipalityRepository,
            MunicipalityRepository>();

        services.AddScoped<
            IOrganizationRepository,
            OrganizationRepository>();

        services.AddScoped<
            IOrganizationCodeGenerator,
            OrganizationCodeGenerator>();

        return services;
    }
}
