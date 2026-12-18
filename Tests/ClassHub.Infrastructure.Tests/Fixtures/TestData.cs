using ClassHub.Domain.Entities.Administration;
using ClassHub.Domain.Enums.Administration;
using ClassHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ClassHub.Infrastructure.Tests.Fixtures;

internal static class TestData
{
    private static int _ibgeSequence = 2_000_000;

    public static string NewIbgeCode() =>
        Interlocked.Increment(ref _ibgeSequence).ToString("D7");

    public static string NewCnpj() =>
        Interlocked.Increment(ref _ibgeSequence).ToString("D14");

    public static Municipality NewMunicipality(
        string? name = null,
        string stateCode = "BA") =>
        new(NewIbgeCode(), name ?? $"Municipio-{Guid.NewGuid():N}"[..18], stateCode);

    public static Tenant NewTenant(string? cnpj = null) =>
        new($"Tenant {Guid.NewGuid():N}", cnpj: cnpj);

    public static Organization NewOrganization(
        Guid tenantId,
        string? code = null,
        string? name = null,
        string? cnpj = null,
        OrganizationType type = OrganizationType.EducationalInstitution)
    {
        return new Organization(
            tenantId,
            code ?? $"ORG{Guid.NewGuid():N}"[..12],
            name ?? $"Organizacao-{Guid.NewGuid():N}"[..20],
            type,
            cnpj: cnpj);
    }

    public static async Task<(Tenant Tenant, Municipality Municipality, Organization Organization)>
        AddOrganizationGraphAsync(
            ClassHubDbContext context,
            OrganizationType type = OrganizationType.EducationalInstitution,
            string? cnpj = null,
            OrganizationStatus status = OrganizationStatus.Active,
            bool includeAddress = true,
            bool includeContact = true)
    {
        var tenant = NewTenant();
        var municipality = NewMunicipality();
        context.Tenants.Add(tenant);
        context.Municipalities.Add(municipality);
        await context.SaveChangesAsync();

        var organization = NewOrganization(
            tenant.Id,
            cnpj: cnpj,
            type: type);
        if (status != OrganizationStatus.Active)
        {
            context.Entry(organization).Property(x => x.Status).CurrentValue = status;
        }

        if (includeAddress)
        {
            organization.AddAddress(new OrganizationAddress(
                organization.Id,
                municipality.Id,
                OrganizationAddressType.Headquarters,
                "Rua de Teste",
                isPrimary: true));
        }

        if (includeContact)
        {
            organization.AddContact(new OrganizationContact(
                organization.Id,
                OrganizationContactType.Email,
                $"contato-{Guid.NewGuid():N}@example.test",
                isPrimary: true));
        }

        context.Organizations.Add(organization);
        await context.SaveChangesAsync();
        return (tenant, municipality, organization);
    }
}
