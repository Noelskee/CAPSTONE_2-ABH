# HotelEase: Alemar Budgetel Management System
## ASP.NET Core MVC 8 | Entity Framework Core | SQL Server

---

## 📋 Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/) (or SQL Server Express / LocalDB)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or VS Code

---

## 🚀 Quick Setup

### 1. Clone / Extract the project
```
cd HotelEase
```

### 2. Configure the database connection
Edit `appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=HotelEaseDb;Trusted_Connection=True;"
}
```
> For SQL Server Express: `Server=.\\SQLEXPRESS;Database=HotelEaseDb;Trusted_Connection=True;`

### 3. Apply migrations & seed data
```bash
dotnet ef database update
```
*(Or simply run the app — Program.cs calls `db.Database.Migrate()` on startup.)*

### 4. Run the application
```bash
dotnet run
```
Then open: `https://localhost:5001`

---

## 🔑 Default Login Credentials

| Role         | Email                        | Password          |
|--------------|------------------------------|-------------------|
| Admin        | admin@hotelease.com          | Admin@123         |
| Front Desk   | frontdesk@hotelease.com      | FrontDesk@123     |
| Housekeeping | housekeeping@hotelease.com   | Housekeeping@123  |

---

## 🏗 Project Structure

```
HotelEase/
├── Controllers/
│   ├── AccountController.cs       # Login, Register, User management
│   ├── HomeController.cs          # Dashboard
│   ├── ReservationController.cs   # All reservation operations + public booking
│   ├── FrontDeskController.cs     # Check-in, Check-out, Billing, Receipt
│   ├── RoomController.cs          # Room CRUD
│   ├── HousekeepingController.cs  # Room status updates & logs
│   └── ReportController.cs        # Report generation
├── Models/
│   ├── ApplicationUser.cs         # Identity user with roles
│   ├── Room.cs                    # Room entity
│   ├── Guest.cs                   # Guest entity
│   ├── Reservation.cs             # Reservation entity
│   ├── BillingRecord.cs           # Billing/payment entity
│   └── HousekeepingLog.cs         # Housekeeping audit log
├── Data/
│   ├── ApplicationDbContext.cs    # EF Core DbContext
│   └── DbInitializer.cs           # Seed users & roles
├── ViewModels/
│   └── ViewModels.cs              # All ViewModels
├── Services/
│   └── BillingService.cs          # Billing computation (Senior/PWD discounts)
├── Views/
│   ├── Account/                   # Login, Register, UserList
│   ├── Home/                      # Dashboard
│   ├── Reservation/               # CRUD + Public booking + Confirmation
│   ├── FrontDesk/                 # Arrivals, Departures, CheckOut, Receipt
│   ├── Room/                      # Room management
│   ├── Housekeeping/              # Status board + Logs
│   ├── Report/                    # Report filter + Results
│   └── Shared/_Layout.cshtml      # Master layout with sidebar
├── wwwroot/
│   ├── css/site.css               # Custom styles
│   └── js/site.js                 # Billing calculator + utilities
└── appsettings.json
```

---

## 📦 Modules

| Module | Features |
|--------|----------|
| **Online Reservation** | Public booking page, reference number generation, pending status |
| **Front Desk** | Today's arrivals/departures, check-in, check-out processing |
| **Billing** | Auto-compute room charges, Senior/PWD 20% discount (RA 9994 / RA 10754), payment processing, receipt printing |
| **Room Management** | CRUD, floor/type/capacity/rate management |
| **Housekeeping** | Visual room status board, status updates, full activity log |
| **Reports** | Arrivals, Departures, Transactions (with revenue totals), Occupancy |
| **User Management** | Admin-only user registration, role-based access (Admin / FrontDesk / Housekeeping) |

---

## 🏷 Room Statuses
- **Available** — Ready for booking
- **Reserved** — Has upcoming/confirmed reservation
- **Occupied** — Guest is currently checked in
- **For Cleaning** — Requires housekeeping after check-out

---

## 💡 Notes
- Senior Citizen and PWD discounts follow **RA 9994** and **RA 10754** (20% off)
- The system does **not** support multi-branch, key card deposits, or external payment gateways (per scope)
- The public booking page (`/Reservation/Public`) is accessible without login
