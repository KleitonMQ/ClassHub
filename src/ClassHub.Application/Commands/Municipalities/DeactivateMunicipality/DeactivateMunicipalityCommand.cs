using MediatR;

namespace ClassHub.Application.Commands.Municipalities.DeactivateMunicipality;

public sealed record DeactivateMunicipalityCommand(
    Guid Id) : IRequest<Unit>;