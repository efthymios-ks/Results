namespace Results.Tests;

public sealed class ResultOfValueTests
{
    [Fact]
    public void Ok_WhenGivenAValue_ShouldCarryIt()
    {
        // Act
        var result = Result<int>.Ok(42);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(42, result.Value);
        Assert.Null(result.Error);
    }

    [Fact]
    public void Ok_WhenTheValueIsNull_ShouldThrow()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => Result<string>.Ok(null!));
    }

    [Fact]
    public void Fail_WhenGivenAnError_ShouldCarryNoValue()
    {
        // Arrange
        var error = new Error("order.missing", "No such order.");

        // Act
        var result = Result<int>.Fail(error);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(0, result.Value);
        Assert.Same(error, result.Error);
    }

    [Fact]
    public void Fail_WhenGivenACodeAndMessage_ShouldBuildTheError()
    {
        // Act
        var result = Result<string>.Fail("order.missing", "No such order.");

        // Assert
        Assert.Equal(new Error("order.missing", "No such order."), result.Error);
    }

    [Fact]
    public void ImplicitOperator_WhenGivenAValue_ShouldSucceed()
    {
        // Act
        Result<string> result = "order-1";

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("order-1", result.Value);
    }

    [Fact]
    public void ImplicitOperator_WhenGivenAnError_ShouldFail()
    {
        // Act
        Result<string> result = new Error("order.missing", "No such order.");

        // Assert
        Assert.True(result.IsFailure);
    }

    [Fact]
    public void ImplicitOperator_WhenConvertedToAPlainResult_ShouldKeepTheOutcome()
    {
        // Arrange
        var succeeded = Result<int>.Ok(42);
        var failed = Result<int>.Fail("order.missing", "No such order.");

        // Act
        Result withoutValue = succeeded;
        Result failedWithoutValue = failed;

        // Assert
        Assert.True(withoutValue.IsSuccess);
        Assert.Same(failed.Error, failedWithoutValue.Error);
    }

    [Fact]
    public void TryGetValue_WhenTheResultSucceeded_ShouldHandBackTheValue()
    {
        // Arrange
        var result = Result<int>.Ok(42);

        // Act
        var got = result.TryGetValue(out var value);

        // Assert
        Assert.True(got);
        Assert.Equal(42, value);
    }

    [Fact]
    public void TryGetValue_WhenTheResultFailed_ShouldHandBackNothing()
    {
        // Arrange
        var result = Result<string>.Fail("order.missing", "No such order.");

        // Act
        var got = result.TryGetValue(out var value);

        // Assert
        Assert.False(got);
        Assert.Null(value);
    }

    [Fact]
    public void EnsureSuccess_WhenTheResultSucceeded_ShouldReturnTheValue()
    {
        // Arrange
        var result = Result<int>.Ok(42);

        // Act
        var value = result.EnsureSuccess();

        // Assert
        Assert.Equal(42, value);
    }

    [Fact]
    public void EnsureSuccess_WhenTheResultFailed_ShouldThrowCarryingTheError()
    {
        // Arrange
        var error = new Error("order.missing", "No such order.");
        var result = Result<int>.Fail(error);

        // Act
        var thrown = Assert.Throws<ResultFailedException>(() => result.EnsureSuccess());

        // Assert
        Assert.Same(error, thrown.Error);
    }

    [Fact]
    public void Match_WhenTheResultSucceeded_ShouldRunTheSuccessBranchWithTheValue()
    {
        // Arrange
        var result = Result<int>.Ok(42);

        // Act
        var outcome = result.Match(value => value * 2, _ => -1);

        // Assert
        Assert.Equal(84, outcome);
    }

    [Fact]
    public void Match_WhenTheResultFailed_ShouldRunTheFailureBranchWithTheError()
    {
        // Arrange
        var result = Result<int>.Fail("order.missing", "No such order.");

        // Act
        var outcome = result.Match(value => value.ToString(), error => error.Code);

        // Assert
        Assert.Equal("order.missing", outcome);
    }

    [Fact]
    public void Map_WhenTheResultSucceeded_ShouldReshapeTheValue()
    {
        // Arrange
        var result = Result<int>.Ok(42);

        // Act
        var mapped = result.Map(value => value.ToString());

        // Assert
        Assert.True(mapped.IsSuccess);
        Assert.Equal("42", mapped.Value);
    }

    [Fact]
    public void Map_WhenTheResultFailed_ShouldCarryTheErrorThrough()
    {
        // Arrange
        var error = new Error("order.missing", "No such order.");
        var result = Result<int>.Fail(error);

        // Act
        var mapped = result.Map(value => value.ToString());

        // Assert
        Assert.True(mapped.IsFailure);
        Assert.Same(error, mapped.Error);
    }

    [Fact]
    public void Map_WhenTheResultFailed_ShouldNotRunTheMapping()
    {
        // Arrange
        var ran = false;
        var result = Result<int>.Fail("order.missing", "No such order.");

        // Act
        result.Map(value =>
        {
            ran = true;

            return value;
        });

        // Assert
        Assert.False(ran);
    }

    [Fact]
    public void Map_WhenTheMappingIsNull_ShouldThrow()
    {
        // Arrange
        var result = Result<int>.Ok(42);

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => result.Map<string>(null!));
    }

    [Fact]
    public void Fail_WhenTheErrorIsNull_ShouldThrow()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => Result<int>.Fail((Error)null!));
    }

    [Fact]
    public void Match_WhenABranchIsNull_ShouldThrow()
    {
        // Arrange
        var result = Result<int>.Ok(42);

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => result.Match(null!, _ => 0));
        Assert.Throws<ArgumentNullException>(() => result.Match(value => value, null!));
    }

    [Fact]
    public void ImplicitOperator_WhenTheTypedResultIsNull_ShouldThrow()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => (Result)(Result<int>)null!);
    }

    [Fact]
    public void Equality_WhenTwoResultsCarryTheSameValue_ShouldBeEqual()
    {
        // Act & Assert
        Assert.Equal(Result<int>.Ok(42), Result<int>.Ok(42));
        Assert.NotEqual(Result<int>.Ok(42), Result<int>.Ok(7));
        Assert.Equal(
            Result<int>.Fail("order.missing", "No such order."),
            Result<int>.Fail("order.missing", "No such order.")
        );
    }

    [Fact]
    public void ToString_WhenCalled_ShouldSayWhichWayItWent()
    {
        // Act & Assert
        Assert.Equal("Ok(42)", Result<int>.Ok(42).ToString());
        Assert.Equal(
            "Fail(order.missing: No such order.)",
            Result<int>.Fail("order.missing", "No such order.").ToString()
        );
    }
}
