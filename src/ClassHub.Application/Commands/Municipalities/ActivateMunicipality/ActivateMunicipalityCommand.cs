using MediatR;

namespace ClassHub.Application.Commands.Municipalities.ActivateMunicipality;

public sealed record ActivateMunicipalityCommand(
    Guid Id) : IRequest<Unit>;