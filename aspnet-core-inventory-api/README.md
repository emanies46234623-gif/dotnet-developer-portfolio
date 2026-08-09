# ASP.NET Core Inventory REST API

A portfolio REST API built with **C#**, **ASP.NET Core**, **Entity Framework Core**, and **SQL Server**. The project demonstrates practical backend development skills including CRUD endpoints, DTOs, validation, dependency injection, asynchronous database operations, filtering, and Swagger/OpenAPI documentation.

## Features

- RESTful CRUD API for products
- ASP.NET Core controllers
- Entity Framework Core with SQL Server
- Service layer with dependency injection
- DTOs for request/response models
- Data annotation validation
- Async/await and cancellation tokens
- Search and in-stock filtering
- Swagger/OpenAPI UI in Development
- Consistent HTTP status codes

## Tech Stack

- C#
- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server / LocalDB
- Swagger / OpenAPI

## API Endpoints

| Method | Endpoint | Purpose |
|---|---|---|
| GET | `/api/products` | Get all products |
| GET | `/api/products/{id}` | Get a product by ID |
| POST | `/api/products` | Create a product |
| PUT | `/api/products/{id}` | Update a product |
| DELETE | `/api/products/{id}` | Delete a product |
| GET | `/api/products?search=keyboard&inStock=true` | Filter/search products |

## Run Locally

### Requirements

- .NET 8 SDK
- SQL Server LocalDB or SQL Server

### Steps

1. Clone the repository.
2. Open a terminal in this project folder.
3. Review `appsettings.json` and update `DefaultConnection` if your SQL Server setup is different.
4. Restore dependencies:

```bash
dotnet restore
```

5. Run the API:

```bash
dotnet run
```

6. In Development, open the Swagger URL printed in the console (typically `/swagger`).

The sample configuration uses SQL Server LocalDB and creates the database automatically on first run with `EnsureCreated()`.

## Example Request

```json
{
  "name": "Mechanical Keyboard",
  "description": "Compact keyboard for development work",
  "price": 79.99,
  "quantity": 15
}
```

## Project Structure

```text
Controllers/    HTTP API endpoints
Data/           Entity Framework Core DbContext
DTOs/           Request and response contracts
Models/         Database entities
Services/       Application/business logic
Program.cs      Dependency injection and API configuration
```

## Skills Demonstrated

This project demonstrates practical familiarity with ASP.NET Core Web API development, REST conventions, dependency injection, EF Core, SQL databases, model validation, asynchronous C# code, and layered application structure.

## Next Improvements

- Add JWT authentication and role-based authorization
- Replace `EnsureCreated()` with EF Core migrations
- Add unit and integration tests
- Add pagination and sorting
- Add centralized validation/error-response conventions
- Containerize with Docker

## Portfolio Note

This is a learning/portfolio project. Before presenting it in an interview, run it locally, test each endpoint in Swagger, and be prepared to explain the controller-service-DbContext flow and why DTOs are used instead of exposing database entities directly.
