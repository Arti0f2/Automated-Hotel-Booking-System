# Automated Hotel Booking System

An advanced, enterprise-grade ASP.NET Core MVC web application designed to streamline hotel operations, handle room inventory, manage guest registrations, and process bookings and payments seamlessly. This system leverages modern software engineering principles, robust design patterns, and an intuitive user interface to deliver an end-to-end hotel management experience.

## 🚀 Project Overview

The **Automated Hotel Booking System** is engineered to replace fragmented manual tracking with a centralized database system. It handles core entities such as Hotels, Rooms, Guests, Bookings, and Payments through clean separation of concerns, providing high data consistency and secure role-based access control.

---

## 🛠️ Tech Stack

* **Backend Framework:** .NET 8.0 / ASP.NET Core MVC
* **Programming Language:** C# 12
* **Data Access Layer:** Entity Framework Core (EF Core) using Code-First Migrations
* **Database Management System:** Microsoft SQL Server / LocalDB
* **Security & Identity:** ASP.NET Core Identity (Authentication & Role-Based Authorization)
* **Frontend Technologies:** Razor Views, HTML5, CSS3, Bootstrap 5, jQuery, and jQuery Validation (for robust client-side validation)

---

## ✨ Key Features

### 🏢 1. Core Management Systems
* **Hotel Management:** Full CRUD capabilities to maintain hotel profiles, location details, and comprehensive metadata.
* **Room Inventory:** Track room status, configurations, standard base pricing, capacities, and relationship mappings to respective hotel properties.
* **Guest Registry:** Detailed guest records including personal details, contact points, and historically associated bookings.

### 📅 2. Advanced Booking Workflow
* **Dynamic Room Search:** Advanced querying capabilities allowing users to find available accommodations filtering by real-time criteria.
* **Interactive Booking Lifecycle:** Multi-stage booking creation with automatic check-in/check-out validation constraints to prevent overlapping reservations.

### 🎨 3. Design Patterns Integration
* **Decorator Pattern:** Implements a concrete `BookingPriceDecorator` pattern. This architectural choice enables the system to dynamically calculate additional service costs (such as adding breakfast packages or premium amenities) atop the base room rate without dirtying core domain entities.
* **Service Layer Pattern:** Uses explicit dependency injection through `IHotelBookingService` and `HotelBookingService` to separate business transactions from web controllers.

### 💳 4. Financial Transactions
* **Payment Processing ViewModels:** Comprehensive UI tracking for payment requests.
* **Transactional Logging:** Each booking safely maps to discrete `Payment` entries tracking payment status (Pending, Completed, Refunded) and amounts.

### 🔒 5. Enterprise Security & Telemetry
* **ASP.NET Core Identity Integration:** Complete schema migrations for managing secure user records, password hashing, and custom authorization claims.
* **Performance Monitoring Dashboard:** Dedicated administration views (`PerformanceController`) engineered to track query execution time, database bottlenecks, and overall system health.

---

## Prerequisites

.NET 8.0 SDK
SQL Server LocalDB or a full SQL Server instance.
Visual Studio 2022 / JetBrains Rider / VS Code


### 1. **Installation & Database Setup**
Clone the Repository:
```
git clone https://github.com/Arti0f2/Automated-Hotel-Booking-System.git

```
### 2. **Configure Connection String:**
Open appsettings.json and adjust the connection string targeting your local SQL Server instance:

```
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=HotelBookingDb;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

### 3. **Apply Code-First Migrations:**
Run the following command in your terminal to create the database and seed initial structural data:

```
dotnet ef database update
```

### 4. **Run the Application:**
Execute the app locally using the .NET CLI:

```
dotnet run
```

Once running, navigate to https://localhost:7051 or the specified HTTP port inside launchSettings.json in your web browser.


License
This project is prepared for academic and engineering demonstration purposes. All rights reserved.
