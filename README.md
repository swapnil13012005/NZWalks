# NZWalks

NZWalks is a .NET solution for exploring walking trails in New Zealand. It contains an ASP.NET Core Web API backed by SQL Server and an ASP.NET Core MVC site that consumes the API.

## Projects

| Project | Description |
| --- | --- |
| `NZWalks/NZWalks.API` | REST API for regions, walks, authentication, and image uploads. Uses Entity Framework Core with SQL Server. |
| `NZWalks/NZWalks.UI` | MVC web application. Its Regions pages call the NZWalks API. |

## Requirements

- .NET 11 SDK
- SQL Server accessible from the API host (the default connection strings use `localhost` and Windows integrated authentication)
- Git, if cloning the repository

## Get started

Clone the repository and restore the solution:

```powershell
git clone https://github.com/swapnil13012005/NZWalks.git
cd NZWalks
dotnet restore .\NZWalks\NZWalks.slnx
```

### Configure the database and JWT key

Update the SQL Server connection strings in `NZWalks/NZWalks.API/appsettings.json` if your SQL Server instance or authentication method differs from the defaults.

The JWT signing key is intentionally not stored in source control. Configure it with .NET user-secrets for local development:

```powershell
cd .\NZWalks\NZWalks.API
 dotnet user-secrets init
 dotnet user-secrets set "Jwt:Key" "replace-with-a-random-secret-of-at-least-32-bytes"
cd ..\..
```

Use a different, securely generated key in production through the `Jwt__Key` environment variable. Never commit the real key. The issuer and audience are configured in appsettings.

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

The API listens on `https://localhost:7070`. In Development, Swagger UI is available at [https://localhost:7070/](https://localhost:7070/).

Start the MVC site in a second terminal:

```powershell
dotnet run --project .\NZWalks\NZWalks.UI\NZWalks.UI.csproj --launch-profile http
```

Open [http://localhost:5272/Regions](http://localhost:5272/Regions). The UI API base URL is configurable through `ApiSettings:BaseUrl` in the UI appsettings file. On first use, trust the local ASP.NET Core development HTTPS certificate if prompted:

```powershell
dotnet dev-certs https --trust
```

## Authentication and authorization

Register with `POST /api/auth/register` and sign in with `POST /api/auth/login`. Public registration always assigns the `Reader` role; clients cannot choose their own roles. Region and walk reads are public. Creating, updating, and deleting regions or walks, and uploading images, require a JWT for a user with the `Writer` role. Grant the Writer role only to trusted accounts through a controlled administrative process.

Passwords must be at least eight characters and include uppercase, lowercase, and a digit. JWT signing key must be supplied through user-secrets or environment configuration.

## Main API routes

| Method | Route | Description |
| --- | --- | --- |
| `GET` | `/api/regions` | List regions |
| `GET` | `/api/regions/{id}` | Get a region |
| `POST` | `/api/regions` | Create a region (Writer) |
| `PUT` | `/api/regions/{id}` | Update a region (Writer) |
| `DELETE` | `/api/regions/{id}` | Delete a region (Writer) |
| `POST` | `/api/auth/register` | Register a Reader account |
| `POST` | `/api/auth/login` | Sign in and receive a JWT |
| `POST` | `/api/images/upload` | Upload a validated JPG, JPEG, or PNG image up to 10 MB (Writer) |
| `GET`, `POST`, `PUT`, `DELETE` | `/api/walks` | Walk resource endpoints (writes require Writer) |

Walk list pagination defaults to 20 items and allows a maximum page size of 100.
