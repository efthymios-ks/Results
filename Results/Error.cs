namespace Results;

/// <summary>Why a result failed: a code to branch on, and a message to read.</summary>
public sealed record Error
{
    public Error(string code, string message)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        ArgumentException.ThrowIfNullOrWhiteSpace(message);

        Code = code;
        Message = message;
    }

    public string Code { get; }

    public string Message { get; }

    public static implicit operator Error((string Code, string Message) error)
        => new(error.Code, error.Message);

    public override string ToString()
        => $"{Code}: {Message}";
}
