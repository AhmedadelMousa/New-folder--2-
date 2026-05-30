# ERP System — Full-Stack Enterprise Resource Planning

A production-ready, modular ERP system built with **ASP.NET Core 8** + **React 18** + **Tailwind CSS**.

---

## Modules

| Module | Description |
|--------|-------------|
| **HR & Attendance** | Excel attendance upload, overtime rules, salary calculation |
| **Accounting** | Chart of accounts, journal entries, trial balance, income statement |
| **Inventory** | Products, stock transactions, low-stock alerts, suppliers |
| **Installments** | Apartments, clients, installment plans, payment tracking |

---

## Tech Stack

### Backend
- ASP.NET Core 8 Web API
- Entity Framework Core 8 + SQL Server
- JWT Authentication + Refresh Tokens
- Clean Architecture (Domain → Application → Infrastructure → API)
- AutoMapper · FluentValidation · Serilog · SignalR · ClosedXML
- Swagger / OpenAPI documentation

### Frontend
- React 18 + Vite
- Tailwind CSS 3 (Dark Mode)
- Zustand (state management)
- Recharts (analytics)
- SignalR client (live notifications)
- React Router v6

---

## Quick Start

### Prerequisites
- .NET 8 SDK
- SQL Server (or LocalDB)
- Node.js 18+

### Backend

```bash
cd backend

# Restore packages
dotnet restore

# Update appsettings.json connection string if needed
# Default: (localdb)\mssqllocaldb;Database=ERPSystemDb

# Run (auto-applies migrations + seeds data)
dotnet run --project ERP.API
```

API available at: `https://localhost:7001`
Swagger UI: `https://localhost:7001/swagger`

### Frontend

```bash
cd frontend/erp-client

npm install
npm run dev
```

App available at: `http://localhost:3000`

---

## Demo Credentials

| Role | Email | Password |
|------|-------|----------|
| Admin | admin@erp.com | Admin@123 |
| HR | hr@erp.com | Hr@123456 |
| Accountant | accountant@erp.com | Account@123 |
| Warehouse | warehouse@erp.com | Warehouse@123 |

---

## Project Structure

```
ERP-System/
├── backend/
│   ├── ERP.Domain/              # Entities, Enums (no dependencies)
│   ├── ERP.Application/         # DTOs, Interfaces, Validators, AutoMapper
│   ├── ERP.Infrastructure/      # EF Core, Repositories, Services, Hubs
│   └── ERP.API/                 # Controllers, Middleware, Program.cs
│
└── frontend/
    └── erp-client/
        └── src/
            ├── components/      # Layout, Common UI
            ├── pages/           # HR, Accounting, Inventory, Installments
            ├── services/        # Axios API wrappers
            ├── store/           # Zustand state
            └── utils/           # Helpers
```

---

## API Endpoints

### Authentication
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/auth/login` | Login |
| POST | `/api/auth/register` | Register (Admin only) |
| POST | `/api/auth/refresh` | Refresh JWT token |
| POST | `/api/auth/logout` | Logout |

### HR Module
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET/POST | `/api/hr/employees` | List / Create employees |
| GET/PUT/DELETE | `/api/hr/employees/{id}` | Get / Update / Delete |
| GET | `/api/hr/attendance?month=&year=` | Monthly attendance |
| POST | `/api/hr/attendance/upload` | Upload Excel file |
| GET/POST | `/api/hr/salary/calculate` | Calculate salaries |
| GET | `/api/hr/salary/export` | Export to Excel |

### Accounting Module
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/accounting/accounts/tree` | Full account tree |
| POST | `/api/accounting/accounts` | Create account |
| GET/POST | `/api/accounting/journalentries` | Journal entries |
| POST | `/api/accounting/journalentries/{id}/post` | Post entry |
| GET | `/api/accounting/reports/trial-balance` | Trial balance |
| GET | `/api/accounting/reports/income-statement` | P&L statement |

### Inventory Module
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET/POST | `/api/inventory/products` | Products |
| GET | `/api/inventory/products/low-stock` | Low stock alert |
| POST | `/api/inventory/transactions` | Stock transaction |
| GET | `/api/inventory/products/summary` | Dashboard summary |

### Installments Module
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET/POST | `/api/installments/clients` | Clients |
| GET/POST | `/api/installments/apartments` | Apartments |
| POST | `/api/installments/plans` | Create installment plan |
| GET | `/api/installments/upcoming` | Upcoming installments |
| GET | `/api/installments/overdue` | Overdue installments |
| POST | `/api/installments/payments` | Record payment |

---

## Excel Attendance Format

The system reads fingerprint machine exports. Required columns:

| Column | Content | Example |
|--------|---------|---------|
| A | Employee Code | EMP001 |
| B | Date | 2025-01-15 |
| C | Check In | 08:30 |
| D | Check Out | 17:00 |

---

## ERD Summary

```
User ──────────────────────────────────────────────────
HR:   Department ──< Employee >── OvertimeRule
               Employee ──< Attendance
               Employee ──< Salary

Accounting: AccountCategory ──< Account (self-ref tree)
            Account ──< JournalEntryLine >── JournalEntry
            FiscalMonth ──< JournalEntry

Inventory:  Category ──< Product >── Supplier
            Warehouse ──< Product
            Product ──< StockTransaction

Installments: Client ──< Apartment ──< InstallmentPlan ──< Installment ──< Payment
```

---

## Features

- [x] JWT Authentication + Refresh Tokens
- [x] Role-Based Authorization (Admin, HR, Accountant, WarehouseManager)
- [x] Dark / Light Mode
- [x] Responsive Dashboard
- [x] Excel Upload (Attendance)
- [x] Excel Export (Salary, Attendance, Inventory, Accounting)
- [x] Real-time Notifications via SignalR
- [x] Swagger API Documentation
- [x] Soft Delete (all entities)
- [x] Global Exception Handling Middleware
- [x] Request Logging Middleware
- [x] FluentValidation
- [x] AutoMapper
- [x] Seed Data (demo users, departments, employees, accounts, products, installments)
- [x] Pagination on all lists
- [x] Search on all modules
- [x] Low Stock Alerts
- [x] Overdue Installment Tracking

---

## Future AI Features

1. **Smart Salary Anomaly Detection** — Flag unusual attendance patterns
2. **Demand Forecasting** — ML model to predict inventory needs
3. **OCR Attendance Import** — Auto-extract from scanned timesheets
4. **Chatbot Assistant** — Natural language queries for reports
5. **Payment Risk Scoring** — Predict installment default probability
6. **Auto Journal Suggestions** — AI-suggested account mappings
