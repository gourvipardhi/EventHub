# EventHub – Event Management System: Capstone Development Plan

EventHub is an enterprise-grade Event Management System designed for **XYZ Events Pvt Ltd**, built as an individual Wipro COE .NET Full Stack Capstone project. It facilitates end-to-end event planning, publishing, capacity-constrained ticket booking, waitlist handling, role-based dashboards, and automated reporting.

---

## 1. Required Software and Tools

Before beginning development, the following tools should be installed on your Windows development environment:

| Tool | Recommended Version | Purpose |
| :--- | :--- | :--- |
| **.NET SDK** | .NET 8.0 SDK (LTS) | C# compiler and runtime for ASP.NET Core Web API |
| **Node.js & npm** | Node.js v18+ or v20+ (LTS) | Runtime and package manager for React + Vite |
| **Database** | SQL Server 2022 Developer / Express or LocalDB | Relational database engine |
| **Database GUI** | SQL Server Management Studio (SSMS) or Azure Data Studio | Inspecting tables, queries, and migrations |
| **IDE / Code Editor** | Visual Studio 2022 (Community) OR VS Code with C# Dev Kit | Primary development environment |
| **Version Control** | Git | Local version control and GitHub synchronization |
| **API Testing** | Swagger UI (built-in) or Postman / Thunder Client | Manual API testing and endpoint validation |

---

## 2. Project Folder Structure

A clean, production-ready directory layout separating the backend API, frontend single-page application (SPA), unit tests, CI workflows, and documentation:

