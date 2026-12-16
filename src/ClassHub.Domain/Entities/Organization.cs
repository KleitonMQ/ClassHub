using ClassHub.Domain.Entities;
using ClassHub.Domain.Enums.Administration;

namespace ClassHub.Domain.Entities.Administration;

public class Organization
{
    public Guid Id { get; set; }

    public Guid TenantId { get; set; }

    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? LegalName { get; set; }
    public string? Cnpj { get; set; }

    public OrganizationType Type { get; set; }
    public GovernmentLevel? GovernmentLevel { get; set; }
    public OrganizationStatus Status { get; set; } = OrganizationStatus.Active;

    public string? Email { get; set; }
    public string? Website { get; set; }
    public string? Notes { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }

    public Tenant Tenant { get; set; } = null!;

    public ICollection<OrganizationAddress> Addresses { get; set; }
        = new List<OrganizationAddress>();

    public ICollection<OrganizationContact> Contacts { get; set; }
        = new List<OrganizationContact>();
}