# HR Management System

My graduation project for the ITI .NET diploma. It is an ASP.NET Core MVC web app for handling basic HR work: departments, employees, attendance, leave requests, payroll and a few reports.

## What the app does

- Login with two built-in roles, Admin and HR. Pages need a login. Payroll is Admin only.
- Departments: list, create, edit, details and delete.
- Employees: list, create, edit and delete. Each employee has a department, job title, contact details, hire date and basic salary.
- Attendance: pick an employee and check in or out for today. Hours worked are calculated from the two times.
- Leave requests: create a request (Annual, Sick, Casual or Unpaid) and approve or reject pending ones.
- Payroll: calculate a monthly salary as basic salary plus allowances minus deductions.
- Reports: employees per department, leave requests by status, and the latest attendance records.

## Stack

- ASP.NET Core MVC on .NET 10
- Entity Framework Core 10 with SQL Server and migrations
- Cookie authentication with roles
- Razor views, Bootstrap 5 and a custom stylesheet (no CDN, everything is served locally)

## Project structure

```
WebApplication1/
  Controllers/   Account, Attendance, Departments, Employees, Home, Leaves, Payroll, Reports
  Models/        Department, Employee, Attendance, Payroll (LeaveRequest sits in Controllers/LeaveRequest.cs)
  data/          ApplicationDbContext
  Migrations/    EF Core migrations for the whole schema
  Views/         Razor views for each area, plus the shared layouts
  wwwroot/       site.css and the Bootstrap and jQuery libraries
```

## How to run

You need the .NET SDK and SQL Server (Express or LocalDB).

1. Check the `DefaultConnection` string in `WebApplication1/appsettings.json` and change the server name if yours is different. It uses Windows authentication, so there is no password in the file.
2. From the `WebApplication1` folder, create the database:

   ```
   dotnet ef database update
   ```

3. Start the app:

   ```
   dotnet run
   ```

4. Open the address shown in the console and log in.

The users are hard-coded in `AccountController` for this project: `admin` / `admin123` and `hr` / `hr123`.

## What I learned

- Building an MVC app with controllers, models and views.
- Using EF Core code-first with migrations.
- Cookie authentication and role-based access.
- Form validation with data annotations.
- Laying out a small admin interface with Bootstrap and custom CSS.

## Known limits

- Users are hard-coded, not stored in the database.
- There is no automated test project.
