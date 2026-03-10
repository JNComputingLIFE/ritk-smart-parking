RITK Smart Parking System

> Developed by **Team BinaryHive** 

A full-stack smart parking management system built with **ASP.NET MVC (.NET 10)** and **Vue.js**.

---

## Prerequisites

Make sure you have the following installed before cloning:

| Tool | Version | Download |
|------|---------|----------|
| .NET SDK | 10.0 | https://dotnet.microsoft.com/download/dotnet/8.0 |
| Node.js | 20.x LTS | https://nodejs.org |
| npm | 10.x+ | comes with Node |
| Git | 2.44+ | https://git-scm.com |

> **IDE:** JetBrains Rider (recommended) or Visual Studio 2022

---

## Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/your-username/ritk-smart-parking.git
cd ritk-smart-parking
```






### 2. Frontend Setup (Vue 3)

From the project root:

```
cd frontend
npm install
```

### 3. Build using 
```
dotnet clean
dotnet build
```
See if there are errors. If so, build whole solution with Jetbrains Rider's toolbar (looks like a hammer).









---

## Project Structure

```
SmartParking.API/
├── Controllers/        # API endpoints
├── DTOs/               # DTOs (data transfer objects)
├── Program.cs
├── appsettings.json
└── Properties/

SmartParking.Core/
├── Models/             # Domain models
├── Services/           # Business logic (domain services)
├── RequestValidators/         # Optional: business rule validators
└── SmartParking.Core.csproj

SmartParking.Infrastructure/
├── Repositories/       # Data access implementations
├── EF/                 # DbContext, migrations
└── SmartParking.Infrastructure.csproj

SmartParking.Tests/
├── CoreTests/
├── InfrastructureTests/
├── APITests/
└── SmartParking.Tests.csproj
```
---
## Architecture

```
Frontend (Vue.js SPA)
        │
        ▼
API Layer (Controllers & DTOs)
        │
        ▼
Core Layer (Domain Models & Services)
        │
        ▼
Infrastructure Layer (Repositories, DB)

```

- Frontend and API are needed to launch app: so frontend never calls Core and Infra (business logic).
- API calls Core services and maps DTOs
- Core calls Infrastructure repositories and db, has domain model
- Tests depend on layers to ensure expected functionality
---

---

## Running Tests

```bash
# .NET tests
dotnet test

# Frontend tests
cd frontend
npm run test
```

---

## Branching

| Branch | Purpose |
|--------|---------|
| `main` | Production only — do not commit directly |
| `dev` | Integration branch — merge features here |
| `feature/1.4.x.x-name` | Feature work tied to WBS |
| `fix/short-desc` | Bug fixes |

Always branch off `dev`, never `main`.
