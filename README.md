# ExaminationSystem

Online examination REST API: courses, instructors, students, exams, questions with choices, and student answers.

## Features

- Courses and enrollments (students per course)
- Exams with questions and multiple-choice options
- Student answers per exam, student-course and student-exam tracking
- Instructors
- Layered architecture: Domain (models, repository contracts), Services + Services.Abstraction, Persistence (EF Core, repositories, migrations), Presentation (controllers), Shared DTOs

## Tech

.NET 8, ASP.NET Core, Entity Framework Core, SQL Server, Swagger

## Running locally

1. Prerequisites: .NET 8 SDK, SQL Server.
2. Update the connection string in `ExaminationSystem.Api/appsettings.json`.
3. `dotnet ef database update`, then run `ExaminationSystem.Api`.
