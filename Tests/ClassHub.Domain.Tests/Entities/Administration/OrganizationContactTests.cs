using ClassHub.Domain.Entities.Administration;
using ClassHub.Domain.Enums.Administration;

namespace ClassHub.Domain.Tests.Entities.Administration;

public class OrganizationContactTests
{
    [Fact]
    public void Constructor_WithValidData_ShouldCreateContactWithAllFields()
    {
        var organizationId = Guid.NewGuid();
        var beforeCreation = DateTimeOffset.UtcNow;

        var contact = new OrganizationContact(
            organizationId,
            OrganizationContactType.Email,
            " secretaria@classhub.com ",
            label: " Secretaria ",
            contactPerson: " Maria Oliveira ",
            department: " Atendimento ",
            isPrimary: true);

        var afterCreation = DateTimeOffset.UtcNow;

        Assert.NotEqual(Guid.Empty, contact.Id);
        Assert.Equal(organizationId, contact.OrganizationId);
        Assert.Equal(OrganizationContactType.Email, contact.ContactType);
        Assert.Equal("secretaria@classhub.com", contact.Value);
        Assert.Equal("Secretaria", contact.Label);
        Assert.Equal("Maria Oliveira", contact.ContactPerson);
        Assert.Equal("Atendimento", contact.Department);
        Assert.True(contact.IsPrimary);
        Assert.Null(contact.UpdatedAt);
        Assert.Equal(TimeSpan.Zero, contact.CreatedAt.Offset);
        Assert.InRange(contact.CreatedAt, beforeCreation, afterCreation);
    }

    [Fact]
    public void Constructor_WithEmptyOrganizationId_ShouldThrowArgumentException()
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new OrganizationContact(
                Guid.Empty,
                OrganizationContactType.Phone,
                "(75) 99999-9999"));

        Assert.Equal("organizationId", exception.ParamName);
    }

    [Fact]
    public void Constructor_WithUndefinedContactType_ShouldThrowArgumentException()
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new OrganizationContact(
                Guid.NewGuid(),
                (OrganizationContactType)999,
                "(75) 99999-9999"));

        Assert.Equal("contactType", exception.ParamName);
    }

    [Theory]
    [InlineData(OrganizationContactType.Phone)]
    [InlineData(OrganizationContactType.Email)]
    [InlineData(OrganizationContactType.WhatsApp)]
    [InlineData(OrganizationContactType.Fax)]
    [InlineData(OrganizationContactType.Other)]
    public void Constructor_WithDefinedContactType_ShouldSucceed(
        OrganizationContactType contactType)
    {
        var contact = new OrganizationContact(
            Guid.NewGuid(),
            contactType,
            "Valor do contato");

        Assert.Equal(contactType, contact.ContactType);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Constructor_WithEmptyOrWhitespaceValue_ShouldThrowArgumentException(
        string value)
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new OrganizationContact(
                Guid.NewGuid(),
                OrganizationContactType.Phone,
                value));

        Assert.Equal("value", exception.ParamName);
    }

    [Fact]
    public void Constructor_WithNullValue_ShouldThrowArgumentException()
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new OrganizationContact(
                Guid.NewGuid(),
                OrganizationContactType.Phone,
                null!));

        Assert.Equal("value", exception.ParamName);
    }

    [Fact]
    public void Constructor_ShouldTrimValueAndOptionalValues()
    {
        var contact = new OrganizationContact(
            Guid.NewGuid(),
            OrganizationContactType.Phone,
            " (75) 99999-9999 ",
            label: " Secretaria ",
            contactPerson: " Maria Oliveira ",
            department: " Atendimento ");

        Assert.Equal("(75) 99999-9999", contact.Value);
        Assert.Equal("Secretaria", contact.Label);
        Assert.Equal("Maria Oliveira", contact.ContactPerson);
        Assert.Equal("Atendimento", contact.Department);
    }

    [Fact]
    public void Constructor_WithWhitespaceOptionalValues_ShouldSetThemToNull()
    {
        var contact = new OrganizationContact(
            Guid.NewGuid(),
            OrganizationContactType.Other,
            "Valor do contato",
            label: " ",
            contactPerson: "   ",
            department: null);

        Assert.Null(contact.Label);
        Assert.Null(contact.ContactPerson);
        Assert.Null(contact.Department);
    }

    [Fact]
    public void Constructor_WithoutPrimaryFlag_ShouldDefaultToNotPrimary()
    {
        var contact = new OrganizationContact(
            Guid.NewGuid(),
            OrganizationContactType.Fax,
            "(75) 3000-0000");

        Assert.False(contact.IsPrimary);
    }

    [Fact]
    public void Constructor_ShouldGenerateUniqueIds()
    {
        var first = new OrganizationContact(
            Guid.NewGuid(),
            OrganizationContactType.Phone,
            "(75) 99999-1111");
        var second = new OrganizationContact(
            Guid.NewGuid(),
            OrganizationContactType.Phone,
            "(75) 99999-2222");

        Assert.NotEqual(first.Id, second.Id);
    }
}
