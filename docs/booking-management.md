
# EventHub - Booking and Waitlist Management

## Overview

Phase 5 implements the Booking and Waitlist Management
module using ASP.NET Core Web API, Entity Framework Core
and SQL Server.

## Features

- Participant event booking
- Unique ticket code generation
- Automatic seat reservation
- Duplicate booking prevention
- Automatic waitlist registration
- Booking cancellation
- Automatic waitlist promotion
- Participant booking history
- Waitlist history
- Role-based authorization
- Serializable database transactions

## Role Permissions

### SuperAdmin
- View all event bookings
- Access booking details

### Organiser
- View bookings for owned events
- Access booking details for owned events

### Participant
- Book published events
- View personal booking history
- Cancel personal bookings
- Join waitlist automatically
- View and cancel personal waitlist entries

## API Endpoints

| Method | Endpoint | Access |
|---|---|---|
| POST | /api/bookings | Participant |
| GET | /api/bookings/{id} | Authorized users |
| GET | /api/bookings/my-bookings | Participant |
| GET | /api/bookings/event/{eventId} | Organiser, SuperAdmin |
| PATCH | /api/bookings/{id}/cancel | Participant |
| GET | /api/waitlist/my-waitlist | Participant |
| PATCH | /api/waitlist/{id}/cancel | Participant |

Ownership restrictions apply to protected endpoints.

## Booking Status

- Confirmed
- Waitlisted
- Cancelled

## Waitlist Status

- Active
- Promoted
- Cancelled

## Booking Workflow

1. Participant selects a published event.
2. Backend validates the event and participant.
3. Existing active reservations are checked.
4. If a seat is available, the booking is confirmed.
5. Otherwise, the participant joins the waitlist.
6. When a confirmed booking is cancelled, a seat is released.
7. The first eligible waitlisted participant is promoted.

## Business Rules

- Only published upcoming events can be booked.
- One active reservation per participant per event.
- Ticket codes must be unique.
- Available seats must not become negative.
- Waitlist follows First Come, First Served.
- Booking cancellation requires a reason.
- Booking history is preserved.
- Inactive participants are skipped during promotion.
- Confirmed booking cancellation closes at event start.

## Security

- JWT authentication
- Role-based authorization
- Resource ownership validation
- Input validation
- Database unique indexes
- Serializable database transactions

## Testing Status

- Backend build: Successful
- Build errors: 0
- Build warnings: 0
- Basic validation and model tests added: 10
- Test execution: Pending
- Runtime verification: Pending
- Integration testing: Pending
- Concurrency testing: Pending

Windows Smart App Control currently blocks local
application and test execution.

## Future Enhancements

- Booking confirmation notifications
- Waitlist promotion notifications
- Event reminders
- Attendance management
- Booking reports
- Frontend booking dashboard
- Database deadlock handling
- Integration and concurrency tests

## Conclusion

The Booking and Waitlist Management implementation
has been added and successfully compiled.

Runtime and integration verification are required
before the module can be considered fully tested.
