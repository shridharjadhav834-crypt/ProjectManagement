#  Project Management System (ASP.NET Core 8 Web API)

##  Overview
A Mini Project Management System built using ASP.NET Core 8 Web API following Clean Architecture principles.

This project demonstrates real-world backend development with:
- Project Management
- Employee Logging
- Analytics Reporting
- EF Core Code-First Approach
- Clean Architecture

---

##  Architecture

- API Layer → Controllers  , Middleware
- Application Layer → Services, DTOs, Interfaces ,Mapping Profiles  
- Domain Layer → Entities  
- Infrastructure Layer → DbContext, Repository  
- Tests → xUnit + Moq  

---

##  Features

- Create Project  
- Get All Projects  
- Employee Hours Logging  
- Analytics Report:
  - Total Hours Logged  
  - Total Employees  
  - Average Daily Hours  
  - Project Status (On Track / Delayed)  

---

##  API Endpoints

GET /api/projects  
POST /api/projects  
GET /api/projects/report  

---

##  Database Setup

This project uses Entity Framework Core Code-First approach.

Database is generated using migrations instead of manual SQL scripts.

Entities are defined in Domain layer, DbContext is configured in Infrastructure layer, and database is created using EF Core migrations.

### Run Migration:
dotnet ef database update --project ProjectManagement.Infrastructure --startup-project ProjectManagement.API

###  Connection String
Connection string is managed securely using **User Secrets Manager** (during development) to avoid exposing sensitive data in source control.

Example (User Secrets):
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=ProjectDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}

###  InMemory DB (Optional)
UseInMemoryDatabase("ProjectDB") can also be used for testing purposes.

---

##  Testing

Run tests using:
dotnet test

---

##  Run Project

dotnet run --project ProjectManagement.API

Swagger:
https://localhost:{port}/swagger

---

##  Tech Stack

ASP.NET Core 8, C#, Entity Framework Core, SQL Server, AutoMapper, LINQ, xUnit, Moq

---

##  Design Patterns

Clean Architecture, Repository Pattern, Unit of Work, Dependency Injection, DTO Pattern, Code-First Approach

---

##  Notes

This project demonstrates scalable backend architecture, clean coding practices, EF Core database management, and unit testing.

---

##  Status

Completed, Tested, and Ready for Submission