using ClassHub.Application.DTOs.Common;
using ClassHub.Application.Interfaces.Repositories;
using ClassHub.Application.Queries.Organizations.GetOrganizations;
using ClassHub.Domain.Entities.Administration;
using ClassHub.Domain.Enums.Administration;
using Moq;

namespace ClassHub.Application.Tests.Queries.Organizations.GetOrganizations;

public class GetOrganizationsQueryHandlerTests
{
    [Fact]
    public async Task Handle_ShouldPassFiltersAndMapPagedOrganizationItems()
    {
        var tenantId = Guid.NewGuid();
        var organization = new Organization(
            tenantId,
            "ORG000001",
            "Organização Exemplo",
            OrganizationType.PublicAdministration,
            GovernmentLevel.Municipal,
            cnpj: "12345678000199");
        var repository = new Mock<IOrganizationRepository>();
        repository
            .Setup(x => x.GetPagedAsync(
                tenantId,
                "Exemplo",
                "12345678000199",
                OrganizationType.PublicAdministration,
                OrganizationStatus.Active,
                2,
                50,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<Organization>([organization], 2, 50, 61));
        var handler = new GetOrganizationsQueryHandler(repository.Object);

        var result = await handler.Handle(
            new GetOrganizationsQuery(
                tenantId,
                "Exemplo",
                "12345678000199",
                OrganizationType.PublicAdministration,
                OrganizationStatus.Active,
                2,
                50),
            CancellationToken.None);

        var item = Assert.Single(result.Items);
        Assert.Equal(organization.Id, item.Id);
        Assert.Equal("ORG000001", item.Code);
        Assert.Equal("Organização Exemplo", item.Name);
        Assert.Equal("12345678000199", item.Cnpj);
        Assert.Equal(OrganizationType.PublicAdministration, item.Type);
        Assert.Equal(GovernmentLevel.Municipal, item.GovernmentLevel);
        Assert.Equal(OrganizationStatus.Active, item.Status);
        Assert.Equal(2, result.Page);
        Assert.Equal(50, result.PageSize);
        Assert.Equal(61, result.TotalCount);
        repository.Verify(
            x => x.GetPagedAsync(
                tenantId,
                "Exemplo",
                "12345678000199",
                OrganizationType.PublicAdministration,
                OrganizationStatus.Active,
                2,
                50,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WithNoOrganizations_ShouldReturnEmptyPage()
    {
        var tenantId = Guid.NewGuid();
        var repository = new Mock<IOrganizationRepository>();
        repository
            .Setup(x => x.GetPagedAsync(
                tenantId,
                null,
                null,
                null,
                null,
                1,
                20,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<Organization>([], 1, 20, 0));
        var handler = new GetOrganizationsQueryHandler(repository.Object);

        var result = await handler.Handle(
            new GetOrganizationsQuery(tenantId),
            CancellationToken.None);

        Assert.Empty(result.Items);
        Assert.Equal(1, result.Page);
        Assert.Equal(20, result.PageSize);
        Assert.Equal(0, result.TotalCount);
    }
}
