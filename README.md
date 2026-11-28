# EventHub – Event Management System

[![Build Status](https://img.shields.io/badge/Build-Passing-brightgreen)]()
[![.NET](https://img.shields.io/badge/.NET-8.0%20LTS-purple)]()
[![React](https://img.shields.io/badge/React-18%20%2B%20Vite-blue)]()
[![Bootstrap](https://img.shields.io/badge/Bootstrap-5.3-indigo)]()
[![Database](https://img.shields.io/badge/Database-SQL%20Server%20LocalDB-red)]()
[![License](https://img.shields.io/badge/Project-Wipro%20COE%20Capstone-orange)]()

An enterprise-grade, full-stack **Event Management System** built for **XYZ Events Pvt Ltd** as an individual **Wipro COE .NET Full Stack Capstone project**.

EventHub streamlines event scheduling, ticket reservation with capacity constraints, automated waitlist promotion upon cancellations, role-based governance, and real-time operational reports.

---

## 🏢 Business Context & Problem Statement

**XYZ Events Pvt Ltd** is an event organizer hosting professional conferences, technical workshops, and community seminars. EventHub replaces manual registration spreadsheets with an automated platform that provides:

1. **Capacity & Duplicate Protection:** Guarantees no overbooking beyond venue limits and blocks duplicate registrations.
2. **Automated Waitlisting:** Enrolls participants on a waitlist when capacity is reached and promotes them automatically if an attendee cancels.
3. **Role-Based Workspaces:** Tailored dashboards for **Super Admin**, **Event Organisers**, and **Participants**.
4. **Actionable Analytics:** Attendee lists, capacity utilization rates, and attendance exports.

---

## 👥 User Roles & Permissions

| Role | Access Level | Key Capabilities |
| :--- | :--- | :--- |
| **Super Admin** | System Governance | Manages user accounts, assigns privileged roles, platform-wide audits, and high-level reports. |
| **Event Organiser** | Management | Creates, edits, publishes, and cancels events. Monitors attendee rosters and views booking reports. |
| **Participant** | Self-Service | Discovers published events, reserves tickets, receives ticket codes, joins waitlists, and manages bookings. |

> [!NOTE]
> Public self-registration assigns the **Participant** role only. Elevated roles (`Event Organiser` and `Super Admin`) can only be granted by an authenticated Super Admin.

---

## 🛠️ Technology Stack

| Layer | Technology | Details |
| :--- | :--- | :--- |
| **Backend API** | ASP.NET Core 8 Web API | C# with layered N-tier architecture |
| **Database** | SQL Server 2022 LocalDB | Relational database (instance: `(localdb)\MSSQLLocalDB`) |
| **ORM** | Entity Framework Core 8 | Code-First migrations with precision constraints |
| **Authentication** | ASP.NET Core Identity + JWT | Symmetric-key signed Bearer tokens with Role claims |
| **Testing** | xUnit + Moq | Unit tests for booking constraints and domain services |
| **Frontend SPA** | React + Vite (JavaScript) | Single Page Application with dynamic routing |
| **Styling** | Bootstrap 5 + Bootstrap Icons | Clean, responsive enterprise UI |
| **Version Control** | Git + GitHub | Conventional commit history and branch governance |
| **CI Automation** | GitHub Actions | Automated build, unit tests, and frontend validation pipeline |

---

## 📁 Project Folder Structure

```plaintext
EventHub/
│
├── .github/
│   └── workflows/
│       └── ci.yml                         # Automated build & test pipeline
│
├── docs/                                  # Capstone project documentation
│   └── screenshots/                       # Application screenshots
│
├── backend/
│   ├── EventHub.sln                       # Visual Studio Solution
│   │
│   ├── EventHub.API/                      # ASP.NET Core 8 Web API
│   │   ├── Controllers/                   # API Endpoints (Health, Auth, Events, Bookings)
│   │   │   └── HealthController.cs        # Backend health-check endpoint
│   │   ├── Models/                        # Domain entities
│   │   ├── DTOs/                          # Request & Response contracts
│   │   ├── Data/                          # DbContext & Database Initializer
│   │   ├── Services/                      # Business logic layer
│   │   ├── appsettings.json               # Development configuration template (no secrets)
│   │   ├── appsettings.Development.json
│   │   └── Program.cs                     # DI container, CORS, Swagger & middleware
│   │
│   └── EventHub.Tests/                    # xUnit Test Project
│       └── HealthCheckTests.cs            # Unit tests for API health validation
│
├── frontend/                              # React + Vite Single Page Application
│   ├── index.html
│   ├── package.json
│   ├── vite.config.js
│   └── src/
│       ├── App.jsx                        # EventHub Welcome Page & API Test interface
│       ├── main.jsx                       # Entry point mounting Bootstrap 5
│       └── index.css                      # Custom theme extensions
│
├── .gitignore                             # Ignores bin/, obj/, node_modules/, secrets, .env
├── .gitattributes                         # Normalized line endings
└── README.md                              # Project documentation
```

---

## 🚀 Getting Started

### Prerequisites

Ensure the following tools are installed:
- [.NET 8.0 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- [Node.js (v18+ or v20+ LTS)](https://nodejs.org/)
- [SQL Server 2022 LocalDB](https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb)
- [Git](https://git-scm.com/)

---

### Step 1: Run the Backend API

1. Open a terminal in the `backend/` folder:
   ```powershell
   cd backend
   dotnet restore
   dotnet run --project EventHub.API
   ```
2. The API will start and display local URLs:
   - **Swagger UI:** [http://localhost:5298/swagger](http://localhost:5298/swagger)
   - **Health Check API:** [http://localhost:5298/api/health](http://localhost:5298/api/health)

---

### Step 2: Run the Frontend Application

1. Open a new terminal in the `frontend/` folder:
   ```powershell
   cd frontend
   npm install
   npm run dev
   ```
2. Open your browser and navigate to:
   - **Frontend App:** [http://localhost:5173](http://localhost:5173)

---

### Step 3: Run the Unit Tests

Execute the xUnit test suite from the `backend/` directory:
```powershell
cd backend
dotnet test
```

---

## 🔒 Security & Secrets Management

To guarantee GitHub compliance and prevent credential leakage:
- **No hardcoded secrets:** Passwords, JWT keys, and database credentials are excluded from Git tracking.
- **User Secrets:** Local development uses [.NET Secret Manager](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets):
  ```powershell
  dotnet user-secrets init --project backend/EventHub.API
  ```
- **Safe .gitignore:** Excludes `bin/`, `obj/`, `node_modules/`, `*.suo`, `.env`, and `appsettings.Production.json`.

---

## 🗺️ Project Implementation Roadmap

- [x] **Phase 1: Project Setup & Repository Foundation** (Completed)
- [ ] **Phase 2: Database Modeling & Entity Framework Core**
- [ ] **Phase 3: Authentication, Security & Role-Based Authorization**
- [ ] **Phase 4: Event Management Module (Backend)**
- [ ] **Phase 5: Booking Engine & Waitlist Management (Backend)**
- [ ] **Phase 6: Notifications & Reporting Module (Backend)**
- [ ] **Phase 7: Backend Unit Testing with xUnit**
- [ ] **Phase 8: Frontend Foundation & Authentication UI**
- [ ] **Phase 9: Frontend Event & Booking Features**
- [ ] **Phase 10: Admin Dashboard & Reports UI**
- [ ] **Phase 11: CI/CD Pipeline & GitHub Polish**
- [ ] **Phase 12: Azure Cloud Deployment Readiness**
