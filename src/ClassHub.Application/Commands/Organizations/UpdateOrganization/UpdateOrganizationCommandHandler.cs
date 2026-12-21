using System.Text.RegularExpressions;
using ClassHub.Application.Interfaces.Repositories;
using MediatR;

namespace ClassHub.Application.Commands.Organizations.UpdateOrganization;

public sealed class UpdateOrganizationCommandHandler
    : IRequestHandler<UpdateOrganizationCommand, Unit>
{
    private readonly IOrganizationRepository _repository;

    public UpdateOrganizationCommandHandler(
        IOrganizationRepository repository)
    {
        _repository = repository;
    }

    public async Task<Unit> Handle(
        UpdateOrganizationCommand request,
        CancellationToken cancellationToken)
    {
        // Busca a organização dentro do Tenant informado.
        // Isso também impede atualizar uma organização de outro Tenant.
        var organization = await _repository.GetByIdAsync(
            request.TenantId,
            request.Id,
            cancellationToken);

        if (organization is null)
            throw new KeyNotFoundException(
                "Organização não encontrada.");

        // Remove pontuação do CNPJ antes de verificar e salvar.
        var cnpj = string.IsNullOrWhiteSpace(request.Cnpj)
            ? null
            : Regex.Replace(request.Cnpj, @"\D", "");

        // Verifica se o CNPJ já pertence a outra organização.
        if (cnpj is not null &&
            await _repository.ExistsByCnpjForOtherOrganizationAsync(
                request.TenantId,
                cnpj,
                request.Id,
                cancellationToken))
        {
            throw new InvalidOperationException(
                "Já existe outra organização com esse CNPJ neste Tenant.");
        }

        // Atualiza somente os dados cadastrais.
        organization.Update(
            request.Name,
            request.Type,
            request.GovernmentLevel,
            request.LegalName,
            cnpj,
            request.Email,
            request.Website,
            request.Notes);

        // Persiste as alterações.
        await _repository.UpdateAsync(
            organization,
            cancellationToken);

        return Unit.Value;
    }
}