namespace Results.Tests;

public sealed class ErrorTests
{
    [Fact]
    public void Constructor_WhenGivenACodeAndMessage_ShouldKeepBoth()
    {
        // Act
        var error = new Error("order.missing", "No such order.");

        // Assert
        Assert.Equal("order.missing", error.Code);
        Assert.Equal("No such order.", error.Message);
    }

    [Theory]
    [InlineData(null, "No such order.")]
    [InlineData("", "No such order.")]
    [InlineData(" ", "No such order.")]
    [InlineData("order.missing", null)]
    [InlineData("order.missing", "")]
    [InlineData("order.missing", " ")]
    public void Constructor_WhenAPartIsMissing_ShouldThrow(string? code, string? message)
    {
        // Act & Assert
        Assert.ThrowsAny<ArgumentException>(() => new Error(code!, message!));
    }

    [Fact]
    public void ImplicitOperator_WhenGivenATuple_ShouldBuildTheError()
    {
        // Act
        Error error = ("order.missing", "No such order.");

        // Assert
        Assert.Equal(new Error("order.missing", "No such order."), error);
    }

    [Fact]
    public void Equality_WhenTwoErrorsReadTheSame_ShouldBeEqual()
    {
        // Arrange
        var error = new Error("order.missing", "No such order.");

        // Act & Assert
        Assert.Equal(error, new Error("order.missing", "No such order."));
        Assert.NotEqual(error, new Error("order.missing", "Another message."));
        Assert.NotEqual(error, new Error("order.other", "No such order."));
    }

    [Fact]
    public void ToString_WhenCalled_ShouldReadAsCodeThenMessage()
    {
        // Arrange
        var error = new Error("order.missing", "No such order.");

        // Act & Assert
        Assert.Equal("order.missing: No such order.", error.ToString());
    }
}
