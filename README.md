\# Car Rental Agency



Final project for the .NET course (EMSI Casablanca, GIIR), supervised by Pr. Y. Tabii.

A car rental website built with ASP.NET Core MVC: clients browse and book cars, the admin manages the whole agency.



\## Features



\*\*Client side\*\*

\- Catalog with filters (brand, category, price range, transmission, fuel, availability between two dates) and pagination

\- Car details with availability and the booked periods

\- Registration, login, logout

\- Booking with automatic price and a live estimate, no double booking possible

\- "My reservations" with cancellation (only if Pending or Confirmed and not started)



\*\*Admin side\*\*

\- CRUD for categories and cars, with image upload and removal

\- Reservation management: filter by status, confirm, complete, cancel, delete cancelled ones

\- Client list

\- Dashboard: number of cars, active reservations, monthly revenue, most rented cars, reservations per month (Chart.js)



\*\*Quality\*\*

\- Roles (Admin, Client) with `\[Authorize]` on every admin and client controller

\- Anti-forgery tokens on every POST, account lockout after 5 failed logins

\- Booking check and insert inside one serializable transaction

\- Custom 404 and error pages, French validation messages, confirmation modals

\- 18 xUnit tests for the price and availability rules



\## Tech stack



ASP.NET Core MVC (.NET 10), C#, Entity Framework Core (Code First, migrations), SQL Server in Docker,

ASP.NET Core Identity, Razor, Bootstrap 5, Chart.js, xUnit.



\## Requirements



\- .NET 10 SDK

\- Docker Desktop (SQL Server runs in a container)

\- Visual Studio 2026, or any editor with the `dotnet` CLI

\- The EF Core tool, installed once: `dotnet tool install --global dotnet-ef`



\## Setup



1\. Clone the repository and open a terminal in the folder that contains `CarRental.csproj`.



2\. Create a `.env` file from the template (it holds the SQL Server password and is ignored by Git):

&#x20;  ```powershell

&#x20;  Copy-Item .env.example .env

&#x20;  ```



3\. Start the database (wait about 30 seconds after the first start):

&#x20;  ```powershell

&#x20;  docker compose up -d

&#x20;  ```



4\. Store the secrets outside Git. Use the same password as in `.env`:

&#x20;  ```powershell

&#x20;  dotnet user-secrets init

&#x20;  dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=CarRentalDb;User Id=sa;Password=ChangeMe\_2026!;TrustServerCertificate=True"

&#x20;  dotnet user-secrets set "SeedAdmin:Email" "admin@carrental.ma"

&#x20;  dotnet user-secrets set "SeedAdmin:Password" "Admin2026"

&#x20;  ```



5\. Create the tables and the starting data:

&#x20;  ```powershell

&#x20;  dotnet ef database update

&#x20;  ```



6\. Run the site:

&#x20;  ```powershell

&#x20;  dotnet run

&#x20;  ```

&#x20;  Open the HTTPS address shown in the terminal. The admin account and the roles are created at startup.



7\. Optional, for a demo: register `client@test.ma` and `client2@test.ma` (password `Client2026`) on the site, then run `Database/demo-data.sql` in SQL Server Object Explorer or any SQL client connected to `localhost,1433`.



Next time, you only need `docker compose up -d`, then run the site.



\## Accounts



| Role | Email | Password |

|---|---|---|

| Admin | admin@carrental.ma | Admin2026 |

| Client | client@test.ma | Client2026 |

| Client | client2@test.ma | Client2026 |



These are development accounts only.



\## Tests



```powershell

dotnet test CarRental.Tests

```

18 tests cover the price calculation and the availability (overlap) rule.



\## Business rules



\- Price = number of days × price per day. Days = end date minus start date.

\- Two reservations of the same car overlap when each one starts before the other ends. A booking may start the day another one ends. Cancelled reservations never block a car.

\- Revenue, rankings and the chart count only Confirmed and Completed reservations.



\## Database (ER diagram)



```mermaid

erDiagram

&#x20;   Category ||--o{ Car : "has"

&#x20;   Car ||--o{ Reservation : "is booked in"

&#x20;   ApplicationUser ||--o{ Reservation : "makes"



&#x20;   Category {

&#x20;       int Id PK

&#x20;       string Name

&#x20;   }

&#x20;   Car {

&#x20;       int Id PK

&#x20;       string Brand

&#x20;       string Model

&#x20;       int Year

&#x20;       decimal PricePerDay

&#x20;       int Transmission

&#x20;       int Fuel

&#x20;       int Seats

&#x20;       string ImagePath

&#x20;       bool IsActive

&#x20;       int CategoryId FK

&#x20;   }

&#x20;   Reservation {

&#x20;       int Id PK

&#x20;       int CarId FK

&#x20;       string UserId FK

&#x20;       datetime StartDate

&#x20;       datetime EndDate

&#x20;       decimal TotalPrice

&#x20;       int Status

&#x20;       datetime CreatedAt

&#x20;   }

&#x20;   ApplicationUser {

&#x20;       string Id PK

&#x20;       string FullName

&#x20;       string Email

&#x20;       string PhoneNumber

&#x20;       string DriverLicenseNumber

&#x20;   }

```



Status: 0 Pending, 1 Confirmed, 2 Cancelled, 3 Completed.

Users and roles use the standard ASP.NET Core Identity tables (`AspNetUsers`, `AspNetRoles`, `AspNetUserRoles`...).



\## Screenshots



| | |

|---|---|

| !\[Home](docs/screenshots/01-home.png) | !\[Catalog](docs/screenshots/02-catalog.png) |

| !\[Car details](docs/screenshots/03-car-details.png) | !\[Booking](docs/screenshots/04-booking.png) |

| !\[My reservations](docs/screenshots/05-my-reservations.png) | !\[Admin cars](docs/screenshots/06-admin-cars.png) |

| !\[Admin reservations](docs/screenshots/07-admin-reservations.png) | !\[Dashboard](docs/screenshots/08-dashboard.png) |

