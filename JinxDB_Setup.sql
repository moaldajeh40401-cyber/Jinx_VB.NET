-- Jinx database setup (run once)
IF DB_ID('JinxDB') IS NULL CREATE DATABASE JinxDB;
GO
USE JinxDB;
GO
IF OBJECT_ID('dbo.Users') IS NULL
CREATE TABLE dbo.Users (
    UserID    INT IDENTITY(1,1) PRIMARY KEY,
    FullName  NVARCHAR(100) NOT NULL,
    Email     NVARCHAR(150) NOT NULL UNIQUE,
    Password  NVARCHAR(100) NOT NULL,
    Role      NVARCHAR(50)  NOT NULL,
    CreatedAt DATETIME      NOT NULL DEFAULT GETDATE()
);
GO
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = 'test@jinx.com')
INSERT INTO dbo.Users (FullName, Email, Password, Role)
VALUES ('Test User', 'test@jinx.com', '1234', 'Developer');
GO
SELECT UserID, FullName, Email, Password, Role FROM dbo.Users;
