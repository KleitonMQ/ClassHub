using ClassHub.Application.Queries.Organizations.GetOrganizationById;

namespace ClassHub.Application.Tests.Queries.Organizations.GetOrganizationById;

public class GetOrganizationByIdQueryValidatorTests
{
    private readonly GetOrganizationByIdQueryValidator _validator = new();

    [Fact]
    public async Task ValidateAsync_WithValidTenantAndId_ShouldSucceed()
    {
        var result = await _validator.ValidateAsync(
            new GetOrganizationByIdQuery(Guid.NewGuid(), Guid.NewGuid()));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task ValidateAsync_WithEmptyTenantId_ShouldFail()
    {
        var result = await _validator.ValidateAsync(
            new GetOrganizationByIdQuery(Guid.Empty, Guid.NewGuid()));

        Assert.Contains(result.Errors, x => x.PropertyName == nameof(GetOrganizationByIdQuery.TenantId));
    }

    [Fact]
    public async Task ValidateAsync_WithEmptyId_ShouldFail()
    {
        var result = await _validator.ValidateAsync(
            new GetOrganizationByIdQuery(Guid.NewGuid(), Guid.Empty));

        Assert.Contains(result.Errors, x => x.PropertyName == nameof(GetOrganizationByIdQuery.Id));
    }
}
