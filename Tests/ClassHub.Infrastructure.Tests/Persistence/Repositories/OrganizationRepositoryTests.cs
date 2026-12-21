using ClassHub.Domain.Entities.Administration;
using ClassHub.Domain.Enums.Administration;
using ClassHub.Infrastructure.Persistence.Repositories;
using ClassHub.Infrastructure.Tests.Fixtures;
using Microsoft.EntityFrameworkCore;

namespace ClassHub.Infrastructure.Tests.Persistence.Repositories;

[Collection(PostgreSqlCollection.Name)]
public class OrganizationRepositoryTests(PostgreSqlFixture fixture)
{
    [Fact]
    public async Task ExistsByCnpjAsync_ShouldBeScopedToTenant()
    {
        await using var context = fixture.CreateContext();
        var cnpj = TestData.NewCnpj();
        var (tenant, _, _) = await TestData.AddOrganizationGraphAsync(
            context, cnpj: cnpj, includeAddress: false, includeContact: false);
        var repository = new OrganizationRepository(context);

        Assert.True(await repository.ExistsByCnpjAsync(tenant.Id, cnpj));
        Assert.False(await repository.ExistsByCnpjAsync(Guid.NewGuid(), cnpj));
        Assert.False(await repository.ExistsByCnpjAsync(tenant.Id, TestData.NewCnpj()));
    }

    [Fact]
    public async Task ExistsByCnpjForOtherOrganizationAsync_ShouldExcludeCurrentOrganizationAndScopeTenant()
    {
        await using var context = fixture.CreateContext();
        var cnpj = TestData.NewCnpj();
        var (tenant, _, organization) = await TestData.AddOrganizationGraphAsync(
            context, cnpj: cnpj, includeAddress: false, includeContact: false);
        var repository = new OrganizationRepository(context);

        var belongsToOtherOrganization = await repository.ExistsByCnpjForOtherOrganizationAsync(
            tenant.Id, cnpj, Guid.NewGuid());
        var belongsToCurrentOrganization = await repository.ExistsByCnpjForOtherOrganizationAsync(
            tenant.Id, cnpj, organization.Id);
        var existsOnlyInDifferentTenant = await repository.ExistsByCnpjForOtherOrganizationAsync(
            Guid.NewGuid(), cnpj, Guid.NewGuid());
        var cnpjDoesNotExist = await repository.ExistsByCnpjForOtherOrganizationAsync(
            tenant.Id, TestData.NewCnpj(), Guid.NewGuid());

        Assert.True(belongsToOtherOrganization);
        Assert.False(belongsToCurrentOrganization);
        Assert.False(existsOnlyInDifferentTenant);
        Assert.False(cnpjDoesNotExist);
    }

    [Fact]
    public async Task ExistsByCodeAsync_ShouldBeScopedToTenant()
    {
        await using var context = fixture.CreateContext();
        var (tenant, _, organization) = await TestData.AddOrganizationGraphAsync(
            context, includeAddress: false, includeContact: false);
        var repository = new OrganizationRepository(context);

        Assert.True(await repository.ExistsByCodeAsync(tenant.Id, organization.Code));
        Assert.False(await repository.ExistsByCodeAsync(Guid.NewGuid(), organization.Code));
        Assert.False(await repository.ExistsByCodeAsync(tenant.Id, $"{organization.Code}-missing"));
    }

    [Fact]
    public async Task GetByIdAsync_ShouldLoadAddressMunicipalityAndContactsAndEnforceTenantScope()
    {
        await using var context = fixture.CreateContext();
        var (tenant, municipality, organization) =
            await TestData.AddOrganizationGraphAsync(context);
        var repository = new OrganizationRepository(context);
        context.ChangeTracker.Clear();

        var found = await repository.GetByIdAsync(tenant.Id, organization.Id);
        var wrongTenant = await repository.GetByIdAsync(Guid.NewGuid(), organization.Id);
        var missing = await repository.GetByIdAsync(tenant.Id, Guid.NewGuid());

        Assert.NotNull(found);
        Assert.Equal(organization.Id, found.Id);
        var address = Assert.Single(found.Addresses);
        Assert.Equal(municipality.Id, address.MunicipalityId);
        Assert.Equal(municipality.Name, address.Municipality.Name);
        Assert.Single(found.Contacts);
        Assert.Null(wrongTenant);
        Assert.Null(missing);
    }

