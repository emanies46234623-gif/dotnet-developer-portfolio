# Patient Record Manager with ADO.NET

A small C# WinForms database application demonstrating SQL Server connectivity and CRUD operations for patient records.

## Tech Stack
- C#
- .NET Framework 4.7.2
- Windows Forms
- ADO.NET (`System.Data.SqlClient`)
- SQL Server LocalDB

## Features
- Load patient records into a DataGridView
- Insert patient records
- Update patient records
- Delete patient records
- Basic exception handling around database operations

## Database
The original project used a local SQL Server `.mdf` database file, which is intentionally excluded from this GitHub-ready copy. The application code expects a `Patient_Detail` table with fields for ID, Name, Age, and Disease.

## Important Portfolio Note
This is a focused ADO.NET learning project. A production version should use parameterized SQL, configuration-based connection strings, input validation, `using` statements for disposable database objects, and a separate repository/data-access layer.

## Local Setup
1. Run `database.sql` against SQL Server LocalDB.
2. Open the solution in Visual Studio.
3. Run the application.

The portfolio copy uses a LocalDB database name instead of a machine-specific absolute file path.
