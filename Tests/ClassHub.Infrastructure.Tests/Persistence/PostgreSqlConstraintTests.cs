using ClassHub.Domain.Entities.Administration;
using ClassHub.Domain.Enums.Administration;
using ClassHub.Infrastructure.Persistence;
using ClassHub.Infrastructure.Tests.Fixtures;
using Microsoft.EntityFrameworkCore;

namespace ClassHub.Infrastructure.Tests.Persistence;

[Collection(PostgreSqlCollection.Name)]
public class PostgreSqlConstraintTests(PostgreSqlFixture fixture)
{
    [Fact]
    public async Task OrganizationCode_ShouldBeUniqueGloballyAcrossTenants()
    {
        await using var context = fixture.CreateContext();
        var tenants = new[] { TestData.NewTenant(), TestData.NewTenant() };
        context.Tenants.AddRange(tenants);
        await context.SaveChangesAsync();
        var code = $"ORG{Guid.NewGuid():N}"[..12];
        context.Organizations.Add(TestData.NewOrganization(tenants[0].Id, code));
        await context.SaveChangesAsync();
        await using var duplicateContext = fixture.CreateContext();
        duplicateContext.Organizations.Add(TestData.NewOrganization(tenants[1].Id, code));

        await Assert.ThrowsAsync<DbUpdateException>(() => duplicateContext.SaveChangesAsync());
    }

    [Fact]
    public async Task OrganizationCnpj_ShouldBeUniquePerTenantButNullableAndReusableAcrossTenants()
    {
        await using var context = fixture.CreateContext();
        var tenants = new[] { TestData.NewTenant(), TestData.NewTenant() };
        context.Tenants.AddRange(tenants);
        await context.SaveChangesAsync();
        var cnpj = TestData.NewCnpj();
        context.Organizations.AddRange(
            TestData.NewOrganization(tenants[0].Id, cnpj: cnpj),
            TestData.NewOrganization(tenants[1].Id, cnpj: cnpj),
            TestData.NewOrganization(tenants[0].Id),
            TestData.NewOrganization(tenants[0].Id));
        await context.SaveChangesAsync();

        await using var duplicateContext = fixture.CreateContext();
        duplicateContext.Organizations.Add(TestData.NewOrganization(tenants[0].Id, cnpj: cnpj));
        await Assert.ThrowsAsync<DbUpdateException>(() => duplicateContext.SaveChangesAsync());
    }

    [Fact]
    public async Task TenantCnpj_ShouldBeUniqueWhenPresentAndAllowMultipleNullValues()
    {
        await using var context = fixture.CreateContext();
        var cnpj = TestData.NewCnpj();
        context.Tenants.AddRange(
            TestData.NewTenant(cnpj),
            TestData.NewTenant(),
            TestData.NewTenant());
        await context.SaveChangesAsync();

        await using var duplicateContext = fixture.CreateContext();
        duplicateContext.Tenants.Add(TestData.NewTenant(cnpj));
        await Assert.ThrowsAsync<DbUpdateException>(() => duplicateContext.SaveChangesAsync());
    }

    [Fact]
    public async Task PrimaryAddress_ShouldBeUniquePerOrganizationAndAllowMultipleNonPrimaryAddresses()
    {
        await using var context = fixture.CreateContext();
        var tenant = TestData.NewTenant();
        var municipality = TestData.NewMunicipality();
        context.AddRange(tenant, municipality);
        await context.SaveChangesAsync();
        var organization = TestData.NewOrganization(tenant.Id);
        context.Organizations.Add(organization);
        await context.SaveChangesAsync();
        context.OrganizationAddresses.AddRange(
            CreateAddress(organization.Id, municipality.Id, true),
            CreateAddress(organization.Id, municipality.Id, false),
            CreateAddress(organization.Id, municipality.Id, false));
        await context.SaveChangesAsync();

        await using var duplicateContext = fixture.CreateContext();
        duplicateContext.OrganizationAddresses.Add(
            CreateAddress(organization.Id, municipality.Id, true));
        await Assert.ThrowsAsync<DbUpdateException>(() => duplicateContext.SaveChangesAsync());
    }

