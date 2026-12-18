
using ClassHub.Domain.Entities.Administration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClassHub.Infrastructure.Persistence.Configurations.Administration;

public class OrganizationAddressConfiguration
    : IEntityTypeConfiguration<OrganizationAddress>
{
    public void Configure(EntityTypeBuilder<OrganizationAddress> builder)
    {
        builder.ToTable("OrganizationAddresses");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.AddressType)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(x => x.Label)
            .HasMaxLength(100);

        builder.Property(x => x.PostalCode)
            .HasMaxLength(8);

        builder.Property(x => x.Street)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Number)
            .HasMaxLength(20);

        builder.Property(x => x.Complement)
            .HasMaxLength(100);

        builder.Property(x => x.District)
            .HasMaxLength(100);

        builder.Property(x => x.IsPrimary)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(x => x.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(x => x.UpdatedAt);

        builder.HasOne(x => x.Organization)
            .WithMany(x => x.Addresses)
            .HasForeignKey(x => x.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Municipality)
            .WithMany(x => x.OrganizationAddresses)
            .HasForeignKey(x => x.MunicipalityId)
            .OnDelete(DeleteBehavior.Restrict);

        // Apenas um endereço principal por organização.
        builder.HasIndex(x => x.OrganizationId)
            .IsUnique()
            .HasFilter("\"IsPrimary\" = TRUE");

        builder.HasIndex(x => x.MunicipalityId);
    }
}
