using System.Diagnostics.CodeAnalysis;

namespace Results;

/// <summary>
/// An operation that either produced a value or failed with one <see cref="Results.Error"/>. A
/// failed result carries no value, so read it through <see cref="TryGetValue"/>,
/// <see cref="EnsureSuccess"/> or <see cref="Match{TOutcome}"/> rather than <see cref="Value"/>.
/// </summary>
public sealed record Result<TValue>
{
    private Result(TValue? value, Error? error)
    {
        Value = value;
        Error = error;
    }

    public TValue? Value { get; }

    public Error? Error { get; }

    public bool IsSuccess
        => Error is null;

    public bool IsFailure
        => Error is not null;

    public static Result<TValue> Ok(TValue value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return new Result<TValue>(value, null);
    }

    public static Result<TValue> Fail(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new Result<TValue>(default, error);
    }

    public static Result<TValue> Fail(string code, string message)
        => Fail(new Error(code, message));

    public static implicit operator Result<TValue>(TValue value)
        => Ok(value);

    public static implicit operator Result<TValue>(Error error)
        => Fail(error);

    /// <summary>Drops the value, for handing a typed result to something that only cares whether it worked.</summary>
    public static implicit operator Result(Result<TValue> result)
    {
        ArgumentNullException.ThrowIfNull(result);

        return result.Error is null ? Result.Ok() : Result.Fail(result.Error);
    }

    public bool TryGetValue([MaybeNullWhen(false)] out TValue value)
    {
        value = Value;

        return Error is null;
    }

    /// <summary>The value, or a throw when the result failed.</summary>
    public TValue EnsureSuccess()
    {
        if (Error is not null)
        {
            throw new ResultFailedException(Error);
        }

        return Value!;
    }

    public TOutcome Match<TOutcome>(Func<TValue, TOutcome> onSuccess, Func<Error, TOutcome> onFailure)
    {
        ArgumentNullException.ThrowIfNull(onSuccess);
        ArgumentNullException.ThrowIfNull(onFailure);

        return Error is null ? onSuccess(Value!) : onFailure(Error);
    }

    /// <summary>Reshapes the value of a successful result, and carries a failure through untouched.</summary>
    public Result<TOutcome> Map<TOutcome>(Func<TValue, TOutcome> map)
    {
        ArgumentNullException.ThrowIfNull(map);

        return Error is null
            ? Result<TOutcome>.Ok(map(Value!))
            : Result<TOutcome>.Fail(Error);
    }

    public override string ToString()
        => Error is null ? $"Ok({Value})" : $"Fail({Error})";
}
