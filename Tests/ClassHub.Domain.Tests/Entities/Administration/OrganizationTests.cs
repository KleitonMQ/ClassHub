
using ClassHub.Domain.Entities.Administration;
using ClassHub.Domain.Enums.Administration;

namespace ClassHub.Domain.Tests.Entities.Administration;

public class OrganizationTests
{
    private static Organization CreateOrganization(
        OrganizationType type = OrganizationType.EducationalInstitution,
        GovernmentLevel? governmentLevel = null)
    {
        return new Organization(
            Guid.NewGuid(),
            "ORG000001",
            "Escola Exemplo",
            type,
            governmentLevel);
    }

    // -------------------------------------------------------
    // CONSTRUTOR E INICIALIZAÇÃO
    // -------------------------------------------------------

    [Fact]
    public void Constructor_WithValidData_ShouldCreateOrganization()
    {
        // Arrange
        var tenantId = Guid.NewGuid();

        // Act
        var organization = new Organization(
            tenantId,
            "ORG000001",
            "Escola Exemplo",
            OrganizationType.EducationalInstitution);

        // Assert
        Assert.NotEqual(Guid.Empty, organization.Id);
        Assert.Equal(tenantId, organization.TenantId);
        Assert.Equal("ORG000001", organization.Code);
        Assert.Equal("Escola Exemplo", organization.Name);
        Assert.Equal(
            OrganizationType.EducationalInstitution,
            organization.Type);

        Assert.Null(organization.GovernmentLevel);
        Assert.Equal(OrganizationStatus.Active, organization.Status);
        Assert.Null(organization.UpdatedAt);

        Assert.NotNull(organization.Addresses);
        Assert.Empty(organization.Addresses);

        Assert.NotNull(organization.Contacts);
        Assert.Empty(organization.Contacts);
    }

    [Fact]
    public void Constructor_ShouldGenerateUniqueIds()
    {
        var first = CreateOrganization();
        var second = CreateOrganization();

        Assert.NotEqual(first.Id, second.Id);
    }

    [Fact]
    public void Constructor_ShouldSetCreatedAtInUtc()
    {
        var beforeCreation = DateTimeOffset.UtcNow;

        var organization = CreateOrganization();

        var afterCreation = DateTimeOffset.UtcNow;

        Assert.Equal(TimeSpan.Zero, organization.CreatedAt.Offset);

        Assert.InRange(
            organization.CreatedAt,
            beforeCreation,
            afterCreation);
    }

    [Fact]
    public void Constructor_WithWhitespace_ShouldTrimCodeAndName()
    {
        var organization = new Organization(
            Guid.NewGuid(),
            " ORG000001 ",
            " Escola Exemplo ",
            OrganizationType.EducationalInstitution);

        Assert.Equal("ORG000001", organization.Code);
        Assert.Equal("Escola Exemplo", organization.Name);
    }

    // -------------------------------------------------------
    // VALIDAÇÕES OBRIGATÓRIAS
    // -------------------------------------------------------

