using ClassHub.Application.Commands.Organizations.UpdateOrganization;
using ClassHub.Application.Interfaces.Repositories;
using ClassHub.Domain.Entities.Administration;
using ClassHub.Domain.Enums.Administration;
using MediatR;
using Moq;

namespace ClassHub.Application.Tests.Commands.Organizations.UpdateOrganization;

public sealed class UpdateOrganizationCommandHandlerTests
{
    private readonly Mock<IOrganizationRepository> _repository = new();
    private readonly UpdateOrganizationCommandHandler _handler;

    public UpdateOrganizationCommandHandlerTests() =>
        _handler = new UpdateOrganizationCommandHandler(_repository.Object);

    [Fact]
    public async Task Handle_WhenOrganizationExists_NormalizesCnpjUpdatesAndPersistsSameEntity()
    {
        var organization = CreateOrganization();
        var address = new OrganizationAddress(
            organization.Id, Guid.NewGuid(), OrganizationAddressType.Headquarters,
            "Rua Principal", isPrimary: true);
        var contact = new OrganizationContact(
            organization.Id, OrganizationContactType.Email, "old@example.test", isPrimary: true);
        organization.AddAddress(address);
        organization.AddContact(contact);
        using var source = new CancellationTokenSource();
        var token = source.Token;
        _repository.Setup(x => x.GetByIdAsync(organization.TenantId, organization.Id, token))
            .ReturnsAsync(organization);

        var result = await _handler.Handle(
            new UpdateOrganizationCommand(
                organization.TenantId, organization.Id, " Nome atualizado ",
                OrganizationType.PublicAdministration, GovernmentLevel.State,
                " Razão atualizada ", "12.345.678/0001-99", " contato@example.test ",
                " https://example.test ", " Observação atualizada "),
            token);

        Assert.Equal(Unit.Value, result);
        Assert.Equal("Nome atualizado", organization.Name);
        Assert.Equal(OrganizationType.PublicAdministration, organization.Type);
        Assert.Equal(GovernmentLevel.State, organization.GovernmentLevel);
        Assert.Equal("Razão atualizada", organization.LegalName);
        Assert.Equal("12345678000199", organization.Cnpj);
        Assert.Equal("contato@example.test", organization.Email);
        Assert.Equal("https://example.test", organization.Website);
        Assert.Equal("Observação atualizada", organization.Notes);
        Assert.NotNull(organization.UpdatedAt);
        Assert.Same(address, Assert.Single(organization.Addresses));
        Assert.Same(contact, Assert.Single(organization.Contacts));
        _repository.Verify(
            x => x.GetByIdAsync(organization.TenantId, organization.Id, token),
            Times.Once);
        _repository.Verify(
            x => x.ExistsByCnpjForOtherOrganizationAsync(
                organization.TenantId, "12345678000199", organization.Id, token),
            Times.Once);
        _repository.Verify(x => x.UpdateAsync(organization, token), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenCnpjIsBlank_ClearsCnpjAndSkipsUniquenessCheck()
    {
        var organization = CreateOrganization(cnpj: "12345678000199");
        _repository.Setup(x => x.GetByIdAsync(
                organization.TenantId, organization.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(organization);

        await _handler.Handle(
            new UpdateOrganizationCommand(
                organization.TenantId, organization.Id, "Nome atualizado",
                OrganizationType.EducationalInstitution, Cnpj: " "),
            CancellationToken.None);

        Assert.Null(organization.Cnpj);
        _repository.Verify(
            x => x.ExistsByCnpjForOtherOrganizationAsync(
                It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _repository.Verify(x => x.UpdateAsync(organization, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenOrganizationDoesNotExist_ThrowsAndDoesNotCheckOrPersist()
    {
        var tenantId = Guid.NewGuid();
        var id = Guid.NewGuid();
        _repository.Setup(x => x.GetByIdAsync(tenantId, id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Organization?)null);

        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _handler.Handle(
                new UpdateOrganizationCommand(
                    tenantId, id, "Nome", OrganizationType.EducationalInstitution,
                    Cnpj: "12345678000199"),
                CancellationToken.None));

        Assert.Equal("Organização não encontrada.", exception.Message);
        _repository.Verify(
            x => x.ExistsByCnpjForOtherOrganizationAsync(
                It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _repository.Verify(
            x => x.UpdateAsync(It.IsAny<Organization>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_WhenCnpjBelongsToAnotherOrganization_ThrowsWithoutChangingOrPersisting()
    {
        var organization = CreateOrganization();
        _repository.Setup(x => x.GetByIdAsync(
                organization.TenantId, organization.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(organization);
        _repository.Setup(x => x.ExistsByCnpjForOtherOrganizationAsync(
                organization.TenantId, "12345678000199", organization.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _handler.Handle(
                new UpdateOrganizationCommand(
                    organization.TenantId, organization.Id, "Nome novo",
                    OrganizationType.EducationalInstitution, Cnpj: "12.345.678/0001-99"),
                CancellationToken.None));

        Assert.Equal("Já existe outra organização com esse CNPJ neste Tenant.", exception.Message);
        Assert.Equal("Escola Exemplo", organization.Name);
        Assert.Null(organization.Cnpj);
        Assert.Null(organization.UpdatedAt);
        _repository.Verify(
            x => x.UpdateAsync(It.IsAny<Organization>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_WhenDomainRejectsUpdate_DoesNotPersist()
    {
        var organization = CreateOrganization();
        _repository.Setup(x => x.GetByIdAsync(
                organization.TenantId, organization.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(organization);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            _handler.Handle(
                new UpdateOrganizationCommand(
                    organization.TenantId, organization.Id, "Nome novo",
                    OrganizationType.EducationalInstitution, GovernmentLevel.Municipal),
                CancellationToken.None));

        Assert.Equal("Escola Exemplo", organization.Name);
        Assert.Null(organization.UpdatedAt);
        _repository.Verify(
            x => x.UpdateAsync(It.IsAny<Organization>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    private static Organization CreateOrganization(string? cnpj = null) => new(
        Guid.NewGuid(), "ORG000001", "Escola Exemplo",
        OrganizationType.EducationalInstitution,
        cnpj: cnpj);
}
