using ClassHub.Application.Commands.Municipalities.ActivateMunicipality;

namespace ClassHub.Application.Tests.Commands.Municipalities.ActivateMunicipality;

public sealed class ActivateMunicipalityCommandValidatorTests
{
    private readonly ActivateMunicipalityCommandValidator _validator = new();

    [Fact]
    public async Task ValidateAsync_WithValidId_ShouldSucceed()
    {
        var result = await _validator.ValidateAsync(
            new ActivateMunicipalityCommand(Guid.NewGuid()));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task ValidateAsync_WithEmptyId_ShouldFailForId()
    {
        var result = await _validator.ValidateAsync(
            new ActivateMunicipalityCommand(Guid.Empty));

        Assert.Contains(result.Errors, error =>
            error.PropertyName == nameof(ActivateMunicipalityCommand.Id));
    }
}
