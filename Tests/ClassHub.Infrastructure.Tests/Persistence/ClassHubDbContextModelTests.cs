
using ClassHub.Domain.Entities.Administration;
using ClassHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

namespace ClassHub.Infrastructure.Tests.Persistence;

public class ClassHubDbContextModelTests
{
    private static ClassHubDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ClassHubDbContext>()
            .UseNpgsql("Host=localhost;Database=model_only;Username=test;Password=test")
            .Options;

        return new ClassHubDbContext(options);
    }

    [Fact]
    public void Model_ShouldContainAllAdministrationEntitiesAndSequence()
    {
        using var context = CreateContext();
        var model = context.GetService<IDesignTimeModel>().Model;

        Assert.NotNull(model.FindEntityType(typeof(Municipality)));
        Assert.NotNull(model.FindEntityType(typeof(Tenant)));
        Assert.NotNull(model.FindEntityType(typeof(Organization)));
        Assert.NotNull(model.FindEntityType(typeof(OrganizationAddress)));
        Assert.NotNull(model.FindEntityType(typeof(OrganizationContact)));
        Assert.Contains(model.GetSequences(), x => x.Name == "OrganizationCodeSequence");
        Assert.Equal("Municipalities", model.FindEntityType(typeof(Municipality))!.GetTableName());
        Assert.Equal("Tenants", model.FindEntityType(typeof(Tenant))!.GetTableName());
        Assert.Equal("Organizations", model.FindEntityType(typeof(Organization))!.GetTableName());
        Assert.Equal("OrganizationAddresses", model.FindEntityType(typeof(OrganizationAddress))!.GetTableName());
        Assert.Equal("OrganizationContacts", model.FindEntityType(typeof(OrganizationContact))!.GetTableName());
    }

    [Fact]
    public void MunicipalityModel_ShouldConfigureRequiredLengthsDefaultsAndUniqueIbgeCode()
    {
        using var context = CreateContext();
        var model = context.GetService<IDesignTimeModel>().Model;
        var entity = model.FindEntityType(typeof(Municipality))!;

        Assert.Equal(7, entity.FindProperty(nameof(Municipality.IbgeCode))!.GetMaxLength());
        Assert.Equal(150, entity.FindProperty(nameof(Municipality.Name))!.GetMaxLength());
        Assert.Equal(2, entity.FindProperty(nameof(Municipality.StateCode))!.GetMaxLength());
        Assert.False(entity.FindProperty(nameof(Municipality.IsActive))!.IsNullable);
        Assert.True((bool)entity.FindProperty(nameof(Municipality.IsActive))!.GetDefaultValue()!);
        Assert.Contains(entity.GetIndexes(), x =>
            x.IsUnique && x.Properties.Single().Name == nameof(Municipality.IbgeCode));
        Assert.Equal("character(2)", entity.FindProperty(nameof(Municipality.StateCode))!.GetColumnType());
    }

    [Fact]
    public void TenantAndOrganizationModels_ShouldConfigurePartialUniqueIndexesAndLengths()
    {
        using var context = CreateContext();
        var model = context.GetService<IDesignTimeModel>().Model;

        var tenant = model.FindEntityType(typeof(Tenant))!;
        var organization = model.FindEntityType(typeof(Organization))!;

        Assert.Contains(tenant.GetIndexes(), x =>
            x.IsUnique && x.Properties.Single().Name == nameof(Tenant.Cnpj) &&
            x.GetFilter() == "\"Cnpj\" IS NOT NULL");
        Assert.Equal(200, tenant.FindProperty(nameof(Tenant.Name))!.GetMaxLength());
        Assert.Equal(250, tenant.FindProperty(nameof(Tenant.LegalName))!.GetMaxLength());
        Assert.Equal(254, tenant.FindProperty(nameof(Tenant.Email))!.GetMaxLength());
        Assert.Equal(500, tenant.FindProperty(nameof(Tenant.Website))!.GetMaxLength());

        Assert.Contains(organization.GetIndexes(), x =>
            x.IsUnique && x.Properties.Single().Name == nameof(Organization.Code));
        Assert.Contains(organization.GetIndexes(), x =>
            x.IsUnique && x.Properties.Count == 2 &&
            x.Properties[0].Name == nameof(Organization.TenantId) &&
            x.Properties[1].Name == nameof(Organization.Cnpj) &&
            x.GetFilter() == "\"Cnpj\" IS NOT NULL");
        Assert.Equal(2000, organization.FindProperty(nameof(Organization.Notes))!.GetMaxLength());

        Assert.Single(organization.GetCheckConstraints(), x =>
            x.Name == "CK_Organizations_GovernmentLevel");
    }

    [Fact]
    public void AddressAndContactModels_ShouldConfigureFilteredUniquePrimaryIndexes()
    {
        using var context = CreateContext();
        var model = context.GetService<IDesignTimeModel>().Model;

        var address = model.FindEntityType(typeof(OrganizationAddress))!;
        var contact = model.FindEntityType(typeof(OrganizationContact))!;

        Assert.Contains(address.GetIndexes(), x =>
            x.IsUnique && x.Properties.Single().Name == nameof(OrganizationAddress.OrganizationId) &&
            x.GetFilter() == "\"IsPrimary\" = TRUE");
        Assert.Contains(contact.GetIndexes(), x =>
            x.IsUnique && x.Properties.Count == 2 &&
            x.Properties[0].Name == nameof(OrganizationContact.OrganizationId) &&
            x.Properties[1].Name == nameof(OrganizationContact.ContactType) &&
            x.GetFilter() == "\"IsPrimary\" = TRUE");
        Assert.Equal(200, address.FindProperty(nameof(OrganizationAddress.Street))!.GetMaxLength());
        Assert.Equal(8, address.FindProperty(nameof(OrganizationAddress.PostalCode))!.GetMaxLength());
        Assert.Equal(300, contact.FindProperty(nameof(OrganizationContact.Value))!.GetMaxLength());
    }

    [Fact]
    public void Relationships_ShouldUseRestrictDeleteBehavior()
    {
        using var context = CreateContext();
        var model = context.GetService<IDesignTimeModel>().Model;

        var foreignKeys = model.GetEntityTypes()
            .Where(entityType => entityType.ClrType.Namespace == typeof(Tenant).Namespace)
            .SelectMany(entityType => entityType.GetForeignKeys())
            .ToArray();

        Assert.NotEmpty(foreignKeys);
        Assert.All(foreignKeys, foreignKey =>
            Assert.Equal(DeleteBehavior.Restrict, foreignKey.DeleteBehavior));
    }

    [Fact]
    public void IdentityRelationships_ShouldUseCascadeDeleteBehavior()
    {
        using var context = CreateContext();
        var model = context.GetService<IDesignTimeModel>().Model;

        var foreignKeys = model.GetEntityTypes()
            .Where(entityType => entityType.GetTableName()?.StartsWith("AspNet", StringComparison.Ordinal) == true)
            .SelectMany(entityType => entityType.GetForeignKeys())
            .ToArray();

        Assert.NotEmpty(foreignKeys);
        Assert.All(foreignKeys, foreignKey =>
            Assert.Equal(DeleteBehavior.Cascade, foreignKey.DeleteBehavior));
    }
}
