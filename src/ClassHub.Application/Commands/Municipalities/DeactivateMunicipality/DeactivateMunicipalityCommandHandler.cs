using ClassHub.Application.Interfaces.Repositories;
using MediatR;

namespace ClassHub.Application.Commands.Municipalities.DeactivateMunicipality;

public sealed class DeactivateMunicipalityCommandHandler
    : IRequestHandler<DeactivateMunicipalityCommand, Unit>
{
    private readonly IMunicipalityRepository _repository;

    public DeactivateMunicipalityCommandHandler(
        IMunicipalityRepository repository)
    {
        _repository = repository;
    }

    public async Task<Unit> Handle(
        DeactivateMunicipalityCommand request,
        CancellationToken cancellationToken)
    {
        // Busca o município que será desativado.
        var municipality = await _repository.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (municipality is null)
            throw new KeyNotFoundException("Município não encontrado.");

        // A entidade controla a alteração do status e do UpdatedAt.
        municipality.Deactivate();

        // Persiste a alteração sem excluir o registro do banco.
        await _repository.UpdateAsync(
            municipality,
            cancellationToken);

        return Unit.Value;
    }
}