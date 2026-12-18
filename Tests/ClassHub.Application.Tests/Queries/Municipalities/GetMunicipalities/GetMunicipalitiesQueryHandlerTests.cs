using ClassHub.Application.DTOs.Common;
using ClassHub.Application.Interfaces.Repositories;
using ClassHub.Application.Queries.Municipalities.GetMunicipalities;
using ClassHub.Domain.Entities.Administration;
using Moq;

namespace ClassHub.Application.Tests.Queries.Municipalities.GetMunicipalities;

public class GetMunicipalitiesQueryHandlerTests
{
    [Fact]
    public async Task Handle_ShouldPassFiltersAndMapPagedMunicipalityItems()
    {
        var municipality = new Municipality("2903201", "Barrocas", "BA");
        var repository = new Mock<IMunicipalityRepository>();
        repository
            .Setup(x => x.GetPagedAsync(
                "Barro",
                "ba",
                false,
                2,
                50,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<Municipality>(
                [municipality],
                2,
                50,
                71));
        var handler = new GetMunicipalitiesQueryHandler(repository.Object);

        var result = await handler.Handle(
            new GetMunicipalitiesQuery("Barro", "ba", false, 2, 50),
            CancellationToken.None);

        var item = Assert.Single(result.Items);
        Assert.Equal(municipality.Id, item.Id);
        Assert.Equal("2903201", item.IbgeCode);
        Assert.Equal("Barrocas", item.Name);
        Assert.Equal("BA", item.StateCode);
        Assert.True(result.HasPreviousPage);
        Assert.Equal(2, result.Page);
        Assert.Equal(50, result.PageSize);
        Assert.Equal(71, result.TotalCount);
        repository.Verify(
            x => x.GetPagedAsync(
                "Barro",
                "ba",
                false,
                2,
                50,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WithNoMunicipalities_ShouldReturnEmptyPage()
    {
        var repository = new Mock<IMunicipalityRepository>();
        repository
            .Setup(x => x.GetPagedAsync(
                null,
                null,
                null,
                1,
                20,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<Municipality>([], 1, 20, 0));
        var handler = new GetMunicipalitiesQueryHandler(repository.Object);

        var result = await handler.Handle(
            new GetMunicipalitiesQuery(),
            CancellationToken.None);

        Assert.Empty(result.Items);
        Assert.Equal(1, result.Page);
        Assert.Equal(20, result.PageSize);
        Assert.Equal(0, result.TotalCount);
    }
}
