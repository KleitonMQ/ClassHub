using ClassHub.Application.Commands.Municipalities.CreateMunicipality;
using ClassHub.Application.Interfaces.Repositories;
using FluentValidation;
using Moq;

namespace ClassHub.Application.Tests.Commands.Municipalities.CreateMunicipality;

public class CreateMunicipalityCommandValidatorTests
{
    private readonly Mock<IMunicipalityRepository> _repository = new();
    private readonly CreateMunicipalityCommandValidator _validator;

    public CreateMunicipalityCommandValidatorTests()
    {
        _repository
            .Setup(x => x.ExistsByIbgeCodeAsync(
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _validator = new CreateMunicipalityCommandValidator(_repository.Object);
    }

    [Fact]
    public async Task ValidateAsync_WithValidCommand_ShouldSucceedAndCheckIbgeUniqueness()
    {
        var result = await _validator.ValidateAsync(
            new CreateMunicipalityCommand("2903201", "Barrocas", "BA"));

        Assert.True(result.IsValid);
        _repository.Verify(
            x => x.ExistsByIbgeCodeAsync("2903201", It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("123456")]
    [InlineData("12345678")]
    [InlineData("123456A")]
    public async Task ValidateAsync_WithInvalidIbgeCode_ShouldFail(string? ibgeCode)
    {
        var result = await _validator.ValidateAsync(
            new CreateMunicipalityCommand(ibgeCode!, "Barrocas", "BA"));

        Assert.Contains(result.Errors, x => x.PropertyName == nameof(CreateMunicipalityCommand.IbgeCode));
    }

    [Fact]
    public async Task ValidateAsync_WithExistingIbgeCode_ShouldFail()
    {
        _repository
            .Setup(x => x.ExistsByIbgeCodeAsync(
                "2903201",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await _validator.ValidateAsync(
            new CreateMunicipalityCommand("2903201", "Barrocas", "BA"));

        Assert.Contains(result.Errors, x => x.PropertyName == nameof(CreateMunicipalityCommand.IbgeCode));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public async Task ValidateAsync_WithMissingName_ShouldFail(string? name)
    {
        var result = await _validator.ValidateAsync(
            new CreateMunicipalityCommand("2903201", name!, "BA"));

        Assert.Contains(result.Errors, x => x.PropertyName == nameof(CreateMunicipalityCommand.Name));
    }

    [Fact]
    public async Task ValidateAsync_WithNameOverMaximumLength_ShouldFail()
    {
        var result = await _validator.ValidateAsync(
            new CreateMunicipalityCommand("2903201", new string('a', 151), "BA"));

        Assert.Contains(result.Errors, x => x.PropertyName == nameof(CreateMunicipalityCommand.Name));
    }

    [Fact]
    public async Task ValidateAsync_WithMaximumLengthName_ShouldSucceed()
    {
        var result = await _validator.ValidateAsync(
            new CreateMunicipalityCommand("2903201", new string('a', 150), "BA"));

        Assert.DoesNotContain(result.Errors, x => x.PropertyName == nameof(CreateMunicipalityCommand.Name));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("B")]
    [InlineData("BAH")]
    [InlineData("B1")]
    public async Task ValidateAsync_WithInvalidStateCode_ShouldFail(string? stateCode)
    {
        var result = await _validator.ValidateAsync(
            new CreateMunicipalityCommand("2903201", "Barrocas", stateCode!));

        Assert.Contains(result.Errors, x => x.PropertyName == nameof(CreateMunicipalityCommand.StateCode));
    }

    [Fact]
    public async Task ValidateAsync_WithLowercaseStateCode_ShouldSucceed()
    {
        var result = await _validator.ValidateAsync(
            new CreateMunicipalityCommand("2903201", "Barrocas", "ba"));

        Assert.DoesNotContain(result.Errors, x => x.PropertyName == nameof(CreateMunicipalityCommand.StateCode));
    }
}
