using FluentValidation;

namespace ClassHub.Application.Queries.Organizations.GetOrganizationById;

public sealed class GetOrganizationByIdQueryValidator
    : AbstractValidator<GetOrganizationByIdQuery>
{
    public GetOrganizationByIdQueryValidator()
    {
        RuleFor(x => x.TenantId)
            .NotEmpty();

        RuleFor(x => x.Id)
            .NotEmpty();
    }
}