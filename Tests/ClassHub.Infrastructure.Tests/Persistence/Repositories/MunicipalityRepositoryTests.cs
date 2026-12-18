using ClassHub.Domain.Entities.Administration;
using ClassHub.Infrastructure.Persistence.Repositories;
using ClassHub.Infrastructure.Tests.Fixtures;
using Microsoft.EntityFrameworkCore;

namespace ClassHub.Infrastructure.Tests.Persistence.Repositories;

[Collection(PostgreSqlCollection.Name)]
public class MunicipalityRepositoryTests(PostgreSqlFixture fixture)
{
    [Fact]
    public async Task ExistsByIbgeCodeAsync_ShouldReturnTrueOnlyForExistingCode()
    {
        await using var context = fixture.CreateContext();
        var municipality = TestData.NewMunicipality();
        context.Municipalities.Add(municipality);
        await context.SaveChangesAsync();
        var repository = new MunicipalityRepository(context);

        Assert.True(await repository.ExistsByIbgeCodeAsync(municipality.IbgeCode));
        Assert.False(await repository.ExistsByIbgeCodeAsync(TestData.NewIbgeCode()));
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnMunicipalityOrNull()
    {
        await using var context = fixture.CreateContext();
        var municipality = TestData.NewMunicipality();
        context.Municipalities.Add(municipality);
        await context.SaveChangesAsync();
        var repository = new MunicipalityRepository(context);

        var found = await repository.GetByIdAsync(municipality.Id);
        var missing = await repository.GetByIdAsync(Guid.NewGuid());

        Assert.Equal(municipality.IbgeCode, found?.IbgeCode);
        Assert.Null(missing);
    }

    [Fact]
    public async Task GetPagedAsync_ShouldApplyNameStateAndActiveFilters()
    {
        await using var context = fixture.CreateContext();
        var marker = Guid.NewGuid().ToString("N")[..8];
        var matching = TestData.NewMunicipality($"Escola {marker} do Norte", "BA");
        var wrongState = TestData.NewMunicipality($"Escola {marker} do Sul", "SP");
        var inactive = TestData.NewMunicipality($"Escola {marker} Inativa", "BA");
        context.Municipalities.AddRange(matching, wrongState, inactive);
        context.Entry(inactive).Property(x => x.IsActive).CurrentValue = false;
        await context.SaveChangesAsync();
        var repository = new MunicipalityRepository(context);

        var result = await repository.GetPagedAsync(
            $"  escola {marker} ", " ba ", true, 1, 20);

        var item = Assert.Single(result.Items);
        Assert.Equal(matching.Id, item.Id);
        Assert.Equal(1, result.TotalCount);
        Assert.Equal(1, result.TotalPages);
    }

    [Fact]
    public async Task GetPagedAsync_ShouldSearchNameWithoutCaseSensitivityAndSortStably()
    {
        await using var context = fixture.CreateContext();
        var marker = Guid.NewGuid().ToString("N")[..8];
        var second = TestData.NewMunicipality($"{marker} Alpha");
        var first = TestData.NewMunicipality($"{marker} Beta");
        context.Municipalities.AddRange(first, second);
        await context.SaveChangesAsync();
        var repository = new MunicipalityRepository(context);

        var result = await repository.GetPagedAsync(marker.ToUpperInvariant(), null, null, 1, 20);

        Assert.Equal(2, result.TotalCount);
        Assert.Equal(new[] { second.Id, first.Id }, result.Items.Select(x => x.Id));
    }

    [Fact]
    public async Task GetPagedAsync_ShouldReturnFilteredCountAndCorrectPage()
    {
        await using var context = fixture.CreateContext();
        var marker = Guid.NewGuid().ToString("N")[..8];
        var municipalities = new[]
        {
            TestData.NewMunicipality($"{marker} A"),
            TestData.NewMunicipality($"{marker} B"),
            TestData.NewMunicipality($"{marker} C")
        };
        context.Municipalities.AddRange(municipalities);
        await context.SaveChangesAsync();
        var repository = new MunicipalityRepository(context);

        var result = await repository.GetPagedAsync(marker, null, null, 2, 2);

        var item = Assert.Single(result.Items);
        Assert.Equal(municipalities[2].Id, item.Id);
        Assert.Equal(3, result.TotalCount);
        Assert.Equal(2, result.Page);
        Assert.Equal(2, result.PageSize);
        Assert.Equal(2, result.TotalPages);
    }

    [Fact]
    public async Task GetPagedAsync_WithNoMatches_ShouldReturnEmptyPage()
    {
        await using var context = fixture.CreateContext();
        var repository = new MunicipalityRepository(context);

        var result = await repository.GetPagedAsync(
            Guid.NewGuid().ToString("N"), null, null, 1, 20);

        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalCount);
        Assert.Equal(0, result.TotalPages);
    }

    [Fact]
    public async Task AddAsync_ShouldPersistMunicipality()
    {
        await using var context = fixture.CreateContext();
        var municipality = TestData.NewMunicipality();
        var repository = new MunicipalityRepository(context);

        await repository.AddAsync(municipality);
        context.ChangeTracker.Clear();

        var persisted = await context.Municipalities.SingleAsync(x => x.Id == municipality.Id);
        Assert.Equal(municipality.IbgeCode, persisted.IbgeCode);
        Assert.True(persisted.IsActive);
        Assert.NotEqual(default, persisted.CreatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldSaveChangesToTrackedMunicipality()
    {
        await using var context = fixture.CreateContext();
        var municipality = TestData.NewMunicipality();
        context.Municipalities.Add(municipality);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();
        var tracked = await context.Municipalities.SingleAsync(x => x.Id == municipality.Id);
        context.Entry(tracked).Property(x => x.Name).CurrentValue = "Nome atualizado";
        var repository = new MunicipalityRepository(context);

        await repository.UpdateAsync(tracked);
        context.ChangeTracker.Clear();

        var persisted = await context.Municipalities.SingleAsync(x => x.Id == municipality.Id);
        Assert.Equal("Nome atualizado", persisted.Name);
    }

    [Fact]
    public async Task GetPagedAsync_WithCanceledToken_ShouldThrowOperationCanceledException()
    {
        await using var context = fixture.CreateContext();
        var repository = new MunicipalityRepository(context);
        using var cancellationSource = new CancellationTokenSource();
        await cancellationSource.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repository.GetPagedAsync(null, null, null, 1, 20, cancellationSource.Token));
    }
}
