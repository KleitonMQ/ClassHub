
namespace ClassHub.Domain.Entities.Administration;

public class Tenant
{
    // Construtor utilizado pelo EF Core.
    private Tenant()
    {
    }

    // Construtor utilizado pela aplicação.
    public Tenant(
        string name,
        string? legalName = null,
        string? cnpj = null,
        string? email = null,
        string? website = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("O nome do Tenant é obrigatório.", nameof(name));

        Id = Guid.NewGuid();

        Name = name.Trim();
        LegalName = NormalizeOptionalValue(legalName);
        Cnpj = NormalizeOptionalValue(cnpj);
        Email = NormalizeOptionalValue(email);
        Website = NormalizeOptionalValue(website);

        IsActive = true;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; } = null!;

    public string? LegalName { get; private set; }

    public string? Cnpj { get; private set; }

    public string? Email { get; private set; }

    public string? Website { get; private set; }

    public bool IsActive { get; private set; } = true;

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? UpdatedAt { get; private set; }

    public ICollection<Organization> Organizations { get; private set; }
        = new List<Organization>();

    private static string? NormalizeOptionalValue(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
