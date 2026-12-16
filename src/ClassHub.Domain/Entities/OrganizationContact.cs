using ClassHub.Domain.Enums.Administration;

namespace ClassHub.Domain.Entities.Administration;

public class OrganizationContact
{
    public Guid Id { get; set; }

    public Guid OrganizationId { get; set; }

    public OrganizationContactType ContactType { get; set; }

    public string? Label { get; set; }
    public string Value { get; set; } = null!;

    public string? ContactPerson { get; set; }
    public string? Department { get; set; }

    public bool IsPrimary { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }

    public Organization Organization { get; set; } = null!;
}