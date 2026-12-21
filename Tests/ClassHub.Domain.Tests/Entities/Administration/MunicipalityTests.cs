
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

    [Fact]
    public void Update_WithValidData_ShouldNormalizeValuesPreserveIbgeCodeAndSetUpdatedAt()
    {
        var municipality = new Municipality("2903201", "Nome antigo", "BA");
        var createdAt = municipality.CreatedAt;
        var beforeUpdate = DateTimeOffset.UtcNow;

        municipality.Update(" Nome novo ", " se ");

        Assert.Equal("2903201", municipality.IbgeCode);
        Assert.Equal("Nome novo", municipality.Name);
        Assert.Equal("SE", municipality.StateCode);
        Assert.Equal(createdAt, municipality.CreatedAt);
        Assert.NotNull(municipality.UpdatedAt);
        Assert.Equal(TimeSpan.Zero, municipality.UpdatedAt!.Value.Offset);
        Assert.True(municipality.UpdatedAt >= beforeUpdate);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Update_WithMissingName_ShouldThrowWithoutChangingMunicipality(string? name)
    {
        var municipality = new Municipality("2903201", "Nome antigo", "BA");

        var exception = Assert.Throws<ArgumentException>(
            () => municipality.Update(name!, "SE"));

        Assert.Equal("name", exception.ParamName);
        Assert.Equal("Nome antigo", municipality.Name);
        Assert.Equal("BA", municipality.StateCode);
        Assert.Null(municipality.UpdatedAt);
    }

    [Fact]
    public void Update_WithNameLongerThan150Characters_ShouldThrow()
    {
        var municipality = new Municipality("2903201", "Nome antigo", "BA");

        var exception = Assert.Throws<ArgumentException>(
            () => municipality.Update(new string('a', 151), "SE"));

        Assert.Equal("name", exception.ParamName);
        Assert.Equal("Nome antigo", municipality.Name);
        Assert.Null(municipality.UpdatedAt);
    }

    [Fact]
    public void Update_WithNameAtMaximumLength_ShouldSucceed()
    {
        var municipality = new Municipality("2903201", "Nome antigo", "BA");
        var name = new string('a', 150);

        municipality.Update(name, "SE");

        Assert.Equal(name, municipality.Name);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Update_WithMissingStateCode_ShouldThrowWithoutChangingMunicipality(string? stateCode)
    {
        var municipality = new Municipality("2903201", "Nome antigo", "BA");

        var exception = Assert.Throws<ArgumentException>(
            () => municipality.Update("Nome novo", stateCode!));

        Assert.Equal("stateCode", exception.ParamName);
        Assert.Equal("Nome antigo", municipality.Name);
        Assert.Equal("BA", municipality.StateCode);
        Assert.Null(municipality.UpdatedAt);
    }

    [Theory]
    [InlineData("B")]
    [InlineData("BAH")]
    [InlineData("B1")]
    [InlineData("1A")]
    public void Update_WithInvalidStateCode_ShouldThrow(string stateCode)
    {
        var municipality = new Municipality("2903201", "Nome antigo", "BA");

        var exception = Assert.Throws<ArgumentException>(
            () => municipality.Update("Nome novo", stateCode));

        Assert.Equal("stateCode", exception.ParamName);
        Assert.Equal("Nome antigo", municipality.Name);
        Assert.Null(municipality.UpdatedAt);
    }

    [Fact]
    public void Activate_WhenInactive_ShouldSetActiveAndUpdatedAt()
    {
        var municipality = new Municipality("2903201", "Barrocas", "BA");
        municipality.Deactivate();
        var beforeActivation = DateTimeOffset.UtcNow;

        municipality.Activate();

        Assert.True(municipality.IsActive);
        Assert.NotNull(municipality.UpdatedAt);
        Assert.Equal(TimeSpan.Zero, municipality.UpdatedAt!.Value.Offset);
        Assert.True(municipality.UpdatedAt >= beforeActivation);
    }

    [Fact]
    public void Activate_WhenAlreadyActive_ShouldNotChangeUpdatedAt()
    {
        var municipality = new Municipality("2903201", "Barrocas", "BA");

        municipality.Activate();

        Assert.True(municipality.IsActive);
        Assert.Null(municipality.UpdatedAt);
    }

    [Fact]
    public void Deactivate_WhenActive_ShouldSetInactiveAndUpdatedAt()
    {
        var municipality = new Municipality("2903201", "Barrocas", "BA");
        var beforeDeactivation = DateTimeOffset.UtcNow;

        municipality.Deactivate();

        Assert.False(municipality.IsActive);
        Assert.NotNull(municipality.UpdatedAt);
        Assert.Equal(TimeSpan.Zero, municipality.UpdatedAt!.Value.Offset);
        Assert.True(municipality.UpdatedAt >= beforeDeactivation);
    }

    [Fact]
    public void Deactivate_WhenAlreadyInactive_ShouldNotChangeUpdatedAt()
    {
        var municipality = new Municipality("2903201", "Barrocas", "BA");
        municipality.Deactivate();
        var updatedAt = municipality.UpdatedAt;

        municipality.Deactivate();

        Assert.False(municipality.IsActive);
        Assert.Equal(updatedAt, municipality.UpdatedAt);
    }

}
