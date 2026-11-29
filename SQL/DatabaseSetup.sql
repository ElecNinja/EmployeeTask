-- Employee Management API - Database Setup


-- 1. Create database if it doesn't exist
IF DB_ID('TrainingCRUDDB') IS NULL
BEGIN
    EXEC('CREATE DATABASE TrainingCRUDDB');
END
GO

USE TrainingCRUDDB;
GO

-- 2. Create Employees table if it doesn't exist
IF OBJECT_ID('dbo.Employees', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Employees
    (
        ID INT IDENTITY(1,1) PRIMARY KEY,
        FirstName NVARCHAR(50) NOT NULL,
        LastName NVARCHAR(50) NOT NULL,
        Email NVARCHAR(100) NOT NULL,
        Position NVARCHAR(100) NOT NULL
    );
END
GO


-- 3. Stored Procedures


-- Get all employees
CREATE OR ALTER PROCEDURE dbo.GetEmployees
AS
BEGIN
    SELECT ID, FirstName, LastName, Email, Position
    FROM dbo.Employees;
END;
GO

-- Get employee by ID
CREATE OR ALTER PROCEDURE dbo.GetEmployeeByID
    @ID INT
AS
BEGIN
    SELECT ID, FirstName, LastName, Email, Position
    FROM dbo.Employees
    WHERE ID = @ID;
END;
GO

-- Insert employee
CREATE OR ALTER PROCEDURE dbo.InsertEmployee
    @FirstName NVARCHAR(50),
    @LastName NVARCHAR(50),
    @Email NVARCHAR(100),
    @Position NVARCHAR(100)
AS
BEGIN
    INSERT INTO dbo.Employees
        (FirstName, LastName, Email, Position)
    VALUES
        (@FirstName, @LastName, @Email, @Position);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS NewEmployeeID;
END;
GO

-- Update employee
CREATE OR ALTER PROCEDURE dbo.UpdateEmployee
    @ID INT,
    @FirstName NVARCHAR(50),
    @LastName NVARCHAR(50),
    @Email NVARCHAR(100),
    @Position NVARCHAR(100)
AS
BEGIN
    UPDATE dbo.Employees
    SET
        FirstName = @FirstName,
        LastName = @LastName,
        Email = @Email,
        Position = @Position
    WHERE ID = @ID;

    SELECT @@ROWCOUNT AS RowsAffected;
END;
GO

-- Delete employee
CREATE OR ALTER PROCEDURE dbo.DeleteEmployee
    @ID INT
AS
BEGIN
    DELETE FROM dbo.Employees
    WHERE ID = @ID;

    SELECT @@ROWCOUNT AS RowsAffected;
END;
GO