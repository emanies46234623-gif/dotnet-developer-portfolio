IF DB_ID('PatientRecordsDb') IS NULL
    CREATE DATABASE PatientRecordsDb;
GO

USE PatientRecordsDb;
GO

IF OBJECT_ID('dbo.Patient_Detail', 'U') IS NULL
CREATE TABLE dbo.Patient_Detail
(
    ID INT IDENTITY(1,1) PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Age INT NOT NULL,
    Disease VARCHAR(150) NOT NULL
);
GO
