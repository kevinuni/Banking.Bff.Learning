using Banking.Bff.Application;
using Banking.Bff.Clients;
using Banking.Bff.GraphQL;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<AccountService>();
builder.Services.AddScoped<CustomerService>();

builder.Services.AddHttpClient<AccountBusinessScenarioClient>(client =>
{
    var baseAddress = builder.Configuration["BusinessScenarioApi:BaseAddress"] ?? "http://localhost:54658";
    client.BaseAddress = new Uri(baseAddress);
});

builder.Services.AddScoped<Banking.Bff.Application.CustomerService>();

builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>()
    .AddTypeExtension<AccountQueries>()
    .AddTypeExtension<CustomerQueries>()
    .AddTypeExtension<CustomerResolvers>();

var app = builder.Build();

app.MapGraphQL();

app.Run();
