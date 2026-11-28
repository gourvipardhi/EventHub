# EventHub Database Schema Documentation

This document describes the database design, entity relationships, constraints, and data dictionary for **EventHub – Event Management System** for **XYZ Events Pvt Ltd**.

---

## 1. Entity-Relationship (ER) Diagram

```mermaid
erDiagram
    AspNetUsers ||--o{ Events : "organizes"
    AspNetUsers ||--o{ Bookings : "reserves"
    AspNetUsers ||--o{ Waitlists : "joins"
    AspNetUsers ||--o{ Notifications : "receives"
    AspNetUsers ||--o{ AspNetUserRoles : "assigned"
    AspNetRoles ||--o{ AspNetUserRoles : "contains"

    Categories ||--o{ Events : "classifies"
    Events ||--o{ Bookings : "contains"
    Events ||--o{ Waitlists : "queues"

    AspNetUsers {
        nvarchar Id PK
        nvarchar FullName
        nvarchar Email
        nvarchar UserName
        nvarchar PasswordHash
        datetime2 CreatedAt
        bit IsActive
    }

    AspNetRoles {
        nvarchar Id PK
        nvarchar Name
        nvarchar NormalizedName
    }

    Categories {
        int Id PK
        nvarchar Name UK
        nvarchar Description
        bit IsActive
        datetime2 CreatedAt
    }

    Events {
        int Id PK
        nvarchar Title
        nvarchar Description
        int CategoryId FK
        datetime2 StartDateTime
        datetime2 EndDateTime
        nvarchar Location
        nvarchar Venue
        int MaxCapacity
        int AvailableSeats
        int Status
        nvarchar OrganiserId FK
        datetime2 CreatedAt
        datetime2 CancelledAt
        nvarchar CancellationReason
    }

    Bookings {
        int Id PK
        int EventId FK
        nvarchar UserId FK
        nvarchar TicketCode UK
        datetime2 BookingDate
        int Status
        datetime2 CancelledAt
        nvarchar CancellationReason
    }

    Waitlists {
        int Id PK
        int EventId FK
        nvarchar UserId FK
        datetime2 JoinedAt
        int Status
        int PriorityPosition
    }

    Notifications {
        int Id PK
        nvarchar UserId FK
        nvarchar Title
        nvarchar Message
        int Type
        bit IsRead
        datetime2 CreatedAt
    }
```

---

## 2. Data Dictionary & Table Specifications

### 2.1 `AspNetUsers` (ApplicationUser)
Stores user accounts managed through **ASP.NET Core Identity**.

| Column | Type | Nullable | Description |
| :--- | :--- | :---: | :--- |
| `Id` | `nvarchar(450)` | No (PK) | Unique user identifier (GUID string) |
| `FullName` | `nvarchar(100)` | No | User's full name |
| `Email` | `nvarchar(256)` | Yes | User's email address (used for login) |
| `NormalizedEmail` | `nvarchar(256)` | Yes | Uppercase normalized email for fast indexing |
| `UserName` | `nvarchar(256)` | Yes | Username (defaults to email) |
| `PasswordHash` | `nvarchar(max)` | Yes | PBKDF2 hashed password with salt |
| `CreatedAt` | `datetime2` | No | Account registration timestamp |
| `IsActive` | `bit` | No | Account active flag (`1 = Active`, `0 = Deactivated`) |

---

### 2.2 `AspNetRoles` (Identity Roles)
Pre-seeded user authorization roles.

| Role Name | Description |
| :--- | :--- |
| **`SuperAdmin`** | Global governance, managing users, assigning privileged roles, and system reports. |
| **`Organiser`** | Event planning, publishing, attendee management, and event-level reports. |
| **`Participant`** | Public self-registration, booking tickets, joining waitlists, and personal history. |

---

### 2.3 `Categories`
Classification for events.

| Column | Type | Nullable | Constraints / Details |
| :--- | :--- | :---: | :--- |
| `Id` | `int` | No (PK) | Auto-increment primary key |
| `Name` | `nvarchar(100)` | No | **Unique Index (`IX_Categories_Name`)** |
| `Description` | `nvarchar(500)` | Yes | Optional category summary |
| `IsActive` | `bit` | No | Default `1` |
| `CreatedAt` | `datetime2` | No | Timestamp of category creation |

*Pre-seeded Categories:* `Technology`, `Workshop`, `Seminar`, `Corporate`.

---

### 2.4 `Events`
Stores event details published by Organisers or Super Admins.

