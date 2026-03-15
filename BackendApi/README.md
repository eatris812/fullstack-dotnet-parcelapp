# 🔙 ZBox Backend API

**ZBox Backend API** — REST API for complete management of the parcel system, boxes, and shipments with JWT-based authentication and user role management.

## 📋 Requirements

- **.NET 8 SDK** — Download from [dotnet.microsoft.com](https://dotnet.microsoft.com)
- **C# 12**

## ✨ Main Features

- ✅ User registration and authentication (roles: User, Admin)
- 📦 CRUD operations for Boxes, Lockers, Shipments
- 🔐 JWT Bearer authentication
- 📊 Swagger/OpenAPI documentation
- 💾 SQLite database
- 🗂️ Dapper ORM for data access

## 🛠️ Technology Stack

- .NET 8, C# 12
- **Dapper** — lightweight ORM for database
- **AutoMapper** — object mapping
- **Microsoft.Data.Sqlite** — SQLite driver
- **JWT Bearer Authentication** — secure authentication
- **Swagger/OpenAPI** — interactive API documentation

## 🚀 Quick Start

### 1. Restore dependencies and build the project

```bash
dotnet restore
dotnet build
```

### 2. Run the Backend API

```bash
dotnet run --project BackendApi
```

The API will start on the default port. Swagger documentation will be available in your browser.

## ⚙️ Configuration

**JWT parameters** in appsettings.json:
- Key — secret signing key
- Issuer — token issuer
- Audience — token audience

**Database:**
- SQLite is used by default
- Database file: zboxdb.sqlite — created automatically on first run

## 🔐 Authentication and Authorization

**User Roles:**
- User (0) — regular user
- Admin (1) — system administrator

**Token Lifetime:** 15 minutes

**⚠️ Important:** For production use bcrypt/Argon2 for password hashing instead of SHA256!

## 📝 Example API Requests

### Register a new user

```bash
curl -X POST http://localhost:5015/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@example.com","password":"P@ssw0rd!","role":1}'
```

### Login to the system

```bash
curl -X POST http://localhost:5015/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@example.com","password":"P@ssw0rd!"}'
```

### Get list of boxes (with authentication)

```bash
curl http://localhost:5015/api/boxes \
  -H "Authorization: Bearer <TOKEN>"
```

## 🎯 Main Endpoints

| Method | Endpoint | Description | Role |
|--------|----------|-------------|------|
| POST | /api/auth/register | Register new user | — |
| POST | /api/auth/login | Login and get JWT token | — |
| GET | /api/boxes | Get all boxes | User, Admin |
| POST | /api/boxes | Create new box | Admin |
| GET | /api/lockers | Get all lockers | User, Admin |
| POST | /api/lockers | Create new locker | Admin |
| GET | /api/shipments | Get all shipments | User, Admin |
| POST | /api/shipments | Create new shipment | Admin |
| POST | /api/shipments/pickup/{id} | Pickup shipment | Admin |


## 📝 License

MIT License — free use for educational and development purposes

