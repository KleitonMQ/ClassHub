using ClassHub.Application.Interfaces.Repositories;
using ClassHub.Application.Queries.Organizations.GetOrganizationById;
using ClassHub.Domain.Entities.Administration;
using ClassHub.Domain.Enums.Administration;
using Moq;

namespace ClassHub.Application.Tests.Queries.Organizations.GetOrganizationById;

public class GetOrganizationByIdQueryHandlerTests
{
    [Fact]
    public async Task Handle_WhenOrganizationDoesNotExistInTenant_ShouldReturnNull()
    {
        var tenantId = Guid.NewGuid();
        var organizationId = Guid.NewGuid();
        var repository = new Mock<IOrganizationRepository>();
        repository
            .Setup(x => x.GetByIdAsync(
                tenantId,
                organizationId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Organization?)null);
        var handler = new GetOrganizationByIdQueryHandler(repository.Object);

        var result = await handler.Handle(
            new GetOrganizationByIdQuery(tenantId, organizationId),
            CancellationToken.None);

        Assert.Null(result);
        repository.Verify(
            x => x.GetByIdAsync(
                tenantId,
                organizationId,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenOrganizationExists_ShouldMapOrganizationAddressesAndContacts()
    {
        var tenantId = Guid.NewGuid();
        var municipality = new Municipality("2903201", "Barrocas", "BA");
        var organization = new Organization(
            tenantId,
            "ORG000042",
            "Organização Exemplo",
            OrganizationType.PublicAdministration,
            GovernmentLevel.State,
            legalName: "Razão Social",
            cnpj: "12345678000199",
            email: "contato@example.com",
            website: "https://example.com",
            notes: "Observações");
        var address = new OrganizationAddress(
            organization.Id,
            municipality.Id,
            OrganizationAddressType.Headquarters,
            "Rua Principal",
            "10",
            "44000-000",
            "Sala 2",
            "Centro",
            "Sede",
            isPrimary: true);
        SetNavigation(address, nameof(OrganizationAddress.Municipality), municipality);
        organization.AddAddress(address);

        var contact = new OrganizationContact(
            organization.Id,
            OrganizationContactType.Email,
            "secretaria@example.com",
            "Secretaria",
            "Ana Souza",
            "Atendimento",
            isPrimary: true);
        organization.AddContact(contact);

        var repository = new Mock<IOrganizationRepository>();
        repository
            .Setup(x => x.GetByIdAsync(
                tenantId,
                organization.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(organization);
        var handler = new GetOrganizationByIdQueryHandler(repository.Object);

        var result = await handler.Handle(
            new GetOrganizationByIdQuery(tenantId, organization.Id),
            CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(organization.Id, result.Id);
        Assert.Equal(tenantId, result.TenantId);
        Assert.Equal("ORG000042", result.Code);
        Assert.Equal("Organização Exemplo", result.Name);
        Assert.Equal("Razão Social", result.LegalName);
        Assert.Equal("12345678000199", result.Cnpj);
        Assert.Equal(OrganizationType.PublicAdministration, result.Type);
        Assert.Equal(GovernmentLevel.State, result.GovernmentLevel);
        Assert.Equal(OrganizationStatus.Active, result.Status);
        Assert.Equal("contato@example.com", result.Email);
        Assert.Equal("https://example.com", result.Website);
        Assert.Equal("Observações", result.Notes);
        Assert.Equal(organization.CreatedAt, result.CreatedAt);
        Assert.Equal(organization.UpdatedAt, result.UpdatedAt);

        var addressDto = Assert.Single(result.Addresses);
        Assert.Equal(address.Id, addressDto.Id);
        Assert.Equal(municipality.Id, addressDto.MunicipalityId);
        Assert.Equal("Barrocas", addressDto.MunicipalityName);
        Assert.Equal("BA", addressDto.MunicipalityStateCode);
        Assert.Equal(OrganizationAddressType.Headquarters, addressDto.AddressType);
        Assert.Equal("Rua Principal", addressDto.Street);
        Assert.Equal("10", addressDto.Number);
        Assert.Equal("44000-000", addressDto.PostalCode);
        Assert.Equal("Sala 2", addressDto.Complement);
        Assert.Equal("Centro", addressDto.District);
        Assert.Equal("Sede", addressDto.Label);
        Assert.True(addressDto.IsPrimary);

        var contactDto = Assert.Single(result.Contacts);
        Assert.Equal(contact.Id, contactDto.Id);
        Assert.Equal(OrganizationContactType.Email, contactDto.ContactType);
        Assert.Equal("secretaria@example.com", contactDto.Value);
        Assert.Equal("Secretaria", contactDto.Label);
        Assert.Equal("Ana Souza", contactDto.ContactPerson);
        Assert.Equal("Atendimento", contactDto.Department);
        Assert.True(contactDto.IsPrimary);
    }

    [Fact]
    public async Task Handle_WhenOrganizationHasNoAddressesOrContacts_ShouldReturnEmptyCollections()
    {
        var tenantId = Guid.NewGuid();
        var organization = new Organization(
            tenantId,
            "ORG000001",
            "Organização Exemplo",
            OrganizationType.EducationalInstitution);
        var repository = new Mock<IOrganizationRepository>();
        repository
            .Setup(x => x.GetByIdAsync(
                tenantId,
                organization.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(organization);
        var handler = new GetOrganizationByIdQueryHandler(repository.Object);

        var result = await handler.Handle(
            new GetOrganizationByIdQuery(tenantId, organization.Id),
            CancellationToken.None);

        Assert.NotNull(result);
        Assert.Empty(result.Addresses);
        Assert.Empty(result.Contacts);
    }

    private static void SetNavigation<TValue>(
        object entity,
        string propertyName,
        TValue value)
    {
        var property = entity.GetType().GetProperty(propertyName);
        Assert.NotNull(property);
        property.SetValue(entity, value);
    }
}
