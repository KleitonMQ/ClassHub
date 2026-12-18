using ClassHub.Domain.Entities.Administration;
using ClassHub.Domain.Enums.Administration;

namespace ClassHub.Domain.Tests.Entities.Administration;

public class OrganizationAddressTests
{
    [Fact]
    public void Constructor_WithValidData_ShouldCreateAddressWithAllFields()
    {
        var organizationId = Guid.NewGuid();
        var municipalityId = Guid.NewGuid();
        var beforeCreation = DateTimeOffset.UtcNow;

        var address = new OrganizationAddress(
            organizationId,
            municipalityId,
            OrganizationAddressType.Headquarters,
            "Rua das Flores",
            number: "120",
            postalCode: " 44000-000 ",
            complement: "Sala 4",
            district: "Centro",
            label: "Sede",
            isPrimary: true);

        var afterCreation = DateTimeOffset.UtcNow;

        Assert.NotEqual(Guid.Empty, address.Id);
        Assert.Equal(organizationId, address.OrganizationId);
        Assert.Equal(municipalityId, address.MunicipalityId);
        Assert.Equal(OrganizationAddressType.Headquarters, address.AddressType);
        Assert.Equal("Rua das Flores", address.Street);
        Assert.Equal("120", address.Number);
        Assert.Equal("44000-000", address.PostalCode);
        Assert.Equal("Sala 4", address.Complement);
        Assert.Equal("Centro", address.District);
        Assert.Equal("Sede", address.Label);
        Assert.True(address.IsPrimary);
        Assert.Null(address.UpdatedAt);
        Assert.Equal(TimeSpan.Zero, address.CreatedAt.Offset);
        Assert.InRange(address.CreatedAt, beforeCreation, afterCreation);
    }

    [Fact]
    public void Constructor_WithEmptyOrganizationId_ShouldThrowArgumentException()
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new OrganizationAddress(
                Guid.Empty,
                Guid.NewGuid(),
                OrganizationAddressType.Headquarters,
                "Rua das Flores"));

        Assert.Equal("organizationId", exception.ParamName);
    }

    [Fact]
    public void Constructor_WithEmptyMunicipalityId_ShouldThrowArgumentException()
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new OrganizationAddress(
                Guid.NewGuid(),
                Guid.Empty,
                OrganizationAddressType.Headquarters,
                "Rua das Flores"));

        Assert.Equal("municipalityId", exception.ParamName);
    }

    [Fact]
    public void Constructor_WithUndefinedAddressType_ShouldThrowArgumentException()
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new OrganizationAddress(
                Guid.NewGuid(),
                Guid.NewGuid(),
                (OrganizationAddressType)999,
                "Rua das Flores"));

        Assert.Equal("addressType", exception.ParamName);
    }

    [Theory]
    [InlineData(OrganizationAddressType.Headquarters)]
    [InlineData(OrganizationAddressType.Administrative)]
    [InlineData(OrganizationAddressType.Billing)]
    [InlineData(OrganizationAddressType.Other)]
    public void Constructor_WithDefinedAddressType_ShouldSucceed(
        OrganizationAddressType addressType)
    {
        var address = new OrganizationAddress(
            Guid.NewGuid(),
            Guid.NewGuid(),
            addressType,
            "Rua das Flores");

        Assert.Equal(addressType, address.AddressType);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Constructor_WithEmptyOrWhitespaceStreet_ShouldThrowArgumentException(
        string street)
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new OrganizationAddress(
                Guid.NewGuid(),
                Guid.NewGuid(),
                OrganizationAddressType.Headquarters,
                street));

        Assert.Equal("street", exception.ParamName);
    }

    [Fact]
    public void Constructor_WithNullStreet_ShouldThrowArgumentException()
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new OrganizationAddress(
                Guid.NewGuid(),
                Guid.NewGuid(),
                OrganizationAddressType.Headquarters,
                null!));

        Assert.Equal("street", exception.ParamName);
    }

    [Fact]
    public void Constructor_ShouldTrimStreetAndOptionalValues()
    {
        var address = new OrganizationAddress(
            Guid.NewGuid(),
            Guid.NewGuid(),
            OrganizationAddressType.Administrative,
            " Rua das Flores ",
            number: " 120 ",
            postalCode: " 44000-000 ",
            complement: " Sala 4 ",
            district: " Centro ",
            label: " Escritório ");

        Assert.Equal("Rua das Flores", address.Street);
        Assert.Equal("120", address.Number);
        Assert.Equal("44000-000", address.PostalCode);
        Assert.Equal("Sala 4", address.Complement);
        Assert.Equal("Centro", address.District);
        Assert.Equal("Escritório", address.Label);
    }

    [Fact]
    public void Constructor_WithWhitespaceOptionalValues_ShouldSetThemToNull()
    {
        var address = new OrganizationAddress(
            Guid.NewGuid(),
            Guid.NewGuid(),
            OrganizationAddressType.Other,
            "Rua das Flores",
            number: " ",
            postalCode: "   ",
            complement: "",
            district: null,
            label: "  ");

        Assert.Null(address.Number);
        Assert.Null(address.PostalCode);
        Assert.Null(address.Complement);
        Assert.Null(address.District);
        Assert.Null(address.Label);
    }

    [Fact]
    public void Constructor_WithoutPrimaryFlag_ShouldDefaultToNotPrimary()
    {
        var address = new OrganizationAddress(
            Guid.NewGuid(),
            Guid.NewGuid(),
            OrganizationAddressType.Billing,
            "Rua das Flores");

        Assert.False(address.IsPrimary);
    }

    [Fact]
    public void Constructor_ShouldGenerateUniqueIds()
    {
        var first = new OrganizationAddress(
            Guid.NewGuid(),
            Guid.NewGuid(),
            OrganizationAddressType.Headquarters,
            "Rua Principal");
        var second = new OrganizationAddress(
            Guid.NewGuid(),
            Guid.NewGuid(),
            OrganizationAddressType.Headquarters,
            "Rua Principal");

        Assert.NotEqual(first.Id, second.Id);
    }
}
