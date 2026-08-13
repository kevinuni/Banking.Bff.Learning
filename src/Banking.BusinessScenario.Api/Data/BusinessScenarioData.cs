namespace Banking.BusinessScenario.Api.Data;

public static class BusinessScenarioData
{
    public static IReadOnlyList<AccountData> Accounts { get; } =
    [
        new(
            "C001",
            "A001",
            "001-111",
            1500.50m,
            "PEN"),

        new(
            "C001",
            "A002",
            "001-112",
            500.00m,
            "PEN"),

        new(
            "C002",
            "A003",
            "001-221",
            3000.00m,
            "PEN"),

        new(
            "C003",
            "A004",
            "001-331",
            850.25m,
            "PEN"),

        new(
            "C004",
            "A005",
            "001-441",
            120.00m,
            "PEN")
    ];

    public record AccountData(
        string CustomerId,
        string Id,
        string AccountNumber,
        decimal AvailableBalance,
        string CurrencyCode);
}