# Personal Finance Manager (C# Windows Forms & SQL Server)

A complete, database-driven **Personal Finance Management** desktop application built using **C# (.NET Windows Forms)** and **Microsoft SQL Server**. This project demonstrates end-to-end relational database design, automated triggers, views, indexes, stored procedures, user-defined functions, and full CRUD GUI connectivity.

---

## Key Features
- **User Authentication & Registration:** Multi-user login and account creation powered by the `RegisterNewUser` stored procedure.
- **Live Financial Dashboard:** Real-time KPI cards calculating Total Income, Total Expense, and Net Balance via SQL Scalar Functions (`GetTotalIncome`, `GetTotalExpense`, `GetNetBalance`).
- **Income & Expense Management:** Complete Add, View, Update, Delete, and Search functionality with payment method tracking (`Cash`, `Bank Transfer`, `Debit Card`, `Credit Card`, `EasyPaisa`, `JazzCash`).
- **Budget Management & Over-Budget Alerts:** Category-wise budget limits with automated variance tracking (`CheckBudgetAlerts`).
- **Savings Goals Tracker:** Target savings tracking with quick deposit updates (`UpdateSavingsProgress`) and automatic status updates (`UpdateSavingsGoalStatus` trigger) when goals are achieved.
- **Automated Audit Trail:** Database triggers (`AfterInsertIncome`, `AfterInsertExpense`, `AfterDeleteExpense`) integrated with a SQL Sequence (`ReceiptNumber`) automatically log all financial activities into the `TRANSACTION` table.
- **Analytical Reports:** Date-range transaction filtering (`GetTransactionsByDateRange`), monthly cashflow summaries (`MonthlyCashflow`), and report snapshot archiving (`SaveReport`).

---

## Database Architecture (`PersonalFinanceDB`)
- **8 Normalized Tables (3NF):** `USER`, `CATEGORY`, `INCOME`, `EXPENSE`, `BUDGET`, `SAVINGS_GOAL`, `TRANSACTION`, `REPORT`
- **160 Pre-Populated Records:** Realistic Pakistani financial dataset (20 records per table)
- **Database Objects:**
  - **1 Sequence:** `ReceiptNumber` (starts at 1001)
  - **4 Non-Clustered Indexes:** Optimized query performance on UserID, CategoryID, and Dates
  - **3 Views:** `UserFinancialOverview`, `ExpenseCategorySummary`, `BudgetPerformance`
  - **4 Triggers:** `AfterInsertIncome`, `AfterInsertExpense`, `UpdateSavingsGoalStatus`, `AfterDeleteExpense`
  - **16 Stored Procedures:** Full CRUD and business logic execution
  - **10 User-Defined Functions:** 4 Scalar Functions, 3 Inline Table-Valued Functions, and 3 Multi-Statement Table-Valued Functions

---

## Folder Structure
```text
Personal-Finance-Manager/
├── CSharp_Source_Code/          # Complete Visual Studio C# Windows Forms project (.sln & Program.cs)
├── Database_Script/             # Complete SQL Server master script (PersonalFinanceDB_Complete.sql)
├── Screenshots/                 # UI screenshots of all 8 application screens
└── README.md                    # Project documentation
```

---

## How to Run Locally
1. **Database Setup:**
   - Open **SQL Server Management Studio (SSMS)**.
   - Open `Database_Script/PersonalFinanceDB_Complete.sql` and press **F5 (Execute)** to create `PersonalFinanceDB` along with all tables, records, triggers, views, procedures, and functions.
2. **Application Setup:**
   - Open the `.sln` file inside `CSharp_Source_Code/` using **Visual Studio**.
   - Press **F5** (or click **Start**) to launch the application.
3. **Login Credentials:**
   - **SQL Server Instance:** `.` or `localhost`
   - **Username:** `ahmed_khan`
   - **Password:** `1234`