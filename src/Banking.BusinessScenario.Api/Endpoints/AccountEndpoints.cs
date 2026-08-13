using Banking.BusinessScenario.Api.Contracts;
using Banking.BusinessScenario.Api.Data;

namespace Banking.BusinessScenario.Api.Endpoints;

public static class AccountEndpoints
{
    public static void MapAccountEndpoints(
        this WebApplication app)
    {
        app.MapGet(
            "/business-scenarios/accounts/{id}",
            GetAccount);

        app.MapPost(
            "/business-scenarios/accounts/search",
            SearchAccounts);
    }

    private static IResult GetAccount(
        string id)
    {
        var account =
            BusinessScenarioData.Accounts
                .FirstOrDefault(x => x.Id == id);

        if (account is null)
        {
            return Results.NotFound();
        }

        return Results.Ok(
            new AccountResponse
            {
                CustomerId = account.CustomerId,
                Id = account.Id,
                AccountNumber = account.AccountNumber,
                AvailableBalance = account.AvailableBalance,
                CurrencyCode = account.CurrencyCode
            });
    }

    private static IResult SearchAccounts(
        AccountSearchRequest request)
    {
        var accounts =
            BusinessScenarioData.Accounts
                .Where(x =>
                    request.CustomerIds.Contains(
                        x.CustomerId))
                .Select(x =>
                    new AccountResponse
                    {
                        CustomerId = x.CustomerId,
                        Id = x.Id,
                        AccountNumber = x.AccountNumber,
                        AvailableBalance =
                            x.AvailableBalance,
                        CurrencyCode =
                            x.CurrencyCode
                    })
                .ToList();

        return Results.Ok(accounts);
    }
}