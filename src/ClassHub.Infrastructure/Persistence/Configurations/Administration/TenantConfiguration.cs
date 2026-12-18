
using ClassHub.Domain.Entities.Administration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClassHub.Infrastructure.Persistence.Configurations.Administration;

public class TenantConfiguration : IEntityTypeConfiguration<Tenant>
{
    public void Configure(EntityTypeBuilder<Tenant> builder)
    {
        builder.ToTable("Tenants");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.LegalName)
            .HasMaxLength(250);

        builder.Property(x => x.Cnpj)
            .HasMaxLength(14);

        builder.Property(x => x.Email)
            .HasMaxLength(254);

        builder.Property(x => x.Website)
            .HasMaxLength(500);

        builder.Property(x => x.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(x => x.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(x => x.UpdatedAt);

        builder.HasIndex(x => x.Cnpj)
            .IsUnique()
            .HasFilter("\"Cnpj\" IS NOT NULL");

        builder.HasMany(x => x.Organizations)
            .WithOne(x => x.Tenant)
            .HasForeignKey(x => x.TenantId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