| Column | Type | Nullable | Constraints / Details |
| :--- | :--- | :---: | :--- |
| `Id` | `int` | No (PK) | Auto-increment primary key |
| `Title` | `nvarchar(200)` | No | Event title |
| `Description` | `nvarchar(2000)` | No | Detailed event schedule & description |
| `CategoryId` | `int` | No (FK) | References `Categories.Id` (Restrict Delete) |
| `StartDateTime` | `datetime2` | No | Event commencement date & time |
| `EndDateTime` | `datetime2` | No | Event conclusion date & time |
| `Location` | `nvarchar(200)` | No | City or "Online / Virtual" |
| `Venue` | `nvarchar(200)` | No | Specific hall, center or webinar link |
| `MaxCapacity` | `int` | No | Maximum number of allowable attendees (> 0) |
| `AvailableSeats` | `int` | No | Remaining unreserved seats (>= 0) |
| `Status` | `int` | No | Enum: `1 = Draft`, `2 = Published`, `3 = Cancelled`, `4 = Completed` |
| `OrganiserId` | `nvarchar(450)` | No (FK) | References `AspNetUsers.Id` (Restrict Delete) |
| `CreatedAt` | `datetime2` | No | Creation timestamp |
| `CancelledAt` | `datetime2` | Yes | Cancellation timestamp (if event was cancelled) |
| `CancellationReason`| `nvarchar(500)` | Yes | Reason provided upon cancellation |

---

### 2.5 `Bookings`
Represents an individual participant's ticket reservation.

| Column | Type | Nullable | Constraints / Details |
| :--- | :--- | :---: | :--- |
| `Id` | `int` | No (PK) | Auto-increment primary key |
| `EventId` | `int` | No (FK) | References `Events.Id` (Cascade Delete) |
| `UserId` | `nvarchar(450)` | No (FK) | References `AspNetUsers.Id` (Restrict Delete) |
| `TicketCode` | `nvarchar(50)` | No | **Unique Index (`IX_Bookings_TicketCode`)** e.g. `EH-2026-XXXX` |
| `BookingDate` | `datetime2` | No | Booking reservation timestamp |
| `Status` | `int` | No | Enum: `1 = Confirmed`, `2 = Cancelled`, `3 = Waitlisted` |
| `CancelledAt` | `datetime2` | Yes | Timestamp if booking was cancelled by attendee |
| `CancellationReason`| `nvarchar(500)` | Yes | Optional attendee cancellation note |

> [!IMPORTANT]
> **Duplicate Booking Prevention (Database Constraint):**
> A filtered unique index (`IX_Bookings_EventId_UserId`) is enforced at the database level:
> ```sql
> CREATE UNIQUE INDEX [IX_Bookings_EventId_UserId] 
> ON [Bookings] ([EventId], [UserId]) 
> WHERE [Status] = 1; -- 1 = Confirmed
> ```
> This prevents a user from ever holding multiple active/confirmed tickets for the same event.

---

### 2.6 `Waitlists`
Maintains an ordered queue when an event's available seats reach zero.

| Column | Type | Nullable | Constraints / Details |
| :--- | :--- | :---: | :--- |
| `Id` | `int` | No (PK) | Auto-increment primary key |
| `EventId` | `int` | No (FK) | References `Events.Id` (Cascade Delete) |
| `UserId` | `nvarchar(450)` | No (FK) | References `AspNetUsers.Id` (Restrict Delete) |
| `JoinedAt` | `datetime2` | No | Enqueued timestamp |
| `Status` | `int` | No | Enum: `1 = Active`, `2 = Promoted`, `3 = Cancelled` |
| `PriorityPosition` | `int` | No | Numerical queue rank (`1, 2, 3...`) |

> [!NOTE]
> **Duplicate Waitlist Prevention:**
> ```sql
> CREATE UNIQUE INDEX [IX_Waitlists_EventId_UserId] 
> ON [Waitlists] ([EventId], [UserId]) 
> WHERE [Status] = 1; -- 1 = Active
> ```

---

### 2.7 `Notifications`
Stores in-app messages and activity logs for users.

| Column | Type | Nullable | Constraints / Details |
| :--- | :--- | :---: | :--- |
| `Id` | `int` | No (PK) | Auto-increment primary key |
| `UserId` | `nvarchar(450)` | No (FK) | References `AspNetUsers.Id` (Cascade Delete) |
| `Title` | `nvarchar(150)` | No | Brief alert title |
| `Message` | `nvarchar(1000)`| No | Detailed notification body |
| `Type` | `int` | No | `1 = BookingConfirmation`, `2 = WaitlistPromoted`, `3 = EventCancelled`, `4 = Reminder` |
| `IsRead` | `bit` | No | Default `0` (`1 = Read`) |
| `CreatedAt` | `datetime2` | No | Notification dispatch timestamp |

---

## 3. Database Connection & Security

- **Database Engine:** Microsoft SQL Server 2022 Express LocalDB (`(localdb)\MSSQLLocalDB`).
- **Database Name:** `EventHubDB`
- **Security:** Integrated Windows Authentication (`Trusted_Connection=True`).
- **Connection String:**
  ```plaintext
  Server=(localdb)\MSSQLLocalDB;Database=EventHubDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True
  ```
- **Zero Credentials in Git:** The connection string relies solely on local Windows process tokens; zero passwords or secrets are committed.
