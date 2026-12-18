using ClassHub.Application.Interfaces.Repositories;
using ClassHub.Application.Queries.Municipalities.GetMunicipalityById;
using ClassHub.Domain.Entities.Administration;
using Moq;

namespace ClassHub.Application.Tests.Queries.Municipalities.GetMunicipalityById;

public class GetMunicipalityByIdQueryHandlerTests
{
    [Fact]
    public async Task Handle_WhenMunicipalityDoesNotExist_ShouldReturnNull()
    {
        var id = Guid.NewGuid();
        var repository = new Mock<IMunicipalityRepository>();
        repository
            .Setup(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Municipality?)null);
        var handler = new GetMunicipalityByIdQueryHandler(repository.Object);

        var result = await handler.Handle(
            new GetMunicipalityByIdQuery(id),
            CancellationToken.None);

        Assert.Null(result);
        repository.Verify(
            x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenMunicipalityExists_ShouldMapAllFields()
    {
        var municipality = new Municipality("2903201", "Barrocas", "BA");
        var repository = new Mock<IMunicipalityRepository>();
        repository
            .Setup(x => x.GetByIdAsync(
                municipality.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(municipality);
        var handler = new GetMunicipalityByIdQueryHandler(repository.Object);

        var result = await handler.Handle(
            new GetMunicipalityByIdQuery(municipality.Id),
            CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(municipality.Id, result.Id);
        Assert.Equal("2903201", result.IbgeCode);
        Assert.Equal("Barrocas", result.Name);
        Assert.Equal("BA", result.StateCode);
        Assert.True(result.IsActive);
        Assert.Equal(municipality.CreatedAt, result.CreatedAt);
        Assert.Equal(municipality.UpdatedAt, result.UpdatedAt);
    }
}
