using ClassHub.Application.DTOs.Municipalities;
using MediatR;

namespace ClassHub.Application.Queries.Municipalities.GetMunicipalityById;

public sealed record GetMunicipalityByIdQuery(
    Guid Id) : IRequest<MunicipalityDto?>;