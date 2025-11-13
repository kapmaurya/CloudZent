# CloudZent

## About
CloudZent is a full-stack web application built using ASP.NET Core with a SQL Server. It provides CRUD operations for Employee Data (Employees, Departments etc.), along with search, filter, dashboard and management features.

## Features
- Employee Management: Create, Read (list + search/filter), Update, Delete employees.  
- Department Management: CRUD operations for Departments.  
- Dashboard: Display total employees and a breakdown of employees per department.  
- Search & Filter: Search employees by Name or Department, filter by Department.  
- Database by SQL Server, using Entity Framework Core for data access & migrations.  
- Seed sample data: Initial set of departments + employees seeded into the database.  
- (Optional / Future) Authentication for Admin/Manager roles, Bootstrap styling, confirmation dialogs before delete actions.

## Tech Stack  
- Backend: ASP.NET Core   
- ORM: Entity Framework Core  
- Database: SQL Server  
- Tooling: .NET 8   
- UI: Bootstrap

## Configure the database

Open appsettings.json, set the ConnectionStrings:DefaultConnection to your SQL Server instance, e.g.:

"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=CloudZentDB;Trusted_Connection=True;TrustServerCertificate=True;"
}

## Apply database migrations

Open a terminal/PowerShell in the project root and run:

- dotnet ef migrations add InitialCreate
- dotnet ef database update

This will create the database schema according to the EF Core models and seed any sample data.

##  How to Contributing

- Fork this repository.
- Create your feature branch (git checkout -b feature/YourFeature).
- Commit your changes (git commit -m 'Add some feature').
- Push to the branch (git push origin feature/YourFeature).
- Open a Pull Request.

