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

## Project Overview

This project includes a simple CRUD API implemented with Repository and Unit of Work patterns.
The API is intentionally simple because the main focus is on the integration testing structure, especially the reusable base test class.

## Main Feature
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

## Current Test Coverage

The current integration tests cover the User CRUD endpoints:

- Get all users returns `200 OK`
- Create user returns `201 Created`
- Get user by id returns `200 OK`
- Update user returns `204 No Content`
- Update with mismatched id returns `400 Bad Request`
- Delete user returns `204 No Content`
- Get deleted user returns `404 Not Found`

## Testing Approach
The integration tests use `WebApplicationFactory` to run the API in a test environment and send real HTTP requests to the endpoints.
For tests, the project uses an isolated SQLite in-memory database, so the test database is separated from the main SQL Server database.

## Notes
This project is designed as a learning and portfolio sample.
The main focus is not building a complex business application, but creating a clean and reusable integration test structure for CRUD APIs.
