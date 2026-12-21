using ClassHub.Application.Commands.Organizations.UpdateOrganization;
using ClassHub.Domain.Enums.Administration;

namespace ClassHub.Application.Tests.Commands.Organizations.UpdateOrganization;

public sealed class UpdateOrganizationCommandValidatorTests
{
    private readonly UpdateOrganizationCommandValidator _validator = new();

    [Fact]
    public async Task ValidateAsync_WithValidCommand_ShouldSucceed()
    {
        var result = await _validator.ValidateAsync(CreateValidCommand());

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task ValidateAsync_WithAllFieldsAtMaximumLength_ShouldSucceed()
    {
        var result = await _validator.ValidateAsync(CreateValidCommand() with
        {
            Name = new string('n', 200),
            LegalName = new string('l', 250),
            Cnpj = "12.345.678/0001-99",
            Email = new string('a', 242) + "@example.com",
            Website = new string('w', 500),
            Notes = new string('x', 2000)
        });

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task ValidateAsync_WithEmptyTenantId_ShouldFailForTenantId()
    {
        var result = await _validator.ValidateAsync(
            CreateValidCommand() with { TenantId = Guid.Empty });

        AssertContainsError(result, nameof(UpdateOrganizationCommand.TenantId));
    }

    [Fact]
    public async Task ValidateAsync_WithEmptyOrganizationId_ShouldFailForId()
    {
        var result = await _validator.ValidateAsync(
            CreateValidCommand() with { Id = Guid.Empty });

        AssertContainsError(result, nameof(UpdateOrganizationCommand.Id));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public async Task ValidateAsync_WithMissingName_ShouldFailForName(string? name)
    {
        var result = await _validator.ValidateAsync(
            CreateValidCommand() with { Name = name! });

        AssertContainsError(result, nameof(UpdateOrganizationCommand.Name));
    }

    [Fact]
    public async Task ValidateAsync_WithNameOver200Characters_ShouldFailForName()
    {
        var result = await _validator.ValidateAsync(
            CreateValidCommand() with { Name = new string('n', 201) });

        AssertContainsError(result, nameof(UpdateOrganizationCommand.Name));
    }

    [Theory]
    [InlineData("LegalName", 251)]
    [InlineData("Email", 255)]
    [InlineData("Website", 501)]
    [InlineData("Notes", 2001)]
    public async Task ValidateAsync_WithOptionalFieldOverMaximumLength_ShouldFail(
        string field,
        int length)
    {
        var command = field switch
        {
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
    public async Task ValidateAsync_WithInvalidEmail_ShouldFailForEmail()
    {
        var result = await _validator.ValidateAsync(
            CreateValidCommand() with { Email = "email-invalido" });

        AssertContainsError(result, nameof(UpdateOrganizationCommand.Email));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("12345678000199")]
    [InlineData("12.345.678/0001-99")]
    [InlineData("11111111111111")]
    public async Task ValidateAsync_WithBlankOrCorrectlyFormattedCnpj_ShouldSucceed(string? cnpj)
    {
        var result = await _validator.ValidateAsync(
            CreateValidCommand() with { Cnpj = cnpj });

        Assert.DoesNotContain(result.Errors, error =>
            error.PropertyName == nameof(UpdateOrganizationCommand.Cnpj));
    }

    [Theory]
    [InlineData("123")]
    [InlineData("1234567800019")]
    [InlineData("1234567800019A")]
    [InlineData("12.345.678/0001-9A")]
    public async Task ValidateAsync_WithMalformedCnpj_ShouldFailForCnpj(string cnpj)
    {
        var result = await _validator.ValidateAsync(
            CreateValidCommand() with { Cnpj = cnpj });

        AssertContainsError(result, nameof(UpdateOrganizationCommand.Cnpj));
    }

    [Fact]
    public async Task ValidateAsync_WithUndefinedOrganizationType_ShouldFailForType()
    {
        var result = await _validator.ValidateAsync(
            CreateValidCommand() with { Type = (OrganizationType)999 });

        AssertContainsError(result, nameof(UpdateOrganizationCommand.Type));
    }

    [Fact]
    public async Task ValidateAsync_WithUndefinedGovernmentLevel_ShouldFailForGovernmentLevel()
    {
        var result = await _validator.ValidateAsync(
            CreateValidCommand() with { GovernmentLevel = (GovernmentLevel)999 });

        AssertContainsError(result, nameof(UpdateOrganizationCommand.GovernmentLevel));
    }

    [Fact]
    public async Task ValidateAsync_WithGovernmentLevelOnNonPublicOrganization_ShouldFail()
    {
        var result = await _validator.ValidateAsync(CreateValidCommand() with
        {
            Type = OrganizationType.EducationalInstitution,
            GovernmentLevel = GovernmentLevel.Municipal
        });

        AssertContainsError(result, nameof(UpdateOrganizationCommand.GovernmentLevel));
    }

    [Theory]
    [InlineData(GovernmentLevel.Municipal)]
    [InlineData(GovernmentLevel.State)]
    [InlineData(GovernmentLevel.Federal)]
    public async Task ValidateAsync_WithPublicOrganizationAndGovernmentLevel_ShouldSucceed(
        GovernmentLevel governmentLevel)
    {
        var result = await _validator.ValidateAsync(CreateValidCommand() with
        {
            Type = OrganizationType.PublicAdministration,
            GovernmentLevel = governmentLevel
        });

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task ValidateAsync_WithNullGovernmentLevelForNonPublicOrganization_ShouldSucceed()
    {
        var result = await _validator.ValidateAsync(CreateValidCommand() with
        {
            Type = OrganizationType.EducationalInstitution,
            GovernmentLevel = null
        });

        Assert.True(result.IsValid);
    }

    private static UpdateOrganizationCommand CreateValidCommand() => new(
        Guid.NewGuid(), Guid.NewGuid(), "Organização Exemplo",
        OrganizationType.EducationalInstitution);

    private static void AssertContainsError(
        FluentValidation.Results.ValidationResult result,
        string propertyName) =>
        Assert.Contains(result.Errors, error => error.PropertyName == propertyName);
}
