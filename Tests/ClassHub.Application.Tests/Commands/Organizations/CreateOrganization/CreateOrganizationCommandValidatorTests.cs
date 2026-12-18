using ClassHub.Application.Commands.Organizations.CreateOrganization;
using ClassHub.Application.DTOs.Organizations;
using ClassHub.Domain.Enums.Administration;

namespace ClassHub.Application.Tests.Commands.Organizations.CreateOrganization;

public class CreateOrganizationCommandValidatorTests
{
    private readonly CreateOrganizationCommandValidator _validator = new();

    [Fact]
    public async Task ValidateAsync_WithValidCommand_ShouldSucceed()
    {
        var result = await _validator.ValidateAsync(CreateValidCommand());

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task ValidateAsync_WithEveryFieldAtItsMaximumLength_ShouldSucceed()
    {
        var command = CreateValidCommand() with
        {
            Name = new string('n', 200),
            LegalName = new string('l', 250),
            Email = new string('a', 242) + "@example.com",
            Website = new string('w', 500),
            Notes = new string('x', 2000),
            Addresses =
            [
                new OrganizationAddressInputDto(
                    Guid.NewGuid(),
                    OrganizationAddressType.Other,
                    new string('s', 200),
                    new string('n', 20),
                    new string('1', 8),
                    new string('c', 100),
                    new string('d', 100),
                    new string('l', 100))
            ],
            Contacts =
            [
                new OrganizationContactInputDto(
                    OrganizationContactType.Other,
                    new string('v', 300),
                    new string('l', 100),
                    new string('p', 150),
                    new string('d', 150))
            ]
        };

        var result = await _validator.ValidateAsync(command);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task ValidateAsync_WithEmptyTenantId_ShouldFail()
    {
        var result = await _validator.ValidateAsync(
            CreateValidCommand() with { TenantId = Guid.Empty });

        AssertContainsError(result, nameof(CreateOrganizationCommand.TenantId));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public async Task ValidateAsync_WithMissingName_ShouldFail(string? name)
    {
        var result = await _validator.ValidateAsync(
            CreateValidCommand() with { Name = name! });

        AssertContainsError(result, nameof(CreateOrganizationCommand.Name));
    }

    [Theory]
    [InlineData("Name", 201)]
    [InlineData("LegalName", 251)]
    [InlineData("Email", 255)]
    [InlineData("Website", 501)]
    [InlineData("Notes", 2001)]
    public async Task ValidateAsync_WithOrganizationFieldOverMaximumLength_ShouldFail(
        string field,
        int length)
    {
        var command = field switch
        {
            "Name" => CreateValidCommand() with { Name = new string('n', length) },
            "LegalName" => CreateValidCommand() with { LegalName = new string('l', length) },
            "Email" => CreateValidCommand() with
            {
                Email = new string('a', length - "@example.com".Length) + "@example.com"
            },
            "Website" => CreateValidCommand() with { Website = new string('w', length) },
            "Notes" => CreateValidCommand() with { Notes = new string('x', length) },
            _ => throw new ArgumentOutOfRangeException(nameof(field), field, null)
        };

        var result = await _validator.ValidateAsync(command);

        AssertContainsError(result, field);
    }

    [Fact]
    public async Task ValidateAsync_WithInvalidEmail_ShouldFail()
    {
        var result = await _validator.ValidateAsync(
            CreateValidCommand() with { Email = "not-an-email" });

        AssertContainsError(result, nameof(CreateOrganizationCommand.Email));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("12345678000199")]
    [InlineData("12.345.678/0001-99")]
    [InlineData("11111111111111")]
    public async Task ValidateAsync_WithMissingOrCorrectlyFormattedCnpj_ShouldSucceed(
        string? cnpj)
    {
        var result = await _validator.ValidateAsync(
            CreateValidCommand() with { Cnpj = cnpj });

        Assert.DoesNotContain(
            result.Errors,
            x => x.PropertyName == nameof(CreateOrganizationCommand.Cnpj));
    }

    [Theory]
    [InlineData("123")]
    [InlineData("1234567800019")]
    [InlineData("1234567800019A")]
    [InlineData("12.345.678/0001-9A")]
    public async Task ValidateAsync_WithMalformedCnpj_ShouldFail(string cnpj)
    {
        var result = await _validator.ValidateAsync(
            CreateValidCommand() with { Cnpj = cnpj });

        AssertContainsError(result, nameof(CreateOrganizationCommand.Cnpj));
    }

    [Fact]
    public async Task ValidateAsync_WithUndefinedOrganizationType_ShouldFail()
    {
        var result = await _validator.ValidateAsync(
            CreateValidCommand() with { Type = (OrganizationType)999 });

        AssertContainsError(result, nameof(CreateOrganizationCommand.Type));
    }

    [Fact]
    public async Task ValidateAsync_WithUndefinedGovernmentLevel_ShouldFail()
    {
        var result = await _validator.ValidateAsync(
            CreateValidCommand() with { GovernmentLevel = (GovernmentLevel)999 });

        AssertContainsError(result, nameof(CreateOrganizationCommand.GovernmentLevel));
    }

    [Theory]
    [InlineData(OrganizationType.PrivateEducationNetwork)]
    [InlineData(OrganizationType.EducationalInstitution)]
    [InlineData(OrganizationType.NonProfitOrganization)]
    [InlineData(OrganizationType.Other)]
    public async Task ValidateAsync_WithGovernmentLevelOnNonPublicOrganization_ShouldFail(
        OrganizationType type)
    {
        var result = await _validator.ValidateAsync(
            CreateValidCommand() with
            {
                Type = type,
                GovernmentLevel = GovernmentLevel.Municipal
            });

        AssertContainsError(result, nameof(CreateOrganizationCommand.GovernmentLevel));
    }

    [Theory]
    [InlineData(GovernmentLevel.Municipal)]
    [InlineData(GovernmentLevel.State)]
    [InlineData(GovernmentLevel.Federal)]
    public async Task ValidateAsync_WithPublicOrganizationAndGovernmentLevel_ShouldSucceed(
        GovernmentLevel level)
    {
        var result = await _validator.ValidateAsync(
            CreateValidCommand() with
            {
                Type = OrganizationType.PublicAdministration,
                GovernmentLevel = level
            });

        Assert.DoesNotContain(
            result.Errors,
            x => x.PropertyName == nameof(CreateOrganizationCommand.GovernmentLevel));
    }

    [Fact]
    public async Task ValidateAsync_WithNullGovernmentLevel_ShouldSucceedForNonPublicOrganization()
    {
        var result = await _validator.ValidateAsync(
            CreateValidCommand() with
            {
                Type = OrganizationType.EducationalInstitution,
                GovernmentLevel = null
            });

        Assert.DoesNotContain(
            result.Errors,
            x => x.PropertyName == nameof(CreateOrganizationCommand.GovernmentLevel));
    }

    [Fact]
    public async Task ValidateAsync_WithNullOrEmptyAddresses_ShouldFail()
    {
        var missing = await _validator.ValidateAsync(
            CreateValidCommand() with { Addresses = null });
        var empty = await _validator.ValidateAsync(
            CreateValidCommand() with { Addresses = [] });

        AssertContainsError(missing, nameof(CreateOrganizationCommand.Addresses));
        AssertContainsError(empty, nameof(CreateOrganizationCommand.Addresses));
    }

    [Theory]
    [InlineData("MunicipalityId")]
    [InlineData("AddressType")]
    [InlineData("Street")]
    [InlineData("Number")]
    [InlineData("PostalCode")]
    [InlineData("Complement")]
    [InlineData("District")]
    [InlineData("Label")]
    public async Task ValidateAsync_WithInvalidAddressField_ShouldReportNestedProperty(
        string field)
    {
        var address = CreateValidAddress();
        var invalidAddress = field switch
        {
            "MunicipalityId" => address with { MunicipalityId = Guid.Empty },
            "AddressType" => address with { AddressType = (OrganizationAddressType)999 },
            "Street" => address with { Street = " " },
            "Number" => address with { Number = new string('n', 21) },
            "PostalCode" => address with { PostalCode = new string('1', 9) },
            "Complement" => address with { Complement = new string('c', 101) },
            "District" => address with { District = new string('d', 101) },
            "Label" => address with { Label = new string('l', 101) },
            _ => throw new ArgumentOutOfRangeException(nameof(field), field, null)
        };

        var result = await _validator.ValidateAsync(
            CreateValidCommand() with { Addresses = [invalidAddress] });

        AssertContainsError(result, $"Addresses[0].{field}");
    }

    [Fact]
    public async Task ValidateAsync_WithNullContacts_ShouldSucceed()
    {
        var result = await _validator.ValidateAsync(
            CreateValidCommand() with { Contacts = null });

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("ContactType")]
    [InlineData("Value")]
    [InlineData("Label")]
    [InlineData("ContactPerson")]
    [InlineData("Department")]
    public async Task ValidateAsync_WithInvalidContactField_ShouldReportNestedProperty(
        string field)
    {
        var contact = CreateValidContact();
        var invalidContact = field switch
        {
            "ContactType" => contact with { ContactType = (OrganizationContactType)999 },
            "Value" => contact with { Value = new string('v', 301) },
            "Label" => contact with { Label = new string('l', 101) },
            "ContactPerson" => contact with { ContactPerson = new string('p', 151) },
            "Department" => contact with { Department = new string('d', 151) },
            _ => throw new ArgumentOutOfRangeException(nameof(field), field, null)
        };

        var result = await _validator.ValidateAsync(
            CreateValidCommand() with { Contacts = [invalidContact] });

        AssertContainsError(result, $"Contacts[0].{field}");
    }

    [Fact]
    public async Task ValidateAsync_WithEmptyContactValue_ShouldFail()
    {
        var result = await _validator.ValidateAsync(
            CreateValidCommand() with
            {
                Contacts = [CreateValidContact() with { Value = " " }]
            });

        AssertContainsError(result, "Contacts[0].Value");
    }

    private static CreateOrganizationCommand CreateValidCommand() => new(
        Guid.NewGuid(),
        "Organização Exemplo",
        OrganizationType.EducationalInstitution,
        Addresses: [CreateValidAddress()],
        Contacts: [CreateValidContact()]);

    private static OrganizationAddressInputDto CreateValidAddress() => new(
        Guid.NewGuid(),
        OrganizationAddressType.Headquarters,
        "Rua Principal");

    private static OrganizationContactInputDto CreateValidContact() => new(
        OrganizationContactType.Phone,
        "(75) 99999-9999");

    private static void AssertContainsError(
        FluentValidation.Results.ValidationResult result,
        string propertyName)
    {
        Assert.Contains(result.Errors, x => x.PropertyName == propertyName);
    }
}
