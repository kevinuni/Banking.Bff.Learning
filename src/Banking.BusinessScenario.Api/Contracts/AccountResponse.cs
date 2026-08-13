namespace Banking.BusinessScenario.Api.Contracts;

public sealed class AccountResponse
{
    public string CustomerId { get; init; } = default!;

    public string Id { get; init; } = default!;

    public string AccountNumber { get; init; } = default!;

    public decimal AvailableBalance { get; init; }

    public string CurrencyCode { get; init; } = default!;
}