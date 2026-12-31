# HR Management System

A web app for the everyday work of an HR department: departments, employees, attendance, leave requests, monthly payroll and a few reports. It was my graduation project for the ITI .NET diploma.

## The problem

A small company keeps this in spreadsheets: a sheet of employees, a sheet for who came in today, leave requests in an email thread, and payroll recalculated by hand every month. That works until someone leaves, a request gets lost, or two people edit the same file.

This puts those four things in one place with a login in front of them, so attendance is recorded once and payroll is calculated from the salary that is already stored.

## How it works

It is an ASP.NET Core MVC app. Controllers handle the pages, Entity Framework Core reads and writes SQL Server, and Razor views render the tables and forms. Login uses cookie authentication with two roles, and the role decides which pages open.

## Features

- Login with two roles, Admin and HR. Every page needs a login, and payroll is Admin only.
- Departments: list, create, edit, details and delete.
- Employees: list, create, edit and delete, each with a department, job title, contact details, hire date and basic salary.
- Attendance: pick an employee and check in or out for today. Hours worked are calculated from the two times, and a second check-in on the same day is refused.
- Leave requests: create a request as Annual, Sick, Casual or Unpaid, and approve or reject the pending ones.
- Payroll: a monthly record per employee with basic salary, allowances and deductions, and the net salary.
- Reports: employees per department, leave requests by status, and the latest attendance records.

## Run it

You need the .NET SDK and SQL Server (Express or LocalDB).

1. Check `DefaultConnection` in `WebApplication1/appsettings.json` and change the server name if yours is different. It uses Windows authentication, so there is no password in the file.
2. From the `WebApplication1` folder, create the database:

   ```bash
   dotnet ef database update
   ```

3. Start the app:

   ```bash
   dotnet run
   ```

4. Open the address the console prints and log in. The users are hard-coded for this project: `admin` / `admin123` and `hr` / `hr123`.

## Tech stack

ASP.NET Core MVC on .NET 10, Entity Framework Core 10 with SQL Server and code-first migrations, cookie authentication with roles, Razor views, Bootstrap 5 and a custom stylesheet (all served locally, no CDN).

## What I would improve next

Login uses two users written into the code instead of being stored with hashed passwords, and there is no test project yet. While tidying this up I found and fixed a real hole: `LeavesController` had no `[Authorize]`, so the leave pages could be opened without logging in. Every controller that should need a login now has it.
