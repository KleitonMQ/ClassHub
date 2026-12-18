using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClassHub.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261217225209_AddOrganizationCodeSequence : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateSequence(
            name: "OrganizationCodeSequence");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropSequence(
            name: "OrganizationCodeSequence");
    }
}
