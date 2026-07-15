# MVCbase.NET

A PHP-to-ASP.NET Core MVC conversion of a custom lightweight MVC framework.

## About

This project is a 1:1 conversion of a custom PHP MVC boilerplate into **ASP.NET Core (.NET 8+)** using:

- **Entity Framework Core** (SQL Server, Code-First)
- **BCrypt.Net** for password hashing
- **Session-based authentication** (mirrors PHP's custom `Auth.php`)
- **Flash notifications** via session (mirrors PHP's `Notifications.php`)
- **Custom middleware filters** (`[AuthRequired]`, `[AdminRequired]`)
- **File-based logger** (mirrors PHP's `Logger.php`)

## Architecture Mapping

| PHP (Original) | C# (.NET) |
|---|---|
| `core/Auth.php` | `Services/AuthService.cs` |
| `core/Notifications.php` | `Services/NotificationService.cs` |
| `core/Roles.php` | `Services/RoleService.cs` |
| `core/Logger.php` | `Services/LoggerService.cs` |
| `core/Helper.php` | `Services/HelperService.cs` |
| `core/Middleware.php` | `Middleware/AuthRequiredAttribute.cs` + `AdminRequiredAttribute.cs` |
| `core/Model.php` (PDO) | `Data/AppDbContext.cs` (EF Core) |
| `public/index.php` | `Program.cs` |

## Setup

### 1. Update the connection string

Edit `appsettings.json`:

```json
"ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=mvc_project;Trusted_Connection=true;TrustServerCertificate=true;"
}
```

### 2. Apply database migration

```bash
dotnet ef database update
```

This creates the `users` table and seeds a default admin user:
- **Email:** `admin@example.com`
- **Password:** `admin123`

### 3. Run the application

```bash
dotnet run
```

Navigate to `http://localhost:5000/`

## Pages

- `/` — Home page
- `/User/Login` — Login form
- `/User/Register` — Registration form
- `/User/Profile` — User profile (requires login)
- `/Admin/Dashboard` — Admin dashboard (requires admin role)

## License

MIT
