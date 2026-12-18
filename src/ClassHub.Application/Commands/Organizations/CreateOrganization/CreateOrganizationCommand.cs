using ClassHub.Application.DTOs.Organizations;
using ClassHub.Domain.Enums.Administration;
using MediatR;

namespace ClassHub.Application.Commands.Organizations.CreateOrganization;

public sealed record CreateOrganizationCommand(
    Guid TenantId,
    string Name,
    OrganizationType Type,
    GovernmentLevel? GovernmentLevel = null,
    string? LegalName = null,
    string? Cnpj = null,
    string? Email = null,
    string? Website = null,
    string? Notes = null,
    IReadOnlyCollection<OrganizationAddressInputDto>? Addresses = null,
    IReadOnlyCollection<OrganizationContactInputDto>? Contacts = null
) : IRequest<Guid>;