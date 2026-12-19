# 🌍 Tour Reservation System

A console-based tour reservation management system developed using C#, Entity Framework Core, and Microsoft SQL Server.

The application provides tour management, customer reservations, user authentication, dynamic booking price calculation, and seat availability tracking through a user-friendly console interface.

## ✨ Features

### 🔐 Authentication

- User registration and login
- Secure password hashing with PBKDF2
- Email format validation
- Unique email verification
- Strong password validation
- Password confirmation
- Login and logout functionality

### 🗺️ Tour Management

- Create, view, update, and delete tours
- Find tours by ID
- Search by tour name or destination
- Filter by destination, price range, and date range
- Sort tours by price in ascending or descending order
- Track available seats
- Display the most booked tours

### 🎫 Booking Management

- Create, view, update, and delete bookings
- Find bookings by ID
- Search bookings by customer name
- Display bookings by tour
- Filter by booking status and creation date
- Sort bookings by seat count
- Cancel reservations without deleting booking history
- Automatically release seats after cancellation
- Prevent reservations exceeding tour capacity

## 💰 Dynamic Booking Price Calculation

The system preserves existing reservation prices when tour prices change.

### Creating a Booking

Total Price = Seat Count × Current Tour Price

### Increasing Seat Count

Additional seats are calculated using the current tour price.

New Total = Old Total + Additional Seats × Current Tour Price

### Decreasing Seat Count

Removed seats are calculated using the average price of the existing reservation.

Average Price = Old Total / Old Seat Count

New Total = Old Total - Removed Seats × Average Price

### Unchanged Seat Count

The existing total price remains unchanged, even if the tour price has changed.

### Example

| Operation | Seats | Tour Price | Total Price |
|-----------|-------|------------|-------------|
| Create booking | 4 | 40 AZN | 160 AZN |
| Change tour price | 4 | 50 AZN | 160 AZN |
| Add one seat | 5 | 50 AZN | 210 AZN |
| Change tour price | 5 | 60 AZN | 210 AZN |
| Add two seats | 7 | 60 AZN | 330 AZN |
| Change tour price | 7 | 70 AZN | 330 AZN |
| Remove one seat | 6 | 70 AZN | 282.86 AZN |

The original creation date is preserved, while the update date is recorded when a booking is modified.

## 🛠️ Technologies

- C#
- .NET
- Entity Framework Core
- Microsoft SQL Server
- LINQ
- Git & GitHub
- Visual Studio

## 🏗️ Project Architecture

The project follows a three-layer architecture to ensure separation of concerns, maintainability, and code organization.

```text
TourReservationSystem/
│
├── TourReservationSystem/
│   ├── Helpers/
│   ├── Menus/
│   └── Program.cs
│
├── TourReservation.Business/
│   ├── Interfaces/
│   └── Services/
│
└── TourReservation.DataAccess/
    ├── Context/
    ├── Entities/
    ├── Enums/
    ├── Interfaces/
    ├── Migrations/
    └── Repositories/
```

### Presentation Layer

Handles console menus, user interaction, input validation, and formatted output.

### Business Layer

Contains business rules, service implementations, booking price calculations, and capacity validation.

### Data Access Layer

Handles database operations, repositories, entity relationships, and Entity Framework Core migrations.

## 🗄️ Database Structure

### Tour

- Id
- Name
- Destination
- StartDate
- Price
- Capacity

### Booking

- Id
- TourId
- CustomerName
- SeatCount
- TotalPrice
- Status
- CreatedAt
- UpdatedDate

### User

- Id
- FullName
- Email
- PasswordHash

### Relationships

A Tour has a one-to-many relationship with Bookings.

```text
Tour (1) ────────── (N) Booking
```

Foreign key constraints protect database integrity and prevent deleting tours that contain booking records.

## 🛡️ Validation and Business Rules

- Required field validation
- Positive prices and seat counts
- Tour name and destination validation
- Valid tour start dates
- Tour capacity validation
- Optional search filter parameters
- Valid date and price ranges
- Duplicate email prevention
- Password strength validation
- Protection against repeated booking cancellation
- Prevention of updates to cancelled bookings
- Preservation of historical booking prices

## 🖥️ Console Interface

The application includes:

- Color-coded console menus
- Formatted data tables
- Success, warning, and error messages
- Interactive input validation
- Password masking
- Confirmation prompts
- ESC-based operation cancellation

## 🚀 Getting Started

### Prerequisites

- Visual Studio
- .NET SDK
- SQL Server LocalDB
- Entity Framework Core tools

### Installation

1. Clone the repository:

```bash
git clone https://github.com/abilova-05/TourReservationSystem.git
```

2. Open the solution in Visual Studio.

3. Restore NuGet packages.

4. Configure the database connection string in AppDbContext if necessary.

5. Open Package Manager Console.

6. Select TourReservation.DataAccess as the default project and apply the database migrations:

```powershell
Update-Database
```

7. Set TourReservationSystem as the startup project.

8. Run the application using Ctrl + F5.

9. Register a new account and log in.

## 📚 Learning Objectives

This project demonstrates practical knowledge of:

- Object-Oriented Programming
- Three-layer architecture
- Repository Pattern
- Dependency Injection
- Entity Framework Core
- Relational database design
- LINQ queries
- CRUD operations
- Business logic implementation
- Authentication and password security
- Git version control

## 👩‍💻 Author

**Valida Abilova**

Computer Science Graduate | C# / .NET Developer

- GitHub: [abilova-05](https://github.com/abilova-05)

---

Developed as part of the C# programming course at Code Academy.
