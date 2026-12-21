using FluentValidation;

namespace ClassHub.Application.Commands.Municipalities.ActivateMunicipality;

public sealed class ActivateMunicipalityCommandValidator
    : AbstractValidator<ActivateMunicipalityCommand>
{
    public ActivateMunicipalityCommandValidator()
    {
        // O identificador é obrigatório para localizar o município.
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("O identificador do município é obrigatório.");
    }
}