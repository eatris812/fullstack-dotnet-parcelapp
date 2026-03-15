# 📦 ZBox System

**ZBox System** is a comprehensive parcel locker management platform consisting of a **REST API**, a **web interface**, and a **desktop administration client**. Manage shipments, lockers, boxes, and users from one unified system.

The system allows managing:

- **Parcel lockers** (Boxes) — physical locker machines
- **Individual locker cells** (Lockers) — compartments inside boxes
- **Shipments** — parcels stored in lockers
- **Users and authentication** — secure access control

All clients communicate with a central **Backend API**.

## 🏗️ Architecture

```
┌─────────────────────┐
│  Desktop Client     │
│      (WPF)          │
└──────────┬──────────┘
           │ HTTP
           ▼
┌─────────────────────┐
│   Backend API       │
│    (.NET 8)         │
└──────────┬──────────┘
           ▲
           │ HTTP
           |
┌─────────────────────┐
│  Web Frontend       │
│   (ASP.NET)         │
└─────────────────────┘
```

The **Backend API** serves as the central service hub. Both the **Web Frontend** and **Desktop Client** communicate with it via HTTP requests.

## 📁 Repository Structure

```
ZBoxSystem/
├── BackendApi/
│   ├── BackendApi.sln
│   ├── Controllers/         # API endpoints
│   ├── Models/              # Data models
│   ├── Data/                # Database repositories
│   └── README.md            # Backend documentation
│
├── FrontendWeb/
│   ├── FrontendWeb.sln
│   ├── Controllers/         # Web controllers
│   ├── Views/               # Razor pages
│   └── README.md            # Web frontend documentation
│
├── DesktopWPF/
│   ├── DesktopWPF.sln
│   ├── Views/               # XAML views
│   └── README.md            # Desktop client documentation
│
└── README.md                # Main documentation
```

Each component has its own documentation inside its folder.

---

## 🔙 Backend API

REST API responsible for the core system logic and data management.

**Features:**
- User registration and authentication
- JWT-based authorization
- Management of boxes, lockers, and shipments
- Shipment pickup operations
- Persistent data storage

**Technologies:**
- .NET 8
- Dapper ORM
- SQLite Database
- JWT Authentication
- Swagger / OpenAPI

**Location:** `/BackendApi`

**Documentation:** `BackendApi/README.md`

---

## 🌐 Web Frontend

A web interface for interacting with the system through a browser.

**Features:**
- Shipment listing and search
- Shipment management
- Locker and box management
- User authentication

**Technologies:**
- ASP.NET Core
- Razor Pages / MVC
- HttpClient for API communication

**Location:** `/FrontendWeb`

**Documentation:** `FrontendWeb/README.md`

---

## 💻 Desktop Client

A Windows desktop application for system administration and management.

**Features:**
- Locker management
- Shipment management
- Box management
- User-friendly interface

**Technologies:**
- WPF (Windows Presentation Foundation)
- .NET 8
- XAML

**Location:** `/DesktopWPF`

**Documentation:** `DesktopWPF/README.md`

---

## 🚀 Quick Start

### 1. Run Backend API

```bash
cd BackendApi
dotnet run
```

The API will start on `http://localhost:5015` with Swagger documentation available.

### 2. Run Web Frontend

```bash
cd FrontendWeb
dotnet run
```

Open in your browser: `http://localhost:5000`

### 3. Run Desktop Client

```bash
cd DesktopWPF
dotnet run
```

---

## 🔐 Authentication

The system uses **JWT tokens** for secure communication.

**Workflow:**
1. Client logs in via the API
2. API returns a JWT token
3. Client includes token with each subsequent request

**Authorization Header:**
```
Authorization: Bearer <token>
```

---

## 💾 Database

The backend uses **SQLite** for data persistence.

The database file is created automatically on the first run:
```
zboxdb.sqlite
```

---

## 📊 Core Entities

| Entity   | Description                         |
|----------|-------------------------------------|
| **Box**  | Physical parcel locker machine      |
| **Locker** | Individual compartment inside a box |
| **Shipment** | Parcel stored in a locker     |
| **User** | System user with authentication     |

---

## 📋 Requirements

- **.NET 8 SDK** — Download from [dotnet.microsoft.com](https://dotnet.microsoft.com)
- **Windows** — Required for WPF client

**Check installed version:**
```bash
dotnet --version
```

---

## 📝 License

MIT License — free use for educational and development purposes

---

**Ready to manage your parcel system! 📦**

