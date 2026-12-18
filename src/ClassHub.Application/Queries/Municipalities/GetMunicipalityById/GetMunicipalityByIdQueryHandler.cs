using ClassHub.Application.DTOs.Municipalities;
using ClassHub.Application.Interfaces.Repositories;
using MediatR;

namespace ClassHub.Application.Queries.Municipalities.GetMunicipalityById;

public sealed class GetMunicipalityByIdQueryHandler
    : IRequestHandler<GetMunicipalityByIdQuery, MunicipalityDto?>
{
    private readonly IMunicipalityRepository _repository;

    public GetMunicipalityByIdQueryHandler(
        IMunicipalityRepository repository)
    {
        _repository = repository;
    }

    public async Task<MunicipalityDto?> Handle(
        GetMunicipalityByIdQuery request,
        CancellationToken cancellationToken)
    {
        var municipality = await _repository.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (municipality is null)
            return null;

        return new MunicipalityDto(
            municipality.Id,
            municipality.IbgeCode,
            municipality.Name,
            municipality.StateCode,
            municipality.IsActive,
            municipality.CreatedAt,
            municipality.UpdatedAt);
    }
}