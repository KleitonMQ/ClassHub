using ClassHub.Application.Commands.Municipalities.DeactivateMunicipality;
using ClassHub.Application.Interfaces.Repositories;
using ClassHub.Domain.Entities.Administration;
using MediatR;
using Moq;

namespace ClassHub.Application.Tests.Commands.Municipalities.DeactivateMunicipality;

public sealed class DeactivateMunicipalityCommandHandlerTests
{
    private readonly Mock<IMunicipalityRepository> _repository = new();
    private readonly DeactivateMunicipalityCommandHandler _handler;

    public DeactivateMunicipalityCommandHandlerTests() =>
        _handler = new DeactivateMunicipalityCommandHandler(_repository.Object);

    [Fact]
    public async Task Handle_WhenMunicipalityExists_DeactivatesAndPersistsSameEntity()
    {
        var municipality = new Municipality("2903201", "Barrocas", "BA");
        using var source = new CancellationTokenSource();
        var token = source.Token;
        _repository.Setup(x => x.GetByIdAsync(municipality.Id, token))
            .ReturnsAsync(municipality);

        var result = await _handler.Handle(new DeactivateMunicipalityCommand(municipality.Id), token);

        Assert.Equal(Unit.Value, result);
        Assert.False(municipality.IsActive);
        Assert.NotNull(municipality.UpdatedAt);
        _repository.Verify(x => x.GetByIdAsync(municipality.Id, token), Times.Once);
        _repository.Verify(x => x.UpdateAsync(municipality, token), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenMunicipalityDoesNotExist_ThrowsAndDoesNotPersist()
    {
        var id = Guid.NewGuid();
        _repository.Setup(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Municipality?)null);

        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _handler.Handle(new DeactivateMunicipalityCommand(id), CancellationToken.None));

        Assert.Equal("Município não encontrado.", exception.Message);
        _repository.Verify(
            x => x.UpdateAsync(It.IsAny<Municipality>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
