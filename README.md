# NZWalks

NZWalks is a .NET solution for exploring walking trails in New Zealand. The main application contains an ASP.NET Core Web API backed by SQL Server and an ASP.NET Core MVC site that consumes the API. The repository also includes a small, independent API versioning sample.

## Projects

| Project | Description |
| --- | --- |
| `NZWalks/NZWalks.API` | REST API for regions, walks, authentication, and image uploads. Uses Entity Framework Core with SQL Server. |
| `NZWalks/NZWalks.UI` | MVC web application. Its Regions pages call the NZWalks API. |
| `Web-API-Versioning/Web-API-Versioning.API` | Standalone in-memory countries API demonstrating URL path versions `v1` and `v2`. |

## Requirements

- .NET 11 SDK
- SQL Server accessible from the API host (the default connection strings use `localhost` and Windows integrated authentication)
- Git, if cloning the repository

## Get started

Clone the repository and restore the main solution:

```powershell
git clone https://github.com/swapnil13012005/NZWalks.git
cd NZWalks
dotnet restore .\NZWalks\NZWalks.slnx
```

### Configure the database

The API reads its SQL Server connection strings from `NZWalks/NZWalks.API/appsettings.json`. Update `DefaultConnection` and `NZWalksAuthConnectionString` if your SQL Server instance or authentication method differs from the defaults.

Apply the included migrations to create the walks and authentication databases:

```powershell
dotnet ef database update --project .\NZWalks\NZWalks.API\NZWalks.API.csproj --startup-project .\NZWalks\NZWalks.API\NZWalks.API.csproj --context NZWalksDbContext
dotnet ef database update --project .\NZWalks\NZWalks.API\NZWalks.API.csproj --startup-project .\NZWalks\NZWalks.API\NZWalks.API.csproj --context NZWalksAuthDbContext
```

If `dotnet ef` is not installed, install the EF Core command-line tool:

```powershell
dotnet tool install --global dotnet-ef
```

### Run the main application

Start the API in one terminal:

```powershell
dotnet run --project .\NZWalks\NZWalks.API\NZWalks.API.csproj --launch-profile https
```

The API listens on `https://localhost:7070` (and redirects HTTP requests from port `5180` to HTTPS). In Development, Swagger UI is available at [https://localhost:7070/](https://localhost:7070/).

Start the MVC site in a second terminal:

```powershell
dotnet run --project .\NZWalks\NZWalks.UI\NZWalks.UI.csproj --launch-profile http
```

Open [http://localhost:5272/Regions](http://localhost:5272/Regions) to view and manage regions. The UI currently calls the API at `https://localhost:7070`, so start the API with the HTTPS profile as shown above. On first use, trust the local ASP.NET Core development HTTPS certificate if prompted:

```powershell
dotnet dev-certs https --trust
```

## Main API routes

The API uses JSON for its resource endpoints unless otherwise noted. Browse the Swagger UI while the API is running for request and response schemas.

| Method | Route | Description |
| --- | --- | --- |
| `GET` | `/api/regions` | List regions |
| `GET` | `/api/regions/{id}` | Get a region |
| `POST` | `/api/regions` | Create a region |
| `PUT` | `/api/regions/{id}` | Update a region |
| `DELETE` | `/api/regions/{id}` | Delete a region |
| `POST` | `/api/auth/register` | Register a user |
| `POST` | `/api/auth/login` | Sign in and receive a JWT |
| `POST` | `/api/images/upload` | Upload a JPG, JPEG, or PNG image (up to 10 MB) |
| `GET`, `POST`, `PUT`, `DELETE` | `/api/walks` | Walk resource endpoints |

The walks list endpoint currently contains an explicit exception in its implementation and will return an error until that code is removed or replaced.

## API versioning sample

The countries API is a separate project and does not use the NZWalks database. Run it from the repository root:

```powershell
dotnet run --project .\Web-API-Versioning\Web-API-Versioning.API\Web-API-Versioning.API.csproj --launch-profile https
```

It listens on `https://localhost:7111` (HTTP port `5153`). Example routes:

- `GET /api/v1/countries` and `GET /api/v1/countries/{id}`
- `GET /api/v2/countries` and `GET /api/v2/countries/{id}`

Swagger UI is available at `/swagger` in Development.
