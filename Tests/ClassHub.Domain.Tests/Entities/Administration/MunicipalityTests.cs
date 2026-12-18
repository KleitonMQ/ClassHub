
using ClassHub.Domain.Entities.Administration;

namespace ClassHub.Domain.Tests.Entities.Administration;

public class MunicipalityTests
{
    [Fact]
    public void Constructor_WithValidData_ShouldCreateMunicipality()
    {
        // Arrange
        var ibgeCode = "2903201";
        var name = "Barrocas";
        var stateCode = "BA";

        // Act
        var municipality = new Municipality(ibgeCode, name, stateCode);

        // Assert
        Assert.NotEqual(Guid.Empty, municipality.Id);
        Assert.Equal(ibgeCode, municipality.IbgeCode);
        Assert.Equal(name, municipality.Name);
        Assert.Equal(stateCode, municipality.StateCode);
        Assert.True(municipality.IsActive);
        Assert.Null(municipality.UpdatedAt);
        Assert.Empty(municipality.OrganizationAddresses);
    }

    [Fact]
    public void Constructor_WithValidData_ShouldSetCreatedAtInUtc()
    {
        // Arrange
        var beforeCreation = DateTimeOffset.UtcNow;

        // Act
        var municipality = new Municipality(
            "2903201",
            "Barrocas",
            "BA");

        var afterCreation = DateTimeOffset.UtcNow;

        // Assert
        Assert.Equal(TimeSpan.Zero, municipality.CreatedAt.Offset);
        Assert.InRange(
            municipality.CreatedAt,
            beforeCreation,
            afterCreation);
    }

    [Fact]
    public void Constructor_WithWhitespace_ShouldTrimValues()
    {
        // Arrange & Act
        var municipality = new Municipality(
            " 2903201 ",
            " Barrocas ",
            " ba ");

        // Assert
        Assert.Equal("2903201", municipality.IbgeCode);
        Assert.Equal("Barrocas", municipality.Name);
        Assert.Equal("BA", municipality.StateCode);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("123456")]
    [InlineData("12345678")]
    [InlineData("123456A")]
    public void Constructor_WithInvalidIbgeCode_ShouldThrowArgumentException(
        string ibgeCode)
    {
        // Act
        var exception = Assert.Throws<ArgumentException>(
            () => new Municipality(ibgeCode, "Barrocas", "BA"));

        // Assert
        Assert.Equal("ibgeCode", exception.ParamName);
    }

    [Fact]
    public void Constructor_WithNullIbgeCode_ShouldThrowArgumentException()
    {
        Assert.Throws<ArgumentException>(
            () => new Municipality(null!, "Barrocas", "BA"));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_WithInvalidName_ShouldThrowArgumentException(
        string name)
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new Municipality("2903201", name, "BA"));

        Assert.Equal("name", exception.ParamName);
    }

    [Fact]
    public void Constructor_WithNullName_ShouldThrowArgumentException()
    {
        Assert.Throws<ArgumentException>(
            () => new Municipality("2903201", null!, "BA"));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("B")]
    [InlineData("BAH")]
    [InlineData("B1")]
    public void Constructor_WithInvalidStateCode_ShouldThrowArgumentException(
        string stateCode)
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new Municipality("2903201", "Barrocas", stateCode));

        Assert.Equal("stateCode", exception.ParamName);
    }

    [Fact]
    public void Constructor_WithNullStateCode_ShouldThrowArgumentException()
    {
        Assert.Throws<ArgumentException>(
            () => new Municipality("2903201", "Barrocas", null!));
    }


    [Fact]
    public void Constructor_ShouldGenerateUniqueIds()
    {
        // Arrange & Act
        var firstMunicipality = new Municipality("2903201", "Barrocas", "BA");
        var secondMunicipality = new Municipality("2910800", "Feira de Santana", "BA");

        // Assert
        Assert.NotEqual(firstMunicipality.Id, secondMunicipality.Id);
    }

    [Theory]
    [InlineData("123456A")]
    [InlineData("12345-1")]
    [InlineData("123 456")]
    public void Constructor_WithNonNumericIbgeCode_ShouldThrowArgumentException(
        string ibgeCode)
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new Municipality(ibgeCode, "Barrocas", "BA"));

        Assert.Equal("ibgeCode", exception.ParamName);
    }

    [Theory]
    [InlineData("B1")]
    [InlineData("B@")]
    [InlineData("1A")]
    public void Constructor_WithNonAlphabeticStateCode_ShouldThrowArgumentException(
        string stateCode)
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new Municipality("2903201", "Barrocas", stateCode));

        Assert.Equal("stateCode", exception.ParamName);
    }

}
