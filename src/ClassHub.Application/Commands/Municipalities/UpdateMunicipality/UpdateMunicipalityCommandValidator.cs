using FluentValidation;

namespace ClassHub.Application.Commands.Municipalities.UpdateMunicipality;

public sealed class UpdateMunicipalityCommandValidator
    : AbstractValidator<UpdateMunicipalityCommand>
{
    public UpdateMunicipalityCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("O identificador do município é obrigatório.");

        RuleFor(x => x.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("O nome do município é obrigatório.")
            .MaximumLength(150)
            .WithMessage(
                "O nome do município não pode ultrapassar 150 caracteres.");

        RuleFor(x => x.StateCode)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("A UF é obrigatória.")
            .Length(2)
            .WithMessage("A UF deve conter exatamente 2 letras.")
            .Matches(@"^[a-zA-Z]{2}$")
            .WithMessage("A UF deve conter somente letras.");
    }
}