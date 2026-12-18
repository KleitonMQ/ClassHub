using ClassHub.Application.Interfaces.Repositories;
using FluentValidation;

namespace ClassHub.Application.Commands.Municipalities.CreateMunicipality;

public sealed class CreateMunicipalityCommandValidator
    : AbstractValidator<CreateMunicipalityCommand>
{
    public CreateMunicipalityCommandValidator(
        IMunicipalityRepository repository)
    {
        RuleFor(x => x.IbgeCode)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .Length(7)
            .Matches(@"^\d{7}$")
            .MustAsync(async (code, cancellationToken) =>
                !await repository.ExistsByIbgeCodeAsync(
                    code.Trim(),
                    cancellationToken))
            .WithMessage("Já existe um município com esse código IBGE.");

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(x => x.StateCode)
            .NotEmpty()
            .Length(2)
            .Matches(@"^[a-zA-Z]{2}$");
    }
}