```plaintext
EventHub/
│
├── .github/
│   └── workflows/
│       └── ci.yml                         # Automated build & test pipeline
│
├── docs/                                  # Capstone project documentation
│   ├── architecture.md                    # System architecture & design choices
│   ├── database-schema.md                 # ER diagrams & table specifications
│   ├── api-documentation.md               # Endpoints, payloads, and responses
│   └── azure-deployment-guide.md          # Step-by-step Azure App Service & SQL guide
│
├── backend/
│   ├── EventHub.sln                       # Visual Studio Solution file
│   │
│   ├── EventHub.API/                      # ASP.NET Core 8 Web API Project
│   │   ├── Controllers/                   # API Endpoints (Auth, Events, Bookings, Reports)
│   │   │   ├── AuthController.cs
│   │   │   ├── EventsController.cs
│   │   │   ├── BookingsController.cs
│   │   │   ├── ReportsController.cs
│   │   │   └── UsersController.cs
│   │   │
│   │   ├── Data/                          # Database context and seeders
│   │   │   ├── EventHubDbContext.cs
│   │   │   └── DbInitializer.cs           # Seeds Roles & default Admin/Organizer accounts
│   │   │
│   │   ├── Models/                        # Domain entities
│   │   │   ├── ApplicationUser.cs         # Extends IdentityUser (FullName, Role)
│   │   │   ├── Event.cs                   # Title, Description, Date, Venue, Capacity, Status
│   │   │   ├── Booking.cs                 # User, Event, TicketCode, Status
│   │   │   └── WaitlistEntry.cs           # Queue for fully booked events
│   │   │
│   │   ├── DTOs/                          # Data Transfer Objects (Request/Response contracts)
│   │   │   ├── Auth/                      # LoginDto, RegisterDto, AuthResponseDto, ResetPasswordDto
│   │   │   ├── Events/                    # CreateEventDto, UpdateEventDto, EventResponseDto
│   │   │   ├── Bookings/                  # CreateBookingDto, BookingResponseDto
│   │   │   └── Reports/                   # DashboardStatsDto, EventReportDto
│   │   │
│   │   ├── Services/                      # Business logic layer
│   │   │   ├── Interfaces/                # IAuthService, IEventService, IBookingService, IReportService
│   │   │   └── Implementations/           # AuthService, EventService, BookingService, ReportService
│   │   │
│   │   ├── Middleware/                    # Global Exception Handler, Logging Middleware
│   │   ├── Migrations/                    # EF Core Entity Framework Migrations
│   │   ├── appsettings.json               # Development configuration (no production secrets)
│   │   ├── appsettings.Development.json
│   │   └── Program.cs                     # DI container, Identity, JWT, CORS, Swagger setup
│   │
│   └── EventHub.Tests/                    # xUnit Test Project
│       ├── Services/                      # Unit tests for core business rules
│       │   ├── BookingServiceTests.cs     # Capacity validation, duplicate prevention, waitlist
│       │   ├── EventServiceTests.cs       # Event lifecycle & filters
│       │   └── AuthServiceTests.cs        # Credential checks & role claims
│       └── TestHelpers/                   # Mock repositories and in-memory DbContext
│
├── frontend/                              # React 18 + Vite SPA
│   ├── index.html
│   ├── package.json
│   ├── vite.config.js
│   ├── public/
│   └── src/
│       ├── api/                           # Axios instance with JWT interceptor
│       │   ├── axiosClient.js
│       │   ├── authApi.js
│       │   ├── eventsApi.js
│       │   ├── bookingsApi.js
│       │   └── reportsApi.js
│       │
│       ├── assets/                        # Brand images, icons, illustrations
│       │
│       ├── components/                    # Reusable UI components
│       │   ├── common/                    # Navbar, Footer, Loader, AlertMessage, ConfirmModal
│       │   ├── events/                    # EventCard, EventFilter, EventForm
│       │   └── bookings/                  # BookingModal, TicketBadge, WaitlistPrompt
│       │
│       ├── context/                       # React Context for state
│       │   └── AuthContext.jsx            # Current user state, login, logout, token persistence
│       │
│       ├── pages/                         # Page Views
│       │   ├── Home.jsx                   # Public landing page with featured upcoming events
│       │   ├── Login.jsx                  # User login
│       │   ├── Register.jsx               # User registration
│       │   ├── Profile.jsx                # Profile view & password reset
│       │   ├── EventsList.jsx             # Search, category filter, pagination
│       │   ├── EventDetails.jsx           # Detail view with booking/waitlist button
│       │   ├── MyBookings.jsx             # Participant booking history & cancellation
│       │   ├── organizer/                 # Organizer workspace
│       │   │   ├── OrganizerDashboard.jsx # Event overview & status
│       │   │   ├── CreateEditEvent.jsx    # Form to create/update events
│       │   │   └── EventAttendees.jsx     # Attendee list and status
│       │   └── admin/                     # Super Admin workspace
│       │       ├── AdminDashboard.jsx     # High-level statistics & charts
│       │       ├── UserManagement.jsx     # Manage users & assign roles
│       │       └── AllEvents.jsx          # Audit and override event statuses
│       │
│       ├── routes/                        # Protected routes & role-based route guards
│       │   └── ProtectedRoute.jsx
│       │
│       ├── App.jsx                        # Routing configuration
│       └── main.jsx                       # Entry point mounting Bootstrap 5
│
├── .gitignore                             # Ignores bin/, obj/, node_modules/, secrets
└── README.md                              # Comprehensive capstone project documentation
```

---

## 3. Project Phases & Detailed Deliverables

The project is structured into **12 incremental, verified phases**. Each phase builds strictly on the previous phase.

### Phase 1: Project Setup & Repository Foundation
* **What we will do:**
  1. Initialize Git repository with standard `.gitignore` (ignoring `.vs`, `bin`, `obj`, `node_modules`, `appsettings.Production.json`).
  2. Create standard folder structure (`backend/`, `frontend/`, `docs/`).
  3. Scaffold ASP.NET Core 8 Web API solution (`EventHub.sln`, `EventHub.API`).
  4. Scaffold React + Vite frontend (`frontend/`).
  5. Install and configure Bootstrap 5 and Bootstrap Icons in the frontend.
  6. Establish basic README.md with project overview and tech stack.
* **How we will test:**
  - Build `EventHub.API` using `dotnet build` to confirm clean compilation with 0 errors.
  - Run `npm install` and `npm run build` in `frontend` to verify client-side tooling.
  - Verify `.gitignore` prevents build artifacts and temporary files from being tracked.

