
# Phase 7: Backend Testing and Verification

## 1. Overview

This phase verifies the reliability, security,
database integration and functional behaviour
of the EventHub backend.

Project: EventHub - Event Management System

Technology stack:

- ASP.NET Core Web API (.NET 8)
- Entity Framework Core
- SQL Server LocalDB
- ASP.NET Core Identity
- JWT Authentication
- xUnit
- Swagger
- Gmail SMTP

Verification date: 30 November 2026

## 2. Automated Testing

The automated test suite includes the following files:

- HealthCheckTests.cs
- DatabaseEntityTests.cs
- EventManagementTests.cs
- BookingManagementTests.cs
- AttendanceManagementTests.cs
- AuthenticationTests.cs
- AuthorizationTests.cs
- TokenServiceTests.cs
- NotificationTests.cs
- ReportCalculationTests.cs
- DatabaseIntegrationTests.cs

### Latest Verified Results

| Metric | Result |
|---|---:|
| Total tests | 121 |
| Passed | 121 |
| Failed | 0 |
| Skipped | 0 |
| Pass percentage | 100% |
| Database integration tests | 10 |

Database integration tests use isolated SQL Server
LocalDB databases to avoid modifying the main
EventHub development database.

## 3. Manual API Verification

| Functionality | Result |
|---|---|
| Health check | Passed |
| Participant registration | Passed |
| User login | Passed |
| JWT authentication | Passed |
| User profile retrieval | Passed |
| Role-based access control | Passed |
| SuperAdmin user management | Passed |
| Organiser role assignment | Passed |
| Category retrieval | Passed |
| Event creation | Passed |
| Event update | Passed |
| Event publishing | Passed |
| Event cancellation | Passed |
| Public event browsing | Passed |
| Booking confirmation | Passed |
| Available seat management | Passed |
| Duplicate booking prevention | Passed |
| Waitlist creation | Passed |
| Automatic waitlist promotion | Passed |
| Booking cancellation | Passed |
| Booking history | Passed |
| Notification history | Passed |
| Notification read management | Passed |
| SuperAdmin dashboard | Passed |
| Organiser dashboard | Passed |
| Participant dashboard | Passed |
| Event reports | Passed |
| Participant reports | Passed |
| Attendance marking | Passed |
| Attendance history | Passed |
| Attendance timing validation | Passed |
| UTC timestamp serialization | Passed |
| Forgot password | Passed |
| Password reset | Passed |
| Login using new password | Passed |
| Old password rejection | Passed |

## 4. Email Integration Testing

Gmail SMTP was configured using a Gmail App Password
stored in .NET User Secrets.

| Email functionality | Result |
|---|---|
| SMTP connectivity | Passed |
| Password reset email delivery | Passed |
| Booking confirmation email delivery | Passed |
| Automatic event reminder delivery | Passed |
| Waitlist promotion email delivery | Not separately verified |
| Event cancellation email delivery | Not separately verified |

Actual email delivery was confirmed using a test
participant account and an accessible Gmail inbox.

No email credentials, JWT tokens, password reset
tokens or private account passwords should be
committed to the repository.

## 5. Security Verification

The following security behaviours were verified:

- Authentication is required for protected APIs.
- Participants cannot access administrative reports.
- Participants cannot access administrative event APIs.
- Participants cannot manage attendance.
- Organiser access is restricted to authorised events.
- Duplicate confirmed bookings are prevented.
- Old passwords are rejected after password reset.
- JWT tokens expire and require fresh authentication.
- Sensitive configuration is stored outside source code.

These checks do not constitute a comprehensive
security audit or penetration test.

## 6. Database Verification

Database: EventHubDB

Provider: SQL Server LocalDB

Applied migrations:

- InitialCreate
- AddBookingReminderSentAt
- AddBookingAttendance

Verified database functionality:

- Entity relationships
- Database migrations
- Booking persistence
- Unique confirmed booking constraints
- Waitlist persistence
- Notification persistence
- Attendance timestamps
- Reminder timestamps
- Report data retrieval

## 7. Issues Resolved During Testing

### Windows Application Control

The development environment previously blocked
execution of the API and test assemblies.

Backend execution, database migration and automated
test execution are now working.

### Swagger Definition Rendering

Swagger UI previously failed to render the OpenAPI
definition.

Swashbuckle.AspNetCore was upgraded to version 7.3.1.

Swagger UI was successfully verified after the upgrade.

### UTC Timestamp Serialization

Event and user response timestamps were updated to
explicitly identify UTC DateTime values.

API responses were verified to include the UTC
timezone indicator.

### SMTP Email Delivery

Initial SMTP email delivery failed.

Gmail App Password configuration was corrected,
and actual email delivery was successfully verified.

### Backend Port Conflict

Starting multiple backend instances caused a
conflict on port 5298.

The existing process was stopped and the backend
was restarted after confirming the port was free.

Automatic reminder email delivery subsequently
succeeded.

## 8. Running the Backend

Run from the project root:

dotnet restore backend/EventHub.sln

dotnet build backend/EventHub.sln

dotnet run --project backend/EventHub.API

Swagger UI:

http://localhost:5298/swagger

Health endpoint:

http://localhost:5298/api/health

## 9. Running Automated Tests

Stop the running backend before building or testing.

Run:

dotnet test backend/EventHub.sln

Run only database integration tests:

dotnet test backend/EventHub.sln --filter Category=Integration

SQL Server LocalDB must be available for the
database integration tests.

## 10. Known Limitations

- Email delivery does not include automatic retries.
- Email delivery is best-effort.
- Reports are not paginated.
- Automatic event completion is not implemented.
- Attendance does not use QR scanning.
- SQL Server LocalDB integration tests require
  a compatible Windows environment.
- SQL Server MARS savepoint warnings were observed
  during runtime testing and require further review.
- Load testing and comprehensive security testing
  have not been performed.
- Frontend integration testing is pending.
- GitHub Actions CI/CD verification is pending.
- Azure deployment verification is pending.

## 11. Conclusion

The EventHub backend has been successfully verified
through 121 passing automated tests, manual API
testing, SQL Server database integration testing
and actual SMTP email delivery testing.

The verified backend functionality is ready for
React frontend integration.

Final regression testing and the Phase 7 Git
checkpoint will be completed before proceeding
to the next development phase.
