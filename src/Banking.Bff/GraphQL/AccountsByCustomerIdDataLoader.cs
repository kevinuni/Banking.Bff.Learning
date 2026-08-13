namespace Banking.Bff.GraphQL;

using Banking.Bff.Clients;
using Banking.Bff.Models;
using GreenDonut;

public sealed class AccountsByCustomerIdDataLoader 
    : GroupedDataLoader<string, Account>
{
    private readonly AccountBusinessScenarioClient _client;

    public AccountsByCustomerIdDataLoader(
        AccountBusinessScenarioClient client,
        IBatchScheduler batchScheduler,
        DataLoaderOptions? options = null)
        : base(batchScheduler, options)
    {
        _client = client;
    }

    protected override async Task<ILookup<string, Account>> LoadGroupedBatchAsync(
        IReadOnlyList<string> keys,
        CancellationToken cancellationToken)
    {
        var responses = await _client.GetAccountsByCustomerIds(
            keys,
            cancellationToken);

        return responses
            .ToLookup(
                response => response.CustomerId,
                response => new Account
                {
                    Id = response.Id,
                    Number = response.AccountNumber,
                    Balance = response.AvailableBalance,
                    Currency = response.CurrencyCode
                });
    }
}
