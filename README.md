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

Note the URL it starts on (printed in the console, usually something like `http://localhost:5000` or `http://localhost:5231` — .NET picks a random port per project unless you configure `launchSettings.json`). Visit `http://localhost:<port>/swagger` to see and test all endpoints interactively.

**Update `frontend/src/App.jsx`** — set `API_URL` to match your actual backend port.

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

## Talking points for interviews
- **Dependency Injection**: `EquipmentController` doesn't create its own data logic — it receives `IEquipmentService` through its constructor, registered in `Program.cs`. This makes the code testable (you could mock `IEquipmentService` in unit tests) and swappable (replace in-memory storage with a real database later without touching the controller).
- **Separation of concerns**: Controllers = HTTP layer, Services = business logic, Models = data shape.
- **RESTful design**: standard verbs (GET/POST/PUT/DELETE) mapped to clear resource routes.
- **CORS**: had to explicitly allow the React dev server's origin to call the API — a real gotcha you'll hit in any separate frontend/backend setup.

## Next steps (optional, if you have more time)
- Swap in-memory list for a real database using Entity Framework Core + SQLite.
- Add basic input validation (e.g., reject empty equipment names).
- Add a "loading" spinner and better error UI on the frontend.
