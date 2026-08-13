namespace Banking.Bff.Application;
using Banking.Bff.Models;



public sealed class CustomerService
{
    public IReadOnlyList<Customer> GetCustomers()
    {
        return
        [
            new Customer
            {
                Id = "C001",
                Name = "Juan"
            },
            new Customer
            {
                Id = "C002",
                Name = "Maria"
            },
            new Customer
            {
                Id = "C003",
                Name = "Pedro"
            },
            new Customer
            {
                Id = "C004",
                Name = "Ana"
            }
        ];
    }
}