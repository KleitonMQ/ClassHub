using ClassHub.Domain.Entities.Administration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ClassHub.Domain.Enums.Administration;

namespace ClassHub.Infrastructure.Persistence.Configurations.Administration;

public class OrganizationConfiguration : IEntityTypeConfiguration<Organization>
{
    public void Configure(EntityTypeBuilder<Organization> builder)
    {
        builder.ToTable("Organizations", table =>
        {
            table.HasCheckConstraint(
                "CK_Organizations_GovernmentLevel",
                "\"GovernmentLevel\" IS NULL OR \"Type\" = 1"
            );
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Code)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.LegalName)
            .HasMaxLength(250);

        builder.Property(x => x.Cnpj)
            .HasMaxLength(14);

        builder.Property(x => x.Type)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(x => x.GovernmentLevel)
            .HasConversion<int>();

        builder.Property(x => x.Status)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(x => x.Email)
            .HasMaxLength(254);

        builder.Property(x => x.Website)
            .HasMaxLength(500);

        builder.Property(x => x.Notes)
            .HasMaxLength(2000);

        builder.Property(x => x.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(x => x.UpdatedAt);

        // Uma organização pertence a um Tenant.
        builder.HasOne(x => x.Tenant)
        .WithMany(x => x.Organizations)
        .HasForeignKey(x => x.TenantId)
        .IsRequired()
        .OnDelete(DeleteBehavior.Restrict);

        // Código único dentro da aplicação.
        builder.HasIndex(x => x.Code)
            .IsUnique();

        // CNPJ único por Tenant, quando informado.
        builder.HasIndex(x => new { x.TenantId, x.Cnpj })
            .IsUnique()
            .HasFilter("\"Cnpj\" IS NOT NULL");

        builder.HasMany(x => x.Addresses)
            .WithOne(x => x.Organization)
            .HasForeignKey(x => x.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Contacts)
            .WithOne(x => x.Organization)
            .HasForeignKey(x => x.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
