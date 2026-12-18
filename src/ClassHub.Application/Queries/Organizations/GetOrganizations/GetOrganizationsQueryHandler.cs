using ClassHub.Application.DTOs.Common;
using ClassHub.Application.DTOs.Organizations;
using ClassHub.Application.Interfaces.Repositories;
using MediatR;

namespace ClassHub.Application.Queries.Organizations.GetOrganizations;

public sealed class GetOrganizationsQueryHandler
    : IRequestHandler<GetOrganizationsQuery,
        PagedResult<OrganizationListItemDto>>
{
    private readonly IOrganizationRepository _repository;

    public GetOrganizationsQueryHandler(
        IOrganizationRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResult<OrganizationListItemDto>> Handle(
        GetOrganizationsQuery request,
        CancellationToken cancellationToken)
    {
        var result = await _repository.GetPagedAsync(
            request.TenantId,
            request.Name,
            request.Cnpj,
            request.Type,
            request.Status,
            request.Page,
            request.PageSize,
            cancellationToken);

        var items = result.Items
            .Select(x => new OrganizationListItemDto(
                x.Id,
                x.Code,
                x.Name,
                x.Cnpj,
                x.Type,
                x.GovernmentLevel,
                x.Status))
            .ToList();

        return new PagedResult<OrganizationListItemDto>(
            items,
            result.Page,
            result.PageSize,
            result.TotalCount);
    }
}