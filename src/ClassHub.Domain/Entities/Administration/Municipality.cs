namespace ClassHub.Domain.Entities.Administration;

public class Municipality
{
    // Construtor utilizado pelo EF Core.
    private Municipality()
    {
    }

    // Construtor utilizado pela aplicação.

    public Municipality(string ibgeCode, string name, string stateCode)
    {
        ibgeCode = ibgeCode?.Trim()!;
        name = name?.Trim()!;
        stateCode = stateCode?.Trim()!;

        if (string.IsNullOrWhiteSpace(ibgeCode))
            throw new ArgumentException("O código IBGE é obrigatório.", nameof(ibgeCode));

        if (ibgeCode.Length != 7 || !ibgeCode.All(char.IsDigit))
            throw new ArgumentException("O código IBGE deve conter 7 dígitos.", nameof(ibgeCode));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("O nome do município é obrigatório.", nameof(name));

        if (string.IsNullOrWhiteSpace(stateCode))
            throw new ArgumentException("A UF é obrigatória.", nameof(stateCode));

        if (stateCode.Length != 2 || !stateCode.All(char.IsLetter))
            throw new ArgumentException("A UF deve conter 2 letras.", nameof(stateCode));

        Id = Guid.NewGuid();
        IbgeCode = ibgeCode;
        Name = name;
        StateCode = stateCode.ToUpperInvariant();

        CreatedAt = DateTimeOffset.UtcNow;
        IsActive = true;
    }


    public Guid Id { get; private set; }

    public string IbgeCode { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public string StateCode { get; private set; } = null!;

    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }

    public bool IsActive { get; private set; } = true;

    public ICollection<OrganizationAddress> OrganizationAddresses { get; private set; }
        = new List<OrganizationAddress>();


    /// <summary>
    /// Atualiza o nome e a UF do município.
    /// O código IBGE permanece inalterado para preservar sua identificação.
    /// </summary>
    public void Update(string name, string stateCode)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(
                "O nome do município é obrigatório.",
                nameof(name));

        if (string.IsNullOrWhiteSpace(stateCode))
            throw new ArgumentException(
                "A UF é obrigatória.",
                nameof(stateCode));

        name = name.Trim();
        stateCode = stateCode.Trim();

        if (name.Length > 150)
            throw new ArgumentException(
                "O nome do município não pode ultrapassar 150 caracteres.",
                nameof(name));

        if (stateCode.Length != 2 || !stateCode.All(char.IsLetter))
            throw new ArgumentException(
                "A UF deve conter exatamente 2 letras.",
                nameof(stateCode));

        Name = name;
        StateCode = stateCode.ToUpperInvariant();

        UpdatedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Ativa o município.
    /// Se já estiver ativo, nenhuma alteração será realizada.
    /// </summary>
    public void Activate()
    {
        if (IsActive)
            return;

        IsActive = true;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Desativa o município sem excluir seus dados ou vínculos.
    /// Se já estiver inativo, nenhuma alteração será realizada.
    /// </summary>
    public void Deactivate()
    {
        if (!IsActive)
            return;

        IsActive = false;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}