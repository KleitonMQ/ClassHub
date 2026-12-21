
using ClassHub.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;

namespace ClassHub.Infrastructure.Tests.Fixtures;

public sealed class PostgreSqlFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:17-alpine")
        .WithDatabase("classhub_tests")
        .WithUsername("postgres")
        .WithPassword("postgres")
        .Build();

    private readonly ServiceProvider _identityServiceProvider =
        new ServiceCollection()
            .AddOptions()
            .Configure<IdentityOptions>(options =>
            {
                options.Stores.SchemaVersion = IdentitySchemaVersions.Version3;
            })
            .BuildServiceProvider();

    public async Task InitializeAsync()
    {
        await _container.StartAsync();

        await using var context = CreateContext();

        var hasPendingChanges = context.Database.HasPendingModelChanges();

        Console.WriteLine(
            $"Modelo possui alterações pendentes: {hasPendingChanges}");

        await context.Database.MigrateAsync();
    }

    public string ConnectionString => _container.GetConnectionString();

    public ClassHubDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ClassHubDbContext>()
            .UseApplicationServiceProvider(_identityServiceProvider)
            .UseNpgsql(ConnectionString)
            .Options;

        return new ClassHubDbContext(options);
    }

    public async Task DisposeAsync()
    {
        _identityServiceProvider.Dispose();
        await _container.DisposeAsync();
    }
}

[CollectionDefinition(Name)]
public sealed class PostgreSqlCollection : ICollectionFixture<PostgreSqlFixture>
{
    public const string Name = "PostgreSQL integration tests";
}
