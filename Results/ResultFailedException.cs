namespace Results;

/// <summary>Thrown by <c>EnsureSuccess</c>, carrying the error that was ignored.</summary>
public sealed class ResultFailedException : InvalidOperationException
{
    public ResultFailedException(Error error)
        : base($"Result failed. {error}")
    {
        ArgumentNullException.ThrowIfNull(error);

        Error = error;
    }

    public Error Error { get; }
}
