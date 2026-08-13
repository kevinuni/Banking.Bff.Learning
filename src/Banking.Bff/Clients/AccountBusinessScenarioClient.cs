using System.Net.Http.Json;
using Banking.Bff.Contracts;

namespace Banking.Bff.Clients;

public sealed class AccountBusinessScenarioClient
{
    private readonly HttpClient _httpClient;

    public AccountBusinessScenarioClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<AccountResponse> GetAccount(
        string accountId,
        CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync(
            $"/business-scenarios/accounts/{accountId}",
            cancellationToken);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<AccountResponse>(
            cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException(
                "Business Scenario returned an empty response.");
    }

    public async Task<IReadOnlyList<AccountByCustomerResponse>> GetAccountsByCustomerIds(
        IReadOnlyList<string> customerIds,
        CancellationToken cancellationToken)
    {
        var request = new AccountSearchRequest
        {
            CustomerIds = customerIds
        };

        using var response = await _httpClient.PostAsJsonAsync(
            "/business-scenarios/accounts/search",
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<
            List<AccountByCustomerResponse>>(
                cancellationToken: cancellationToken)
            ?? [];
    }
}