    [Fact]
    public async Task PrimaryContact_ShouldBeUniquePerOrganizationAndType()
    {
        await using var context = fixture.CreateContext();
        var tenant = TestData.NewTenant();
        context.Tenants.Add(tenant);
        await context.SaveChangesAsync();
        var organization = TestData.NewOrganization(tenant.Id);
        context.Organizations.Add(organization);
        await context.SaveChangesAsync();
        context.OrganizationContacts.AddRange(
            CreateContact(organization.Id, OrganizationContactType.Email),
            CreateContact(organization.Id, OrganizationContactType.Phone));
        await context.SaveChangesAsync();

        await using var duplicateContext = fixture.CreateContext();
        duplicateContext.OrganizationContacts.Add(
            CreateContact(organization.Id, OrganizationContactType.Email));
        await Assert.ThrowsAsync<DbUpdateException>(() => duplicateContext.SaveChangesAsync());
    }

    [Fact]
    public async Task Relationships_ShouldRejectMissingReferencesAndRestrictDeletes()
    {
        await using var context = fixture.CreateContext();
        var tenant = TestData.NewTenant();
        var municipality = TestData.NewMunicipality();
        context.AddRange(tenant, municipality);
        await context.SaveChangesAsync();
        var organization = TestData.NewOrganization(tenant.Id);
        context.Organizations.Add(organization);
        await context.SaveChangesAsync();
        context.OrganizationAddresses.Add(
            CreateAddress(organization.Id, municipality.Id, false));
        await context.SaveChangesAsync();

        await using var missingReferenceContext = fixture.CreateContext();
        missingReferenceContext.Organizations.Add(TestData.NewOrganization(Guid.NewGuid()));
        await Assert.ThrowsAsync<DbUpdateException>(() => missingReferenceContext.SaveChangesAsync());

        await using var deleteTenantContext = fixture.CreateContext();
        deleteTenantContext.Tenants.Remove(await deleteTenantContext.Tenants.SingleAsync(x => x.Id == tenant.Id));
        await Assert.ThrowsAsync<DbUpdateException>(() => deleteTenantContext.SaveChangesAsync());

        await using var deleteOrganizationContext = fixture.CreateContext();
        deleteOrganizationContext.Organizations.Remove(
            await deleteOrganizationContext.Organizations.SingleAsync(x => x.Id == organization.Id));
        await Assert.ThrowsAsync<DbUpdateException>(() => deleteOrganizationContext.SaveChangesAsync());

        await using var deleteMunicipalityContext = fixture.CreateContext();
        deleteMunicipalityContext.Municipalities.Remove(
            await deleteMunicipalityContext.Municipalities.SingleAsync(x => x.Id == municipality.Id));
        await Assert.ThrowsAsync<DbUpdateException>(() => deleteMunicipalityContext.SaveChangesAsync());
    }

    [Fact]
    public async Task Database_ShouldEnforceGovernmentLevelCheckConstraint()
    {
        await using var context = fixture.CreateContext();
        var tenant = TestData.NewTenant();
        context.Tenants.Add(tenant);
        await context.SaveChangesAsync();
        var organization = TestData.NewOrganization(
            tenant.Id, type: OrganizationType.EducationalInstitution);
        context.Organizations.Add(organization);
        context.Entry(organization).Property(x => x.GovernmentLevel).CurrentValue =
            GovernmentLevel.Municipal;

        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
    }

    private static OrganizationAddress CreateAddress(
        Guid organizationId,
        Guid municipalityId,
        bool isPrimary) =>
        new(organizationId, municipalityId, OrganizationAddressType.Headquarters,
            "Rua de Teste", isPrimary: isPrimary);

    private static OrganizationContact CreateContact(
        Guid organizationId,
        OrganizationContactType type) =>
        new(organizationId, type, $"valor-{Guid.NewGuid():N}", isPrimary: true);
}
