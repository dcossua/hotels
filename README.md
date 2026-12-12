# Hotels

![CI](https://github.com/dcossua/hotels/actions/workflows/ci.yml/badge.svg)

An HTTP API to list, search, create, update and delete hotels and their rooms.

Built with ASP.NET Core (.NET 10), Entity Framework Core and SQLite.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Any editor. Visual Studio Code with the C# Dev Kit extension works well.

## Getting started

1. Clone the repository:
   ```bash
   git clone https://github.com/dcossua/hotels.git
   cd hotels
   ```
2. Run the API:
   ```bash
   dotnet run --project hotels --launch-profile http
   ```
3. Open http://localhost:5023/swagger to explore and try the endpoints.

## Running the tests

```bash
dotnet test
```

The tests also run automatically on GitHub Actions on every push and pull request to `master`.

## Endpoints

| Method | Route              | Description                 | Responses     |
|--------|--------------------|-----------------------------|---------------|
| GET    | `/api/hotels`      | List hotels (with filters)  | 200, 400      |
| GET    | `/api/hotels/{id}` | Get one hotel               | 200, 404      |
| POST   | `/api/hotels`      | Create a hotel              | 201, 400      |
| PUT    | `/api/hotels/{id}` | Update a hotel              | 200, 400, 404 |
| DELETE | `/api/hotels/{id}` | Delete a hotel              | 204, 404      |

### Filters

All filters are optional and can be combined:

| Parameter    | Example                    | Meaning                                  |
|--------------|----------------------------|------------------------------------------|
| `location`   | `?location=alps`           | Location contains the text (any case)    |
| `minRating`  | `?minRating=4.5`           | Rating greater than or equal (0 to 5)    |
| `boardBasis` | `?boardBasis=AllInclusive` | Exact board basis                        |

Example: `GET /api/hotels?location=maldives&minRating=4`

The file `hotels/hotels.http` has ready-to-run requests for VS Code.

## Database

The API uses a SQLite database stored in `hotels/App_Data/hotels.db`.

- On the first run the database is created and filled with the sample data from `hotels/App_Data/hotels.json`.
- The `.db` file is not committed to git.
- To start again from the sample data, stop the API, delete `hotels/App_Data/hotels.db` and run it again.

## Project structure

```
hotels/            The API
  Controllers/     HTTP endpoints
  Data/            Database context and initial data loader
  Models/          Entities, requests and filters
  Repositories/    Data access
hotels.Tests/      Unit tests (xUnit + Moq)
.github/workflows/ CI configuration
```