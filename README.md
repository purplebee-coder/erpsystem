# Enterprise ERP System (Billing, Inventory, and Accounting)

A complete, enterprise-grade Enterprise Resource Planning (ERP) system designed for Billing, Inventory Management, and Double-entry Accounting. Built using ASP.NET Core 9, Web API, Entity Framework Core 9, SQL Server, and a mobile-responsive Bootstrap 5 UI.

## Architecture

This solution implements **Clean Architecture** patterns combined with DDD (Domain-Driven Design) principles. The dependencies flow strictly inward:

```
[ ERP.Web (Bootstrap 5 MVC) ]
            │
            ▼ (JWT Secure HTTP REST Claims)
   [ ERP.API (Web API) ]
      │             │
      ▼             ▼
[ ERP.Persistence ] [ ERP.Infrastructure ]
      │             │
      ▼             ▼
   [ ERP.Application ]
            │
            ▼
    [ ERP.Domain ] (Entities & Specs)
```

1. **ERP.Domain**: Core enterprise entities, structures, and common base properties.
2. **ERP.Shared**: Request/Response wrapper models, parameters, and common serializable DTOs.
3. **ERP.Application**: Mappings, validators, interfaces, and primary services (Invoice, Auth).
4. **ERP.Persistence**: DbContext, Entity Fluent API, Generic Repositories, Unit of Work, and DB Migrations.
5. **ERP.API**: Web API controllers, API versioning, JWT Bearer Token Security, Swagger UI, and Global Exception Middleware.
6. **ERP.Web**: MVC front-end application, proxy API service agent, Chart.js integrations, jQuery DataTables pagination, and invoice printing.

---

## Features Implemented

- **Secure JWT Session Integration**: Secured client session tokens inside secure `HttpOnly` Cookies.
- **Master Lists**: Company details, branch routing, customer ledgers, product catalog sub-categories, taxes, warehouses.
- **Real-Time POS Billing**: Select2 search-as-you-type product additions, tax/discount sums, cash change math, and printable tax receipts.
- **Double-Entry Ledger Postings**: Automatic double-entry Voucher journal entries mapping debits/credits on invoicing.
- **Inventory Stock Ledger**: Stock ledgers tracking stock levels, preventing negative inventory sales.
- **Interactive Metrics Dashboard**: Quick count cards, operational charts, and top-selling product logs.
- **Tabular Lists**: jQuery DataTables server-side pagination, sorting, and text-based column filter matches.
- **Export Reports**: EPPlus-based Excel spreadsheets downloaded on click.
- **Responsive Layout**: Light and Dark mode toggles with theme state preservation.

---

## Seeding & Credentials

The system seeds the database automatically upon startup. You can log in using:

- **Admin Account**: `admin@erp.com`
- **Password**: `Admin@123`
- **Role**: `Super Admin`

---

## Installation & Launch Guide

### Prerequisites
- .NET 9 SDK
- SQL Server (LocalDB instance `(localdb)\mssqllocaldb` is configured by default)

### 1. Restore and Build
Run the following from the root workspace:
```bash
dotnet restore
dotnet build
```

### 2. Startup Applications
Run the API project and then the MVC Web project:

#### Start API:
```bash
dotnet run --project ERP.API
```
*Note:* The API Swagger explorer will launch at `https://localhost:7196/swagger/index.html`.

#### Start MVC Web Portal:
```bash
dotnet run --project ERP.Web
```
*Note:* Open `https://localhost:7197` in your browser to view the login screen and enter the admin credentials.
