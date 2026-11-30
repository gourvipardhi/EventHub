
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

Gmail SMTP integration has been configured and verified.

Verified email delivery:

- Password reset email
- Booking confirmation email
- Upcoming event reminder email

Waitlist promotion and event cancellation notifications
have been verified through in-app notifications.
Their actual email delivery requires separate verification.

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

Automatic reminder email delivery has been successfully
verified through an actual Gmail inbox.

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

Dashboard APIs have been successfully verified for all
three user roles.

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

Report calculations and role-based access have been
verified through automated and manual testing.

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

Runtime verification confirmed:

- Attendance marking during an active event
- Rejection of attendance before event start
- Rejection of unauthorised participant access
- Attendance persistence in the database
- Correct attendance report calculations

## 6. Database Changes

Booking model properties:

- ReminderSentAt
- AttendedAt

Migration status:

- AddBookingReminderSentAt: Created and applied.
- AddBookingAttendance: Created and applied.

Attendance migration:

20261130075334_AddBookingAttendance

The earlier Windows Application Control execution
blocker has been resolved in the development environment.

The SQL Server LocalDB database schema has been updated
successfully.

## 7. Testing

AttendanceManagementTests.cs contains 10 basic tests
covering model and DTO defaults and timestamp storage.

Additional automated tests cover authentication,
authorisation, notifications, JWT tokens, report
calculations and database integration.

Latest verified automated test results:

- Total tests: 121
- Passed: 121
- Failed: 0
- Skipped: 0

Manual API verification and actual email delivery
testing have also been performed.

## 8. Known Limitations

- Automatic event completion is not implemented.
- Attendance uses booking IDs instead of QR scanning.
- Reports are not paginated.
- Email delivery does not include automatic retries.
- Email delivery is best-effort.
- Actual waitlist promotion and cancellation email
  delivery has not been separately verified.
- The reminder service requires the backend to be running.
- Increasing event capacity with an active waitlist
  is currently restricted.

## 9. Implementation Status

Phase 6 backend functionality has been implemented
and verified through automated tests, database
integration tests and manual API testing.

Database migrations have been applied successfully.

Password reset, booking confirmation and automatic
reminder email delivery have been verified.

Frontend integration and cloud deployment are
scheduled for subsequent project phases.
