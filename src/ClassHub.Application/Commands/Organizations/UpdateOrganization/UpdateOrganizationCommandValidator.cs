using ClassHub.Domain.Enums.Administration;
using FluentValidation;

namespace ClassHub.Application.Commands.Organizations.UpdateOrganization;

public sealed class UpdateOrganizationCommandValidator
    : AbstractValidator<UpdateOrganizationCommand>
{
    public UpdateOrganizationCommandValidator()
    {
        RuleFor(x => x.TenantId)
            .NotEmpty()
            .WithMessage("O Tenant é obrigatório.");

        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("O identificador da organização é obrigatório.");

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200)
            .WithMessage("O nome da organização deve ter no máximo 200 caracteres.");

        RuleFor(x => x.LegalName)
            .MaximumLength(250);

        // Aceita CNPJ com ou sem pontuação, desde que contenha 14 dígitos.
        RuleFor(x => x.Cnpj)
            .Must(BeValidCnpjFormat)
            .WithMessage("O CNPJ deve conter 14 dígitos.");

        // Valida e-mail somente quando informado.
        When(x => !string.IsNullOrWhiteSpace(x.Email), () =>
        {
            RuleFor(x => x.Email)
                .EmailAddress()
                .MaximumLength(254);
        });

        RuleFor(x => x.Website)
            .MaximumLength(500);

        RuleFor(x => x.Notes)
            .MaximumLength(2000);

        RuleFor(x => x.Type)
            .IsInEnum()
            .WithMessage("Tipo de organização inválido.");

        RuleFor(x => x.GovernmentLevel)
            .IsInEnum()
            .When(x => x.GovernmentLevel.HasValue);

        RuleFor(x => x.GovernmentLevel)
            .Must((command, level) =>
                !level.HasValue ||
                command.Type == OrganizationType.PublicAdministration)
            .WithMessage(
                "O nível governamental só pode ser informado para organizações públicas.");
    }

    private static bool BeValidCnpjFormat(string? cnpj)
    {
        if (string.IsNullOrWhiteSpace(cnpj))
            return true;

        return cnpj.Count(char.IsDigit) == 14 &&
               cnpj.All(c =>
                   char.IsDigit(c) ||
                   c is '.' or '/' or '-');
    }
}