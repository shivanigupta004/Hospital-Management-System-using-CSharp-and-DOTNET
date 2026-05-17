# Project Documentation

## Architecture Overview

The Hospital Management System is organized in layers:

- **Models**: Domain entities for users, patients, doctors, appointments, billing, and medical records.
- **Data**: `HospitalDbContext` manages EF Core persistence and relationship configuration.
- **Services**: Business logic layer providing async CRUD operations, search, reporting, and notification events.
- **Controllers**: MVC controllers handle HTTP requests and return views or API responses.
- **Views**: Razor pages implement a responsive Bootstrap UI for administration, search, and data entry.

## Key Technical Concepts Demonstrated

- OOP: inheritance and abstraction via `EntityBase` and `PersonBase`
- Dependency Injection: service registration in `Program.cs`
- Async programming: async/await in service and controller actions
- Event handling: appointment notification events in `NotificationService`
- File handling: log files persist appointment creation events
- Authentication/authorization: cookie-based login and role restrictions
- LINQ and EF Core queries: data search, filtering, and reporting
- REST API: `HospitalApiController` exposes JSON endpoints for patients, doctors, and appointments

## Deployment Notes

- The application uses SQL Server LocalDB by default; change the connection string in `appsettings.json` if your environment differs.
- The first run seeds sample data and creates the database schema.
- Use Visual Studio or `dotnet run` in the `HospitalManagementSystem` folder to launch the app.

## Sample Data

The seed data includes:

- Admin user: `admin@hospital` / `Admin@1234`
- Doctor: `Dr. Asha Kapoor`
- Patient: `Rahul Sharma`
- Appointment, billing, and medical record sample entries
