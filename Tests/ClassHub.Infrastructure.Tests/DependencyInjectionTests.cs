
using ClassHub.Application.Interfaces.Repositories;
using ClassHub.Application.Interfaces.Services;
using ClassHub.Infrastructure;
using ClassHub.Infrastructure.Identity;
using ClassHub.Infrastructure.Identity.Email;
using ClassHub.Infrastructure.Identity.Activation;
using ClassHub.Infrastructure.Identity.Bootstrap;
using ClassHub.Infrastructure.Persistence;
using ClassHub.Infrastructure.Persistence.Repositories;
using ClassHub.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Resend;

namespace ClassHub.Infrastructure.Tests;

public class DependencyInjectionTests
{
    [Fact]
    public void AddInfrastructure_ShouldRegisterServicesAsScoped()
    {
        var services = new ServiceCollection();
        var configuration = CreateValidConfiguration();

        services.AddInfrastructure(configuration);

        AssertScoped<
            IMunicipalityRepository,
            MunicipalityRepository>(services);

        AssertScoped<
            IOrganizationRepository,
            OrganizationRepository>(services);

        AssertScoped<
            IOrganizationCodeGenerator,
            OrganizationCodeGenerator>(services);

        AssertScoped<
            IEmailSender<ApplicationUser>,
            ResendIdentityEmailSender>(services);

        AssertScoped<PlatformAdminBootstrapper, PlatformAdminBootstrapper>(services);
        AssertScoped<AccountActivationService, AccountActivationService>(services);
    }

    [Fact]
    public void AddInfrastructure_ShouldBindResendOptions()
    {
        var services = new ServiceCollection();
        var configuration = CreateValidConfiguration();

        services.AddInfrastructure(configuration);

        using var provider = services.BuildServiceProvider();

        var options = provider
            .GetRequiredService<IOptions<ResendOptions>>()
            .Value;

        Assert.Equal("re_test_api_key", options.ApiKey);
        Assert.Equal("noreply@classhub.com.br", options.FromEmail);
        Assert.Equal("ClassHub", options.FromName);
    }

    [Fact]
    public void AddInfrastructure_ShouldBindBootstrapAdminOptions()
    {
        var services = new ServiceCollection();
        var configuration = CreateValidConfiguration();
        services.AddInfrastructure(configuration);

        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<BootstrapAdminOptions>>().Value;

        Assert.False(options.Enabled);
        Assert.Equal(string.Empty, options.Email);
        Assert.Equal(string.Empty, options.PublicBaseUrl);
    }

    [Theory]
    [InlineData("not-an-email", "https://classhub.example.test")]
    [InlineData("admin@example.test", "ftp://classhub.example.test")]
    [InlineData("admin@example.test", "not-a-url")]
    public void AddInfrastructure_WhenEnabledBootstrapOptionsAreInvalid_ThrowsValidationException(
        string email,
        string publicBaseUrl)
    {
        var settings = new Dictionary<string, string?>
        {
            ["Resend:ApiKey"] = "re_test_api_key",
            ["Resend:FromEmail"] = "noreply@classhub.com.br",
            ["Resend:FromName"] = "ClassHub",
            ["BootstrapAdmin:Enabled"] = "true",
            ["BootstrapAdmin:Email"] = email,
            ["BootstrapAdmin:PublicBaseUrl"] = publicBaseUrl
        };
        var services = new ServiceCollection();
        services.AddInfrastructure(new ConfigurationBuilder().AddInMemoryCollection(settings).Build());
        using var provider = services.BuildServiceProvider();

        Assert.Throws<OptionsValidationException>(() =>
            provider.GetRequiredService<IOptions<BootstrapAdminOptions>>().Value);
    }

    [Fact]
    public void AddInfrastructure_ShouldRegisterResendClient()
    {
        var services = new ServiceCollection();
        var configuration = CreateValidConfiguration();

        services.AddInfrastructure(configuration);

        var descriptor = Assert.Single(
            services,
            service => service.ServiceType == typeof(IResend));

        Assert.NotNull(descriptor);
    }

    [Fact]
    public void AddInfrastructure_ShouldResolveServicesPerScope()
    {
        var services = new ServiceCollection();
        var configuration = CreateValidConfiguration();

        services.AddDbContext<ClassHubDbContext>(options =>
            options.UseNpgsql(
                "Host=localhost;Database=di_only;Username=test;Password=test"));

        services.AddInfrastructure(configuration);

        using var provider = services.BuildServiceProvider();
        using var firstScope = provider.CreateScope();
        using var secondScope = provider.CreateScope();

        var firstMunicipalityRepository =
            firstScope.ServiceProvider
                .GetRequiredService<IMunicipalityRepository>();

        var firstOrganizationRepository =
            firstScope.ServiceProvider
                .GetRequiredService<IOrganizationRepository>();

        var firstCodeGenerator =
            firstScope.ServiceProvider
                .GetRequiredService<IOrganizationCodeGenerator>();

        var secondMunicipalityRepository =
            secondScope.ServiceProvider
                .GetRequiredService<IMunicipalityRepository>();

        Assert.IsType<MunicipalityRepository>(
            firstMunicipalityRepository);

        Assert.IsType<OrganizationRepository>(
            firstOrganizationRepository);

        Assert.IsType<OrganizationCodeGenerator>(
            firstCodeGenerator);

        Assert.NotSame(
            firstMunicipalityRepository,
            secondMunicipalityRepository);

        Assert.Same(
            firstScope.ServiceProvider
                .GetRequiredService<IMunicipalityRepository>(),
            firstMunicipalityRepository);
    }

    private static IConfiguration CreateValidConfiguration()
    {
        var settings = new Dictionary<string, string?>
        {
            ["Resend:ApiKey"] = "re_test_api_key",
            ["Resend:FromEmail"] = "noreply@classhub.com.br",
            ["Resend:FromName"] = "ClassHub"
        };

        return new ConfigurationBuilder()
            .AddInMemoryCollection(settings)
            .Build();
    }

    private static void AssertScoped<TService, TImplementation>(
        IServiceCollection services)
        where TService : class
        where TImplementation : class, TService
    {
        var descriptor = Assert.Single(
            services,
            service => service.ServiceType == typeof(TService));

        Assert.Equal(
            ServiceLifetime.Scoped,
            descriptor.Lifetime);

        Assert.Equal(
            typeof(TImplementation),
            descriptor.ImplementationType);
    }
}
