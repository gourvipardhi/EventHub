
# EventHub - Event Management System

A full-stack Event Management System developed as part of the Wipro COE .NET Full Stack Capstone Project.

## Project Links

- Live Application: https://eventhubadmin-dbhueubxgrdadme7.eastasia-01.azurewebsites.net
- GitHub Repository: https://github.com/gourvipardhi/EventHub
- CI/CD Pipeline: https://github.com/gourvipardhi/EventHub/actions

## Project Overview

EventHub is a centralized platform that enables event organisers to create and manage events, participants to discover and book events, and administrators to manage users and monitor system activities.

The application provides secure authentication, role-based authorization, event booking, automated waitlist management, email notifications, attendance tracking and reporting.

## Project Objectives

- Simplify event creation and management.
- Provide an efficient online event booking system.
- Manage event capacity and participant waitlists.
- Provide secure role-based access.
- Automate booking confirmations and notifications.
- Provide dashboards, attendance tracking and reports.
- Implement automated testing and cloud deployment.

## Technology Stack

### Frontend

- React.js
- Vite
- Bootstrap
- JavaScript
- Axios
- React Router

### Backend

- ASP.NET Core Web API (.NET 8)
- C#
- Entity Framework Core
- ASP.NET Core Identity
- JWT Authentication
- Swagger / OpenAPI

### Database

- Microsoft SQL Server
- SQL Server LocalDB
- Azure SQL Database

### Email Services

- Brevo Transactional Email API
- Email notifications
- Password reset emails
- Booking confirmations
- Event reminders

### Development and Deployment Tools

- Visual Studio Code
- Git
- GitHub
- GitHub Actions
- xUnit
- Microsoft Azure App Service
- Azure Managed Identity

## User Roles

### SuperAdmin

- Manage registered users.
- Assign user roles.
- Activate and deactivate accounts.
- Manage events.
- Monitor system dashboards.
- View event and participant reports.
- Manage attendance.

### Organiser

- Create and update events.
- Publish and cancel events.
- Manage event capacity.
- View participant bookings.
- View event reports.
- Mark participant attendance.

### Participant

- Register and log in securely.
- Browse and search events.
- View event details.
- Book available events.
- Join event waitlists.
- Cancel bookings.
- View booking history and tickets.
- Receive email and in-app notifications.
- Manage profile and password.

## Key Features

- Secure JWT authentication
- Role-based authorization
- User management
- Event creation and management
- Event search and filtering
- Event booking and cancellation
- Automated waitlist promotion
- Ticket generation
- Email and in-app notifications
- Forgot password and password reset
- Event reminders
- Role-based dashboards
- Attendance management
- Event and participant reports
- Responsive user interface
- Automated CI/CD pipeline
- Microsoft Azure cloud deployment

## System Architecture

```mermaid
flowchart TD
    A[React Frontend] --> B[REST API]
    B --> C[ASP.NET Core Web API]
    C --> D[Business Logic and Services]
    D --> E[Entity Framework Core]
    E --> F[Azure SQL Database]
    C --> G[Identity and JWT Authentication]
    D --> H[Brevo Email API]
    D --> I[In-App Notifications]
```

## Deployment Architecture

```mermaid
flowchart LR
    A[Developer] --> B[GitHub Repository]
    B --> C[GitHub Actions]
    C --> D[Build and Test]
    D --> E[Publish Application]
    E --> F[Azure App Service]
    F --> G[Azure SQL Database]
    F --> H[Brevo Email API]
    I[End User] --> F
```

## Project Structure

```text
EventHub/
|-- .github/
|   |-- workflows/
|-- backend/
|   |-- EventHub.API/
|   |-- EventHub.Tests/
|   |-- EventHub.sln
|-- frontend/
|   |-- src/
|   |   |-- components/
|   |   |-- context/
|   |   |-- layouts/
|   |   |-- pages/
|   |   |-- routes/
|   |   |-- services/
|   |   |-- utils/
|   |-- package.json
|   |-- vite.config.js
|-- docs/
|   |-- screenshots/
|-- .gitignore
|-- README.md
```

## Database Design

The application uses Entity Framework Core with a relational SQL Server database.

Major database entities include:

- ApplicationUser
- Category
- Event
- Booking
- Waitlist
- Notification
- ASP.NET Core Identity tables

The database supports user authentication, event management, participant bookings, waitlist management, attendance and notifications.

## Prerequisites

- .NET 8 SDK
- Node.js 22 or 24
- npm
- SQL Server LocalDB
- Entity Framework Core CLI tools
- Git

## Running the Project Locally

Clone the repository:

```bash
git clone https://github.com/gourvipardhi/EventHub.git
cd EventHub
```

### Backend Setup

Configure the database connection, JWT settings, administrator credentials and email settings using .NET User Secrets.

Restore dependencies:

```bash
dotnet restore backend/EventHub.sln
```

Apply database migrations:

```bash
dotnet ef database update --project backend/EventHub.API
```

Run the backend:

```bash
dotnet run --project backend/EventHub.API
```

Backend URL:

http://localhost:5298

Swagger API documentation:

http://localhost:5298/swagger

Health check:

http://localhost:5298/api/health

### Frontend Setup

Open another terminal:

```bash
cd frontend
npm ci
npm run dev
```

Frontend URL:

http://localhost:5173

## Testing

### Backend Testing

Run automated tests:

```bash
dotnet test backend/EventHub.sln
```

Backend testing covers:

