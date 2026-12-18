using MediatR;

namespace ClassHub.Application.Commands.Municipalities.CreateMunicipality;

public sealed record CreateMunicipalityCommand(
    string IbgeCode,
    string Name,
    string StateCode) : IRequest<Guid>;