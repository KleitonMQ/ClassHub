using ClassHub.Application.Commands.Organizations.CreateOrganization;
using ClassHub.Application.DTOs.Organizations;
using ClassHub.Application.Interfaces.Repositories;
using ClassHub.Application.Interfaces.Services;
using ClassHub.Domain.Entities.Administration;
using ClassHub.Domain.Enums.Administration;
using Moq;

namespace ClassHub.Application.Tests.Commands.Organizations.CreateOrganization;

public class CreateOrganizationCommandHandlerTests
{
    private readonly Mock<IOrganizationRepository> _repository = new();
    private readonly Mock<IOrganizationCodeGenerator> _codeGenerator = new();
    private readonly CreateOrganizationCommandHandler _handler;

    public CreateOrganizationCommandHandlerTests()
    {
        _repository
            .Setup(x => x.ExistsByCnpjAsync(
                It.IsAny<Guid>(),
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _repository
            .Setup(x => x.AddAsync(
                It.IsAny<Organization>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _codeGenerator
            .Setup(x => x.GenerateNextCodeAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync("ORG000042");

        _handler = new CreateOrganizationCommandHandler(
            _repository.Object,
            _codeGenerator.Object);
    }

    [Fact]
    public async Task Handle_WithValidCommand_ShouldNormalizeAndSaveOrganizationGraph()
    {
        var tenantId = Guid.NewGuid();
        var municipalityId = Guid.NewGuid();
        using var cancellationSource = new CancellationTokenSource();
        var token = cancellationSource.Token;
        Organization? savedOrganization = null;
        _repository
            .Setup(x => x.AddAsync(It.IsAny<Organization>(), token))
            .Callback<Organization, CancellationToken>(
                (organization, _) => savedOrganization = organization)
            .Returns(Task.CompletedTask);

        var command = new CreateOrganizationCommand(
            tenantId,
            " Organização Exemplo ",
            OrganizationType.PublicAdministration,
            GovernmentLevel.State,
            LegalName: " Razão Social ",
            Cnpj: "12.345.678/0001-99",
            Email: " contato@example.com ",
            Website: " https://example.com ",
            Notes: " Observações ",
            Addresses:
            [
                new OrganizationAddressInputDto(
                    municipalityId,
                    OrganizationAddressType.Headquarters,
                    " Rua Principal ",
                    Number: " 10 ",
                    PostalCode: " 44000-000 ",
                    Complement: " Sala 2 ",
                    District: " Centro ",
                    Label: " Sede ",
                    IsPrimary: true)
            ],
            Contacts:
            [
                new OrganizationContactInputDto(
                    OrganizationContactType.Email,
                    " secretaria@example.com ",
                    Label: " Secretaria ",
                    ContactPerson: " Ana Souza ",
                    Department: " Atendimento ",
                    IsPrimary: true)
            ]);

        var result = await _handler.Handle(command, token);

        Assert.NotNull(savedOrganization);
        Assert.Equal(savedOrganization.Id, result);
        Assert.Equal(tenantId, savedOrganization.TenantId);
        Assert.Equal("ORG000042", savedOrganization.Code);
        Assert.Equal("Organização Exemplo", savedOrganization.Name);
        Assert.Equal("Razão Social", savedOrganization.LegalName);
        Assert.Equal("12345678000199", savedOrganization.Cnpj);
        Assert.Equal(OrganizationType.PublicAdministration, savedOrganization.Type);
        Assert.Equal(GovernmentLevel.State, savedOrganization.GovernmentLevel);
        Assert.Equal("contato@example.com", savedOrganization.Email);
        Assert.Equal("https://example.com", savedOrganization.Website);
        Assert.Equal("Observações", savedOrganization.Notes);

        var address = Assert.Single(savedOrganization.Addresses);
        Assert.Equal(municipalityId, address.MunicipalityId);
        Assert.Equal(OrganizationAddressType.Headquarters, address.AddressType);
        Assert.Equal("Rua Principal", address.Street);
        Assert.Equal("10", address.Number);
        Assert.Equal("44000-000", address.PostalCode);
        Assert.Equal("Sala 2", address.Complement);
        Assert.Equal("Centro", address.District);
        Assert.Equal("Sede", address.Label);
        Assert.True(address.IsPrimary);
        Assert.Equal(savedOrganization.Id, address.OrganizationId);

        var contact = Assert.Single(savedOrganization.Contacts);
        Assert.Equal(OrganizationContactType.Email, contact.ContactType);
        Assert.Equal("secretaria@example.com", contact.Value);
        Assert.Equal("Secretaria", contact.Label);
        Assert.Equal("Ana Souza", contact.ContactPerson);
        Assert.Equal("Atendimento", contact.Department);
        Assert.True(contact.IsPrimary);
        Assert.Equal(savedOrganization.Id, contact.OrganizationId);

        _repository.Verify(
            x => x.ExistsByCnpjAsync(tenantId, "12345678000199", token),
            Times.Once);
        _codeGenerator.Verify(x => x.GenerateNextCodeAsync(token), Times.Once);
        _repository.Verify(x => x.AddAsync(savedOrganization, token), Times.Once);
    }

    [Fact]
    public async Task Handle_WithBlankCnpj_ShouldSkipUniquenessCheckAndSave()
    {
        Organization? savedOrganization = null;
        _repository
            .Setup(x => x.AddAsync(
                It.IsAny<Organization>(),
                It.IsAny<CancellationToken>()))
            .Callback<Organization, CancellationToken>(
                (organization, _) => savedOrganization = organization)
            .Returns(Task.CompletedTask);

        var result = await _handler.Handle(
            CreateValidCommand(cnpj: " ", contacts: null),
            CancellationToken.None);

        Assert.NotNull(savedOrganization);
        Assert.Equal(result, savedOrganization.Id);
        Assert.Null(savedOrganization.Cnpj);
        Assert.Empty(savedOrganization.Contacts);
        _repository.Verify(
            x => x.ExistsByCnpjAsync(
                It.IsAny<Guid>(),
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
        _repository.Verify(
            x => x.AddAsync(savedOrganization, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenCnpjAlreadyExists_ShouldThrowBeforeGeneratingCodeOrSaving()
    {
        var tenantId = Guid.NewGuid();
        _repository
            .Setup(x => x.ExistsByCnpjAsync(
                tenantId,
                "12345678000199",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _handler.Handle(
                CreateValidCommand(tenantId, "12.345.678/0001-99"),
                CancellationToken.None));

        Assert.Contains("CNPJ", exception.Message);
        _codeGenerator.Verify(
            x => x.GenerateNextCodeAsync(It.IsAny<CancellationToken>()),
            Times.Never);
        _repository.Verify(
            x => x.AddAsync(It.IsAny<Organization>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_WhenCodeGenerationFails_ShouldPropagateAndNotSave()
    {
        var expectedException = new InvalidOperationException("Falha ao gerar código.");
        _codeGenerator
            .Setup(x => x.GenerateNextCodeAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(expectedException);

        var actualException = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _handler.Handle(CreateValidCommand(), CancellationToken.None));

        Assert.Same(expectedException, actualException);
        _repository.Verify(
            x => x.AddAsync(It.IsAny<Organization>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    private static CreateOrganizationCommand CreateValidCommand(
        Guid? tenantId = null,
        string? cnpj = null,
        IReadOnlyCollection<OrganizationContactInputDto>? contacts = null) => new(
            tenantId ?? Guid.NewGuid(),
            "Organização Exemplo",
            OrganizationType.EducationalInstitution,
            Cnpj: cnpj,
            Addresses:
            [
                new OrganizationAddressInputDto(
                    Guid.NewGuid(),
                    OrganizationAddressType.Headquarters,
                    "Rua Principal")
            ],
            Contacts: contacts);
}
