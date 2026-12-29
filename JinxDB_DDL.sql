-- =============================================
-- JinxDB - DDL (database structure only, no data)
-- Server: (localdb)\MSSQLLocalDB
-- =============================================

CREATE DATABASE JinxDB;
GO

USE JinxDB;
GO

-- Users: everyone who can sign in to Jinx
CREATE TABLE [dbo].[Users]
(
    [UserID]    INT            NOT NULL PRIMARY KEY IDENTITY(1,1),
    [FullName]  NVARCHAR(100)  NOT NULL,
    [Email]     NVARCHAR(150)  NOT NULL UNIQUE,
    [Password]  NVARCHAR(100)  NOT NULL,
    [Role]      NVARCHAR(50)   NOT NULL,   -- QA Engineer / Developer / Project Manager
    [CreatedAt] DATETIME       NOT NULL DEFAULT GETDATE()
);
GO
