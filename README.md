# Student Grade Tracker (ASP.NET Core MVC).

A web application that helps teachers and administrators record student marks, calculate each
student's average automatically, and see whether the student passed or failed (pass mark 50%).
It replaces paper grade books with one organised digital record.

It is the web (ASP.NET Core MVC) implementation of the functional requirements in the
*Student Grade Tracker SRS* (FR1 to FR5).

## Technology

- C# / ASP.NET Core MVC (.NET 10), Razor views, Bootstrap 5
- PostgreSQL with Entity Framework Core (Npgsql provider)
- BCrypt for password hashing, session-based login

## Setup

1. Create the database in pgAdmin or psql: `CREATE DATABASE grade_tracker_mvc_db;`
2. Connect to it and run `database.sql`. This creates the tables and some sample records.
3. In `appsettings.json`, replace `YOUR_PASSWORD` in the connection string with your PostgreSQL password
   (or put your own connection string in `appsettings.Development.json`, which is not committed to git).
4. Run the app with `dotnet run` or F5 in Visual Studio, then register an account and log in.

> The database is named `grade_tracker_mvc_db` instead of the SRS name `grade_tracker_db`,
> because `grade_tracker_db` is already used by the Windows Forms version of the project.
> That version has a different table design, and the two apps must not share tables.

## Database design

| Table      | Key columns                                   | Notes |
|------------|-----------------------------------------------|-------|
| `users`    | `id` (PK), `username` (unique), `password`    | Password is stored as a BCrypt hash |
| `students` | `id` (PK), `student_code` (unique), `full_name`, `course` | `student_code` is the Student ID shown to users |
| `grades`   | `id` (PK), `student_id` (FK to students), `subject`, `mark` | `mark` is checked to be 0 to 100; one mark per student per subject; deleting a student deletes their grades (cascade) |

Relationship: one **student** has many **grades**.

## Functional requirements and where they are implemented

| FR | Requirement | Implementation |
|----|-------------|----------------|
| FR1 | Login and registration | `AccountController`, `RegisterViewModel`, `LoginViewModel`, `Filters/AuthFilter.cs` (blocks every page until logged in) |
| FR2 | Student registration | `StudentController.Create`: all fields required, Student ID unique |
| FR3 | Grade entry (0 to 100) | `GradeController.Enter`: validates subject and mark, replaces an existing mark for the same subject |
| FR4 | Average and Passed/Failed | `Student.GetAverage()` and `Student.GetStatus()`, pass mark in `Helpers/AppConstants.cs` |
| FR5 | View, search, update, delete | `StudentController.Index` (search by name or ID), `Edit` (name and course), `Delete` (confirmation page) |

## Project structure

```
Controllers/   AccountController, HomeController, StudentController, GradeController
Models/        User, Student, Grade + view models for the forms
Data/          AppDbContext (EF Core mapping, unique indexes, relationship)
Filters/       AuthFilter (login check)
Helpers/       AppConstants (pass mark, subject list)
Views/         Razor views with a shared layout and navigation
database.sql   Table creation script and sample data
```

## Validation and error handling

- Required fields and length limits use data annotations, checked in the browser and again on the server.
- Duplicate Student IDs and usernames are rejected with a clear message.
- Marks outside 0 to 100, empty marks, non-numeric marks and unknown subjects are rejected.
- All database access goes through EF Core, so queries are parameterised (no SQL concatenation).
- Every form carries an anti-forgery token; missing records redirect with a friendly message.

## Test checklist

| Test | Expected result |
|------|-----------------|
| Open any page without logging in | Redirected to the login page |
| Register with mismatched passwords or an existing username | Error message, no account created |
| Log in with a wrong password | "Invalid username or password" |
| Register a student with an empty field | "... is required" under the field |
| Register a student with an existing Student ID | "A student with ID ... already exists" |
| Enter mark 150, an empty mark or "abc" | Rejected with a clear message |
| Enter a mark for a subject that already has one | Mark is replaced ("updated from X to Y") |
| Student average 50 or higher / below 50 | Shows "Passed" / "Failed" |
| Search by part of a name or ID | Only matching students are listed |
| Edit a student's name or course | Saved; Student ID stays the same |
| Delete a student and confirm | Student and their marks are removed |
