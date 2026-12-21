using FluentValidation;

namespace ClassHub.Application.Commands.Municipalities.DeactivateMunicipality;

public sealed class DeactivateMunicipalityCommandValidator
    : AbstractValidator<DeactivateMunicipalityCommand>
{
    public DeactivateMunicipalityCommandValidator()
    {
        // O identificador é obrigatório para localizar o município.
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("O identificador do município é obrigatório.");
    }
}