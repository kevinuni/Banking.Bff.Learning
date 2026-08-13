namespace Banking.Bff.Models;

public sealed class Account
{
    public string Id { get; init; } = default!;
    public string Number { get; init; } = default!;
    public decimal Balance { get; init; }
    public string Currency { get; init; } = default!;
}
