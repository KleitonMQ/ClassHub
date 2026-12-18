using ClassHub.Application.Queries.Organizations.GetOrganizations;
using ClassHub.Domain.Enums.Administration;

namespace ClassHub.Application.Tests.Queries.Organizations.GetOrganizations;

public class GetOrganizationsQueryValidatorTests
{
    private readonly GetOrganizationsQueryValidator _validator = new();

    [Fact]
    public async Task ValidateAsync_WithValidQuery_ShouldSucceed()
    {
        var result = await _validator.ValidateAsync(
            new GetOrganizationsQuery(Guid.NewGuid()));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task ValidateAsync_WithEmptyTenantId_ShouldFail()
    {
        var result = await _validator.ValidateAsync(
            new GetOrganizationsQuery(Guid.Empty));

        Assert.Contains(result.Errors, x => x.PropertyName == nameof(GetOrganizationsQuery.TenantId));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task ValidateAsync_WithPageLessThanOne_ShouldFail(int page)
    {
        var result = await _validator.ValidateAsync(
            new GetOrganizationsQuery(Guid.NewGuid(), Page: page));

        Assert.Contains(result.Errors, x => x.PropertyName == nameof(GetOrganizationsQuery.Page));
    }

    [Theory]
    [InlineData(20)]
    [InlineData(50)]
    [InlineData(100)]
    public async Task ValidateAsync_WithAllowedPageSize_ShouldSucceed(int pageSize)
    {
        var result = await _validator.ValidateAsync(
            new GetOrganizationsQuery(Guid.NewGuid(), PageSize: pageSize));

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(19)]
    [InlineData(21)]
    [InlineData(101)]
    public async Task ValidateAsync_WithDisallowedPageSize_ShouldFail(int pageSize)
    {
        var result = await _validator.ValidateAsync(
            new GetOrganizationsQuery(Guid.NewGuid(), PageSize: pageSize));

        Assert.Contains(result.Errors, x => x.PropertyName == nameof(GetOrganizationsQuery.PageSize));
    }

    [Fact]
    public async Task ValidateAsync_WithUndefinedOrganizationType_ShouldFail()
    {
        var result = await _validator.ValidateAsync(
            new GetOrganizationsQuery(
                Guid.NewGuid(),
                Type: (OrganizationType)999));

        Assert.Contains(result.Errors, x => x.PropertyName == nameof(GetOrganizationsQuery.Type));
    }

    [Fact]
    public async Task ValidateAsync_WithUndefinedOrganizationStatus_ShouldFail()
    {
        var result = await _validator.ValidateAsync(
            new GetOrganizationsQuery(
                Guid.NewGuid(),
                Status: (OrganizationStatus)999));

        Assert.Contains(result.Errors, x => x.PropertyName == nameof(GetOrganizationsQuery.Status));
    }
}
