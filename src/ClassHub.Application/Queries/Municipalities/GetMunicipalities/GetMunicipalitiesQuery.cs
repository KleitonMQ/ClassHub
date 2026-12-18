using ClassHub.Application.DTOs.Common;
using ClassHub.Application.DTOs.Municipalities;
using MediatR;

namespace ClassHub.Application.Queries.Municipalities.GetMunicipalities;

public sealed record GetMunicipalitiesQuery(
    string? Name = null,
    string? StateCode = null,
    bool? IsActive = null,
    int Page = 1,
    int PageSize = 20) : IRequest<PagedResult<MunicipalityListItemDto>>;