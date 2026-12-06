# Campus Equipment Borrowing System

A campus inventory and borrowing system for tracking equipment, managing borrowers, and handling the borrow/return workflow with overdue tracking and a dashboard overview.

## Course Information

- Course: Applications Development & Emerging Technologies (ADET) - Final Project
- School: Polytechnic University of the Philippines
- Section: BSCS 3-5
- Academic Year: 2026-2027
- Professor: Prof. Bedis M. Severino

## Group Members

- Mac Lozano
- Gabriel Brillo
- Isaiah Cañas
- Rikki Celestial
- Jarmenkel Limon

## Tech Stack

- ASP.NET Core MVC
- Entity Framework Core
- SQLite
- Bootstrap 5

## Features

- Equipment inventory
- Borrower management
- Borrowing and returning workflow
- Overdue tracking
- Dashboard

## How to Run

```bash
cd EquipmentBorrowing
dotnet run
```

Then open the URL shown in the console (e.g. `http://localhost:5000`).

## How to Reset the Database

Delete the SQLite file and restart the app — the schema is recreated via migrations and the seed data is restored automatically:

```bash
rm equipment.db
dotnet run
```

## Entities & Relationships

| Entity | Fields | Relationships |
|---|---|---|
| **Category** | Id, Name (unique), Description | One Category → many Equipment |
| **Equipment** | Id, Name, AssetTag (unique), CategoryId, Description, Condition, Status, DateAcquired | Many Equipment → one Category; one Equipment → many BorrowRecords |
| **Borrower** | Id, FullName, IdNumber (unique), BorrowerType, Email, ContactNumber, Department | one Borrower → many BorrowRecords |
| **BorrowRecord** | Id, EquipmentId, BorrowerId, DateBorrowed, DueDate, DateReturned, ConditionOnReturn, Remarks | many BorrowRecord → one Equipment, one Borrower |

- All foreign keys use `DeleteBehavior.Restrict`.
- Enums (`Condition`, `Status`, `BorrowerType`, `ConditionOnReturn`) are stored as strings.
- `BorrowRecord.IsOverdue` and `BorrowRecord.DisplayStatus` are non-mapped computed properties.
- Unique indexes: `Category.Name`, `Equipment.AssetTag`, `Borrower.IdNumber`.

## Business Rules

1. Only equipment with status **Available** can be borrowed; the borrow form lists only available items.
2. `DueDate` must be on or after `DateBorrowed` (validated server-side and client-side).
3. A borrower may have at most **3 active (unreturned)** borrow records — the 4th is blocked with a friendly error.
4. Creating a borrow record sets the equipment status to **Borrowed**.
5. Returning a record sets `DateReturned = today`. If the condition on return is **Damaged**, the equipment becomes **Under Maintenance / Damaged**; otherwise it becomes **Available** and its condition is updated. Both rows are saved in a single `SaveChanges`.
6. A record that is already returned cannot be returned again and cannot be edited.
7. Deleting a Category with equipment, or Equipment/Borrowers with borrow records, is blocked with a friendly message.
8. Equipment that is currently **Borrowed** cannot be manually edited to a different status.

## Pages

- **Dashboard** (`/`): summary cards, overdue records table, 5 most recent borrow records, Quick Borrow button.
- **Equipment**: search by name/asset tag, filter by category and status, colored status badges, Quick Borrow on available rows.
- **Categories**: equipment count per category.
- **Borrowers**: search by name or ID number; details page shows borrow history.
- **Borrow Records**: filter tabs (All / Active / Overdue / Returned), search, borrow form, details, and return flow with overdue highlighting (`Overdue by N days`).
