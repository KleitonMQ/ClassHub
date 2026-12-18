using ClassHub.Application.DTOs.Common;

namespace ClassHub.Application.Tests.DTOs.Common;

public class PagedResultTests
{
    [Fact]
    public void FirstPage_WithMoreThanOnePage_ShouldExposeNavigationFlags()
    {
        var result = new PagedResult<string>(["a", "b"], 1, 20, 45);

        Assert.Equal(3, result.TotalPages);
        Assert.False(result.HasPreviousPage);
        Assert.True(result.HasNextPage);
    }

    [Fact]
    public void MiddlePage_ShouldExposeBothNavigationFlags()
    {
        var result = new PagedResult<string>(["a"], 2, 20, 45);

        Assert.Equal(3, result.TotalPages);
        Assert.True(result.HasPreviousPage);
        Assert.True(result.HasNextPage);
    }

    [Fact]
    public void LastPage_ShouldNotHaveNextPage()
    {
        var result = new PagedResult<string>(["a"], 3, 20, 45);

        Assert.Equal(3, result.TotalPages);
        Assert.True(result.HasPreviousPage);
        Assert.False(result.HasNextPage);
    }

    [Fact]
    public void ExactPageMultiple_ShouldNotCreateAnExtraPage()
    {
        var result = new PagedResult<string>([], 1, 20, 40);

        Assert.Equal(2, result.TotalPages);
    }

    [Fact]
    public void EmptyResult_ShouldHaveNoPagesOrNextPage()
    {
        var result = new PagedResult<string>([], 1, 20, 0);

        Assert.Equal(0, result.TotalPages);
        Assert.False(result.HasPreviousPage);
        Assert.False(result.HasNextPage);
    }
}
