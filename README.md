# Fitness Club Membership System

## Overview
This project is a **Gym Membership System** built as part of a SQL relational database assignment.  
It demonstrates database modeling, normalization, constraints, CRUD operations, joins, views, and integration with a .NET Console Application using Entity Framework Core.

The system is designed to resemble a **realistic gym backend**, supporting:
- Users and accounts
- Memberships and membership types
- Gym classes and schedules
- Class enrollments
- Equipment tracking
- Roles and basic access control

---

## Technologies Used
- **SQL Server / SQL Server Express**
- **T-SQL**
- **.NET Console Application**
- **Entity Framework Core**
- **GitHub for version control**

---

## Database Design
The database follows **3rd Normal Form (3NF)** and uses proper relational modeling.

### Key Features
- **14 tables**
- **Primary Keys in every table**
- **Foreign Key constraints for all relationships**
- **Many-to-many relationship** via `ClassEnrollment`
- **UNIQUE constraints** (e.g. email, role names, membership type names)
- **CHECK constraints** for data validity (dates, capacity, amounts)
- **DEFAULT constraints** for timestamps and active flags

### Core Tables
- `User`
- `Account`
- `Role`
- `Membership`
- `MembershipType`
- `Class`
- `ClassSchedule`
- `ClassEnrollment`
- `Equipment`
- `Payment`
- `CheckIn`

---

## ER Diagram
An ER diagram is included in the repository and matches the final database schema.


---

## SQL Script Structure
/SQL Queries/
│
├── 01_CreateDatabase.sql
├── 02_CreateTables.sql
├── 03_SeedData.sql
├── 04_CRUD_Insert.sql
├── 05_CRUD_Select.sql
├── 06_CRUD_Update.sql
├── 07_CRUD_Delete.sql
├── 08_Joins_Queries.sql
├── 09_Views_NextWeek.sql
└── 10_StoredProcedures_NextWeek.sql


---

## Script Execution Order (IMPORTANT)
Run the SQL files **in this exact order**:

1. `01_CreateDatabase.sql`
2. `02_CreateTables.sql`
3. `03_SeedData.sql`
4. `04_CRUD_Insert.sql`
5. `05_CRUD_Select.sql`
6. `06_CRUD_Update.sql`
7. `07_CRUD_Delete.sql`
8. `08_Joins_Queries.sql`
9. `09_Views_NextWeek.sql`
10. `10_StoredProcedures_NextWeek.sql`

This ensures that:
- Tables exist before inserts
- Seed data is available before joins
- Views and procedures reference valid tables

---

## Seed Data
The database includes **30+ rows of meaningful test data**, including:
- Roles (`Customer`, `Staff`, `Trainer`)
- Membership types (`Basic`, `Premium`, `VIP`)
- 30 users
- Accounts (1 per user)
- Active memberships
- Classes and schedules
- Equipment

Seed data is written to be **safe to re-run** using `IF NOT EXISTS` and `LEFT JOIN` checks to avoid duplicates.

---

## CRUD Coverage
CRUD operations are demonstrated using SQL scripts:

### Insert
- Create classes and schedules
- Create users, accounts, memberships

### Select
- Simple selects
- Filtered queries
- Joined queries across multiple tables

### Update
- Update user information
- Upgrade membership
- Change roles
- Modify class schedules

### Delete
- Controlled deletes in correct FK order
- Demonstrates understanding of referential integrity

---

## Joins & Queries (VG Level)
The project includes advanced queries:
- **JOINs across 3+ tables**
- **LEFT JOINs** to handle missing relationships
- Queries answering real questions such as:
  - Which users are enrolled in which classes?
  - What membership does each user have?
  - Upcoming scheduled classes

---

## Views (Planned / Partially Implemented)
Views are defined to simplify complex queries:
- `v_UsersWithAccountAndRole`
- `v_UpcomingClassSchedule`

These are placed in `09_Views_NextWeek.sql` and documented for future expansion.

---

## Stored Procedures (Planned / Bonus)
Stored procedures demonstrate:
- Transactions
- Multi-step inserts
- Business rules enforcement

Examples:
- Create user + account + membership
- Enroll user in class
- Upgrade membership


## Console Application

A .NET Console Application is included as a **VG bonus**.

### Features
- Connects to SQL Server using Entity Framework Core
- Interactive menu system
- Login & signup flow
- Class browsing and enrollment
- Membership status and upgrades
- Equipment listing

### Important Note
When running the console application:
- **You must create an account first**
- Login requires **email + password**
- Passwords are stored as placeholders (hashing planned)

---

## Security Notes
- Password hashing is intentionally simplified for this assignment
- User management and security are planned for future improvements

---

## Reflection & Future Improvements
If expanded further, the system could include:
- Real password hashing
- Role-based authorization
- Payment processing logic
- Web frontend
- More detailed reporting views
