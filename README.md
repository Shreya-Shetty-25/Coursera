# User Management API (.NET)

This project is a .NET Web API for user management with CRUD operations, validation, and middleware.

## Rubric Coverage

- **GitHub repository created**: [https://github.com/Shreya-Shetty-25/Coursera](https://github.com/Shreya-Shetty-25/Coursera)
- **CRUD endpoints**:
  - `GET /api/users`
  - `GET /api/users/{id}`
  - `POST /api/users`
  - `PUT /api/users/{id}`
  - `DELETE /api/users/{id}`
- **Debugging with Copilot**:
  - Used Copilot chat suggestions to resolve request pipeline and endpoint issues.
  - Used Copilot guidance to fix model validation and duplicate email checks.
- **Validation**:
  - Data annotations: required name/email, email format, age range.
  - Duplicate email protection for create and update.
- **Middleware**:
  - Request logging middleware.
  - API key authentication middleware (`X-Api-Key` header).

## Project Structure

- `src/UserManagementApi/Program.cs` - App startup and middleware pipeline
- `src/UserManagementApi/Controllers/UsersController.cs` - CRUD endpoints
- `src/UserManagementApi/Models/User.cs` - User model + validation rules
- `src/UserManagementApi/Data/UserStore.cs` - In-memory data storage
- `src/UserManagementApi/Middleware/RequestLoggingMiddleware.cs` - Logging middleware
- `src/UserManagementApi/Middleware/ApiKeyAuthMiddleware.cs` - API key authentication middleware

## Run Locally

1. Install .NET 8 SDK.
2. From `src/UserManagementApi`, run:

```bash
dotnet restore
dotnet run
```

3. Include this header in API requests:

- `X-Api-Key: coursera-demo-api-key`

## Sample Request (Create User)

```http
POST /api/users
X-Api-Key: coursera-demo-api-key
Content-Type: application/json

{
  "name": "Charlie Brown",
  "email": "charlie@example.com",
  "age": 28
}
```

## Push to GitHub

```bash
git init
git add .
git commit -m "Initial commit"
git branch -M main
git remote add origin https://github.com/Shreya-Shetty-25/Coursera.git
git push -u origin main
```
