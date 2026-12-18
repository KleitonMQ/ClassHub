using FluentValidation;

namespace ClassHub.Application.Queries.Organizations.GetOrganizations;

public sealed class GetOrganizationsQueryValidator
    : AbstractValidator<GetOrganizationsQuery>
{
    public GetOrganizationsQueryValidator()
    {
        RuleFor(x => x.TenantId)
            .NotEmpty();

        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.PageSize)
            .Must(x => x is 20 or 50 or 100)
            .WithMessage("A quantidade por página deve ser 20, 50 ou 100.");
    }
}