# CRUD API Integration Test Sample

A simple ASP.NET Core Web API project focused on reusable CRUD integration testing.
The main goal of this project is to create a reusable base test structure for common CRUD API scenarios, so similar tests can be written with less duplicated code.

## Tech Stack

- .NET 9
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- SQLite In-Memory for integration tests
- xUnit
- FluentAssertions
- AutoMapper
- Swagger

**Reusable CRUD Base Test**

The key part of this project is:
`CrudApiBaseTest<TCreateDto, TUpdateDto, TId>`

This base test class contains shared helper methods for common CRUD endpoint tests, such as:
- Create
- Get All
- Get By Id
- Update
- Delete
- Not Found scenarios
- Invalid update scenarios

By using this base class, new controller tests can reuse the same common CRUD test logic and only focus on their own specific test cases.


## Testing Approach
The integration tests use `WebApplicationFactory` to run the API in a test environment and send real HTTP requests to the endpoints.
For tests, the project uses an isolated SQLite in-memory database, so the test database is separated from the main SQL Server database.
