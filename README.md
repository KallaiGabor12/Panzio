# Panzio – Pension Booking Management API

A RESTful ASP.NET Core Web API built with **Entity Framework Core (Code First)** and **SQLite** for managing a pension's room types, rooms, guests, bookings, reviews, and operator reports.

## Table of Contents

1. [Overview & Architecture](#overview--architecture)
2. [Tech Stack](#tech-stack)
3. [Getting Started](#getting-started)
4. [Database Diagram](#database-diagram)
5. [Booking Status Values](#booking-status-values)
6. [Business Rules](#business-rules)
7. [API Endpoints Reference](#api-endpoints-reference)
8. [Pagination, Filtering & Sorting](#pagination-filtering--sorting)
9. [Testing with `Panzio.http`](#testing-with-panziohttp)

## Overview & Architecture

The application follows a clean, layered architecture using Dependency Injection:

* **Controllers (`Controllers/`):** Thin HTTP entry points that bind routes/query parameters, delegate work to services, and return appropriate HTTP status codes (`200`, `201`, `204`, `400`, `404`, `409`).
* **Services (`Services/`):** Encapsulate all domain logic, validation, state transitions, and EF Core queries (`BookingService`, `RoomService`, `RoomTypeService`, `GuestService`, `ReviewService`, `ReportsService`).
* **DTOs (`DTOs/`):** All API inputs and outputs use dedicated record DTOs (`Get`, `Post`, `Put`, `PagedResultDto<T>`, and report DTOs) so database entities are never exposed directly.
* **Extensions (`Extensions/`):** Contains the reusable generic `ToPagedResultAsync<T>` extension method on `IQueryable<T>` so filtering, sorting, counting, and pagination execute on the database side.

## Tech Stack

* **.NET 10** / ASP.NET Core Web API
* **Entity Framework Core** (Code First + Migrations)
* **SQLite** (`hotel.db`)
* **Swagger / OpenAPI** & **`Panzio.http`** for API exploration and testing

## Getting Started

### Prerequisites

* [.NET 10 SDK](https://dotnet.microsoft.com/)
* JetBrains Rider, Visual Studio, or VS Code (optional, for running `.http` requests)

### Installation & Running

1. Clone the repository and navigate to the project folder:
   ```bash
   cd Panzio
   ```
2. Restore dependencies:
   ```bash
   dotnet restore
   ```
3. Apply EF Core migrations to create/update the SQLite database:
   ```bash
   dotnet ef database update
   ```
4. Run the application:
   ```bash
   dotnet run
   ```
   Default URLs configured in `Properties/launchSettings.json`:
   * **HTTP:** `http://localhost:5020`
   * **HTTPS:** `https://localhost:7240` (and `http://localhost:5020`)

## Database Diagram

View the entity-relationship diagram on dbdiagram.io: https://dbdiagram.io/d/6b23ebffa0e1079a3a87651a

## Booking Status Values

In API requests and responses (such as `status` query filters or `PATCH /api/Bookings/{id}?newStatus=1`), `BookingStatus` must be passed as its integer enum value:

| Int Value | Enum Name | Display Name | Hungarian |
| :---: | :--- | :--- | :--- |
| `0` | `Pending` | Pending | Függő |
| `1` | `Confirmed` | Confirmed | Megerősített |
| `2` | `CheckedIn` | Checked In | Bejelentkezett |
| `3` | `CheckedOut` | Checked Out | Kijelentkezett |
| `4` | `Cancelled` | Cancelled | Lemondott |

## Business Rules

All business rules are enforced server-side with descriptive error messages and appropriate HTTP status codes (`400 Bad Request`, `404 Not Found`, `409 Conflict`):

1. **Booking Date & Guest Validation**
   * `CheckOut` must be strictly later than `CheckIn`.
   * `NumberOfGuests` must be at least `1` and cannot exceed the selected room type's `Capacity`.
   * Only active rooms (`IsAvailable == true`) can be booked.
   * The referenced `Guest` and `Room` must exist.

2. **No Overlapping Bookings**
   * A room cannot have two non-cancelled (`Status != 4`) bookings with overlapping date ranges (`CheckIn < requestedCheckOut && requestedCheckIn < CheckOut`).

3. **Automatic Price Calculation**
   * `TotalPrice` is computed on the server upon booking creation and modification as:
     $$\text{TotalPrice} = (\text{CheckOut} - \text{CheckIn})_{\text{days}} \times \text{RoomType.PricePerNight}$$

4. **Booking Status State Machine**
   * Allowed transitions:
     * `0` (`Pending`) $\rightarrow$ `1` (`Confirmed`) or `4` (`Cancelled`)
     * `1` (`Confirmed`) $\rightarrow$ `2` (`CheckedIn`) or `4` (`Cancelled`)
     * `2` (`CheckedIn`) $\rightarrow$ `3` (`CheckedOut`)
     * `3` (`CheckedOut`) and `4` (`Cancelled`) are **terminal** states (no further transitions allowed).
   * **Cancellation Cutoff:** A booking can only be cancelled strictly **before** its `CheckIn` date (`today < CheckIn`).

5. **Modification & Deletion Guards**
   * `CheckedOut` (`3`) and `Cancelled` (`4`) bookings cannot be modified.
   * Guests with existing bookings cannot be deleted (`409 Conflict`).
   * Rooms with existing bookings cannot be deleted (`409 Conflict`).
   * Rooms with open bookings cannot be deactivated or reassigned to a room type with smaller capacity than those open bookings (`409 Conflict`).
   * Room types with existing rooms cannot be deleted, and their capacity cannot be reduced below open bookings (`409 Conflict`).
   * Duplicate guest emails, room numbers, and room type names are rejected (`409 Conflict`).

6. **Review Rules**
   * A review can only be added to a **completed** (`CheckedOut` / `3`) booking.
   * Each booking can have **at most one** review (`409 Conflict` if a review already exists).

## API Endpoints Reference

### 1. Room Types (`/api/RoomType`)

| Method | Endpoint | Description |
| :--- | :--- | :--- |
| `GET` | `/api/RoomType` | Get all room types |
| `GET` | `/api/RoomType/{id}` | Get a room type by ID |
| `POST` | `/api/RoomType` | Create a new room type |
| `PUT` | `/api/RoomType/{id}` | Update an existing room type |
| `DELETE` | `/api/RoomType/{id}` | Delete a room type |

### 2. Rooms (`/api/Room`)

| Method | Endpoint | Description |
| :--- | :--- | :--- |
| `GET` | `/api/Room` | Get all rooms |
| `GET` | `/api/Room/{id}` | Get a room by ID |
| `POST` | `/api/Room` | Create a new room |
| `PUT` | `/api/Room/{id}` | Update an existing room |
| `DELETE` | `/api/Room/{id}` | Delete a room |

### 3. Guests (`/api/Guest`)

| Method | Endpoint | Description |
| :--- | :--- | :--- |
| `GET` | `/api/Guest?page=1&pageSize=10` | Get guests (paginated) |
| `GET` | `/api/Guest/{id}` | Get a guest by ID |
| `POST` | `/api/Guest` | Create a new guest |
| `PUT` | `/api/Guest/{id}` | Update an existing guest |
| `DELETE` | `/api/Guest/{id}` | Delete a guest (fails if guest has bookings) |

### 4. Bookings (`/api/Bookings`)

| Method | Endpoint | Description |
| :--- | :--- | :--- |
| `GET` | `/api/Bookings?page=1&pageSize=10&guestId=&status=1&periodStart=&periodEnd=` | Get bookings (paginated & filterable; `status` uses `0`–`4`) |
| `GET` | `/api/Bookings/{id}` | Get a booking by ID |
| `POST` | `/api/Bookings` | Create a new booking (calculates `TotalPrice`, starts as `0` / `Pending`) |
| `PUT` | `/api/Bookings/{id}` | Update an existing booking (re-validates & recalculates `TotalPrice`) |
| `PATCH` | `/api/Bookings/{id}?newStatus=1` | Transition a booking's status using integer values (`0`–`4`) |
| `DELETE` | `/api/Bookings/{id}` | Delete a booking |

### 5. Reviews (`/api/Review`)

| Method | Endpoint | Description |
| :--- | :--- | :--- |
| `GET` | `/api/Review?page=1&pageSize=10` | Get reviews (paginated) |
| `GET` | `/api/Review/{id}` | Get a review by ID |
| `POST` | `/api/Review` | Create a review for a `CheckedOut` (`3`) booking |
| `PUT` | `/api/Review/{id}` | Update a review's rating and comment |
| `DELETE` | `/api/Review/{id}` | Delete a review |

### 6. Reports (`/api/Reports`)

| Method | Endpoint | Description |
| :--- | :--- | :--- |
| `GET` | `/api/Reports/room-type-occupancy?periodStart=YYYY-MM-DD&periodEnd=YYYY-MM-DD&page=1&pageSize=10` | Occupancy count and percentage per room type |
| `GET` | `/api/Reports/revenue?periodStart=YYYY-MM-DD&periodEnd=YYYY-MM-DD` | Total bookings and revenue for a period |
| `GET` | `/api/Reports/room-average-ratings` | Average review rating and review count per room |
| `GET` | `/api/Reports/top-guests?page=1&pageSize=10` | Guests ranked by non-cancelled booking count |

## Pagination, Filtering & Sorting

Paginated endpoints return a `PagedResultDto<T>` wrapper:

```json
{
  "items": [],
  "page": 1,
  "pageSize": 10,
  "totalCount": 0,
  "totalPages": 0
}
```

* `page` defaults to `1` and is clamped to at least `1`.
* `pageSize` defaults to `10` and is clamped between `1` and `100`.
* All filtering, sorting, counting (`CountAsync`), and paging (`Skip`/`Take`) run on the database via EF Core before materializing results.

## Testing with `Panzio.http`

The repository includes `Panzio.http` containing ready-to-run requests for both **happy-path** operations and **error scenarios** (`400 Bad Request`, `404 Not Found`, `409 Conflict`) across every controller.

1. Start the API (`dotnet run` or via your IDE's `http` / `https` launch profile).
2. Open `Panzio.http` and verify `@baseUrl` matches your running server (e.g. `http://localhost:5020`).
3. Execute individual requests directly inside **JetBrains Rider**, **Visual Studio**, or **VS Code** (with the REST Client extension).
