# Capstone Project - Policy Management System

A comprehensive ASP.NET Core Web API for managing users, policies and policy enrollments with JWT authentication and role-based authorization.

## 🚀 Features

- **User Management**: Registration, login, and user management
- **Policy Management**: CRUD operations for policies (Admin and user specific access)
- **Policy Enrollment**: Users can enroll in policies with approval workflow
- **JWT Authentication**: Secure token-based authentication
- **Role-Based Authorization**: Admin and User roles with different permissions
- **Global Error Handling**: Consistent error responses across all endpoints
- **Global Response Filtering**: Standardized success response structure
- **Swagger Documentation**: Interactive API documentation and testing

## 🏗️ Architecture

### Project Structure

```
CapstoneProject/
├── Controllers/           # API endpoints
│   ├── AuthController.cs
│   ├── UserController.cs
│   ├── PolicyController.cs
│   └── PolicyEnrollmentController.cs
├── Services/             # Business logic layer
├── Repositories/         # Data access layer
├── Entities/             # Database models
├── Dtos/                 # Data Transfer Objects
├── Filters/              # Global filters (Exception, Response, Time)
├── Data/                 # Database context
└── Scripts/              # SQL scripts

```

### Technology Stack

- **Framework**: ASP.NET Core 10.0
- **Database**: PostgreSQL with Entity Framework Core
- **Authentication**: JWT Bearer tokens
- **Documentation**: Swagger/OpenAPI
- **Password Hashing**: BCrypt.Net

## 🔐 Authentication & Authorization

### JWT Configuration

The API uses JWT tokens for authentication. Tokens include:
- User ID
- Username
- Email
- Role (Admin/User)
- Expiration time

### Roles

- **Admin**: Full access to policy management and enrollment approvals
- **User**: Can view policies and create enrollments and view his/her enrollments

## 📡 API Endpoints

### Authentication (`/api/auth`)

- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - Login and receive JWT token

### Users (`/api/users`)

- `GET /api/users` - Get all users (Admin only)
- `GET /api/users/{id}` - Get user by ID
- `PUT /api/users/{id}` - Update user
- `DELETE /api/users/{id}` - Delete user

### Policies (`/api/policies`)

- `GET /api/policies` - Get all active policies
- `GET /api/policies/{id}` - Get policy by ID
- `GET /search?minAmount={min}&maxAmount={max}` - Search policies by amount
- `GET /status?isActive={true|false}` - Filter policies by status
- `POST /api/admin/policies` - Create policy (Admin only)
- `PUT /api/admin/policies/{id}` - Update policy (Admin only)
- `PATCH /api/admin/policies/{id}/status` - Toggle policy status (Admin only)

### Policy Enrollments (`/api`)

- `GET /api/my/enrollments` - Get current user's enrollments
- `GET /api/enrollments/{id}` - Get enrollment by ID
- `POST /api/policies/{policyId}/enroll` - Enroll in a policy
- `GET /api/admin/enrollments?status={status}` - Get all enrollments (Admin only)
- `POST /api/admin/enrollments/{id}/approve` - Approve enrollment (Admin only)
- `POST /api/admin/enrollments/{id}/reject` - Reject enrollment (Admin only)

## 📋 Response Formats

### Success Response

```json
{
  "success": true,
  "statusCode": 200,
  "message": "Request processed successfully",
  "data": { ... },
  "timestamp": "2026-02-08T14:30:00.000Z"
}
```

### Error Response

```json
{
  "statusCode": 400,
  "errorCode": "INVALID_OPERATION",
  "message": "Policy with ID 1 not found.",
  "traceId": "0HN4...",
  "errors": null
}
```

### Authentication Errors (401/403)

```json
{
  "success": false,
  "statusCode": 401,
  "errorCode": "UNAUTHORIZED",
  "message": "You must be authenticated to access this resource",
  "traceId": "0HN4...",
  "timestamp": "2026-02-08T14:30:00.000Z"
}
```

## 🛠️ Setup Instructions

### Prerequisites

- .NET 10.0 SDK
- PostgreSQL database
- Visual Studio 2022 or VS Code

### Configuration

1. **Create `.env` file from template**:

```bash
# Copy the example file
copy .env.example .env

# Or on Unix/Mac
cp .env.example .env
```

# Not configured .env
2. **Update `.env` file** with your actual credentials:

```env
# Database Configuration
DB_HOST=localhost
DB_PORT=5432
DB_NAME=capstoneDb
DB_USER=postgres
DB_PASSWORD=your_actual_password

# JWT Configuration
JWT_SECRET_KEY=your-actual-secret-key-min-32-characters-long
JWT_ISSUER=CapstoneProjectAPI
JWT_AUDIENCE=CapstoneProjectUsers
JWT_EXPIRY_HOURS=24
```

**Important**: Never commit the `.env` file to version control. It's already in `.gitignore`.

3. **Install dependencies**:

```bash
dotnet restore
```

4. **Run database migrations**:

```bash
dotnet ef database update
```

Or execute SQL scripts from the `Scripts/` folder.

5. **Build and run**:

```bash
dotnet build
dotnet run
```

6. **Access Swagger UI**:

Navigate to `http://localhost:5279/swagger`

## 🔒 Using Authentication in Swagger

1. Register or login via `/api/auth/login` endpoint
2. Copy the JWT token from the response
3. Click the **Authorize** button (🔓) at the top right
4. Enter the token (without "Bearer" prefix)
5. Click "Authorize" and "Close"
6. All subsequent requests will include the token automatically

## 🧩 Global Filters

### GlobalExceptionFilter

Catches all unhandled exceptions and returns consistent error responses:
- `UnauthorizedAccessException` → 401
- `KeyNotFoundException` → 404
- `InvalidOperationException` → 400
- `ArgumentException` → 400
- Other exceptions → 500

### GlobalResponseFilter

Wraps all successful responses in a standardized format with success status, message, and timestamp.

### GlobalTimeActionFilter

Logs the execution time of each API request for performance monitoring.

## 📦 NuGet Packages

- `Microsoft.EntityFrameworkCore`
- `Npgsql.EntityFrameworkCore.PostgreSQL`
- `Microsoft.AspNetCore.Authentication.JwtBearer`
- `BCrypt.Net-Next`
- `Swashbuckle.AspNetCore`
- `DotNetEnv` - For loading environment variables from .env file (Not configued yet)

## 📝 License

This project is developed as a part of training as the Capstone Project.

## 👥 Contributors

- Mahendhar

---

**Note**: Replace placeholders in configuration files with actual values before running the application.
