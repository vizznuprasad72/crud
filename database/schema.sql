-- Student Management Database Setup Script (Idempotent)
-- Target: Microsoft SQL Server (SQLEXPRESS / LocalDB / SQL Server)

IF DB_ID(N'damdom') IS NULL
BEGIN
    CREATE DATABASE [damdom];
END;
GO

USE [damdom];
GO

IF OBJECT_ID(N'dbo.Students', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Students
    (
        [Id]         INT            IDENTITY(1,1) NOT NULL,
        [Name]       NVARCHAR(100)  NOT NULL,
        [Age]        INT            NOT NULL,
        [Department] NVARCHAR(100)  NOT NULL,
        [Class]      NVARCHAR(100)  NOT NULL,
        CONSTRAINT [PK_Students] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [CK_Students_Age] CHECK ([Age] BETWEEN 1 AND 120)
    );
END;
GO
