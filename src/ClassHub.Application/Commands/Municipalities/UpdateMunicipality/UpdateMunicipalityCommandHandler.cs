using ClassHub.Application.Interfaces.Repositories;
using MediatR;

namespace ClassHub.Application.Commands.Municipalities.UpdateMunicipality;

public sealed class UpdateMunicipalityCommandHandler
    : IRequestHandler<UpdateMunicipalityCommand, Unit>
{
    private readonly IMunicipalityRepository _repository;

    public UpdateMunicipalityCommandHandler(
        IMunicipalityRepository repository)
    {
        _repository = repository;
    }

    public async Task<Unit> Handle(
        UpdateMunicipalityCommand request,
        CancellationToken cancellationToken)
    {
        // Busca o município que será atualizado.
        var municipality = await _repository.GetByIdAsync(
            request.Id,
            cancellationToken);

        // Não permite atualizar um registro inexistente.
        if (municipality is null)
        {
            throw new KeyNotFoundException(
                "Município não encontrado.");
        }

        // A entidade aplica as regras de domínio e atualiza UpdatedAt.
        municipality.Update(
            request.Name,
            request.StateCode);

        // Persiste as alterações no banco de dados.
        await _repository.UpdateAsync(
            municipality,
            cancellationToken);

        return Unit.Value;
    }
}