# MiniBNB API

MiniBNB is a **.NET 8 Web API** project using **Entity Framework Core** with **SQL Server**.  
The API supports dependency injection of `AppDbContext` and allows recreating the database from your models and migrations.

---

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)  
- SQL Server (local or remote)  
- Optional: [Visual Studio 2022](https://visualstudio.microsoft.com/) or VS Code  
- Optional: Docker (for running SQL Server containers)

> Note: Docker is optional and not required for local testing.

---

## 1. Configure the database

Edit `appsettings.json` and set your connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=MiniBNB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}


---

## 2. Install EfCore Tools

dotnet new tool-manifest   # only if .config/tool-manifest.json doesn't exist
dotnet tool install dotnet-ef --version 8.0.5
 
---

## 3. Create the database

dotnet tool run dotnet-ef database update

---

## 4. Run the API

dotnet run
