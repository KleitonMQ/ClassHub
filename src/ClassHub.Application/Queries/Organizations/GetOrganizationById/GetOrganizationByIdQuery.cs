using ClassHub.Application.DTOs.Organizations;
using MediatR;

namespace ClassHub.Application.Queries.Organizations.GetOrganizationById;

public sealed record GetOrganizationByIdQuery(
    Guid TenantId,
    Guid Id) : IRequest<OrganizationDto?>;