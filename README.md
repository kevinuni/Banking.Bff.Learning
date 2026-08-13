# Banking.Bff.Learning

Proyecto didáctico para aprender BFF + GraphQL + Hot Chocolate + .NET,
usando el contexto:

Frontend -> GraphQL BFF -> Business Scenario API -> Core Bancario

## Objetivo de esta primera versión

El BFF expone:

```graphql
query {
  account(id: "123") {
    id
    number
    balance
    currency
  }
}
```

El resolver llama a `AccountService`, que usa `AccountBusinessScenarioClient`
para consumir una API HTTP de Business Scenario.

La Business Scenario API está simulada dentro de la misma aplicación bajo:

GET /business-scenarios/accounts/{id}

Esto nos permite ejecutar y analizar todo el circuito sin depender de otro proyecto.

## Requisitos

- .NET 8 SDK o compatible con el target configurado
- Acceso a NuGet para restaurar Hot Chocolate

## Ejecutar

```bash
dotnet restore
dotnet run --project src/Banking.Bff
```

Luego abre el endpoint GraphQL que indique ASP.NET Core, normalmente:

http://localhost:5000/graphql

Puedes probar:

```graphql
query {
  account(id: "123") {
    id
    number
    balance
    currency
  }
}
```

## Estructura

- `GraphQL/AccountQueries.cs`: entrada GraphQL.
- `Application/AccountService.cs`: lógica/adaptación del BFF.
- `Clients/AccountBusinessScenarioClient.cs`: cliente HTTP hacia Business Scenario.
- `Contracts/AccountResponse.cs`: DTO de la API de Business Scenario.
- `Models/Account.cs`: modelo expuesto por GraphQL.
- `BusinessScenario/BusinessScenarioEndpoints.cs`: simulación de la API de Business Scenario.

## Siguiente evolución

1. Separar la Business Scenario API en otro proceso.
2. Agregar manejo de errores.
3. Agregar autenticación y propagación de tokens.
4. Agregar DataLoader y demostrar N+1.
5. Agregar tests.
6. Mapear el escenario contra BIAN.