---

### Phase 2: Database Modeling & Entity Framework Core
* **What we will do:**
  1. Install EF Core packages (`Microsoft.EntityFrameworkCore.SqlServer`, `Tools`, `Design`).
  2. Create domain entities:
     - `ApplicationUser` (inherits `IdentityUser` with `FullName`, `CreatedAt`).
     - `Event` (Title, Description, Category, StartDateTime, EndDateTime, Location, Venue, MaxCapacity, AvailableSeats, Status, OrganizerId).
     - `Booking` (UserId, EventId, BookingDate, Status [Confirmed, Cancelled, Waitlisted], TicketCode).
     - `WaitlistEntry` (EventId, UserId, RequestDate, PriorityPosition).
  3. Configure `EventHubDbContext` with entity relationships and precision constraints.
  4. Generate and apply initial EF Core migration (`InitialCreate`).
  5. Implement `DbInitializer` to seed default roles (`SuperAdmin`, `Organizer`, `Participant`) and default demo users.
* **How we will test:**
  - Execute `dotnet ef database update` to ensure tables and foreign keys are created without errors in SQL Server.
  - Query SQL Server via SSMS or SQL script to verify the seeded roles and users exist.

---

### Phase 3: Authentication & Role-Based Authorization (JWT)
* **What we will do:**
  1. Configure ASP.NET Core Identity in `Program.cs` with secure password policies.
  2. Configure JWT Bearer Authentication (`JwtBearerDefaults`) and symmetric security key signing.
  3. Create Auth DTOs (`RegisterDto`, `LoginDto`, `AuthResponseDto`, `ResetPasswordDto`).
  4. Implement `IAuthService` and `AuthService` handling registration, password hashing, claims generation, and token issuing.
  5. Build `AuthController` with endpoints:
     - `POST /api/auth/register` (Registers as Participant or Organizer)
     - `POST /api/auth/login` (Returns JWT token and user role)
     - `GET /api/auth/profile` (Protected endpoint returning current user info)
     - `POST /api/auth/reset-password` (Allows authenticated password changes)
  6. Enable Swagger JWT authorization header (`Bearer <token>`) for interactive API testing.
