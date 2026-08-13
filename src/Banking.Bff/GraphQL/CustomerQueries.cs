using Banking.Bff.Application;
using Banking.Bff.Models;

namespace Banking.Bff.GraphQL;

[ExtendObjectType(typeof(Query))]
public sealed class CustomerQueries
{
    public IReadOnlyList<Customer> Customers(
        CustomerService service)
    {
        return service.GetCustomers();
    }
}