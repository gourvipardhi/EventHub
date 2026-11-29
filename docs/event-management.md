
# EventHub - Event Management Module

## Overview

Phase 4 implements the Event Management module using
ASP.NET Core Web API, Entity Framework Core and SQL Server.

## Features

- Create and update events
- Publish draft events
- Cancel events without deleting booking history
- Search and filter published events
- Pagination
- Event capacity management
- Role-based authorization
- Category listing
- Booking and waitlist cancellation

## Role Permissions

### SuperAdmin
- View all events
- Create, update, publish and cancel events

### Organiser
- Create events
- View and manage own events
- Publish and cancel own events

### Participant
- Browse published events
- Search and filter events
- View published event details

## API Endpoints

| Method | Endpoint | Access |
|--------|----------|--------|
| GET | /api/events | Public |
| GET | /api/events/{id} | Published or authorized |
| POST | /api/events | Organiser, SuperAdmin |
| GET | /api/events/my-events | Organiser, SuperAdmin |
| GET | /api/events/all | SuperAdmin |
| PUT | /api/events/{id} | Owner, SuperAdmin |
| PATCH | /api/events/{id}/publish | Owner, SuperAdmin |
| PATCH | /api/events/{id}/cancel | Owner, SuperAdmin |
| GET | /api/categories | Public |
| GET | /api/categories/{id} | Public |

## Event Lifecycle

Draft -> Published -> Cancelled

Completed status exists in the database model.
Automatic event completion is pending.

## Business Rules

- New events are created in Draft status.
- Event dates must be provided in UTC.
- Start date must be in the future.
- End date must be after start date.
- Event category must exist and be active.
- Maximum capacity must be greater than zero.
- Capacity cannot be lower than confirmed bookings.
- Capacity increases are restricted when an active
  waitlist exists.
- Organisers can only manage their own events.
- Cancelled events retain their booking history.
- Cancellation requires a reason.

## Security

- JWT authentication
- Role-based authorization
- Event ownership validation
- Input validation using Data Annotations
- Serializable database transactions for event changes

## Testing Status

- Backend build: Successful
- Compilation errors: 0
- Compilation warnings: 0
- New validation tests: 10
- Test execution: Blocked by Windows Smart App Control
- API runtime verification: Pending
- Integration testing: Pending

## Future Enhancements

- Automatic waitlist promotion
- Event cancellation notifications
- Automatic event completion
- Event image management
- Category administration
- Frontend event dashboard
- Integration and concurrency testing

## Conclusion

The Event Management backend implementation has been
added and successfully compiled. Runtime verification
and integration testing are required before the module
can be considered fully tested.
