using ClassHub.Application;
using ClassHub.Application.Commands.Organizations.CreateOrganization;
using ClassHub.Application.Interfaces.Repositories;
using ClassHub.Application.Interfaces.Services;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace ClassHub.Application.Tests;

public class DependencyInjectionTests
{
    [Fact]
    public async Task AddApplication_ShouldRegisterHandlersValidatorsAndValidationPipeline()
    {
        var municipalityRepository = new Mock<IMunicipalityRepository>();
        var organizationRepository = new Mock<IOrganizationRepository>();
        var codeGenerator = new Mock<IOrganizationCodeGenerator>();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton(municipalityRepository.Object);
        services.AddSingleton(organizationRepository.Object);
        services.AddSingleton(codeGenerator.Object);
        services.AddApplication();

        using var provider = services.BuildServiceProvider();

        Assert.NotNull(provider.GetRequiredService<IMediator>());
        Assert.NotNull(provider.GetRequiredService<
            IRequestHandler<CreateOrganizationCommand, Guid>>());
        Assert.NotEmpty(provider.GetServices<IValidator<CreateOrganizationCommand>>());

        var mediator = provider.GetRequiredService<IMediator>();
        var exception = await Assert.ThrowsAsync<ValidationException>(
            () => mediator.Send(new CreateOrganizationCommand(
                Guid.Empty,
                "",
                (ClassHub.Domain.Enums.Administration.OrganizationType)999)));

        Assert.NotEmpty(exception.Errors);
        organizationRepository.Verify(
            x => x.AddAsync(It.IsAny<ClassHub.Domain.Entities.Administration.Organization>(), It.IsAny<CancellationToken>()),
            Times.Never);
        codeGenerator.Verify(
            x => x.GenerateNextCodeAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
