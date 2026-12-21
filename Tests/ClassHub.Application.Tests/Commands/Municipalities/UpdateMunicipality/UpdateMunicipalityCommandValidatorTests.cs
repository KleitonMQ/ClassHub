using ClassHub.Application.Commands.Municipalities.UpdateMunicipality;

namespace ClassHub.Application.Tests.Commands.Municipalities.UpdateMunicipality;

public sealed class UpdateMunicipalityCommandValidatorTests
{
    private readonly UpdateMunicipalityCommandValidator _validator = new();

    [Fact]
    public async Task ValidateAsync_WithValidCommand_ShouldSucceed()
    {
        var result = await _validator.ValidateAsync(
            new UpdateMunicipalityCommand(Guid.NewGuid(), "Barrocas", "BA"));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task ValidateAsync_WithLowercaseStateCode_ShouldSucceed()
    {
        var result = await _validator.ValidateAsync(
            new UpdateMunicipalityCommand(Guid.NewGuid(), "Barrocas", "ba"));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task ValidateAsync_WithEmptyId_ShouldFailForId()
    {
        var result = await _validator.ValidateAsync(
            new UpdateMunicipalityCommand(Guid.Empty, "Barrocas", "BA"));

        Assert.Contains(result.Errors, error =>
            error.PropertyName == nameof(UpdateMunicipalityCommand.Id));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public async Task ValidateAsync_WithMissingName_ShouldFailForName(string? name)
    {
        var result = await _validator.ValidateAsync(
            new UpdateMunicipalityCommand(Guid.NewGuid(), name!, "BA"));

        Assert.Contains(result.Errors, error =>
            error.PropertyName == nameof(UpdateMunicipalityCommand.Name));
    }

    [Fact]
    public async Task ValidateAsync_WithNameLongerThan150Characters_ShouldFailForName()
    {
        var result = await _validator.ValidateAsync(
            new UpdateMunicipalityCommand(Guid.NewGuid(), new string('a', 151), "BA"));

        Assert.Contains(result.Errors, error =>
            error.PropertyName == nameof(UpdateMunicipalityCommand.Name));
    }

    [Fact]
    public async Task ValidateAsync_WithNameAtMaximumLength_ShouldSucceed()
    {
        var result = await _validator.ValidateAsync(
            new UpdateMunicipalityCommand(Guid.NewGuid(), new string('a', 150), "BA"));

        Assert.DoesNotContain(result.Errors, error =>
            error.PropertyName == nameof(UpdateMunicipalityCommand.Name));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("B")]
    [InlineData("BAH")]
    [InlineData("B1")]
    [InlineData("1A")]
    public async Task ValidateAsync_WithInvalidStateCode_ShouldFailForStateCode(string? stateCode)
    {
        var result = await _validator.ValidateAsync(
            new UpdateMunicipalityCommand(Guid.NewGuid(), "Barrocas", stateCode!));

        Assert.Contains(result.Errors, error =>
            error.PropertyName == nameof(UpdateMunicipalityCommand.StateCode));
    }
}