- Authentication
- Authorization
- JWT token management
- Database entities
- Event management
- Booking management
- Waitlist management
- Notifications
- Attendance management
- Report calculations
- SQL Server database integration

### Frontend Testing

```bash
cd frontend
npm run lint
npm run build
```

## Testing Results

| Test | Result |
| --- | --- |
| Backend automated tests | 121 passed locally |
| Database integration tests | Passed locally |
| Frontend production build | Passed |
| Frontend lint | Passed |
| SuperAdmin login | Manually verified |
| Organiser login | Manually verified |
| Participant login | Manually verified |
| Event management | Manually verified |
| Booking and waitlist management | Manually verified |
| Notifications | Manually verified |
| Attendance management | Manually verified |
| GitHub Actions CI | Passed |
| Azure CI/CD workflow | Passed |

Frontend functional testing is based on manual developer testing.

## Continuous Integration and Continuous Deployment

EventHub uses GitHub Actions to automate application building, testing and deployment.

The CI/CD pipeline performs the following operations:

1. Checkout source code.
2. Configure .NET and Node.js.
3. Restore backend dependencies.
4. Build the backend.
5. Execute automated backend tests.
6. Install frontend dependencies.
7. Build the React frontend.
8. Copy frontend files to the backend wwwroot folder.
9. Publish the complete application.
10. Authenticate with Azure using managed identity and federated credentials.
11. Deploy the application to Azure App Service.

Workflow results:

https://github.com/gourvipardhi/EventHub/actions

## Microsoft Azure Deployment

| Component | Configuration |
| --- | --- |
| Cloud platform | Microsoft Azure |
| Hosting service | Azure App Service |
| Web application | eventhubadmin |
| Database | EventHubDB |
| Database service | Azure SQL Database |
| Resource group | EventHub-RG |
| Region | East Asia |
| Deployment automation | GitHub Actions |
| Deployment authentication | Managed Identity |
| Email provider | Brevo |

## Deployment Status

| Component | Status |
| --- | --- |
| Backend development | Completed |
| Frontend development | Completed |
| Local database | Configured |
| GitHub repository | Uploaded |
| Continuous Integration | Passed |
| Azure App Service | Deployed |
| Azure SQL Database | Configured |
| Continuous Deployment | Passed |
| Brevo email integration | Implemented |
| Project screenshots | Collected |

## Application Screenshots

### Homepage

![Homepage](docs/screenshots/homepage.png)

### Registration

![Registration](docs/screenshots/register.png)

### Login

![Login](docs/screenshots/login%20page.png)

### Participant Dashboard

![Participant Dashboard](docs/screenshots/participate%20dashboard.png)

### Explore Events

![Explore Events](docs/screenshots/explore%20events.png)

### Event Details

![Event Details](docs/screenshots/event%20details%20page.png)

### Booking Confirmation

![Booking Confirmation](docs/screenshots/booking%20confirmation%20page.png)

### My Bookings

![My Bookings](docs/screenshots/my%20booking%20page.png)

### Notifications

![Notifications](docs/screenshots/notification%20page.png)

### Organiser Dashboard

![Organiser Dashboard](docs/screenshots/organiser%20dashboard.png)

### Manage Events

![Manage Events](docs/screenshots/manage%20event%20page.png)

### SuperAdmin Dashboard

![SuperAdmin Dashboard](docs/screenshots/superadmin%20dashboard.png)

### Manage Users

![Manage Users](docs/screenshots/manage%20user%20page.png)

### Reports

![Reports](docs/screenshots/report%20page.png)

### Attendance Management

![Attendance Management](docs/screenshots/attendence%20page.png)

### Email Notification

![Email Notification](docs/screenshots/notification%20email.png)

## Technical Screenshots

### GitHub Repository

![GitHub Repository](docs/screenshots/git%20repo%20page.png)

### Successful CI/CD Pipeline

![CI/CD Pipeline](docs/screenshots/ci%20cd%20pipeline.png)

### Azure App Service

![Azure App Service](docs/screenshots/azure%20app%20service.png)

### Azure SQL Database

![Azure SQL Database](docs/screenshots/database%20page.png)

### Backend Testing

![Backend Testing](docs/screenshots/backend%20page.png)

## Security

The application implements the following security measures:

- JWT-based authentication
- Role-based access control
- ASP.NET Core Identity password hashing
- Input validation
- Protected API endpoints
- Account activation and deactivation
- Environment-specific configuration
- .NET User Secrets for local sensitive settings
- Azure application settings for cloud configuration
- Managed Identity for deployment authentication

Passwords, JWT signing keys, database credentials and email API keys must not be committed to the repository.

## Known Limitations

- Free-tier cloud hosting may experience cold starts.
- Background reminders depend on application availability.
- Email delivery depends on the external email provider.
- Cloud service usage is subject to subscription limits.
- Frontend functional testing is primarily manual.

## Future Enhancements

- QR code-based attendance
- Online payment integration
- Advanced reporting and analytics
- Mobile application
- Calendar integration
- Enhanced notification management
- Automated frontend end-to-end testing

## Developed By

**Gourvi Pardhi**

Computer Science and Engineering

Lakshmi Narain College of Technology, Bhopal

Wipro COE .NET Full Stack Capstone Project

## Conclusion

EventHub provides a centralized platform for managing events, participants, bookings, notifications and administrative operations.

The project demonstrates full-stack application development, secure authentication, relational database management, automated testing, version control, continuous integration, continuous deployment and cloud hosting using Microsoft Azure.
