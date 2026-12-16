using ClassHub.Domain.Enums.Administration;

namespace ClassHub.Domain.Entities.Administration;

public class OrganizationAddress
{
    public Guid Id { get; set; }

    public Guid OrganizationId { get; set; }
    public Guid MunicipalityId { get; set; }

    public OrganizationAddressType AddressType { get; set; }

    public string? Label { get; set; }

    public string? PostalCode { get; set; }
    public string Street { get; set; } = null!;
    public string? Number { get; set; }
    public string? Complement { get; set; }
    public string? District { get; set; }

    public bool IsPrimary { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }

    public Organization Organization { get; set; } = null!;
    public Municipality Municipality { get; set; } = null!;
}