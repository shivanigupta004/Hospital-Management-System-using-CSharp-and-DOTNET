# Hospital Management System using C# and .NET

A complete ASP.NET Core MVC project demonstrating software engineering principles, database integration, authentication, authorization, backend business logic, reporting, and responsive UI for recruitment purposes.

## Features

- User authentication and role-based authorization
- Patient registration and management
- Doctor management module
- Appointment booking and cancellation
- Billing creation and payment tracking
- Medical records management
- Admin dashboard analytics
- Search, filter, and export reports to CSV
- Custom notifications and file logging for appointment events
- REST API endpoints for patient, doctor, and appointment data

## Technology Stack

- Language: C#
- Framework: ASP.NET Core 8.0
- ORM: Entity Framework Core
- Database: SQL Server LocalDB
- Frontend: Razor Views, Bootstrap 5

## Getting Started

1. Open the solution file `HospitalManagementSystem.sln` in Visual Studio.
2. Restore NuGet packages.
3. Update the database connection string in `HospitalManagementSystem/appsettings.json` if necessary.
4. Run the application with IIS Express or `dotnet run` from the `HospitalManagementSystem` folder.

The application will automatically apply EF migrations and seed sample data on first launch.

## Sample Credentials

- Username: `admin@hospital`
- Password: `Admin@1234`

## Notes

- The project uses `HospitalDbContext` with automatic migrations and seed data.
- CSV exports are available from the Reports section.
- `Logs/appointments.log` is created automatically when appointments are booked.

## Deliverables Included

- Source code and ASP.NET Core project
- Database schema script (`Database/Schema.sql`)
- ER diagram documentation (`ERDiagram.md`)
- Setup instructions and sample data
- Clean folder structure with controllers, services, models, views, and docs
