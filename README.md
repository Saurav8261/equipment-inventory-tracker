# Equipment Inventory Tracker

A simple full-stack CRUD app: ASP.NET Core Web API (controller-based) + React frontend.

## Project structure
```
EquipmentTracker/
├── backend/
│   ├── Controllers/
│   │   └── EquipmentController.cs   # API endpoints
│   ├── Services/
│   │   ├── IEquipmentService.cs     # Service interface (for DI)
│   │   └── EquipmentService.cs      # In-memory data logic
│   ├── Models/
│   │   └── Equipment.cs             # Data model
│   ├── Program.cs                   # App startup, DI registration
│   └── backend.csproj
└── frontend/
    ├── src/
    │   ├── App.jsx                  # Main UI + API calls
    │   └── main.jsx                 # React entry point
    ├── index.html
    └── package.json
```

## Why this structure (controller-based ASP.NET Core)
- **Controllers** handle HTTP requests/responses only.
- **Services** (`IEquipmentService` / `EquipmentService`) hold the actual business logic, injected into the controller via **Dependency Injection** — this is the standard pattern in real ASP.NET Core apps and worth understanding for interviews.
- Data is stored in-memory for now (no database setup needed) — swap in Entity Framework Core + SQL later if you want to extend this.

## Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org/) (v18+) and npm

## Running the backend

```bash
cd EquipmentTracker/backend
dotnet restore
dotnet run
```

## Running the frontend

```bash
cd EquipmentTracker/frontend
npm install
npm run dev
```

Visit `http://localhost:5173`.

## API Endpoints

| Method | Route                | Description              |
|--------|-----------------------|---------------------------|
| GET    | /api/equipment        | Get all equipment         |
| GET    | /api/equipment/{id}   | Get one equipment by id   |
| POST   | /api/equipment        | Add new equipment         |
| PUT    | /api/equipment/{id}   | Update equipment status   |
| DELETE | /api/equipment/{id}   | Delete equipment          |
