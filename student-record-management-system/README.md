# Student Record Management System

A C# WinForms academic project for managing student records with SQL Server LocalDB. It includes a splash screen, account signup/login flow, student CRUD operations, searching, and a DataGridView-based records interface.

## Tech Stack
- C#
- .NET Framework 4.7.2
- Windows Forms
- ADO.NET (`System.Data.SqlClient`)
- SQL Server LocalDB

## Features
- User signup and login UI
- Add, update, delete, and search student records
- Student fields such as department, program, semester, CGPA, email, contact, and enrollment date
- DataGridView display of stored records
- Splash/loading screen

## Database
The original coursework used a local `.mdf` SQL Server database. `SQLQuery1.sql` contains the table definitions used by the project. Local database binary files are intentionally excluded from this GitHub-ready copy.

## Important Portfolio Note
This is an academic/learning project rather than production-ready software. Before using the same patterns in a production application, the database access should be improved with parameterized queries, configuration-based connection strings, password hashing, validation, and a cleaner data-access layer.

## What This Demonstrates
- Practical C# WinForms development
- SQL CRUD operations with ADO.NET
- Form navigation and event-driven programming
- Basic authentication workflow
- Database-backed desktop application design

## Local Setup
1. Open SQL Server Management Studio or a LocalDB-compatible SQL client.
2. Run `database.sql` to create `StudentRecordManagementDb` and its tables.
3. Open the solution in Visual Studio and run the application.

The portfolio copy uses a LocalDB database name instead of a machine-specific absolute file path.
