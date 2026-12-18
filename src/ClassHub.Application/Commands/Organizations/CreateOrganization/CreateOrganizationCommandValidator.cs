
using ClassHub.Domain.Enums.Administration;
using FluentValidation;

namespace ClassHub.Application.Commands.Organizations.CreateOrganization;

public sealed class CreateOrganizationCommandValidator
    : AbstractValidator<CreateOrganizationCommand>
{
    public CreateOrganizationCommandValidator()
    {
        RuleFor(x => x.TenantId)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.LegalName)
            .MaximumLength(250);

        // CNPJ: aceita vazio, mas valida o formato quando informado.
        RuleFor(x => x.Cnpj)
            .Must(BeValidCnpjFormat)
            .WithMessage("O CNPJ deve conter 14 dígitos.");

        // E-mail: valida somente quando informado.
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
            .IsInEnum();

        RuleFor(x => x.GovernmentLevel)
            .IsInEnum()
            .When(x => x.GovernmentLevel.HasValue);

        RuleFor(x => x.GovernmentLevel)
            .Must((command, level) =>
                !level.HasValue ||
                command.Type == OrganizationType.PublicAdministration)
            .WithMessage(
                "O nível governamental só pode ser informado para organizações públicas.");

        RuleFor(x => x.Addresses)
            .NotNull()
            .Must(addresses => addresses is { Count: > 0 })
            .WithMessage(
                "A organização precisa ter pelo menos um endereço.");

        RuleForEach(x => x.Addresses)
            .ChildRules(address =>
            {
                address.RuleFor(x => x.MunicipalityId)
                    .NotEmpty();

                address.RuleFor(x => x.AddressType)
                    .IsInEnum();

                address.RuleFor(x => x.Street)
                    .NotEmpty()
                    .MaximumLength(200);

                address.RuleFor(x => x.Number)
                    .MaximumLength(20);

                address.RuleFor(x => x.PostalCode)
                    .MaximumLength(8);

                address.RuleFor(x => x.Complement)
                    .MaximumLength(100);

                address.RuleFor(x => x.District)
                    .MaximumLength(100);

                address.RuleFor(x => x.Label)
                    .MaximumLength(100);
            });

        RuleForEach(x => x.Contacts)
            .ChildRules(contact =>
            {
                contact.RuleFor(x => x.ContactType)
                    .IsInEnum();

                contact.RuleFor(x => x.Value)
                    .NotEmpty()
                    .MaximumLength(300);

                contact.RuleFor(x => x.Label)
                    .MaximumLength(100);

                contact.RuleFor(x => x.ContactPerson)
                    .MaximumLength(150);

                contact.RuleFor(x => x.Department)
                    .MaximumLength(150);
            });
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
