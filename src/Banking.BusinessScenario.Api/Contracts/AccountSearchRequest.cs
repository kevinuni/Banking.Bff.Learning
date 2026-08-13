namespace Banking.BusinessScenario.Api.Contracts;

public sealed class AccountSearchRequest
{
    public IReadOnlyList<string> CustomerIds { get; init; } = [];
}
