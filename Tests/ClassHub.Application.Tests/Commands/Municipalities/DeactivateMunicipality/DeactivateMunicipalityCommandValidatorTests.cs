using ClassHub.Application.Commands.Municipalities.DeactivateMunicipality;

namespace ClassHub.Application.Tests.Commands.Municipalities.DeactivateMunicipality;

public sealed class DeactivateMunicipalityCommandValidatorTests
{
    private readonly DeactivateMunicipalityCommandValidator _validator = new();

    [Fact]
    public async Task ValidateAsync_WithValidId_ShouldSucceed()
    {
        var result = await _validator.ValidateAsync(
            new DeactivateMunicipalityCommand(Guid.NewGuid()));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task ValidateAsync_WithEmptyId_ShouldFailForId()
    {
        var result = await _validator.ValidateAsync(
            new DeactivateMunicipalityCommand(Guid.Empty));

        Assert.Contains(result.Errors, error =>
            error.PropertyName == nameof(DeactivateMunicipalityCommand.Id));
    }
}
