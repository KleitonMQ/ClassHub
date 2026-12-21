using MediatR;

namespace ClassHub.Application.Commands.Municipalities.UpdateMunicipality;

public sealed record UpdateMunicipalityCommand(
    Guid Id,
    string Name,
    string StateCode) : IRequest<Unit>;