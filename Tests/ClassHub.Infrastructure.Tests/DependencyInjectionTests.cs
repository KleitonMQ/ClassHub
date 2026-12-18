using ClassHub.Application.Interfaces.Repositories;
using ClassHub.Application.Interfaces.Services;
using ClassHub.Infrastructure;
using ClassHub.Infrastructure.Persistence;
using ClassHub.Infrastructure.Persistence.Repositories;
using ClassHub.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ClassHub.Infrastructure.Tests;

public class DependencyInjectionTests
{
    [Fact]
    public void AddInfrastructure_ShouldRegisterServicesAsScoped()
    {
        var services = new ServiceCollection();

        services.AddInfrastructure();

        AssertScoped<IMunicipalityRepository, MunicipalityRepository>(services);
        AssertScoped<IOrganizationRepository, OrganizationRepository>(services);
        AssertScoped<IOrganizationCodeGenerator, OrganizationCodeGenerator>(services);
    }

    [Fact]
    public void AddInfrastructure_ShouldResolveServicesPerScope()
    {
        var services = new ServiceCollection();
        services.AddDbContext<ClassHubDbContext>(options =>
            options.UseNpgsql("Host=localhost;Database=di_only;Username=test;Password=test"));
        services.AddInfrastructure();
        using var provider = services.BuildServiceProvider();
        using var firstScope = provider.CreateScope();
        using var secondScope = provider.CreateScope();

        var firstMunicipalityRepository =
            firstScope.ServiceProvider.GetRequiredService<IMunicipalityRepository>();
        var firstOrganizationRepository =
            firstScope.ServiceProvider.GetRequiredService<IOrganizationRepository>();
        var firstCodeGenerator =
            firstScope.ServiceProvider.GetRequiredService<IOrganizationCodeGenerator>();
        var secondMunicipalityRepository =
            secondScope.ServiceProvider.GetRequiredService<IMunicipalityRepository>();

        Assert.IsType<MunicipalityRepository>(firstMunicipalityRepository);
        Assert.IsType<OrganizationRepository>(firstOrganizationRepository);
        Assert.IsType<OrganizationCodeGenerator>(firstCodeGenerator);
        Assert.NotSame(firstMunicipalityRepository, secondMunicipalityRepository);
        Assert.Same(
            firstScope.ServiceProvider.GetRequiredService<IMunicipalityRepository>(),
            firstMunicipalityRepository);
    }

    private static void AssertScoped<TService, TImplementation>(IServiceCollection services)
        where TService : class
        where TImplementation : class, TService
    {
        var descriptor = Assert.Single(services.Where(x => x.ServiceType == typeof(TService)));
        Assert.Equal(ServiceLifetime.Scoped, descriptor.Lifetime);
        Assert.Equal(typeof(TImplementation), descriptor.ImplementationType);
    }
}
