using ClassHub.Infrastructure.Tests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ClassHub.Infrastructure.Tests.Persistence;

[Collection(PostgreSqlCollection.Name)]
public class MigrationsTests(PostgreSqlFixture fixture)
{
    [Fact]
    public async Task MigrateAsync_ShouldApplyAllExpectedMigrationsAndMatchCurrentModel()
    {
        await using var context = fixture.CreateContext();

        var migrations = (await context.Database.GetAppliedMigrationsAsync()).ToArray();

        Assert.Equal(4, migrations.Length);
        Assert.Contains("20261217041633_InitialCreate", migrations);
        Assert.Contains("20261217225209_AddOrganizationCodeSequence", migrations);
        Assert.Contains("20261217230038_UpdateOrganizationCodeIndex", migrations);
        Assert.Contains("20261218194513_AddIdentityPersistence", migrations);
        Assert.False(context.Database.HasPendingModelChanges());
    }

    [Fact]
    public async Task Migrations_ShouldCreateExpectedTablesAndSequence()
    {
        await using var context = fixture.CreateContext();
        var tables = await context.Database.SqlQueryRaw<string>("""
            SELECT table_name AS "Value"
            FROM information_schema.tables
            WHERE table_schema = 'public'
            """).ToListAsync();

        Assert.Contains("Municipalities", tables);
        Assert.Contains("Tenants", tables);
        Assert.Contains("Organizations", tables);
        Assert.Contains("OrganizationAddresses", tables);
        Assert.Contains("OrganizationContacts", tables);
        Assert.Contains("AspNetUsers", tables);
        Assert.Contains("AspNetRoles", tables);
        Assert.Contains("AspNetUserRoles", tables);
        Assert.Contains("AspNetUserClaims", tables);
        Assert.Contains("AspNetRoleClaims", tables);
        Assert.Contains("AspNetUserLogins", tables);
        Assert.Contains("AspNetUserTokens", tables);

        var sequenceExists = await context.Database.SqlQueryRaw<bool>("""
            SELECT EXISTS (
                SELECT 1
                FROM pg_sequences
                WHERE schemaname = 'public'
                  AND sequencename = 'OrganizationCodeSequence'
            ) AS "Value"
            """).SingleAsync();

        Assert.True(sequenceExists);
    }

    [Fact]
    public async Task LatestMigration_ShouldRollbackAndReapplyCodeUniquenessIndex()
    {
        await using var context = fixture.CreateContext();
        var migrator = context.GetService<IMigrator>();

        try
        {
            await migrator.MigrateAsync("20261217225209_AddOrganizationCodeSequence");

            var oldIndexExists = await context.Database.SqlQueryRaw<bool>("""
                SELECT EXISTS (
                    SELECT 1 FROM pg_indexes
                    WHERE schemaname = 'public'
                      AND tablename = 'Organizations'
                      AND indexname = 'IX_Organizations_TenantId_Code'
                ) AS "Value"
                """).SingleAsync();

            Assert.True(oldIndexExists);
        }
        finally
        {
            await migrator.MigrateAsync();
        }
    }
}