* **How we will test:**
  - Test registration of a new user in Swagger; verify password is encrypted in `AspNetUsers`.
  - Test login with valid credentials; inspect returned JWT on [jwt.io](https://jwt.io) to verify claims (`sub`, `email`, `role`).
  - Test unauthorized requests to protected endpoints (expect `401 Unauthorized`).
  - Test role authorization with invalid role (expect `403 Forbidden`).

---

### Phase 4: Event Management Module (Backend)
* **What we will do:**
  1. Define Event DTOs (`CreateEventDto`, `UpdateEventDto`, `EventResponseDto`, `EventQueryParameters`).
  2. Implement `IEventService` and `EventService` with full business logic:
     - Create event (organizer-only, status default to Draft or Published).
     - Update event details (title, dates, location, capacity).
     - Cancel event (triggers notifications/status update).
     - Publish event (makes it visible to participants).
     - Filter events by category, date range, location, and search text.
  3. Create `EventsController` with role-based policies:
     - `GET /api/events` (Public/Participant: active published events with search/filter)
     - `GET /api/events/{id}` (Event details)
     - `POST /api/events` (Organizer/Admin only)
     - `PUT /api/events/{id}` (Organizer of this event or Admin)
     - `PATCH /api/events/{id}/status` (Change status: Publish / Cancel)
     - `GET /api/events/my-organized` (Organizer's own events)
* **How we will test:**
  - Create events as an Organizer; verify validation (e.g. EndDate must be after StartDate, capacity > 0).
  - Attempt event modification by a different user; verify authorization prevents it.
  - Test search and category filtering with sample queries.

---

### Phase 5: Booking Engine & Waitlist Management (Backend)
* **What we will do:**
  1. Create Booking DTOs (`CreateBookingDto`, `BookingResponseDto`).
  2. Implement `IBookingService` and `BookingService` with transactional integrity:
     - **Capacity Check:** Decrement `AvailableSeats` safely upon confirmed booking.
     - **Duplicate Booking Prevention:** Reject booking if user already has an active booking for the same event.
     - **Waitlist Logic:** If `AvailableSeats == 0`, offer automatic enrollment into `WaitlistEntry`.
     - **Cancellation Workflow:** When a participant cancels a confirmed ticket, check waitlist; if waitlist entry exists, promote the first waitlist entry to `Confirmed` and notify user; otherwise increment `AvailableSeats`.
     - Generate unique alphanumeric ticket code (e.g. `EH-2026-XXXX`).
  3. Create `BookingsController`:
     - `POST /api/bookings` (Book event or join waitlist)
     - `GET /api/bookings/my-bookings` (Current participant's bookings)
     - `PATCH /api/bookings/{id}/cancel` (Cancel booking)
     - `GET /api/bookings/event/{eventId}` (Organizer view of attendees)
* **How we will test:**
  - Create an event with capacity = 2.
  - Book ticket for User A (Confirmed, seats remaining = 1).
  - Attempt duplicate booking for User A (expect validation error).
  - Book ticket for User B (Confirmed, seats remaining = 0).
  - Attempt booking for User C (placed on Waitlist).
  - Cancel User A's booking; verify User C is promoted to Confirmed and seats remaining stays 0.

---

### Phase 6: Notifications & Reporting Module (Backend)
* **What we will do:**
  1. Implement Notification and Activity tracking:
     - Log notifications for ticket confirmation, cancellation, and waitlist promotion.
  2. Implement `IReportService` and `ReportsController`:
     - `GET /api/reports/dashboard`: Summary statistics (Total Events, Active Bookings, Total Attendees, Popular Categories).
     - `GET /api/reports/event/{id}`: Detailed attendance and occupancy percentage per event.
     - `GET /api/reports/organizer`: Summary metrics for specific organizer.
     - `GET /api/reports/export/attendees/{eventId}`: Generate CSV export data for attendees.
* **How we will test:**
  - Query dashboard reports endpoint; verify calculated totals match database rows.
  - Check attendance rates and category distribution responses.

---

### Phase 7: Backend Unit Testing with xUnit
* **What we will do:**
  1. Set up `EventHub.Tests` project using `xUnit` and `Moq`.
  2. Write isolated unit tests for critical business rules:
     - `BookingService`: Valid bookings, capacity limits, duplicate booking prevention, waitlist promotion on cancellation.
     - `EventService`: Date validations (start date > now, end date > start date), capacity updates.
     - `AuthService`: Role assignment validation, invalid credentials handling.
* **How we will test:**
  - Run `dotnet test` from the terminal or Visual Studio Test Explorer; verify 100% test pass rate.

---

### Phase 8: Frontend Foundation & Authentication UI (React + Bootstrap 5)
* **What we will do:**
  1. Configure Axios client (`axiosClient.js`) with request interceptors to inject JWT token and response interceptors to handle `401 Unauthorized`.
  2. Implement `AuthContext.jsx` for persistent login state in `localStorage`.
  3. Build responsive Bootstrap 5 layout:
     - Modern navigation bar (`Navbar.jsx`) with dynamic links based on user role (Guest, Participant, Organizer, Admin).
     - Informative footer (`Footer.jsx`) and notification banners.
  4. Create views:
     - `Login.jsx` (form validation, error alerts, redirect to intended page).
     - `Register.jsx` (role selection: Participant / Organizer, password confirmation).
     - `Profile.jsx` (view profile details, update password).
  5. Implement `ProtectedRoute.jsx` for client-side route guard enforcing required roles.
* **How we will test:**
  - Register a new account via the UI; verify redirection and automatic login.
  - Log in with wrong credentials; verify clean error toast/alert.
  - Inspect browser storage; verify JWT token presence and expiry handling.
  - Attempt to navigate to `/organizer/dashboard` as a Participant; verify redirect to unauthorized warning.

---

### Phase 9: Frontend Event Browsing & Booking Experience (Participant & Organizer)
* **What we will do:**
  1. Build Public/Participant Views:
     - `Home.jsx`: Hero banner, quick stats, featured upcoming events.
     - `EventsList.jsx`: Search input, category pill filter, date range filter, responsive Bootstrap grid of `EventCard` components.
     - `EventDetails.jsx`: Event venue, date/time, organizer info, live available seat counter.
     - `BookingModal.jsx`: Booking confirmation dialog with instant seat reservation or Waitlist enrollment prompt.
     - `MyBookings.jsx`: List of booked tickets with ticket codes, status badge (Confirmed / Waitlisted / Cancelled), and "Cancel Booking" action.
  2. Build Organizer Views:
     - `OrganizerDashboard.jsx`: List of organizer's created events with status badges.
     - `CreateEditEvent.jsx`: Clean Bootstrap form with validation for Title, Description, Date/Time, Venue, Category, and Capacity.
     - `EventAttendees.jsx`: Tabular view of all registered participants with search and filter.
* **How we will test:**
  - Create an event as Organizer; verify it immediately appears on the event exploration page.
  - Log in as Participant, book the event, verify ticket code appears in `MyBookings`.
  - Cancel ticket from `MyBookings`; verify seat count restores on event page.

---

### Phase 10: Super Admin Workspace & Reporting Dashboard UI
* **What we will do:**
  1. Build Super Admin Views:
     - `AdminDashboard.jsx`: Metrics cards (Total Users, Total Events, Total Bookings, Capacity Utilization rate).
     - `UserManagement.jsx`: Table of all users, role badges, capability to activate/deactivate or change roles.
     - `AllEvents.jsx`: Administrative overview of all events with emergency cancel or republish capabilities.
  2. Build Visual Analytics:
     - Category breakdown and booking trends using lightweight CSS charts or Chart.js.
     - CSV export button to download attendee records.
* **How we will test:**
  - Log in as Super Admin (`admin@eventhub.com`).
  - View system stats and verify numbers reflect database state.
  - Test role update for a test user and verify changed permissions on next login.

---

### Phase 11: CI/CD Pipeline & GitHub Repository Preparation
* **What we will do:**
  1. Configure GitHub Actions workflow (`.github/workflows/ci.yml`):
     - Check out code.
     - Setup .NET 8, restore dependencies, build solution, and run xUnit test suite.
     - Setup Node.js, install frontend dependencies, and run `npm run build`.
  2. Audit all code files to ensure:
     - Zero hardcoded connection strings or JWT secrets.
     - `.gitignore` strictly excludes local settings with real secrets.
  3. Create comprehensive, capstone-quality `README.md`:
     - Project overview, problem statement, XYZ Events Pvt Ltd use case.
     - Architecture diagram (Mermaid).
     - Tech stack badges.
     - Step-by-step local setup instructions for Backend & Frontend.
     - Default credentials table for testing (Admin, Organizer, Participant).
     - Screenshots placeholder and API endpoint index.
  4. Create clean, structured Git commit history following conventional commits (`feat:`, `fix:`, `docs:`, `test:`).
* **How we will test:**
  - Test GitHub Actions locally or via git push to ensure the CI build passes with green checks.
  - Review repository file tree to confirm no sensitive files (`.env`, `*.suo`, `appsettings.Production.json`) are committed.

---

### Phase 12: Azure Cloud Deployment Readiness & Documentation
* **What we will do:**
  1. Prepare `EventHub.API` for Azure App Service:
     - Environment variable overrides for SQL connection strings (`ConnectionStrings__DefaultConnection`) and JWT secret keys.
     - CORS settings for production frontend domain.
  2. Database migration strategy for Azure SQL:
     - Generate idempotent EF Core SQL migration script (`dotnet ef migrations script -i -o publish/migrate.sql`).
  3. Author comprehensive `docs/azure-deployment-guide.md`:
     - Step-by-step guide for deploying Azure SQL Database (free/serverless tier).
     - Step-by-step guide for deploying API to Azure App Service (F1 Free tier / B1).
     - Step-by-step guide for deploying React frontend to Azure Static Web Apps.
     - Cost management recommendations to ensure zero unauthorized spending.
* **How we will test:**
  - Verify that the API builds with `dotnet publish -c Release` without errors.
  - Verify that the migration script compiles cleanly and is ready for execution against Azure SQL.

---

## 4. Proposed Changes & Execution Order

We will proceed strictly one phase at a time. The first step will be Phase 1.

| Phase | Description | Key Deliverables | Verification Gateway |
| :---: | :--- | :--- | :--- |
| **Phase 1** | Repository Foundation & Scaffolding | Git setup, .gitignore, .NET 8 API solution, React Vite frontend, Bootstrap 5 | `dotnet build` succeeds (0 errors), `npm run build` succeeds |
| **Phase 2** | Database & EF Core Modeling | Entities, DbContext, Migrations, Seed data for roles & admin | `dotnet ef database update` succeeds, tables populated |
| **Phase 3** | Authentication & JWT Security | Identity, JWT token generation, Register/Login/Profile APIs, Swagger auth | Valid JWT returned, Swagger bearer auth verified |
| **Phase 4** | Event Management Backend | Event CRUD, filtering, publishing, status control | Event API endpoints tested via Swagger |
| **Phase 5** | Booking & Waitlist Engine | Concurrency-safe booking, duplicate checks, waitlist promotion | Booking and cancellation scenarios verified |
| **Phase 6** | Reports & Notifications Backend | Dashboard stats, attendance metrics, CSV export endpoint | Stats and reporting endpoints verified |
| **Phase 7** | Unit Testing (xUnit) | Test suite for booking rules, waitlist, event rules | `dotnet test` executes with 100% pass rate |
| **Phase 8** | Frontend Foundation & Auth UI | React layout, Bootstrap 5, AuthContext, Login/Register pages | Successful login and role-based route guard |
| **Phase 9** | Event & Booking Frontend | Event list/search, Event Details, Booking modal, My Bookings, Organizer tools | Complete participant booking flow verified |
| **Phase 10** | Admin & Reporting UI | Admin dashboard, user management, metrics cards, reports | Admin actions and metrics verified |
| **Phase 11** | GitHub CI & Repository Polish | GitHub Actions workflow, polished README.md, clean commit tree | CI workflow runs green, no secrets committed |
| **Phase 12** | Azure Deployment Readiness | Release publish bundle, migration scripts, Azure deployment guide | Release builds succeed, deployment guide complete |

---

## 5. User Review Required

> [!IMPORTANT]
> **Database Preference**: We will configure the backend to use Microsoft SQL Server (`Server=(localdb)\\mssqllocaldb;Database=EventHubDb;Trusted_Connection=True;MultipleActiveResultSets=true` for local development or SQL Server Express). This is 100% compatible with Azure SQL when deploying.
>
> **Demo Accounts Seeded**:
> - **Super Admin:** `admin@eventhub.com` / `Admin@123`
> - **Organizer:** `organizer@eventhub.com` / `Organizer@123`
> - **Participant:** `participant@eventhub.com` / `Participant@123`

---

## 6. Open Questions

1. Do you have **SQL Server (or LocalDB / SQL Server Express)** already installed on your machine, or would you like guidance on checking/installing it?
2. Do you have **.NET 8 SDK** and **Node.js** installed on your system?

---

## 7. Next Step Upon Approval

Once you approve this plan, we will start **Phase 1**:
1. Initialize the clean repository structure with proper `.gitignore` and `.gitattributes`.
2. Scaffold `EventHub.API` (.NET 8 Web API) and the solution file.
3. Scaffold `frontend` (React + Vite + JavaScript) and install Bootstrap 5.
4. Verify both compile and build cleanly before moving to Phase 2.
