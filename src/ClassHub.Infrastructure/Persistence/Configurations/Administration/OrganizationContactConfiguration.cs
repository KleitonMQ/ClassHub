using ClassHub.Domain.Entities.Administration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClassHub.Infrastructure.Persistence.Configurations.Administration;

public class OrganizationContactConfiguration
    : IEntityTypeConfiguration<OrganizationContact>
{
    public void Configure(EntityTypeBuilder<OrganizationContact> builder)
    {
        builder.ToTable("OrganizationContacts");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ContactType)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(x => x.Label)
            .HasMaxLength(100);

        builder.Property(x => x.Value)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(x => x.ContactPerson)
            .HasMaxLength(150);

        builder.Property(x => x.Department)
            .HasMaxLength(150);

        builder.Property(x => x.IsPrimary)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(x => x.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(x => x.UpdatedAt);

        builder.HasOne(x => x.Organization)
            .WithMany(x => x.Contacts)
            .HasForeignKey(x => x.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        // Apenas um contato principal por tipo e organização.
        builder.HasIndex(x => new { x.OrganizationId, x.ContactType })
            .IsUnique()
            .HasFilter("\"IsPrimary\" = TRUE");
    }
}
