# MiniBNB API

MiniBNB is a **.NET 8 Web API** project using **Entity Framework Core** with **PostgreSQL**.  
The API supports dependency injection of `AppDbContext` and connects to a deployed database.

---

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)  
- PostgreSQL (deployed instance, not local)  
- Optional: [Visual Studio 2022](https://visualstudio.microsoft.com/) or VS Code  
- Optional: Docker and Docker Compose (for containerized API)

---

## 1. Configure the Database

Since the database is already deployed, you do not need to run migrations locally nor configure anything.

 2. Install EF Core Tools (Optional)
EF Core tools are only needed if you want to run migrations locally:

dotnet new tool-manifest   # only if .config/tool-manifest.json doesn't exist
dotnet tool install dotnet-ef --version 8.0.5
dotnet tool list           # verify installation
No migrations are needed if using the deployed database.

3. Run the API Locally
From the project root:

dotnet run
By default, the API runs on http://localhost:5235/ or https://localhost:7238/.

You can test endpoints via Swagger if enabled in Program.cs.

4. Running Tests
The project includes unit tests for Bookings, Listings, and Ratings.

Uses In-Memory Database (Microsoft.EntityFrameworkCore.InMemory) for testing.

Uses Moq for mocking services like IListingService.

Unit tests do not connect to the deployed PostgreSQL database.

Run tests with:

dotnet test

5. Docker (Optional)
You can run the API using Docker Compose.

From the project root:

docker-compose up