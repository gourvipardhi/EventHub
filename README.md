
# EventHub - Event Management System

## Project Overview

EventHub is a full-stack Event Management System developed as part of the Wipro COE .NET Full Stack Capstone Project.

The application enables event organisers to manage events, participants to discover and book events, and administrators to manage users and monitor system activities.

## GitHub Repository

https://github.com/gourvipardhi/EventHub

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

### Development and Automation Tools
- Visual Studio Code
- Git and GitHub
- GitHub Actions
- xUnit

## User Roles

### SuperAdmin
- Manage users and assign roles
- Activate and deactivate accounts
- Manage events
- View reports and dashboards
- Manage attendance

### Organiser
- Create and update events
- Publish and cancel events
- Manage event capacity
- View participant reports
- Mark participant attendance

### Participant
- Register and log in
- Browse and search events
- Book events
- Join event waitlists
- Cancel bookings
- View booking history and tickets
- Receive notifications
- Manage profile and password

## Key Features

- Secure JWT authentication
- Role-based authorization
- Event management
- Automated waitlist promotion
- Booking and ticket management
- Email and in-app notifications
- Password reset functionality
- Event reminders
- Role-based dashboards
- Attendance management
- Event and participant reports
- Responsive user interface

## System Architecture

```mermaid
flowchart TD
    A[React Frontend] --> B[REST API]
    B --> C[ASP.NET Core Web API]
    C --> D[Business Logic and Services]
    D --> E[Entity Framework Core]
    E --> F[SQL Server Database]
    C --> G[Identity and JWT Authentication]
    D --> H[Email and In-App Notifications]
```

## Project Structure

    EventHub/
    ├── .github/
    │   └── workflows/
    ├── backend/
    │   ├── EventHub.API/
    │   ├── EventHub.Tests/
    │   └── EventHub.sln
    ├── frontend/
    │   ├── src/
    │   │   ├── components/
    │   │   ├── context/
    │   │   ├── layouts/
    │   │   ├── pages/
    │   │   ├── routes/
    │   │   ├── services/
    │   │   └── utils/
    │   ├── package.json
    │   └── vite.config.js
    ├── docs/
    ├── .gitignore
    └── README.md

## Prerequisites

- .NET 8 SDK
- Node.js 24
- npm
- SQL Server LocalDB
- Entity Framework Core CLI tools
- Git

## Running the Project Locally

Clone the repository:

    git clone https://github.com/gourvipardhi/EventHub.git
    cd EventHub

### Backend

Configure the database connection, JWT settings, initial administrator credentials and optional SMTP settings using .NET User Secrets.

Restore dependencies:

    dotnet restore backend/EventHub.sln

Apply database migrations:

    dotnet ef database update --project backend/EventHub.API

Run the backend:

    dotnet run --project backend/EventHub.API

Backend URL:

    http://localhost:5298

Swagger API documentation:

    http://localhost:5298/swagger

Health check:

    http://localhost:5298/api/health

### Frontend

Open another terminal:

    cd frontend
    npm ci
    npm run dev

Frontend URL:

    http://localhost:5173

## Testing

### Backend Testing

Run automated tests:

    dotnet test backend/EventHub.sln

Backend testing covers:

- Authentication
- Authorization
- JWT token management
- Database entities
- Event management
- Booking management
- Notifications
- Attendance management
- Report calculations
- SQL Server database integration

### Frontend Testing

    cd frontend
    npm run build
    npm run lint

## Final Testing Results

| Test | Result |
| --- | --- |
| Backend automated tests | 121 Passed locally |
| Database integration tests | Passed locally |
| Frontend production build | Passed |
| Frontend lint | Passed |
| SuperAdmin login | Passed |
| Organiser login | Passed |
| Participant login | Passed |
| User management | Manually verified |
| Event management | Manually verified |
| Booking functionality | Manually verified |
| Notifications | Manually verified |
| GitHub Actions CI | Passed |

Frontend functional results are based on manual developer testing.

## Continuous Integration

The project uses GitHub Actions for Continuous Integration.

The EventHub CI pipeline has successfully executed on the main branch.

Workflow execution results are available at:

https://github.com/gourvipardhi/EventHub/actions

## Security

- JWT-based authentication
- Role-based access control
- ASP.NET Core Identity password hashing
- Input validation
- Protected API endpoints
- Account activation and deactivation
- Environment-specific configuration
- .NET User Secrets for local sensitive settings

Actual passwords, JWT signing keys and SMTP credentials must not be committed to GitHub.

## Deployment Status

| Component | Status |
| --- | --- |
| Backend development | Completed |
| Frontend development | Completed |
| Local database | Configured |
| Local application | Working |
| GitHub repository | Uploaded |
| Continuous Integration | Passed |
| Microsoft Azure deployment | Deferred |
| Continuous Deployment | Pending |

Azure deployment has been deferred because academic account verification is pending.

The application can be demonstrated locally using the React frontend, ASP.NET Core Web API and SQL Server LocalDB.

## Future Enhancements

- Microsoft Azure cloud deployment
- Automated continuous deployment
- QR code-based attendance
- Advanced reporting and analytics
- Enhanced notification management

## Developed By

**Gourvi Pardhi**

Computer Science and Engineering

Lakshmi Narain College of Technology, Bhopal

Wipro COE .NET Full Stack Capstone Project

## Conclusion

EventHub provides a centralized platform for managing events, participants, bookings, notifications and administrative operations using modern full-stack development technologies.

The project demonstrates full-stack development, secure authentication, relational database management, automated testing, version control and continuous integration.
