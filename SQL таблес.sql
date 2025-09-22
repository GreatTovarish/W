IF NOT EXISTS (SELECT name FROM master.dbo.sysdatabases WHERE name = 'Promt')
BEGIN
    CREATE DATABASE Promt;
END
GO

USE Promt;
GO

CREATE TABLE Roles(
    RoleId INT IDENTITY(1,1) PRIMARY KEY,
    RoleName NVARCHAR(50) NOT NULL UNIQUE
);
GO

CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    [Password] NVARCHAR(255) NOT NULL,
    RoleId INT NOT NULL
);
GO

CREATE TABLE Products (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    [Name] NVARCHAR(100) NOT NULL,
    Price DECIMAL(10, 2) NOT NULL,
    [Description] NVARCHAR(MAX) NULL
);
GO

ALTER TABLE Users
    ADD CONSTRAINT FK_Roles FOREIGN KEY (RoleId)
    REFERENCES Roles(RoleId);
GO

-- Добавление ролей.  Исправлено для правильной вставки нескольких значений.
INSERT INTO Roles (RoleName) VALUES ('Admin'), ('Manager');
GO