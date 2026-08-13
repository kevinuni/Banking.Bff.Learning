namespace Banking.Bff.Contracts;

public sealed class AccountSearchRequest
{
    public IReadOnlyList<string> CustomerIds { get; init; } = [];
}
