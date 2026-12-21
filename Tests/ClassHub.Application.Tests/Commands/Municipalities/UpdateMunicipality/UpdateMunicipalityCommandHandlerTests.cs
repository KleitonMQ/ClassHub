using ClassHub.Application.Commands.Municipalities.UpdateMunicipality;
using ClassHub.Application.Interfaces.Repositories;
using ClassHub.Domain.Entities.Administration;
using MediatR;
using Moq;

namespace ClassHub.Application.Tests.Commands.Municipalities.UpdateMunicipality;

public sealed class UpdateMunicipalityCommandHandlerTests
{
    private readonly Mock<IMunicipalityRepository> _repository = new();
    private readonly UpdateMunicipalityCommandHandler _handler;

    public UpdateMunicipalityCommandHandlerTests()
    {
        _handler = new UpdateMunicipalityCommandHandler(_repository.Object);
    }

    [Fact]
    public async Task Handle_WhenMunicipalityExists_UpdatesFieldsAndPersistsSameEntity()
    {
        var municipality = new Municipality("2903201", "Nome Antigo", "BA");
        var originalIbgeCode = municipality.IbgeCode;
        using var source = new CancellationTokenSource();
        var token = source.Token;
        _repository.Setup(x => x.GetByIdAsync(municipality.Id, token))
            .ReturnsAsync(municipality);

        var result = await _handler.Handle(
            new UpdateMunicipalityCommand(municipality.Id, " Nome Atualizado ", "se "),
            token);

        Assert.Equal(Unit.Value, result);
        Assert.Equal(originalIbgeCode, municipality.IbgeCode);
        Assert.Equal("Nome Atualizado", municipality.Name);
        Assert.Equal("SE", municipality.StateCode);
        Assert.NotNull(municipality.UpdatedAt);
        Assert.Equal(TimeSpan.Zero, municipality.UpdatedAt!.Value.Offset);
        _repository.Verify(x => x.GetByIdAsync(municipality.Id, token), Times.Once);
        _repository.Verify(x => x.UpdateAsync(municipality, token), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenMunicipalityDoesNotExist_ThrowsAndDoesNotPersist()
    {
        var municipalityId = Guid.NewGuid();
        _repository.Setup(x => x.GetByIdAsync(municipalityId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Municipality?)null);

        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _handler.Handle(
                new UpdateMunicipalityCommand(municipalityId, "Nome Atualizado", "BA"),
                CancellationToken.None));

        Assert.Equal("Município não encontrado.", exception.Message);
        _repository.Verify(
            x => x.UpdateAsync(It.IsAny<Municipality>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_WhenDomainRejectsUpdate_DoesNotPersist()
    {
        var municipality = new Municipality("2903201", "Nome Antigo", "BA");
        _repository.Setup(x => x.GetByIdAsync(municipality.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(municipality);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            _handler.Handle(
                new UpdateMunicipalityCommand(municipality.Id, "Nome", "B1"),
                CancellationToken.None));

        Assert.Equal("Nome Antigo", municipality.Name);
        Assert.Equal("BA", municipality.StateCode);
        Assert.Null(municipality.UpdatedAt);
        _repository.Verify(
            x => x.UpdateAsync(It.IsAny<Municipality>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
