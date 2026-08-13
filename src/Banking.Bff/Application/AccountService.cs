using Banking.Bff.Clients;
using Banking.Bff.Models;

namespace Banking.Bff.Application;

public sealed class AccountService
{
    private readonly AccountBusinessScenarioClient _client;

    private readonly ILogger<AccountService> _logger;

    public AccountService(AccountBusinessScenarioClient client,
        ILogger<AccountService> logger)
    {
        _client = client;
        _logger = logger;
    }

    public async Task<Account> GetAccount(
        string accountId,
        CancellationToken cancellationToken)
    {
        var response = await _client.GetAccount(
            accountId,
            cancellationToken);

        _logger.LogInformation("Getting account {AccountId}", accountId);

        return new Account
        {
            Id = response.Id,
            Number = response.AccountNumber,
            Balance = response.AvailableBalance,
            Currency = response.CurrencyCode
        };
    }
}
