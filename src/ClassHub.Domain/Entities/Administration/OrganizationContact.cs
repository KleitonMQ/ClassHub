
using ClassHub.Domain.Enums.Administration;

namespace ClassHub.Domain.Entities.Administration;

public class OrganizationContact
{
    // Construtor utilizado pelo EF Core.
    private OrganizationContact()
    {
    }

    // Construtor utilizado pela aplicação.
    public OrganizationContact(
        Guid organizationId,
        OrganizationContactType contactType,
        string value,
        string? label = null,
        string? contactPerson = null,
        string? department = null,
        bool isPrimary = false)
    {
        if (organizationId == Guid.Empty)
            throw new ArgumentException("A organização é obrigatória.", nameof(organizationId));

        if (!Enum.IsDefined(contactType))
            throw new ArgumentException("Tipo de contato inválido.", nameof(contactType));

        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("O valor do contato é obrigatório.", nameof(value));

        Id = Guid.NewGuid();

        OrganizationId = organizationId;
        ContactType = contactType;

        Value = value.Trim();
        Label = NormalizeOptionalValue(label);
        ContactPerson = NormalizeOptionalValue(contactPerson);
        Department = NormalizeOptionalValue(department);

        IsPrimary = isPrimary;

        CreatedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid OrganizationId { get; private set; }

    public OrganizationContactType ContactType { get; private set; }

    public string? Label { get; private set; }
    public string Value { get; private set; } = null!;

    public string? ContactPerson { get; private set; }
    public string? Department { get; private set; }

    public bool IsPrimary { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }

    public Organization Organization { get; private set; } = null!;

    private static string? NormalizeOptionalValue(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
