using System.Text.RegularExpressions;
using ClassHub.Application.Interfaces.Repositories;
using ClassHub.Application.Interfaces.Services;
using ClassHub.Domain.Entities.Administration;
using MediatR;

namespace ClassHub.Application.Commands.Organizations.CreateOrganization;

public sealed class CreateOrganizationCommandHandler
    : IRequestHandler<CreateOrganizationCommand, Guid>
{
    private readonly IOrganizationRepository _repository;
    private readonly IOrganizationCodeGenerator _codeGenerator;

    public CreateOrganizationCommandHandler(
        IOrganizationRepository repository,
        IOrganizationCodeGenerator codeGenerator)
    {
        _repository = repository;
        _codeGenerator = codeGenerator;
    }

    public async Task<Guid> Handle(
        CreateOrganizationCommand request,
        CancellationToken cancellationToken)
    {
        var cnpj = string.IsNullOrWhiteSpace(request.Cnpj)
            ? null
            : Regex.Replace(request.Cnpj, @"\D", "");

        if (cnpj is not null &&
            await _repository.ExistsByCnpjAsync(
                request.TenantId, cnpj, cancellationToken))
        {
            throw new InvalidOperationException(
                "Já existe uma organização com esse CNPJ neste Tenant.");
        }

        var code = await _codeGenerator.GenerateNextCodeAsync(
            cancellationToken);

        var organization = new Organization(
            request.TenantId,
            code,
            request.Name,
            request.Type,
            request.GovernmentLevel,
            request.LegalName,
            cnpj,
            request.Email,
            request.Website,
            request.Notes);

        foreach (var addressInput in request.Addresses!)
        {
            var address = new OrganizationAddress(
                organization.Id,
                addressInput.MunicipalityId,
                addressInput.AddressType,
                addressInput.Street,
                addressInput.Number,
                addressInput.PostalCode,
                addressInput.Complement,
                addressInput.District,
                addressInput.Label,
                addressInput.IsPrimary);

            organization.AddAddress(address);
        }

        if (request.Contacts is not null)
        {
            foreach (var contactInput in request.Contacts)
            {
                var contact = new OrganizationContact(
                    organization.Id,
                    contactInput.ContactType,
                    contactInput.Value,
                    contactInput.Label,
                    contactInput.ContactPerson,
                    contactInput.Department,
                    contactInput.IsPrimary);

                organization.AddContact(contact);
            }
        }

        await _repository.AddAsync(
            organization,
            cancellationToken);

        return organization.Id;
    }
}