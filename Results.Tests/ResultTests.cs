namespace Results.Tests;

public sealed class ResultTests
{
    [Fact]
    public void Ok_WhenCalled_ShouldSucceedWithoutAnError()
    {
        // Act
        var result = Result.Ok();

        // Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.Null(result.Error);
    }

    [Fact]
    public void Ok_WhenCalledTwice_ShouldHandBackTheSameInstance()
    {
        // Act
        var first = Result.Ok();
        var second = Result.Ok();

        // Assert
        Assert.Same(first, second);
    }

    [Fact]
    public void Fail_WhenGivenAnError_ShouldCarryIt()
    {
        // Arrange
        var error = new Error("order.missing", "No such order.");

        // Act
        var result = Result.Fail(error);

        // Assert
        Assert.True(result.IsFailure);
        Assert.False(result.IsSuccess);
        Assert.Same(error, result.Error);
    }

    [Fact]
    public void Fail_WhenGivenACodeAndMessage_ShouldBuildTheError()
    {
        // Act
        var result = Result.Fail("order.missing", "No such order.");

        // Assert
        Assert.Equal(new Error("order.missing", "No such order."), result.Error);
    }

    [Fact]
    public void Fail_WhenTheErrorIsNull_ShouldThrow()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => Result.Fail((Error)null!));
    }

    [Fact]
    public void Fail_WhenTheCodeIsEmpty_ShouldThrow()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => Result.Fail(" ", "No such order."));
    }

    [Fact]
    public void ImplicitOperator_WhenGivenAnError_ShouldBecomeAFailure()
    {
        // Arrange
        var error = new Error("order.missing", "No such order.");

        // Act
        Result result = error;

        // Assert
        Assert.True(result.IsFailure);
        Assert.Same(error, result.Error);
    }

    [Fact]
    public void EnsureSuccess_WhenTheResultSucceeded_ShouldNotThrow()
    {
        // Arrange
        var result = Result.Ok();

        // Act
        result.EnsureSuccess();

        // Assert
        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void EnsureSuccess_WhenTheResultFailed_ShouldThrowCarryingTheError()
    {
        // Arrange
        var error = new Error("order.missing", "No such order.");
        var result = Result.Fail(error);

        // Act
        var thrown = Assert.Throws<ResultFailedException>(result.EnsureSuccess);

        // Assert
        Assert.Same(error, thrown.Error);
        Assert.Contains("order.missing", thrown.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Match_WhenTheResultSucceeded_ShouldRunTheSuccessBranch()
    {
        // Arrange
        var result = Result.Ok();

        // Act
        var outcome = result.Match(() => "ok", error => error.Code);

        // Assert
        Assert.Equal("ok", outcome);
    }

    [Fact]
    public void Match_WhenTheResultFailed_ShouldRunTheFailureBranchWithTheError()
    {
        // Arrange
        var result = Result.Fail("order.missing", "No such order.");

        // Act
        var outcome = result.Match(() => "ok", error => error.Code);

        // Assert
        Assert.Equal("order.missing", outcome);
    }

    [Fact]
    public void Match_WhenABranchIsNull_ShouldThrow()
    {
        // Arrange
        var result = Result.Ok();

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => result.Match(null!, _ => "fail"));
        Assert.Throws<ArgumentNullException>(() => result.Match(() => "ok", null!));
    }

    [Fact]
    public void Equality_WhenTwoResultsCarryTheSameError_ShouldBeEqual()
    {
        // Arrange
        var first = Result.Fail("order.missing", "No such order.");
        var second = Result.Fail("order.missing", "No such order.");

        // Act & Assert
        Assert.Equal(first, second);
        Assert.NotEqual(first, Result.Ok());
    }

    [Fact]
    public void ResultFailedException_WhenTheErrorIsNull_ShouldThrow()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new ResultFailedException(null!));
    }

    [Fact]
    public void ToString_WhenCalled_ShouldSayWhichWayItWent()
    {
        // Act & Assert
        Assert.Equal("Ok", Result.Ok().ToString());
        Assert.Equal("Fail(order.missing: No such order.)", Result.Fail("order.missing", "No such order.").ToString());
    }
}
