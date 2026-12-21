# Personal Task Manager

An ASP.NET Core MVC application for managing personal tasks and categories, with user authentication, role-based access, and task recovery through a Recycle Bin.

Users can organize their tasks, track completion, and manage their own categories. Administrators have additional access to view and manage tasks across the application.

## Features

### User Accounts and Access
- User registration and login using ASP.NET Core Identity
- Role-based authorization for Users and Administrators
- Account management through ASP.NET Core Identity UI

### Task Management
- Create, view, edit, and delete tasks
- Assign tasks to personal categories
- Track task completion and due dates
- User-specific task access

### Category Management
- Create and manage personal categories
- Organize tasks by category
- Dynamic category sidebar navigation

### Recycle Bin
- Soft-delete tasks instead of immediately removing them from the database
- View tasks deleted by the current user
- Restore deleted tasks
- Permanently delete tasks
- Track who deleted a task

### Administrator Features
- View tasks across users
- Manage tasks for moderation
- Role-based access to administrative functionality

## Technology Stack

| Category | Technologies |
|---|---|
| Language | C# |
| Framework | .NET 10, ASP.NET Core MVC |
| Authentication | ASP.NET Core Identity |
| Data Access | Entity Framework Core 10 |
| Database | Microsoft SQL Server |
| Frontend | Razor Views, HTML, CSS, JavaScript |
| UI | Bootstrap, jQuery |
| Configuration | .NET User Secrets |

## Project Organization

The application is organized by responsibility:

- **Application** – Service contracts, service implementations, DTOs, and seed services.
- **Domain** – Core application entities, including tasks and categories.
- **Infrastructure** – Entity Framework Core database context, migrations, and email implementation.
- **Controllers** – MVC controllers responsible for handling application requests.
- **ViewModels** – Models used to pass data between controllers and views.
- **Views** – Razor views for the application interface.
- **Areas/Identity** – Identity pages for authentication and account management.
- **ViewComponents** – Reusable components for dynamic UI elements.

## Screenshots

| Login | Task Dashboard |
|---|---|
| ![Login Page](./Screenshots/LoginPage.png) | ![Task Dashboard](./Screenshots/TodoPage.png) |

| Task Details | Categories |
|---|---|
| ![Task Details](./Screenshots/DetailsPage.png) | ![Categories](./Screenshots/CategoryPage.png) |

| Recycle Bin |
|---|
| ![Recycle Bin](./Screenshots/RecycleBin.png) |

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Microsoft SQL Server
- Visual Studio 2026 or another .NET-compatible IDE

### 1. Clone the Repository

```bash
git clone https://github.com/TanyaDThomas/PersonalTaskManager.git
cd PersonalTaskManager
```

### 2. Configure the Database Connection

The application uses .NET User Secrets to store the local database connection string rather than committing it to source control.

From the directory containing `PersonalTaskManager.csproj`, run:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=TaskManagerDb;Trusted_Connection=True;TrustServerCertificate=True;"
```

Update the connection string as needed for your SQL Server installation.

### 3. Apply Database Migrations

```bash
dotnet ef database update
```

If the Entity Framework CLI is not installed, install it first:

```bash
dotnet tool install --global dotnet-ef
```

### 4. Run the Application

```bash
dotnet run
```

The application will start using the configured development environment.

## Architecture

An architecture diagram and database relationship diagram will be added here to document the application's structure and data relationships.

## License

See the [LICENSE](./LICENSE) file.

## Author

**Tanya Thomas**

- [GitHub Profile](https://github.com/TanyaDThomas)
- [Personal Portfolio](https://www.tanyadthomas.com/)