    [Fact]
    public void Constructor_WithEmptyTenantId_ShouldThrowArgumentException()
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new Organization(
                Guid.Empty,
                "ORG000001",
                "Escola Exemplo",
                OrganizationType.EducationalInstitution));

        Assert.Equal("tenantId", exception.ParamName);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Constructor_WithInvalidCode_ShouldThrowArgumentException(
        string code)
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new Organization(
                Guid.NewGuid(),
                code,
                "Escola Exemplo",
                OrganizationType.EducationalInstitution));

        Assert.Equal("code", exception.ParamName);
    }

    [Fact]
    public void Constructor_WithNullCode_ShouldThrowArgumentException()
    {
        Assert.Throws<ArgumentException>(
            () => new Organization(
                Guid.NewGuid(),
                null!,
                "Escola Exemplo",
                OrganizationType.EducationalInstitution));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Constructor_WithInvalidName_ShouldThrowArgumentException(
        string name)
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new Organization(
                Guid.NewGuid(),
                "ORG000001",
                name,
                OrganizationType.EducationalInstitution));

        Assert.Equal("name", exception.ParamName);
    }

    [Fact]
    public void Constructor_WithNullName_ShouldThrowArgumentException()
    {
        Assert.Throws<ArgumentException>(
            () => new Organization(
                Guid.NewGuid(),
                "ORG000001",
                null!,
                OrganizationType.EducationalInstitution));
    }

    // -------------------------------------------------------
    // TIPOS DE ORGANIZAÇÃO
    // -------------------------------------------------------

    [Theory]
    [InlineData(OrganizationType.PublicAdministration)]
    [InlineData(OrganizationType.PrivateEducationNetwork)]
    [InlineData(OrganizationType.EducationalInstitution)]
    [InlineData(OrganizationType.NonProfitOrganization)]
    [InlineData(OrganizationType.Other)]
    public void Constructor_WithValidType_ShouldCreateOrganization(
        OrganizationType type)
    {
        var organization = CreateOrganization(type);

        Assert.Equal(type, organization.Type);
    }

    [Fact]
    public void Constructor_WithInvalidType_ShouldThrowArgumentException()
    {
        var invalidType = (OrganizationType)999;

        var exception = Assert.Throws<ArgumentException>(
            () => CreateOrganization(invalidType));

        Assert.Equal("type", exception.ParamName);
    }

    // -------------------------------------------------------
    // NÍVEL GOVERNAMENTAL
    // -------------------------------------------------------

    [Theory]
    [InlineData(GovernmentLevel.Municipal)]
    [InlineData(GovernmentLevel.State)]
    [InlineData(GovernmentLevel.Federal)]
    public void Constructor_WithPublicAdministrationAndValidGovernmentLevel_ShouldSucceed(
        GovernmentLevel governmentLevel)
    {
        var organization = CreateOrganization(
            OrganizationType.PublicAdministration,
            governmentLevel);

        Assert.Equal(governmentLevel, organization.GovernmentLevel);
    }

    [Theory]
    [InlineData(OrganizationType.PrivateEducationNetwork)]
    [InlineData(OrganizationType.EducationalInstitution)]
    [InlineData(OrganizationType.NonProfitOrganization)]
    [InlineData(OrganizationType.Other)]
    public void Constructor_WithNonPublicTypeAndGovernmentLevel_ShouldThrowArgumentException(
        OrganizationType type)
    {
        var exception = Assert.Throws<ArgumentException>(
            () => CreateOrganization(type, GovernmentLevel.Municipal));

        Assert.Equal("governmentLevel", exception.ParamName);
    }

    [Fact]
    public void Constructor_WithInvalidGovernmentLevel_ShouldThrowArgumentException()
    {
        var invalidLevel = (GovernmentLevel)999;

        var exception = Assert.Throws<ArgumentException>(
            () => CreateOrganization(
                OrganizationType.PublicAdministration,
                invalidLevel));

        Assert.Equal("governmentLevel", exception.ParamName);
    }

    // -------------------------------------------------------
    // CAMPOS OPCIONAIS
    // -------------------------------------------------------

    [Fact]
    public void Constructor_WithOptionalValues_ShouldTrimValues()
    {
        var organization = new Organization(
            Guid.NewGuid(),
            "ORG000001",
            "Escola Exemplo",
            OrganizationType.EducationalInstitution,
            legalName: " Razão Social ",
            cnpj: " 12345678000199 ",
            email: " contato@escola.com ",
            website: " https://escola.com ",
            notes: " Observações ");

        Assert.Equal("Razão Social", organization.LegalName);
        Assert.Equal("12345678000199", organization.Cnpj);
        Assert.Equal("contato@escola.com", organization.Email);
        Assert.Equal("https://escola.com", organization.Website);
        Assert.Equal("Observações", organization.Notes);
    }

    [Fact]
    public void Constructor_WithEmptyOptionalValues_ShouldSetNull()
    {
        var organization = new Organization(
            Guid.NewGuid(),
            "ORG000001",
            "Escola Exemplo",
            OrganizationType.EducationalInstitution,
            legalName: "",
            cnpj: " ",
            email: null,
            website: "",
            notes: "   ");

        Assert.Null(organization.LegalName);
        Assert.Null(organization.Cnpj);
        Assert.Null(organization.Email);
        Assert.Null(organization.Website);
        Assert.Null(organization.Notes);
    }

    // -------------------------------------------------------
    // ENDEREÇOS
    // -------------------------------------------------------

    [Fact]
    public void AddAddress_WithValidAddress_ShouldAddToCollection()
    {
        var organization = CreateOrganization();

        var address = new OrganizationAddress(
            organization.Id,
            Guid.NewGuid(),
            OrganizationAddressType.Headquarters,
            "Rua Principal");

        organization.AddAddress(address);

        Assert.Single(organization.Addresses);
        Assert.Contains(address, organization.Addresses);
    }

    [Fact]
    public void AddAddress_WithNull_ShouldThrowArgumentNullException()
    {
        var organization = CreateOrganization();

        Assert.Throws<ArgumentNullException>(
            () => organization.AddAddress(null!));
    }

    [Fact]
    public void AddAddress_WithAddressFromAnotherOrganization_ShouldThrowArgumentException()
    {
        var organization = CreateOrganization();

        var address = new OrganizationAddress(
            Guid.NewGuid(),
            Guid.NewGuid(),
            OrganizationAddressType.Headquarters,
            "Rua Principal");

        var exception = Assert.Throws<ArgumentException>(
            () => organization.AddAddress(address));

        Assert.Equal("address", exception.ParamName);
        Assert.Empty(organization.Addresses);
    }

    [Fact]
    public void AddAddress_WithMultipleAddresses_ShouldAddAllToCollection()
    {
        var organization = CreateOrganization();
        var firstAddress = new OrganizationAddress(
            organization.Id,
            Guid.NewGuid(),
            OrganizationAddressType.Headquarters,
            "Rua Principal");
        var secondAddress = new OrganizationAddress(
            organization.Id,
            Guid.NewGuid(),
            OrganizationAddressType.Administrative,
            "Avenida Central");

        organization.AddAddress(firstAddress);
        organization.AddAddress(secondAddress);

        Assert.Equal(2, organization.Addresses.Count);
        Assert.Contains(firstAddress, organization.Addresses);
        Assert.Contains(secondAddress, organization.Addresses);
    }

    // -------------------------------------------------------
    // CONTATOS
    // -------------------------------------------------------

    [Fact]
    public void AddContact_WithValidContact_ShouldAddToCollection()
    {
        var organization = CreateOrganization();

        var contact = new OrganizationContact(
            organization.Id,
            OrganizationContactType.Phone,
            "(75) 99999-9999");

        organization.AddContact(contact);

        Assert.Single(organization.Contacts);
        Assert.Contains(contact, organization.Contacts);
    }

    [Fact]
    public void AddContact_WithNull_ShouldThrowArgumentNullException()
    {
        var organization = CreateOrganization();

        Assert.Throws<ArgumentNullException>(
            () => organization.AddContact(null!));
    }

    [Fact]
    public void AddContact_WithContactFromAnotherOrganization_ShouldThrowArgumentException()
    {
        var organization = CreateOrganization();

        var contact = new OrganizationContact(
            Guid.NewGuid(),
            OrganizationContactType.Phone,
            "(75) 99999-9999");

        var exception = Assert.Throws<ArgumentException>(
            () => organization.AddContact(contact));

        Assert.Equal("contact", exception.ParamName);
        Assert.Empty(organization.Contacts);
    }

    [Fact]
    public void AddContact_WithMultipleContacts_ShouldAddAllToCollection()
    {
        var organization = CreateOrganization();
        var firstContact = new OrganizationContact(
            organization.Id,
            OrganizationContactType.Phone,
            "(75) 99999-1111");
        var secondContact = new OrganizationContact(
            organization.Id,
            OrganizationContactType.Phone,
            "(75) 99999-2222");

        organization.AddContact(firstContact);
        organization.AddContact(secondContact);

        Assert.Equal(2, organization.Contacts.Count);
        Assert.Contains(firstContact, organization.Contacts);
        Assert.Contains(secondContact, organization.Contacts);
    }

    [Fact]
    public void Update_WithValidData_ShouldNormalizeFieldsPreserveIdentityAndSetUpdatedAt()
    {
        var organization = new Organization(
            Guid.NewGuid(), "ORG000001", "Nome antigo",
            OrganizationType.EducationalInstitution,
            legalName: "Razão antiga", cnpj: "12345678000199",
            email: "antigo@example.test", website: "https://old.example.test",
            notes: "Notas antigas");
        var tenantId = organization.TenantId;
        var id = organization.Id;
        var createdAt = organization.CreatedAt;
        var address = new OrganizationAddress(
            organization.Id, Guid.NewGuid(), OrganizationAddressType.Headquarters,
            "Rua Principal", isPrimary: true);
        var contact = new OrganizationContact(
            organization.Id, OrganizationContactType.Email, "old@example.test", isPrimary: true);
        organization.AddAddress(address);
        organization.AddContact(contact);
        var beforeUpdate = DateTimeOffset.UtcNow;

        organization.Update(
            " Nome novo ", OrganizationType.PublicAdministration, GovernmentLevel.State,
            " Razão nova ", " 12345678000199 ", " novo@example.test ",
            " https://new.example.test ", " Notas novas ");

        Assert.Equal(id, organization.Id);
        Assert.Equal(tenantId, organization.TenantId);
        Assert.Equal("ORG000001", organization.Code);
        Assert.Equal(createdAt, organization.CreatedAt);
        Assert.Equal(OrganizationStatus.Active, organization.Status);
        Assert.Equal("Nome novo", organization.Name);
        Assert.Equal(OrganizationType.PublicAdministration, organization.Type);
        Assert.Equal(GovernmentLevel.State, organization.GovernmentLevel);
        Assert.Equal("Razão nova", organization.LegalName);
        Assert.Equal("12345678000199", organization.Cnpj);
        Assert.Equal("novo@example.test", organization.Email);
        Assert.Equal("https://new.example.test", organization.Website);
        Assert.Equal("Notas novas", organization.Notes);
        Assert.Same(address, Assert.Single(organization.Addresses));
        Assert.Same(contact, Assert.Single(organization.Contacts));
        Assert.NotNull(organization.UpdatedAt);
        Assert.Equal(TimeSpan.Zero, organization.UpdatedAt!.Value.Offset);
        Assert.True(organization.UpdatedAt >= beforeUpdate);
    }

    [Fact]
    public void Update_WithBlankOptionalFields_ShouldNormalizeThemToNull()
    {
        var organization = CreateOrganization();

        organization.Update(
            "Nome novo", OrganizationType.EducationalInstitution,
            legalName: " ", cnpj: null, email: "", website: "  ", notes: null);

        Assert.Null(organization.LegalName);
        Assert.Null(organization.Cnpj);
        Assert.Null(organization.Email);
        Assert.Null(organization.Website);
        Assert.Null(organization.Notes);
        Assert.NotNull(organization.UpdatedAt);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Update_WithMissingName_ShouldThrowWithoutChangingOrganization(string? name)
    {
        var organization = CreateOrganization();

        var exception = Assert.Throws<ArgumentException>(
            () => organization.Update(name!, OrganizationType.Other));

        Assert.Equal("name", exception.ParamName);
        Assert.Equal("Organização de Teste", organization.Name);
        Assert.Null(organization.UpdatedAt);
    }

    [Fact]
    public void Update_WithNameLongerThan200Characters_ShouldThrow()
    {
        var organization = CreateOrganization();

        var exception = Assert.Throws<ArgumentException>(
            () => organization.Update(new string('n', 201), OrganizationType.Other));

        Assert.Equal("name", exception.ParamName);
        Assert.Equal("Organização de Teste", organization.Name);
        Assert.Null(organization.UpdatedAt);
    }

    [Fact]
    public void Update_WithNameAtMaximumLength_ShouldSucceed()
    {
        var organization = CreateOrganization();
        var name = new string('n', 200);

        organization.Update(name, OrganizationType.Other);

        Assert.Equal(name, organization.Name);
    }

    [Fact]
    public void Update_WithUndefinedType_ShouldThrowWithoutChangingOrganization()
    {
        var organization = CreateOrganization();

        var exception = Assert.Throws<ArgumentException>(
            () => organization.Update("Nome novo", (OrganizationType)999));

        Assert.Equal("type", exception.ParamName);
        Assert.Equal("Organização de Teste", organization.Name);
        Assert.Null(organization.UpdatedAt);
    }

    [Fact]
    public void Update_WithGovernmentLevelForNonPublicType_ShouldThrowWithoutChangingOrganization()
    {
        var organization = CreateOrganization();

        var exception = Assert.Throws<ArgumentException>(
            () => organization.Update(
                "Nome novo", OrganizationType.EducationalInstitution,
                GovernmentLevel.Municipal));

        Assert.Equal("governmentLevel", exception.ParamName);
        Assert.Equal("Organização de Teste", organization.Name);
        Assert.Null(organization.UpdatedAt);
    }

    [Fact]
    public void Update_WithUndefinedGovernmentLevel_ShouldThrowWithoutChangingOrganization()
    {
        var organization = CreateOrganization();

        var exception = Assert.Throws<ArgumentException>(
            () => organization.Update(
                "Nome novo", OrganizationType.PublicAdministration,
                (GovernmentLevel)999));

        Assert.Equal("governmentLevel", exception.ParamName);
        Assert.Equal("Organização de Teste", organization.Name);
        Assert.Null(organization.UpdatedAt);
    }

    [Fact]
    public void Suspend_WhenOrganizationIsActive_ShouldChangeStatusToSuspended()
    {
        // Arrange
        var organization = CreateOrganization();

        // Act
        organization.Suspend();

        // Assert
        Assert.Equal(OrganizationStatus.Suspended, organization.Status);
        Assert.NotNull(organization.UpdatedAt);
    }

    [Fact]
    public void Suspend_WhenOrganizationIsAlreadySuspended_ShouldThrow()
    {
        // Arrange
        var organization = CreateOrganization();
        organization.Suspend();

        // Act
        var exception = Assert.Throws<InvalidOperationException>(
            () => organization.Suspend());

        // Assert
        Assert.Equal(
            "Somente organizações ativas podem ser suspensas.",
            exception.Message);
    }

    [Fact]
    public void Suspend_WhenOrganizationIsInactive_ShouldThrow()
    {
        // Arrange
        var organization = CreateOrganization();

        // Inativação será implementada na próxima etapa.
        // Por enquanto, simulamos o estado para testar a regra.
        SetStatus(organization, OrganizationStatus.Inactive);

        // Act
        var exception = Assert.Throws<InvalidOperationException>(
            () => organization.Suspend());

        // Assert
        Assert.Equal(
            "Somente organizações ativas podem ser suspensas.",
            exception.Message);
    }

    [Fact]
    public void Suspend_ShouldPreserveOrganizationData()
    {
        // Arrange
        var organization = CreateOrganization();

        var originalId = organization.Id;
        var originalTenantId = organization.TenantId;
        var originalCode = organization.Code;
        var originalName = organization.Name;
        var originalCreatedAt = organization.CreatedAt;

        // Act
        organization.Suspend();

        // Assert
        Assert.Equal(originalId, organization.Id);
        Assert.Equal(originalTenantId, organization.TenantId);
        Assert.Equal(originalCode, organization.Code);
        Assert.Equal(originalName, organization.Name);
        Assert.Equal(originalCreatedAt, organization.CreatedAt);
    }

    private static Organization CreateOrganization()
    {
        return new Organization(
            Guid.NewGuid(),
            "ORG000001",
            "Organização de Teste",
            OrganizationType.EducationalInstitution);
    }

    private static void SetStatus(
        Organization organization,
        OrganizationStatus status)
    {
        var property = typeof(Organization).GetProperty(nameof(Organization.Status));

        Assert.NotNull(property);

        property.SetValue(organization, status);
    }
}
