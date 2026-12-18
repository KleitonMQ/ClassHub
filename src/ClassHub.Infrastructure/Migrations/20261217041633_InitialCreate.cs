using System;
using Microsoft.EntityFrameworkCore.Migrations;
using ClassHub.Infrastructure.Persistence;

#nullable disable

namespace ClassHub.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261217041633_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Municipalities",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                IbgeCode = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false),
                Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                StateCode = table.Column<string>(type: "character(2)", fixedLength: true, maxLength: 2, nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Municipalities", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Tenants",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                LegalName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                Cnpj = table.Column<string>(type: "character varying(14)", maxLength: 14, nullable: true),
                Email = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: true),
                Website = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Tenants", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Organizations",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                Code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                LegalName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                Cnpj = table.Column<string>(type: "character varying(14)", maxLength: 14, nullable: true),
                Type = table.Column<int>(type: "integer", nullable: false),
                GovernmentLevel = table.Column<int>(type: "integer", nullable: true),
                Status = table.Column<int>(type: "integer", nullable: false),
                Email = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: true),
                Website = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                Notes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Organizations", x => x.Id);
                table.CheckConstraint("CK_Organizations_GovernmentLevel", "\"GovernmentLevel\" IS NULL OR \"Type\" = 1");
                table.ForeignKey(
                    name: "FK_Organizations_Tenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "Tenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "OrganizationAddresses",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                MunicipalityId = table.Column<Guid>(type: "uuid", nullable: false),
                AddressType = table.Column<int>(type: "integer", nullable: false),
                Label = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                PostalCode = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true),
                Street = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                Number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                Complement = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                District = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                IsPrimary = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OrganizationAddresses", x => x.Id);
                table.ForeignKey(
                    name: "FK_OrganizationAddresses_Municipalities_MunicipalityId",
                    column: x => x.MunicipalityId,
                    principalTable: "Municipalities",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_OrganizationAddresses_Organizations_OrganizationId",
                    column: x => x.OrganizationId,
                    principalTable: "Organizations",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "OrganizationContacts",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                ContactType = table.Column<int>(type: "integer", nullable: false),
                Label = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                Value = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                ContactPerson = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                Department = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                IsPrimary = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OrganizationContacts", x => x.Id);
                table.ForeignKey(
                    name: "FK_OrganizationContacts_Organizations_OrganizationId",
                    column: x => x.OrganizationId,
                    principalTable: "Organizations",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Municipalities_IbgeCode",
            table: "Municipalities",
            column: "IbgeCode",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_OrganizationAddresses_MunicipalityId",
            table: "OrganizationAddresses",
            column: "MunicipalityId");

        migrationBuilder.CreateIndex(
            name: "IX_OrganizationAddresses_OrganizationId",
            table: "OrganizationAddresses",
            column: "OrganizationId",
            unique: true,
            filter: "\"IsPrimary\" = TRUE");

        migrationBuilder.CreateIndex(
            name: "IX_OrganizationContacts_OrganizationId_ContactType",
            table: "OrganizationContacts",
            columns: new[] { "OrganizationId", "ContactType" },
            unique: true,
            filter: "\"IsPrimary\" = TRUE");

        migrationBuilder.CreateIndex(
            name: "IX_Organizations_TenantId_Cnpj",
            table: "Organizations",
            columns: new[] { "TenantId", "Cnpj" },
            unique: true,
            filter: "\"Cnpj\" IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Organizations_TenantId_Code",
            table: "Organizations",
            columns: new[] { "TenantId", "Code" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Tenants_Cnpj",
            table: "Tenants",
            column: "Cnpj",
            unique: true,
            filter: "\"Cnpj\" IS NOT NULL");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "OrganizationAddresses");

        migrationBuilder.DropTable(
            name: "OrganizationContacts");

        migrationBuilder.DropTable(
            name: "Municipalities");

        migrationBuilder.DropTable(
            name: "Organizations");

        migrationBuilder.DropTable(
            name: "Tenants");
    }
}
