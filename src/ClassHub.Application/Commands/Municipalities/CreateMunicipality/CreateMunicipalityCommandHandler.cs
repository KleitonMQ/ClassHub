using ClassHub.Application.Interfaces.Repositories;
using ClassHub.Domain.Entities.Administration;
using MediatR;

namespace ClassHub.Application.Commands.Municipalities.CreateMunicipality;

public sealed class CreateMunicipalityCommandHandler
    : IRequestHandler<CreateMunicipalityCommand, Guid>
{
    private readonly IMunicipalityRepository _repository;

    public CreateMunicipalityCommandHandler(
        IMunicipalityRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(
        CreateMunicipalityCommand request,
        CancellationToken cancellationToken)
    {
        var ibgeCode = request.IbgeCode.Trim();

        if (await _repository.ExistsByIbgeCodeAsync(
            ibgeCode, cancellationToken))
        {
            throw new InvalidOperationException(
                "Já existe um município cadastrado com esse código IBGE.");
        }

        var municipality = new Municipality(
            ibgeCode,
            request.Name,
            request.StateCode);

        await _repository.AddAsync(
            municipality,
            cancellationToken);

        return municipality.Id;
    }
}