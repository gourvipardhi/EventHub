
# Phase 6: Notifications, Dashboard, Reports and Attendance

## Overview

This phase implements notification management, automatic
event reminders, role-based dashboards, event reports
and participant attendance management in EventHub.

## 1. Notification Management

Features:

- Booking confirmation notifications
- Waitlist promotion notifications
- Event cancellation notifications
- Automatic event reminders
- In-app notification history
- Unread notification count
- Mark individual notifications as read
- Mark all notifications as read
- SMTP email integration

Email credentials are stored using .NET User Secrets.
Credentials must never be committed to GitHub.

Email delivery is best-effort and has not been verified
through runtime testing.

## 2. Automatic Event Reminders

EventReminderService is implemented as an ASP.NET Core
background service.

- Checks upcoming events every 15 minutes.
- Processes events starting within the next 24 hours.
- Sends reminders for confirmed bookings.
- Skips cancelled and waitlisted bookings.
- Uses ReminderSentAt to prevent duplicate reminders.
- Uses UTC timestamps.
- Requires the application to be running.

ReminderSentAt records successful in-app reminder creation,
not guaranteed email delivery.

## 3. Dashboard Management

Endpoint:

GET /api/dashboard/stats

### SuperAdmin

- Total users
- Active users
- Total organisers and participants
- Event statistics
- Booking statistics
- Capacity and available seats
- Recorded attendance

### Organiser

- Own event statistics
- Own event booking statistics
- Capacity and available seats
- Participant attendance

### Participant

- Personal booking statistics
- Upcoming booked events
- Distinct attended events
- Unread notifications

## 4. Report Management

Endpoints:

- GET /api/reports/events
- GET /api/reports/events/{eventId}
- GET /api/reports/events/{eventId}/participants

Features:

- Event-wise reports
- Participant booking reports
- Confirmed booking count
- Cancelled booking count
- Waitlisted booking count
- Occupancy percentage
- Actual attendance count
- Attendance percentage

SuperAdmin can access all event reports.

Organisers can access reports for their own events only.

Participants cannot access administrative reports.

Occupancy percentage is calculated using confirmed
bookings divided by maximum capacity, multiplied by 100.

Attendance percentage is calculated using recorded
attendance divided by eligible bookings, multiplied by 100.

Eligible bookings include confirmed bookings and previously
attended bookings.

For cancelled events, this is a historical attendance
measure rather than the original expected attendance rate.

## 5. Attendance Management

Endpoints:

- PATCH /api/attendance/bookings/{bookingId}/mark
- GET /api/attendance/events/{eventId}

Features:

- Role-based attendance management
- Confirmed booking validation
- Event timing validation
- Duplicate attendance prevention
- UTC attendance timestamps
- Attendance history
- Dashboard attendance integration
- Report attendance integration

Attendance is recorded using the AttendedAt property
in the Booking model.

Only SuperAdmin and authorised Organisers can mark
attendance.

New attendance can be marked only during a published event.

Previously recorded attendance is preserved.

## 6. Database Changes

Booking model properties:

- ReminderSentAt
- AttendedAt

Migration status:

- AddBookingReminderSentAt: Created and applied.
- AddBookingAttendance: Pending.

The attendance migration is currently blocked by Windows
Smart App Control, which prevents Entity Framework Core
from loading the EventHub.API assembly.

The database schema must be updated before runtime
verification of the updated booking model.

## 7. Testing

AttendanceManagementTests.cs contains 10 basic tests
covering model and DTO defaults and timestamp storage.

These tests do not replace service-level, authorisation
or database integration tests.

Test execution is pending due to Windows Application
Control restrictions.

## 8. Known Limitations

- Attendance migration is pending.
- Database schema update is pending.
- Runtime API verification is pending.
- Actual email delivery verification is pending.
- Automated test execution is pending.
- Automatic event completion is not implemented.
- Attendance uses booking IDs instead of QR scanning.
- Reports are not paginated.
- Email delivery does not include automatic retries.

## 9. Pending Migration Commands

Run these commands in an authorised development
environment after resolving the assembly loading issue:

dotnet ef migrations add AddBookingAttendance --project backend/EventHub.API --startup-project backend/EventHub.API

dotnet ef database update --project backend/EventHub.API --startup-project backend/EventHub.API

dotnet test backend/EventHub.sln

## 10. Implementation Status

Phase 6 source code has been implemented.

Final build verification, database migration,
runtime testing and integration verification are required
before declaring this phase fully complete.
