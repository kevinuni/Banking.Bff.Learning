using Banking.Bff.Application;
using Banking.Bff.Models;

namespace Banking.Bff.GraphQL;

[ExtendObjectType(typeof(Query))]
public sealed class AccountQueries
{
    public Task<Account> Account(
        string id,
        AccountService service,
        CancellationToken cancellationToken)
    {
        return service.GetAccount(
            id,
            cancellationToken);
    }
}