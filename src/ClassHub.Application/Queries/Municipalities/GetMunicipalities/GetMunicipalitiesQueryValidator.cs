using FluentValidation;

namespace ClassHub.Application.Queries.Municipalities.GetMunicipalities;

public sealed class GetMunicipalitiesQueryValidator
    : AbstractValidator<GetMunicipalitiesQuery>
{
    public GetMunicipalitiesQueryValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.PageSize)
            .Must(x => x is 20 or 50 or 100)
            .WithMessage("A quantidade por página deve ser 20, 50 ou 100.");

        RuleFor(x => x.StateCode)
            .Must(x => string.IsNullOrWhiteSpace(x) ||
                       System.Text.RegularExpressions.Regex.IsMatch(
                           x.Trim(),
                           @"^[a-zA-Z]{2}$"))
            .WithMessage("A UF deve conter duas letras.");
    }
}