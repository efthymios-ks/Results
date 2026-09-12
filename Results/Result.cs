namespace Results;

/// <summary>An operation that either worked or failed with one <see cref="Results.Error"/>.</summary>
public sealed record Result
{
    private static readonly Result _ok = new(null);

    private Result(Error? error)
        => Error = error;

    public Error? Error { get; }

    public bool IsSuccess
        => Error is null;

    public bool IsFailure
        => !IsSuccess;

    public static Result Ok()
        => _ok;

    public static Result Fail(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new Result(error);
    }

    public static Result Fail(string code, string message)
        => Fail(new Error(code, message));

    public static implicit operator Result(Error error)
        => Fail(error);

    /// <summary>Throws when the result failed, for the boundary where a failure is exceptional.</summary>
    public void EnsureSuccess()
    {
        if (Error is not null)
        {
            throw new ResultFailedException(Error);
        }
    }

    public TOutcome Match<TOutcome>(Func<TOutcome> onSuccess, Func<Error, TOutcome> onFailure)
    {
        ArgumentNullException.ThrowIfNull(onSuccess);
        ArgumentNullException.ThrowIfNull(onFailure);

        return Error is null ? onSuccess() : onFailure(Error);
    }

    public override string ToString()
        => Error is null ? "Ok" : $"Fail({Error})";
}
