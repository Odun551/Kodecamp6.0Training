# ToDoApp API

## Project Overview
The ToDoApp API is an ASP.NET Core Web API that allows users to register, log in, and manage their personal task lists securely using JWT Authentication.

## Technologies Used
- ASP.NET Core Web API (.NET 8)
- Entity Framework Core
- SQL Server
- JWT Authentication
- Swagger/OpenAPI

## Database Relationships

### User → TaskList (One-to-Many)
A single user can own multiple task lists, while each task list belongs to one user.

### TaskList → TaskItem (One-to-Many)
A task list can contain multiple task items, while each task item belongs to one task list.

### TaskItem ↔ Tag (Many-to-Many)
A task item can have multiple tags, and a tag can be assigned to multiple task items through the TaskTag join entity.

## Authentication

Users register with their Full Name, Email, and Password.

Passwords are securely hashed using ASP.NET Core's PasswordHasher.

Users log in with their email and password.

A JWT token is generated after successful login.

Protected endpoints require a valid JWT token using the `[Authorize]` attribute.

## Authorization

Members can only access their own TaskLists.

Admins can access all TaskLists.

Ownership is checked before updating or deleting records.

## Features Implemented

- User Registration
- User Login
- JWT Authentication
- Password Hashing
- Entity Framework Core
- SQL Server Database
- Database Migrations
- TaskList CRUD
- Swagger Documentation

## How to Run

1. Clone the repository.
2. Open the project in Visual Studio.
3. Update the connection string in `appsettings.json`.
4. Run the following commands:

```
Add-Migration InitialCreate
Update-Database
```

5. Press **F5** to run the application.
6. Open Swagger and test the endpoints.

## Note

The JWT secret key used during development should be stored using **dotnet user-secrets** instead of committing a real secret key to source control.