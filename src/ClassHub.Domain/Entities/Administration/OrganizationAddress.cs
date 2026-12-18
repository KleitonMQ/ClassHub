
using ClassHub.Domain.Enums.Administration;

namespace ClassHub.Domain.Entities.Administration;

public class OrganizationAddress
{
    // Construtor utilizado pelo EF Core.
    private OrganizationAddress()
    {
    }

    // Construtor utilizado pela aplicação.
    public OrganizationAddress(
        Guid organizationId,
        Guid municipalityId,
        OrganizationAddressType addressType,
        string street,
        string? number = null,
        string? postalCode = null,
        string? complement = null,
        string? district = null,
        string? label = null,
        bool isPrimary = false)
    {
        if (organizationId == Guid.Empty)
            throw new ArgumentException("A organização é obrigatória.", nameof(organizationId));

        if (municipalityId == Guid.Empty)
            throw new ArgumentException("O município é obrigatório.", nameof(municipalityId));

        if (!Enum.IsDefined(addressType))
            throw new ArgumentException("Tipo de endereço inválido.", nameof(addressType));

        if (string.IsNullOrWhiteSpace(street))
            throw new ArgumentException("O logradouro é obrigatório.", nameof(street));

        Id = Guid.NewGuid();

        OrganizationId = organizationId;
        MunicipalityId = municipalityId;

        AddressType = addressType;

        Street = street.Trim();
        Number = NormalizeOptionalValue(number);
        PostalCode = NormalizeOptionalValue(postalCode);
        Complement = NormalizeOptionalValue(complement);
        District = NormalizeOptionalValue(district);
        Label = NormalizeOptionalValue(label);

        IsPrimary = isPrimary;

        CreatedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid OrganizationId { get; private set; }
    public Guid MunicipalityId { get; private set; }

    public OrganizationAddressType AddressType { get; private set; }

    public string? Label { get; private set; }

    public string? PostalCode { get; private set; }
    public string Street { get; private set; } = null!;
    public string? Number { get; private set; }
    public string? Complement { get; private set; }
    public string? District { get; private set; }

    public bool IsPrimary { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }

    public Organization Organization { get; private set; } = null!;
    public Municipality Municipality { get; private set; } = null!;

    private static string? NormalizeOptionalValue(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
