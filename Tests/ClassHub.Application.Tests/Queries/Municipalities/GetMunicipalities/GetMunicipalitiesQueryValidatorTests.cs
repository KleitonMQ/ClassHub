using ClassHub.Application.Queries.Municipalities.GetMunicipalities;

namespace ClassHub.Application.Tests.Queries.Municipalities.GetMunicipalities;

public class GetMunicipalitiesQueryValidatorTests
{
    private readonly GetMunicipalitiesQueryValidator _validator = new();

    [Theory]
    [InlineData(20)]
    [InlineData(50)]
    [InlineData(100)]
    public async Task ValidateAsync_WithAllowedPageSize_ShouldSucceed(int pageSize)
    {
        var result = await _validator.ValidateAsync(
            new GetMunicipalitiesQuery(Page: 1, PageSize: pageSize));

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task ValidateAsync_WithPageLessThanOne_ShouldFail(int page)
    {
        var result = await _validator.ValidateAsync(
            new GetMunicipalitiesQuery(Page: page));

        Assert.Contains(result.Errors, x => x.PropertyName == nameof(GetMunicipalitiesQuery.Page));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(19)]
    [InlineData(21)]
    [InlineData(101)]
    public async Task ValidateAsync_WithDisallowedPageSize_ShouldFail(int pageSize)
    {
        var result = await _validator.ValidateAsync(
            new GetMunicipalitiesQuery(PageSize: pageSize));

        Assert.Contains(result.Errors, x => x.PropertyName == nameof(GetMunicipalitiesQuery.PageSize));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("BA")]
    [InlineData(" ba ")]
    public async Task ValidateAsync_WithOptionalStateCodeOfTwoCharacters_ShouldSucceed(
        string? stateCode)
    {
        var result = await _validator.ValidateAsync(
            new GetMunicipalitiesQuery(StateCode: stateCode));

        Assert.DoesNotContain(
            result.Errors,
            x => x.PropertyName == nameof(GetMunicipalitiesQuery.StateCode));
    }

    [Theory]
    [InlineData("B")]
    [InlineData("BAH")]
    public async Task ValidateAsync_WithStateCodeOfWrongLength_ShouldFail(
        string stateCode)
    {
        var result = await _validator.ValidateAsync(
            new GetMunicipalitiesQuery(StateCode: stateCode));

        Assert.Contains(result.Errors, x => x.PropertyName == nameof(GetMunicipalitiesQuery.StateCode));
    }

    [Theory]
    [InlineData("B1")]
    [InlineData("1!")]
    public async Task ValidateAsync_WithNonAlphabeticStateCode_ShouldFail(
        string stateCode)
    {
        var result = await _validator.ValidateAsync(
            new GetMunicipalitiesQuery(StateCode: stateCode));

        Assert.Contains(result.Errors, x => x.PropertyName == nameof(GetMunicipalitiesQuery.StateCode));
    }
}