    [Fact]
    public async Task GetByCodeAsync_ShouldFindOnlyWithinTenantAndNotTrackResult()
    {
        await using var context = fixture.CreateContext();
        var (tenant, _, organization) = await TestData.AddOrganizationGraphAsync(
            context, includeAddress: false, includeContact: false);
        context.ChangeTracker.Clear();
        var repository = new OrganizationRepository(context);

        var found = await repository.GetByCodeAsync(tenant.Id, organization.Code);
        var wrongTenant = await repository.GetByCodeAsync(Guid.NewGuid(), organization.Code);

        Assert.NotNull(found);
        Assert.Equal(organization.Id, found.Id);
        Assert.Equal(EntityState.Detached, context.Entry(found).State);
        Assert.Null(wrongTenant);
    }

    [Fact]
    public async Task GetByCnpjAsync_ShouldFindOnlyWithinTenantAndNotTrackResult()
    {
        await using var context = fixture.CreateContext();
        var cnpj = TestData.NewCnpj();
        var (tenant, _, organization) = await TestData.AddOrganizationGraphAsync(
            context, cnpj: cnpj, includeAddress: false, includeContact: false);
        context.ChangeTracker.Clear();
        var repository = new OrganizationRepository(context);

        var found = await repository.GetByCnpjAsync(tenant.Id, cnpj);
        var wrongTenant = await repository.GetByCnpjAsync(Guid.NewGuid(), cnpj);

        Assert.NotNull(found);
        Assert.Equal(organization.Id, found.Id);
        Assert.Equal(EntityState.Detached, context.Entry(found).State);
        Assert.Null(wrongTenant);
    }

    [Fact]
    public async Task GetPagedAsync_ShouldApplyTenantNameCnpjTypeAndStatusFilters()
    {
        await using var context = fixture.CreateContext();
        var tenant = TestData.NewTenant();
        var otherTenant = TestData.NewTenant();
        context.Tenants.AddRange(tenant, otherTenant);
        await context.SaveChangesAsync();
        var marker = Guid.NewGuid().ToString("N")[..8];
        var cnpj = TestData.NewCnpj();
        var matching = TestData.NewOrganization(
            tenant.Id, name: $"Instituto {marker} Principal", cnpj: cnpj,
            type: OrganizationType.EducationalInstitution);
        var wrongType = TestData.NewOrganization(
            tenant.Id, name: $"Instituto {marker} Outro Tipo",
            type: OrganizationType.PrivateEducationNetwork);
        var wrongStatus = TestData.NewOrganization(
            tenant.Id, name: $"Instituto {marker} Inativo");
        context.Organizations.AddRange(matching, wrongType, wrongStatus);
        context.Entry(wrongStatus).Property(x => x.Status).CurrentValue = OrganizationStatus.Inactive;
        var crossTenant = TestData.NewOrganization(
            otherTenant.Id, name: $"Instituto {marker} Outro Tenant", cnpj: TestData.NewCnpj());
        context.Organizations.Add(crossTenant);
        await context.SaveChangesAsync();
        var repository = new OrganizationRepository(context);

        var result = await repository.GetPagedAsync(
            tenant.Id,
            $" instituto {marker} ",
            $" {cnpj} ",
            OrganizationType.EducationalInstitution,
            OrganizationStatus.Active,
            1,
            20);

        var item = Assert.Single(result.Items);
        Assert.Equal(matching.Id, item.Id);
        Assert.Equal(1, result.TotalCount);
    }

