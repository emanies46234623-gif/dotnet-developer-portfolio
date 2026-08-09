# School Management CRUD System

A C# WinForms + SQL Server academic project that manages multiple school entities through separate forms: students, teachers, courses, and departments.

## Tech Stack
- C#
- .NET Framework 4.7.2
- Windows Forms
- ADO.NET (`System.Data.SqlClient`)
- SQL Server LocalDB

## Features
- Student CRUD operations
- Teacher CRUD operations
- Course CRUD operations
- Department CRUD operations
- DataGridView-based record display
- Navigation between management forms

## Database
`SQLQuery1.sql` contains the schema/sample SQL used by the project. The original local `.mdf/.ldf` files are excluded from this GitHub-ready copy.

## Important Portfolio Note
The project was built as coursework and demonstrates hands-on database programming. For production use, replace string-concatenated SQL with parameterized commands, move connection strings to configuration, add validation, and separate UI and data-access concerns.

## What This Demonstrates
- Multi-form WinForms application structure
- SQL Server CRUD operations
- ADO.NET connections, commands, adapters, and DataTables
- Working with several related business entities

## Local Setup
1. Run `database.sql` against SQL Server LocalDB.
2. Open the solution in Visual Studio.
3. Run the application and add records through the forms.

The portfolio copy uses a LocalDB database name instead of a machine-specific absolute file path.
