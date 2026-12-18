using ClassHub.Domain.Entities.Administration;

namespace ClassHub.Domain.Tests.Entities.Administration;

public class TenantTests
{
    [Fact]
    public void Constructor_WithValidData_ShouldCreateTenant()
    {
        var beforeCreation = DateTimeOffset.UtcNow;

        var tenant = new Tenant(
            " ClassHub ",
            legalName: " ClassHub Serviços Educacionais Ltda. ",
            cnpj: " 12345678000199 ",
            email: " contato@classhub.com ",
            website: " https://classhub.com ");

        var afterCreation = DateTimeOffset.UtcNow;

        Assert.NotEqual(Guid.Empty, tenant.Id);
        Assert.Equal("ClassHub", tenant.Name);
        Assert.Equal("ClassHub Serviços Educacionais Ltda.", tenant.LegalName);
        Assert.Equal("12345678000199", tenant.Cnpj);
        Assert.Equal("contato@classhub.com", tenant.Email);
        Assert.Equal("https://classhub.com", tenant.Website);
        Assert.True(tenant.IsActive);
        Assert.Null(tenant.UpdatedAt);
        Assert.NotNull(tenant.Organizations);
        Assert.Empty(tenant.Organizations);
        Assert.Equal(TimeSpan.Zero, tenant.CreatedAt.Offset);
        Assert.InRange(tenant.CreatedAt, beforeCreation, afterCreation);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Constructor_WithMissingOrWhitespaceName_ShouldThrowArgumentException(
        string? name)
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new Tenant(name!));

        Assert.Equal("name", exception.ParamName);
    }

    [Fact]
    public void Constructor_WithWhitespaceOptionalValues_ShouldSetThemToNull()
    {
        var tenant = new Tenant(
            "ClassHub",
            legalName: " ",
            cnpj: "   ",
            email: "",
            website: null);

        Assert.Null(tenant.LegalName);
        Assert.Null(tenant.Cnpj);
        Assert.Null(tenant.Email);
        Assert.Null(tenant.Website);
    }

    [Fact]
    public void Constructor_ShouldGenerateUniqueIds()
    {
        var first = new Tenant("ClassHub A");
        var second = new Tenant("ClassHub B");

        Assert.NotEqual(first.Id, second.Id);
    }
}
