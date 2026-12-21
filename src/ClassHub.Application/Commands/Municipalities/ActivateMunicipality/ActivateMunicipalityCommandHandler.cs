using ClassHub.Application.Interfaces.Repositories;
using MediatR;

namespace ClassHub.Application.Commands.Municipalities.ActivateMunicipality;

public sealed class ActivateMunicipalityCommandHandler
    : IRequestHandler<ActivateMunicipalityCommand, Unit>
{
    private readonly IMunicipalityRepository _repository;

    public ActivateMunicipalityCommandHandler(
        IMunicipalityRepository repository)
    {
        _repository = repository;
    }

    public async Task<Unit> Handle(
        ActivateMunicipalityCommand request,
        CancellationToken cancellationToken)
    {
        // Busca o município que será reativado.
        var municipality = await _repository.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (municipality is null)
            throw new KeyNotFoundException("Município não encontrado.");

        // A entidade controla a alteração do status e do UpdatedAt.
        municipality.Activate();

        // Persiste a alteração no banco de dados.
        await _repository.UpdateAsync(
            municipality,
            cancellationToken);

        return Unit.Value;
    }
}