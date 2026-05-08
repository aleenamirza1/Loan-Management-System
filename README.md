# 🏦 Loan Management System

A full-stack **Loan Management Web Application** built with **Angular 17** and **ASP.NET Core Web API (.NET 8)**. The system handles the complete loan lifecycle — from application submission to approval, EMI calculation, payment tracking, and admin management — all in one clean, intuitive platform.

---

## 🚀 Live Demo
> Coming soon

---

## 📸 Screenshots

> Add your screenshots in a `/screenshots` folder and update the paths below

| Dashboard | Loan Applications |
|-----------|------------------|
| ![Dashboard](screenshots/dashboard.png) | ![Applications](screenshots/applications.png) |

| EMI Calculator | Admin Panel |
|----------------|-------------|
| ![EMI](screenshots/emi.png) | ![Admin](screenshots/admin.png) |

| Loan Status | Payment History |
|-------------|----------------|
| ![Status](screenshots/status.png) | ![Payments](screenshots/payments.png) |

---

## ✨ Features

- 📝 **Loan Application & Approval** — Users apply for loans; admins review and approve/reject
- 📊 **Dashboard with Charts** — Visual summary of active loans, payments, and stats
- 🧮 **EMI Calculation** — Automatically calculates monthly installments based on amount, rate & tenure
- 👥 **User Management** — Manage borrower accounts and profiles
- 📍 **Loan Status Tracking** — Real-time status updates (Pending → Approved → Active → Closed)
- 💳 **Payment History** — Full record of all payments made against each loan
- 🛠️ **Admin Panel** — Dedicated admin interface to manage loans, users, and approvals

---

## 🛠️ Tech Stack

### Frontend
| Technology | Version |
|------------|---------|
| Angular | 17 |
| TypeScript | 5.x |
| Angular Material | Latest |
| Chart.js | Latest |

### Backend
| Technology | Version |
|------------|---------|
| ASP.NET Core Web API | .NET 8 |
| Entity Framework Core | 8.x |
| SQL Server | Latest |
| JWT Bearer Authentication | Latest |

---

## 📁 Project Structure

```
LoanManagementSystem/
├── frontend/                  # Angular 17 application
│   ├── src/
│   │   ├── app/
│   │   │   ├── components/
│   │   │   │   ├── dashboard/
│   │   │   │   ├── loan-application/
│   │   │   │   ├── emi-calculator/
│   │   │   │   ├── payment-history/
│   │   │   │   └── admin/
│   │   │   ├── services/
│   │   │   ├── models/
│   │   │   └── guards/
│   └── package.json
│
└── backend/                   # ASP.NET Core Web API
    ├── Controllers/
    │   ├── AuthController.cs
    │   ├── LoanController.cs
    │   ├── PaymentController.cs
    │   └── AdminController.cs
    ├── Data/
    ├── DTOs/
    ├── Models/
    │   ├── Loan.cs
    │   ├── Payment.cs
    │   └── User.cs
    ├── Services/
    │   └── EMICalculatorService.cs
    └── appsettings.json
```

---

## ⚙️ Getting Started

### Prerequisites
- Node.js v18+
- Angular CLI 17
- .NET 8 SDK
- SQL Server

---

### 🔧 Backend Setup

```bash
cd backend

# Restore packages
dotnet restore

# Update appsettings.json with your connection string
# "ConnectionStrings": { "DefaultConnection": "your-sql-server-connection" }

# Run migrations
dotnet ef database update

# Start the API
dotnet run
```

> API runs on `https://localhost:5001`

---

### 🎨 Frontend Setup

```bash
cd frontend

# Install dependencies
npm install

# Start the dev server
ng serve
```

> App runs on `http://localhost:4200`

---

## 🔑 Environment Variables

In `backend/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "your-sql-server-string"
  },
  "JWT": {
    "Key": "your-secret-key",
    "Issuer": "your-issuer",
    "Audience": "your-audience"
  }
}
```

---

## 📡 API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/auth/register` | Register new user |
| POST | `/api/auth/login` | Login & get token |
| GET | `/api/loans` | Get all loans |
| POST | `/api/loans/apply` | Submit loan application |
| PUT | `/api/loans/{id}/approve` | Approve a loan (Admin) |
| PUT | `/api/loans/{id}/reject` | Reject a loan (Admin) |
| GET | `/api/loans/{id}/status` | Get loan status |
| GET | `/api/payments/{loanId}` | Get payment history |
| POST | `/api/payments` | Record a payment |
| GET | `/api/emi/calculate` | Calculate EMI |
| GET | `/api/admin/users` | Get all users (Admin) |
| GET | `/api/dashboard` | Get dashboard stats |

---

## 🧮 EMI Formula

```
EMI = [P × R × (1+R)^N] / [(1+R)^N - 1]

Where:
  P = Principal loan amount
  R = Monthly interest rate (Annual Rate / 12 / 100)
  N = Loan tenure in months
```

---

## 🔄 Loan Lifecycle

```
User Applies for Loan
        ↓
Status: PENDING
        ↓
Admin Reviews Application
        ↓
   ┌────┴────┐
APPROVED   REJECTED
   ↓
Status: ACTIVE
   ↓
User Makes Monthly Payments (EMI)
   ↓
Status: CLOSED ✅
```

---

## 👩‍💻 Author

**Aleena Mirza**
- GitHub: [@aleenamirza1](https://github.com/aleenamirza1)

---

## 📄 License

This project is open source and available under the [MIT License](LICENSE).

---

⭐ If you found this project helpful, please give it a star!
