using ClassHub.Infrastructure.Services;
using ClassHub.Infrastructure.Tests.Fixtures;
using Microsoft.EntityFrameworkCore;

namespace ClassHub.Infrastructure.Tests.Services;

[Collection(PostgreSqlCollection.Name)]
public class OrganizationCodeGeneratorTests(PostgreSqlFixture fixture)
{
    [Fact]
    public async Task GenerateNextCodeAsync_ShouldStartAtOneAndUseSixDigitMinimum()
    {
        await using var context = fixture.CreateContext();
        await context.Database.ExecuteSqlRawAsync(
            "ALTER SEQUENCE \"OrganizationCodeSequence\" RESTART WITH 1");
        var generator = new OrganizationCodeGenerator(context);

        var code = await generator.GenerateNextCodeAsync();

        Assert.Equal("ORG000001", code);
    }

    [Fact]
    public async Task GenerateNextCodeAsync_ShouldIncrementSequenceAndExpandBeyondSixDigits()
    {
        await using var context = fixture.CreateContext();
        await context.Database.ExecuteSqlRawAsync(
            "ALTER SEQUENCE \"OrganizationCodeSequence\" RESTART WITH 999999");
        var generator = new OrganizationCodeGenerator(context);

        var first = await generator.GenerateNextCodeAsync();
        var second = await generator.GenerateNextCodeAsync();

        Assert.Equal("ORG999999", first);
        Assert.Equal("ORG1000000", second);
    }

    [Fact]
    public async Task GenerateNextCodeAsync_ConcurrentCallsShouldReturnDistinctCodes()
    {
        await using (var context = fixture.CreateContext())
        {
            await context.Database.ExecuteSqlRawAsync(
                "ALTER SEQUENCE \"OrganizationCodeSequence\" RESTART WITH 1");
        }

        var codes = await Task.WhenAll(Enumerable.Range(0, 12).Select(async _ =>
        {
            await using var context = fixture.CreateContext();
            var generator = new OrganizationCodeGenerator(context);
            return await generator.GenerateNextCodeAsync();
        }));

        Assert.Equal(codes.Length, codes.Distinct().Count());
        Assert.Equal(12, codes.Select(code => long.Parse(code[3..])).Distinct().Count());
    }

    [Fact]
    public async Task GenerateNextCodeAsync_WithCanceledTokenShouldThrowOperationCanceledException()
    {
        await using var context = fixture.CreateContext();
        var generator = new OrganizationCodeGenerator(context);
        using var cancellationSource = new CancellationTokenSource();
        await cancellationSource.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            generator.GenerateNextCodeAsync(cancellationSource.Token));
    }
}
