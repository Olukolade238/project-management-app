# ProjectManagementApp

A simple ASP.NET Core MVC application for managing clients, projects, and tasks.

## Technologies

- C#
- ASP.NET Core MVC
- Entity Framework Core
- SQL Server
- ASP.NET Core Identity
- Bootstrap
- .NET 8

---

## Main Features

- User registration and login
- Admin and User roles
- Add, edit, view, and delete clients
- Add, edit, view, and delete projects
- Add, edit, view, and delete tasks
- Users can manage their own records
- Admins can manage all records
- Dashboard showing basic project information
- SQL Server database using Entity Framework Core

---

## Project Structure

```text
ProjectManagement
│
├── Controllers
│   ├── AccountController
│   ├── ClientController
│   ├── DashboardController
│   ├── HomeController
│   ├── ProjectController
│   └── TaskController
│
├── Models
│   ├── LoginViewModel
│   └── RegisterViewModel
│
├── Views
│
├── wwwroot
│
├── ProjectManagement.Models
│   ├── ApplicationUser
│   ├── Client
│   ├── Project
│   ├── ProjectTask
│   └── ProjectTaskLink
│
├── ProjectManagement.DAL
│   ├── ProjectManageContext
│   ├── ClientRepository
│   ├── ProjectRepository
│   ├── TaskRepository
│   └── Migrations
│
└── ProjectManagement.BLL
    ├── ClientService
    ├── ProjectService
    ├── TaskService
    └── DashboardService
```

---

## Database Relationships

### Client and Project

One client can have many projects.

```text
Client → Projects
```

### Project and Task

A project can have many tasks, and a task can belong to many projects.

```text
Project → ProjectTaskLink ← ProjectTask
```

The **ProjectTaskLink** table connects projects and tasks.

---

## Authentication

The application uses **ASP.NET Core Identity** for authentication and user management.

### Roles

#### Admin
- Can manage all records.

#### User
- Can manage only their own records.

---

## Default Login Accounts

> These accounts are for testing and demonstration purposes only.

### Admin Account

**Email:** admin@pma.com  
**Password:** Admin@123!

### User Account

**Email:** user@pma.com  
**Password:** User@123!

---

## Getting Started

### 1. Open the Project

Open the solution in **Visual Studio**.

### 2. Configure the Database Connection

Open:

```text
ProjectManagement/appsettings.json
```

Update the SQL Server connection string if required:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=ProjectManagement;Integrated Security=True;TrustServerCertificate=True;"
}
```

### 3. Apply Database Migrations

Run:

```bash
dotnet ef database update --project ProjectManagement.DAL --startup-project ProjectManagement
```

### 4. Run the Application

Using Visual Studio or:

```bash
dotnet run --project ProjectManagement
```

---

## Architecture

The solution follows a layered architecture:

### Models
Contains the application's domain entities.

### DAL (Data Access Layer)
Handles database operations using Entity Framework Core and repositories.

### BLL (Business Logic Layer)
Contains business rules and application services.

### MVC Layer
Contains controllers, views, authentication, and the user interface.

---

## Entity Framework Core

The project uses **Entity Framework Core** to communicate with SQL Server.

### Database Context
```csharp
ProjectManageContext
```

### Features Used

- Code-First Migrations
- Fluent API Configuration
- Repository Pattern
- Relationship Mapping

Fluent API is used to configure database relationships and rules.

---

## Concepts Demonstrated

This project demonstrates:
- ASP.NET Core MVC
- Entity Framework Core
- SQL Server
- ASP.NET Core Identity
- Role-Based Authorization
- CRUD Operations
- Repository Pattern
- Service Layer Pattern
- One-to-Many Relationships
- Many-to-Many Relationships
- Fluent API Configuration

---

## Author
**Olukolade Kaka**

This project was created for educational and learning purposes.
