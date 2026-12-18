using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClassHub.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261217230038_UpdateOrganizationCodeIndex : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Organizations_TenantId_Code",
            table: "Organizations");

        migrationBuilder.CreateIndex(
            name: "IX_Organizations_Code",
            table: "Organizations",
            column: "Code",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Organizations_Code",
            table: "Organizations");

        migrationBuilder.CreateIndex(
            name: "IX_Organizations_TenantId_Code",
            table: "Organizations",
            columns: new[] { "TenantId", "Code" },
            unique: true);
    }
}
