# Car Rental Agency

Final project for the .NET course (EMSI Casablanca, GIIR), supervised by Pr. Y. Tabii.
A car rental website built with ASP.NET Core MVC: clients browse and book cars, the admin manages the whole agency.

## Features

**Client side**
- Catalog with filters (brand, category, price range, transmission, fuel, availability between two dates) and pagination
- Car details with availability and the booked periods
- Registration, login, logout
- Booking with automatic price and a live estimate, no double booking possible
- "My reservations" with cancellation (only if Pending or Confirmed and not started)

**Admin side**
- CRUD for categories and cars, with image upload and removal
- Reservation management: filter by status, confirm, complete, cancel, delete cancelled ones
- Client list
- Dashboard: number of cars, active reservations, monthly revenue, most rented cars, reservations per month (Chart.js)

**Quality**
- Roles (Admin, Client) with `[Authorize]` on every admin and client controller
- Anti-forgery tokens on every POST, account lockout after 5 failed logins
- Booking check and insert inside one serializable transaction
- Custom 404 and error pages, French validation messages, confirmation modals
- 18 xUnit tests for the price and availability rules

## Tech stack

ASP.NET Core MVC (.NET 10), C#, Entity Framework Core (Code First, migrations), SQL Server in Docker,
ASP.NET Core Identity, Razor, Bootstrap 5, Chart.js, xUnit.

## Requirements

- .NET 10 SDK
- Docker Desktop (SQL Server runs in a container)
- Visual Studio 2026, or any editor with the `dotnet` CLI
- The EF Core tool, installed once: `dotnet tool install --global dotnet-ef`

## Setup

1. Clone the repository and open a terminal in the folder that contains `CarRental.csproj`.

2. Create a `.env` file from the template (it holds the SQL Server password and is ignored by Git):
   ```powershell
   Copy-Item .env.example .env
   ```

3. Start the database (wait about 30 seconds after the first start):
   ```powershell
   docker compose up -d
   ```

4. Store the secrets outside Git. Use the same password as in `.env`:
   ```powershell
   dotnet user-secrets init
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=CarRentalDb;User Id=sa;Password=ChangeMe_2026!;TrustServerCertificate=True"
   dotnet user-secrets set "SeedAdmin:Email" "admin@carrental.ma"
   dotnet user-secrets set "SeedAdmin:Password" "Admin2026"
   ```

5. Create the tables and the starting data:
   ```powershell
   dotnet ef database update
   ```

6. Run the site:
   ```powershell
   dotnet run
   ```
   Open the HTTPS address shown in the terminal. The admin account and the roles are created at startup.

7. Optional, for a demo: register `client@test.ma` and `client2@test.ma` (password `Client2026`) on the site, then run `Database/demo-data.sql` in SQL Server Object Explorer or any SQL client connected to `localhost,1433`.

Next time, you only need `docker compose up -d`, then run the site.

## Accounts

| Role | Email | Password |
|---|---|---|
| Admin | admin@carrental.ma | Admin2026 |
| Client | client@test.ma | Client2026 |
| Client | client2@test.ma | Client2026 |

These are development accounts only.

## Tests

```powershell
dotnet test CarRental.Tests
```
18 tests cover the price calculation and the availability (overlap) rule.

## Business rules

- Price = number of days × price per day. Days = end date minus start date.
- Two reservations of the same car overlap when each one starts before the other ends. A booking may start the day another one ends. Cancelled reservations never block a car.
- Revenue, rankings and the chart count only Confirmed and Completed reservations.

## Database (ER diagram)

```mermaid
erDiagram
    Category ||--o{ Car : "has"
    Car ||--o{ Reservation : "is booked in"
    ApplicationUser ||--o{ Reservation : "makes"

    Category {
        int Id PK
        string Name
    }
    Car {
        int Id PK
        string Brand
        string Model
        int Year
        decimal PricePerDay
        int Transmission
        int Fuel
        int Seats
        string ImagePath
        bool IsActive
        int CategoryId FK
    }
    Reservation {
        int Id PK
        int CarId FK
        string UserId FK
        datetime StartDate
        datetime EndDate
        decimal TotalPrice
        int Status
        datetime CreatedAt
    }
    ApplicationUser {
        string Id PK
        string FullName
        string Email
        string PhoneNumber
        string DriverLicenseNumber
    }
```

Status: 0 Pending, 1 Confirmed, 2 Cancelled, 3 Completed.
Users and roles use the standard ASP.NET Core Identity tables (`AspNetUsers`, `AspNetRoles`, `AspNetUserRoles`...).

## Screenshots

| | |
|---|---|
| ![Home](docs/screenshots/01-home.png) | ![Catalog](docs/screenshots/02-catalog.png) |
| ![Car details](docs/screenshots/03-car-details.png) | ![Booking](docs/screenshots/04-booking.png) |
| ![My reservations](docs/screenshots/05-my-reservations.png) | ![Admin cars](docs/screenshots/06-admin-cars.png) |
| ![Admin reservations](docs/screenshots/07-admin-reservations.png) | ![Dashboard](docs/screenshots/08-dashboard.png) |