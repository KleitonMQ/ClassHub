
using ClassHub.Domain.Enums.Administration;

namespace ClassHub.Domain.Entities.Administration;

public class Organization
{
    // Construtor utilizado pelo EF Core.
    private Organization()
    {
    }

    // Construtor utilizado pela aplicação.
    public Organization(
        Guid tenantId,
        string code,
        string name,
        OrganizationType type,
        GovernmentLevel? governmentLevel = null,
        string? legalName = null,
        string? cnpj = null,
        string? email = null,
        string? website = null,
        string? notes = null)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("O Tenant é obrigatório.", nameof(tenantId));

        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("O código da organização é obrigatório.", nameof(code));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("O nome da organização é obrigatório.", nameof(name));

        if (!Enum.IsDefined(type))
            throw new ArgumentException("Tipo de organização inválido.", nameof(type));

        if (governmentLevel.HasValue &&
            type != OrganizationType.PublicAdministration)
        {
            throw new ArgumentException(
                "O nível governamental só pode ser informado para organizações públicas.",
                nameof(governmentLevel));
        }

        if (governmentLevel.HasValue &&
            !Enum.IsDefined(governmentLevel.Value))
        {
            throw new ArgumentException(
                "Nível governamental inválido.",
                nameof(governmentLevel));
        }

        Id = Guid.NewGuid();
        TenantId = tenantId;

        Code = code.Trim();
        Name = name.Trim();
        Type = type;
        GovernmentLevel = governmentLevel;

        LegalName = NormalizeOptionalValue(legalName);
        Cnpj = NormalizeOptionalValue(cnpj);
        Email = NormalizeOptionalValue(email);
        Website = NormalizeOptionalValue(website);
        Notes = NormalizeOptionalValue(notes);

        Status = OrganizationStatus.Active;

        CreatedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public string? LegalName { get; private set; }
    public string? Cnpj { get; private set; }

    public OrganizationType Type { get; private set; }
    public GovernmentLevel? GovernmentLevel { get; private set; }
    public OrganizationStatus Status { get; private set; } = OrganizationStatus.Active;

    public string? Email { get; private set; }
    public string? Website { get; private set; }
    public string? Notes { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }

    public Tenant Tenant { get; private set; } = null!;

    public ICollection<OrganizationAddress> Addresses { get; private set; }
        = new List<OrganizationAddress>();

    public ICollection<OrganizationContact> Contacts { get; private set; }
        = new List<OrganizationContact>();

    private static string? NormalizeOptionalValue(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    public void AddAddress(OrganizationAddress address)
    {
        ArgumentNullException.ThrowIfNull(address);

        if (address.OrganizationId != Id)
            throw new ArgumentException(
                "O endereço não pertence a esta organização.",
                nameof(address));

        Addresses.Add(address);
    }

    public void AddContact(OrganizationContact contact)
    {
        ArgumentNullException.ThrowIfNull(contact);

        if (contact.OrganizationId != Id)
            throw new ArgumentException(
                "O contato não pertence a esta organização.",
                nameof(contact));

        Contacts.Add(contact);
    }

    public void Update(
        string name,
        OrganizationType type,
        GovernmentLevel? governmentLevel = null,
        string? legalName = null,
        string? cnpj = null,
        string? email = null,
        string? website = null,
        string? notes = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(
                "O nome da organização é obrigatório.",
                nameof(name));

        if (name.Trim().Length > 200)
            throw new ArgumentException(
                "O nome da organização não pode ultrapassar 200 caracteres.",
                nameof(name));

        if (!Enum.IsDefined(type))
            throw new ArgumentException(
                "Tipo de organização inválido.",
                nameof(type));

        if (governmentLevel.HasValue &&
            type != OrganizationType.PublicAdministration)
        {
            throw new ArgumentException(
                "O nível governamental só pode ser informado para organizações públicas.",
                nameof(governmentLevel));
        }

        if (governmentLevel.HasValue &&
            !Enum.IsDefined(governmentLevel.Value))
        {
            throw new ArgumentException(
                "Nível governamental inválido.",
                nameof(governmentLevel));
        }

        Name = name.Trim();
        Type = type;
        GovernmentLevel = governmentLevel;

        LegalName = NormalizeOptionalValue(legalName);
        Cnpj = NormalizeOptionalValue(cnpj);
        Email = NormalizeOptionalValue(email);
        Website = NormalizeOptionalValue(website);
        Notes = NormalizeOptionalValue(notes);

        UpdatedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Suspende temporariamente a organização.
    /// Somente organizações ativas podem ser suspensas.
    /// </summary>
    public void Suspend()
    {
        if (Status != OrganizationStatus.Active)
        {
            throw new InvalidOperationException(
                "Somente organizações ativas podem ser suspensas.");
        }

        Status = OrganizationStatus.Suspended;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
