using ClassHub.Domain.Entities.Administration;

namespace ClassHub.Domain.Entities.Administration;

public class Municipality
{
    public Guid Id { get; set; }

    public string IbgeCode { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string StateCode { get; set; } = null!;

    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<OrganizationAddress> OrganizationAddresses { get; set; }
        = new List<OrganizationAddress>();
}