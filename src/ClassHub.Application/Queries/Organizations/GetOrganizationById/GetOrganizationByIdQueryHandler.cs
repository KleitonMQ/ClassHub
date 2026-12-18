using ClassHub.Application.DTOs.Organizations;
using ClassHub.Application.Interfaces.Repositories;
using MediatR;

namespace ClassHub.Application.Queries.Organizations.GetOrganizationById;

public sealed class GetOrganizationByIdQueryHandler
    : IRequestHandler<GetOrganizationByIdQuery, OrganizationDto?>
{
    private readonly IOrganizationRepository _repository;

    public GetOrganizationByIdQueryHandler(
        IOrganizationRepository repository)
    {
        _repository = repository;
    }

    public async Task<OrganizationDto?> Handle(
        GetOrganizationByIdQuery request,
        CancellationToken cancellationToken)
    {
        var organization = await _repository.GetByIdAsync(
            request.TenantId,
            request.Id,
            cancellationToken);

        if (organization is null)
            return null;

        var addresses = organization.Addresses
            .Select(x => new OrganizationAddressDto(
                x.Id,
                x.MunicipalityId,
                x.Municipality.Name,
                x.Municipality.StateCode,
                x.AddressType,
                x.Street,
                x.Number,
                x.PostalCode,
                x.Complement,
                x.District,
                x.Label,
                x.IsPrimary))
            .ToList();

        var contacts = organization.Contacts
            .Select(x => new OrganizationContactDto(
                x.Id,
                x.ContactType,
                x.Value,
                x.Label,
                x.ContactPerson,
                x.Department,
                x.IsPrimary))
            .ToList();

        return new OrganizationDto(
            organization.Id,
            organization.TenantId,
            organization.Code,
            organization.Name,
            organization.LegalName,
            organization.Cnpj,
            organization.Type,
            organization.GovernmentLevel,
            organization.Status,
            organization.Email,
            organization.Website,
            organization.Notes,
            organization.CreatedAt,
            organization.UpdatedAt,
            addresses,
            contacts);
    }
}