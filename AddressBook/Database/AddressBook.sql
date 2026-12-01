/* ============================================================
   Адресная книга: создание базы данных и таблиц (SQL Server)
   Запускать в SSMS, подключившись к НУЖНОМУ экземпляру (например .\ADDRESSBOOK).
   Скрипт можно запускать повторно: существующее он не трогает.
   Учётные записи (admin / user) и тестовые контакты программа
   создаёт сама при первом запуске.
   ============================================================ */

IF DB_ID(N'AddressBook') IS NULL
    CREATE DATABASE AddressBook COLLATE Cyrillic_General_CI_AS;
GO

USE AddressBook;
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
CREATE TABLE dbo.Users (
    Id           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
    Login        NVARCHAR(32)  NOT NULL CONSTRAINT UQ_Users_Login UNIQUE,
    PasswordHash NVARCHAR(100) NOT NULL,
    Salt         NVARCHAR(50)  NOT NULL,
    Role         NVARCHAR(10)  NOT NULL CONSTRAINT CK_Users_Role CHECK (Role IN (N'Admin', N'User'))
);
GO

IF OBJECT_ID(N'dbo.Groups', N'U') IS NULL
CREATE TABLE dbo.Groups (
    Id   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Groups PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL CONSTRAINT UQ_Groups_Name UNIQUE
);
GO

IF OBJECT_ID(N'dbo.Contacts', N'U') IS NULL
CREATE TABLE dbo.Contacts (
    Id         INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Contacts PRIMARY KEY,
    LastName   NVARCHAR(60)  NOT NULL,
    FirstName  NVARCHAR(60)  NOT NULL,
    MiddleName NVARCHAR(60)  NULL,
    Phone      NVARCHAR(20)  NULL,
    Email      NVARCHAR(80)  NULL,
    City       NVARCHAR(60)  NULL,
    Street     NVARCHAR(80)  NULL,
    House      NVARCHAR(10)  NULL,
    Apartment  NVARCHAR(10)  NULL,
    GroupId    INT NULL CONSTRAINT FK_Contacts_Groups REFERENCES dbo.Groups(Id) ON DELETE SET NULL,
    Notes      NVARCHAR(500) NULL
);
GO

INSERT INTO dbo.Groups (Name)
SELECT v.Name FROM (VALUES (N'Семья'), (N'Друзья'), (N'Работа'), (N'Другое')) AS v(Name)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Groups g WHERE g.Name = v.Name);
GO
