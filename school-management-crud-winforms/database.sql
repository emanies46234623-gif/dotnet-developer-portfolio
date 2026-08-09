IF DB_ID('SchoolManagementDb') IS NULL
    CREATE DATABASE SchoolManagementDb;
GO

USE SchoolManagementDb;
GO

IF OBJECT_ID('dbo.Student', 'U') IS NULL
CREATE TABLE dbo.Student
(
    RegNo VARCHAR(20) PRIMARY KEY,
    FirstName VARCHAR(50),
    LastName VARCHAR(50),
    EnrollmentDate DATE
);
GO

IF OBJECT_ID('dbo.Teacher', 'U') IS NULL
CREATE TABLE dbo.Teacher
(
    TeacherID VARCHAR(20) PRIMARY KEY,
    Name VARCHAR(50),
    Subject VARCHAR(50),
    Qualification VARCHAR(50)
);
GO

IF OBJECT_ID('dbo.Course', 'U') IS NULL
CREATE TABLE dbo.Course
(
    CourseCode VARCHAR(20) PRIMARY KEY,
    CourseName VARCHAR(50),
    CreditHours INT
);
GO

IF OBJECT_ID('dbo.Department', 'U') IS NULL
CREATE TABLE dbo.Department
(
    DepartmentID VARCHAR(20) PRIMARY KEY,
    DepartmentName VARCHAR(50),
    Location VARCHAR(50)
);
GO
