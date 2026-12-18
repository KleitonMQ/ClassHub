using ClassHub.Application.DTOs.Common;
using ClassHub.Application.DTOs.Municipalities;
using ClassHub.Application.Interfaces.Repositories;
using MediatR;

namespace ClassHub.Application.Queries.Municipalities.GetMunicipalities;

public sealed class GetMunicipalitiesQueryHandler
    : IRequestHandler<GetMunicipalitiesQuery,
        PagedResult<MunicipalityListItemDto>>
{
    private readonly IMunicipalityRepository _repository;

    public GetMunicipalitiesQueryHandler(
        IMunicipalityRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResult<MunicipalityListItemDto>> Handle(
        GetMunicipalitiesQuery request,
        CancellationToken cancellationToken)
    {
        var result = await _repository.GetPagedAsync(
            request.Name,
            request.StateCode,
            request.IsActive,
            request.Page,
            request.PageSize,
            cancellationToken);

        var items = result.Items
            .Select(x => new MunicipalityListItemDto(
                x.Id,
                x.IbgeCode,
                x.Name,
                x.StateCode,
                x.IsActive))
            .ToList();

        return new PagedResult<MunicipalityListItemDto>(
            items,
            result.Page,
            result.PageSize,
            result.TotalCount);
    }
}