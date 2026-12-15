# Gym & Studio OS

A gym operations prototype built with ASP.NET Core MVC, Razor, Entity Framework Core, SQL Server, and ASP.NET Core Identity. [Project walkthrough and screenshots](https://tornikeshatberashvili.com/corely.html)

## What you can explore

- Register and sign in, create a gym, and manage its branches.
- Manage classes and browse scheduled sessions by branch.
- Browse member and staff records. The data model associates people with gyms and branches and stores gym-specific roles.

The dashboard includes sample figures. Membership plans, bookings, and payments are represented in the data model. Use a local development database to try the app.

## Run locally

You need the **.NET 9 SDK** and a reachable **SQL Server** instance. Use an empty development database with a login that can create or update its schema. The connection string below uses SQL Server authentication.

```sh
git clone https://github.com/Shatbera/gym-studio-os.git
cd gym-studio-os/GymStudioOS/GymStudioOS

export ConnectionStrings__DefaultConnection='Server=localhost,1433;Database=GymStudioOSDev;User ID=YOUR_LOCAL_LOGIN;Password=YOUR_LOCAL_PASSWORD;TrustServerCertificate=True'

ef_tools="$(mktemp -d)"
dotnet tool install --tool-path "$ef_tools" dotnet-ef --version 9.0.8
"$ef_tools/dotnet-ef" database update
dotnet run --launch-profile http
```

On Windows, set the same `ConnectionStrings__DefaultConnection` environment variable using PowerShell and run the EF Core 9 CLI against the project before starting the app.

Open [http://localhost:5150](http://localhost:5150). Register a local account, then open [Create Gym](http://localhost:5150/Gym/CreateGym) to create your first gym. The linked project screenshots show sample screens with populated data.
