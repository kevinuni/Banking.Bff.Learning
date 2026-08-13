namespace Banking.Bff.Contracts;

public sealed class AccountResponse
{
    public string Id { get; init; } = default!;
    public string AccountNumber { get; init; } = default!;
    public decimal AvailableBalance { get; init; }
    public string CurrencyCode { get; init; } = default!;
}
