using ClassHub.Application.Commands.Municipalities.CreateMunicipality;
using ClassHub.Application.Interfaces.Repositories;
using ClassHub.Domain.Entities.Administration;
using Moq;

namespace ClassHub.Application.Tests.Commands.Municipalities.CreateMunicipality;

public class CreateMunicipalityCommandHandlerTests
{
    private readonly Mock<IMunicipalityRepository> _repository = new();
    private readonly CreateMunicipalityCommandHandler _handler;

    public CreateMunicipalityCommandHandlerTests()
    {
        _repository
            .Setup(x => x.ExistsByIbgeCodeAsync(
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _repository
            .Setup(x => x.AddAsync(
                It.IsAny<Municipality>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _handler = new CreateMunicipalityCommandHandler(_repository.Object);
    }

    [Fact]
    public async Task Handle_WithValidCommand_ShouldNormalizeCheckAndSaveMunicipality()
    {
        using var cancellationSource = new CancellationTokenSource();
        var token = cancellationSource.Token;
        Municipality? savedMunicipality = null;
        _repository
            .Setup(x => x.AddAsync(
                It.IsAny<Municipality>(),
                token))
            .Callback<Municipality, CancellationToken>(
                (municipality, _) => savedMunicipality = municipality)
            .Returns(Task.CompletedTask);

        var result = await _handler.Handle(
            new CreateMunicipalityCommand(" 2903201 ", " Barrocas ", " ba "),
            token);

        Assert.NotNull(savedMunicipality);
        Assert.Equal(savedMunicipality.Id, result);
        Assert.Equal("2903201", savedMunicipality.IbgeCode);
        Assert.Equal("Barrocas", savedMunicipality.Name);
        Assert.Equal("BA", savedMunicipality.StateCode);
        _repository.Verify(
            x => x.ExistsByIbgeCodeAsync("2903201", token),
            Times.Once);
        _repository.Verify(
            x => x.AddAsync(savedMunicipality, token),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenIbgeCodeAlreadyExists_ShouldThrowAndNotSave()
    {
        _repository
            .Setup(x => x.ExistsByIbgeCodeAsync(
                "2903201",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _handler.Handle(
                new CreateMunicipalityCommand("2903201", "Barrocas", "BA"),
                CancellationToken.None));

        Assert.Contains("código IBGE", exception.Message);
        _repository.Verify(
            x => x.AddAsync(It.IsAny<Municipality>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
