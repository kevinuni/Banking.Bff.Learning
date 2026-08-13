using Banking.Bff.Models;

namespace Banking.Bff.GraphQL;

[ExtendObjectType(typeof(Customer))]
public sealed class CustomerResolvers
{
    public async Task<IReadOnlyList<Account>> Accounts(
        [Parent] Customer customer,
        AccountsByCustomerIdDataLoader loader,
        CancellationToken cancellationToken)
    {
        var accounts = await loader.LoadAsync(
            customer.Id,
            cancellationToken);

        return accounts ?? Array.Empty<Account>();
    }
}
