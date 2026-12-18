using ClassHub.Application.DTOs.Common;
using ClassHub.Application.DTOs.Organizations;
using ClassHub.Domain.Enums.Administration;
using MediatR;

namespace ClassHub.Application.Queries.Organizations.GetOrganizations;

public sealed record GetOrganizationsQuery(
    Guid TenantId,
    string? Name = null,
    string? Cnpj = null,
    OrganizationType? Type = null,
    OrganizationStatus? Status = null,
    int Page = 1,
    int PageSize = 20
) : IRequest<PagedResult<OrganizationListItemDto>>;