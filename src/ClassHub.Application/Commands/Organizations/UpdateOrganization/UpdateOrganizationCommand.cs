using ClassHub.Domain.Enums.Administration;
using MediatR;

namespace ClassHub.Application.Commands.Organizations.UpdateOrganization;

// Solicita a atualização dos dados cadastrais de uma organização.
public sealed record UpdateOrganizationCommand(
    Guid TenantId,
    Guid Id,
    string Name,
    OrganizationType Type,
    GovernmentLevel? GovernmentLevel = null,
    string? LegalName = null,
    string? Cnpj = null,
    string? Email = null,
    string? Website = null,
    string? Notes = null
) : IRequest<Unit>;