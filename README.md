
# EventHub - Event Management System

## Project Overview

EventHub is a full-stack Event Management System developed as part of the Wipro COE .NET Full Stack Capstone Project.

The application enables event organisers to manage events, participants to discover and book events, and administrators to manage users and monitor system activities.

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

### Development Tools
- Visual Studio Code
- Git and GitHub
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

React Frontend
        |
     REST API
        |
ASP.NET Core Web API
        |
Business Logic and Services
        |
Entity Framework Core
        |
SQL Server Database

## Project Structure

    EventHub/
    ├── backend/
    │   ├── EventHub.API/
    │   ├── EventHub.Tests/
    │   └── EventHub.sln
    ├── frontend/
    │   ├── src/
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

Swagger documentation:

    http://localhost:5298/swagger

### Frontend

Open another terminal:

    cd frontend
    npm install
    npm run dev

Frontend URL:

    http://localhost:5173

## Testing

Run backend tests:

    dotnet test backend/EventHub.sln

Frontend validation:

    cd frontend
    npm run build
    npm run lint

Development testing results:

- 121 backend automated tests passed
- SQL Server database integration tests passed
- Frontend production build successful
- Frontend lint validation passed
- Login verified for all three user roles

Full frontend end-to-end testing is partially verified.

## Security

- JWT-based authentication
- Role-based access control
- ASP.NET Core Identity password hashing
- Input validation
- Sensitive configuration stored outside source control
- Environment-specific configuration

Actual passwords, JWT signing keys and SMTP credentials must not be committed to GitHub.

## Deployment Status

- Local development: Working
- GitHub Actions CI/CD: Pending verification
- Microsoft Azure deployment: Pending

## Developed By

Gourvi Pardhi

Computer Science and Engineering

Lakshmi Narain College of Technology, Bhopal

Wipro COE .NET Full Stack Capstone Project

## Conclusion

EventHub provides a centralized platform for managing events, participants, bookings, notifications and administrative operations using modern full-stack development technologies.