    [Fact]
    public async Task GetPagedAsync_ShouldApplyOptionalFiltersAndReturnStablePages()
    {
        await using var context = fixture.CreateContext();
        var tenant = TestData.NewTenant();
        context.Tenants.Add(tenant);
        await context.SaveChangesAsync();
        var marker = Guid.NewGuid().ToString("N")[..8];
        var first = TestData.NewOrganization(tenant.Id, name: $"{marker} Alpha");
        var second = TestData.NewOrganization(tenant.Id, name: $"{marker} Beta");
        var third = TestData.NewOrganization(tenant.Id, name: $"{marker} Gamma");
        context.Organizations.AddRange(third, first, second);
        await context.SaveChangesAsync();
        var repository = new OrganizationRepository(context);

        var firstPage = await repository.GetPagedAsync(tenant.Id, marker.ToUpperInvariant(), null,
            null, null, 1, 2);
        var secondPage = await repository.GetPagedAsync(tenant.Id, marker, null,
            null, null, 2, 2);

        Assert.Equal(3, firstPage.TotalCount);
        Assert.Equal(new[] { first.Id, second.Id }, firstPage.Items.Select(x => x.Id));
        Assert.Equal(third.Id, Assert.Single(secondPage.Items).Id);
        Assert.Equal(3, secondPage.TotalCount);
        Assert.Equal(2, secondPage.TotalPages);
    }

    [Fact]
    public async Task GetPagedAsync_WithNoMatches_ShouldReturnEmptyPage()
    {
        await using var context = fixture.CreateContext();
        var repository = new OrganizationRepository(context);

        var result = await repository.GetPagedAsync(
            Guid.NewGuid(), null, null, null, null, 1, 20);

        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalCount);
    }

    [Fact]
    public async Task AddAsync_ShouldPersistOrganizationAndItsChildren()
    {
        await using var context = fixture.CreateContext();
        var tenant = TestData.NewTenant();
        var municipality = TestData.NewMunicipality();
        context.AddRange(tenant, municipality);
        await context.SaveChangesAsync();
        var organization = TestData.NewOrganization(tenant.Id);
        var address = new OrganizationAddress(
            organization.Id, municipality.Id, OrganizationAddressType.Headquarters,
            "Rua da Escola", isPrimary: true);
        var contact = new OrganizationContact(
            organization.Id, OrganizationContactType.Phone, "+5511000000000");
        organization.AddAddress(address);
        organization.AddContact(contact);
        var repository = new OrganizationRepository(context);

        await repository.AddAsync(organization);
        context.ChangeTracker.Clear();

        var persisted = await context.Organizations
            .Include(x => x.Addresses)
            .Include(x => x.Contacts)
            .SingleAsync(x => x.Id == organization.Id);
        Assert.Equal(tenant.Id, persisted.TenantId);
        Assert.Single(persisted.Addresses);
        Assert.Single(persisted.Contacts);
    }

    [Fact]
    public async Task UpdateAsync_ShouldSaveChangesToTrackedOrganization()
    {
        await using var context = fixture.CreateContext();
        var (_, _, organization) = await TestData.AddOrganizationGraphAsync(
            context, includeAddress: false, includeContact: false);
        context.ChangeTracker.Clear();
        var tracked = await context.Organizations.SingleAsync(x => x.Id == organization.Id);
        context.Entry(tracked).Property(x => x.Name).CurrentValue = "Nome atualizado";
        var repository = new OrganizationRepository(context);

        await repository.UpdateAsync(tracked);
        context.ChangeTracker.Clear();

        var persisted = await context.Organizations.SingleAsync(x => x.Id == organization.Id);
        Assert.Equal("Nome atualizado", persisted.Name);
    }

    [Fact]
    public async Task GetPagedAsync_WithCanceledToken_ShouldThrowOperationCanceledException()
    {
        await using var context = fixture.CreateContext();
        var repository = new OrganizationRepository(context);
        using var cancellationSource = new CancellationTokenSource();
        await cancellationSource.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repository.GetPagedAsync(Guid.NewGuid(), null, null, null, null, 1, 20,
                cancellationSource.Token));
    }
}
