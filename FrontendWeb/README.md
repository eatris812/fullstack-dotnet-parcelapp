# 🌐 FrontendWeb

**FrontendWeb** — a web portal for managing shipments, lockers, and boxes based on ASP.NET Core. An interactive interface for communicating with the central Backend API with support for authentication and data management.

## 📋 Requirements

- **Platform:** .NET 8
- **Language:** C# 12
- **Type:** Razor Pages / ASP.NET Core MVC

## 🚀 Quick Start

### 1. Restore dependencies and run

```bash
dotnet restore
dotnet run
```

### 2. Open in browser

```
http://localhost:5000
```

## ⚙️ Configuration

**API Server:**
- Backend API address is configured in appsettings.json
- Default: http://localhost:5015/

**Authentication:**
- JWT tokens are passed in the header: Authorization: Bearer <token>
- Token is stored in cookies to maintain session

## 📁 Project Structure

- **Controllers/** — request handlers
  - ShipmentsController — shipment management
  - LockersController — locker management
  - BoxesController — box management
  - AccountController — authentication and profile

- **Models/** — ViewModels for data transfer
  - ShipmentViewModel
  - ShipmentStatsViewModel
  - ShipmentCombinedViewModel

- **Views/** — Razor views (CSHTML)

- **Middleware/** — request processing components
  - AuthorizationCheckMiddleware.cs — authorization check

## 🎯 Main Features

#### 📦 Shipment Management
- **View:** GET /Shipments/Index — list of all shipments with filtering
- **Search:** POST /Shipments/Search — search by ID
- **CRUD Operations:** Create, edit, delete shipments

#### 🔒 Locker and Box Management
- Full control over lockers and boxes
- View statistics and status

#### 🔐 Security
- JWT tokens for authentication
- Authorization check in Middleware

## 💡 Tips and Notes

**Changing API address:**
- If you need to change the address, edit httpClient.BaseAddress in the configuration

**Error handling:**
- Errors are handled in catch blocks and displayed via TempData

## 🤝 Contribution and License

Pull requests and issues are welcome!

## 📝 License

MIT License — free use for educational and development purposes

