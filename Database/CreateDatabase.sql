-- Sewing Production Database - SQL Server
-- Создание БД по ERD и словарю данных
-- Кодировка файла: UTF-8

SET NOCOUNT ON;
GO

IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = N'SewingProduction')
BEGIN
    CREATE DATABASE [SewingProduction] COLLATE Cyrillic_General_CI_AS;
END
GO

USE [SewingProduction];
GO

-- Удаление таблиц в порядке зависимостей (сначала дочерние)
IF OBJECT_ID(N'dbo.Заказанные_изделия', N'U') IS NOT NULL
    DROP TABLE dbo.[Заказанные_изделия];
GO
IF OBJECT_ID(N'dbo.Заказ', N'U') IS NOT NULL
    DROP TABLE dbo.[Заказ];
GO
IF OBJECT_ID(N'dbo.Фурнитура_изделия', N'U') IS NOT NULL
    DROP TABLE dbo.[Фурнитура_изделия];
GO
IF OBJECT_ID(N'dbo.Ткани_изделия', N'U') IS NOT NULL
    DROP TABLE dbo.[Ткани_изделия];
GO
IF OBJECT_ID(N'dbo.Склад_фурнитуры', N'U') IS NOT NULL
    DROP TABLE dbo.[Склад_фурнитуры];
GO
IF OBJECT_ID(N'dbo.Склад_ткани', N'U') IS NOT NULL
    DROP TABLE dbo.[Склад_ткани];
GO
IF OBJECT_ID(N'dbo.Изделие', N'U') IS NOT NULL
    DROP TABLE dbo.[Изделие];
GO
IF OBJECT_ID(N'dbo.Фурнитура', N'U') IS NOT NULL
    DROP TABLE dbo.[Фурнитура];
GO
IF OBJECT_ID(N'dbo.Окантовка', N'U') IS NOT NULL
    DROP TABLE dbo.[Окантовка];
GO
IF OBJECT_ID(N'dbo.Ткань', N'U') IS NOT NULL
    DROP TABLE dbo.[Ткань];
GO
IF OBJECT_ID(N'dbo.Пользователь', N'U') IS NOT NULL
    DROP TABLE dbo.[Пользователь];
GO

-- Пользователь
CREATE TABLE dbo.[Пользователь] (
    [Логин] NVARCHAR(100) NOT NULL PRIMARY KEY,
    [Пароль] NVARCHAR(256) NOT NULL,
    [Роль] NVARCHAR(50) NOT NULL CHECK ([Роль] IN (N'Заказчик', N'Менеджер', N'Кладовщик', N'Руководитель')),
    [Наименование] NVARCHAR(200) NULL
);

-- Ткань
CREATE TABLE dbo.[Ткань] (
    [Артикул] NVARCHAR(50) NOT NULL PRIMARY KEY,
    [Наименование] NVARCHAR(200) NOT NULL,
    [Цвет] NVARCHAR(100) NULL,
    [Рисунок] NVARCHAR(200) NULL,
    [Состав] NVARCHAR(200) NULL,
    [Ширина] DECIMAL(10,2) NOT NULL,
    [Длина] DECIMAL(10,2) NOT NULL,
    [Цена] DECIMAL(18,2) NOT NULL,
    [Изображение] NVARCHAR(500) NULL
);

-- Фурнитура
CREATE TABLE dbo.[Фурнитура] (
    [Артикул] NVARCHAR(50) NOT NULL PRIMARY KEY,
    [Наименование] NVARCHAR(200) NOT NULL,
    [Тип] NVARCHAR(100) NOT NULL,
    [Ширина] DECIMAL(10,2) NOT NULL,
    [Длина] DECIMAL(10,2) NULL,
    [Вес] DECIMAL(10,2) NULL,
    [Цена] DECIMAL(18,2) NOT NULL,
    [Изображение] NVARCHAR(500) NULL
);

-- Окантовка (справочник для конструктора)
CREATE TABLE dbo.[Окантовка] (
    [Артикул] NVARCHAR(50) NOT NULL PRIMARY KEY,
    [Наименование] NVARCHAR(200) NOT NULL,
    [Цвет] NVARCHAR(100) NULL,
    [Цена] DECIMAL(18,2) NOT NULL,
    [Изображение] NVARCHAR(500) NULL
);

-- Изделие
CREATE TABLE dbo.[Изделие] (
    [Артикул] NVARCHAR(50) NOT NULL PRIMARY KEY,
    [Наименование] NVARCHAR(200) NOT NULL,
    [Ширина] DECIMAL(10,2) NOT NULL,
    [Длина] DECIMAL(10,2) NOT NULL,
    [Изображение] NVARCHAR(500) NULL,
    [Комментарий] NVARCHAR(MAX) NULL
);

-- Ткани изделия (связь M:N)
CREATE TABLE dbo.[Ткани_изделия] (
    [Артикул_ткани] NVARCHAR(50) NOT NULL,
    [Артикул_изделия] NVARCHAR(50) NOT NULL,
    PRIMARY KEY ([Артикул_ткани], [Артикул_изделия]),
    FOREIGN KEY ([Артикул_ткани]) REFERENCES dbo.[Ткань]([Артикул]),
    FOREIGN KEY ([Артикул_изделия]) REFERENCES dbo.[Изделие]([Артикул])
);

-- Фурнитура изделия
CREATE TABLE dbo.[Фурнитура_изделия] (
    [Артикул_фурнитуры] NVARCHAR(50) NOT NULL,
    [Артикул_изделия] NVARCHAR(50) NOT NULL,
    [Размещение] NVARCHAR(500) NOT NULL,
    [Ширина] DECIMAL(10,2) NULL,
    [Длина] DECIMAL(10,2) NULL,
    [Поворот] DECIMAL(10,2) NULL,
    [Количество] INT NOT NULL DEFAULT 1,
    PRIMARY KEY ([Артикул_фурнитуры], [Артикул_изделия]),
    FOREIGN KEY ([Артикул_фурнитуры]) REFERENCES dbo.[Фурнитура]([Артикул]),
    FOREIGN KEY ([Артикул_изделия]) REFERENCES dbo.[Изделие]([Артикул])
);

-- Склад ткани
CREATE TABLE dbo.[Склад_ткани] (
    [Рулон] NVARCHAR(50) NOT NULL PRIMARY KEY,
    [Артикул_ткани] NVARCHAR(50) NOT NULL,
    [Ширина] DECIMAL(10,2) NOT NULL,
    [Длина] DECIMAL(10,2) NOT NULL,
    FOREIGN KEY ([Артикул_ткани]) REFERENCES dbo.[Ткань]([Артикул])
);

-- Склад фурнитуры
CREATE TABLE dbo.[Склад_фурнитуры] (
    [Партия] NVARCHAR(50) NOT NULL PRIMARY KEY,
    [Артикул_фурнитуры] NVARCHAR(50) NOT NULL,
    [Количество] INT NOT NULL,
    FOREIGN KEY ([Артикул_фурнитуры]) REFERENCES dbo.[Фурнитура]([Артикул])
);

-- Заказ
CREATE TABLE dbo.[Заказ] (
    [Номер] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Дата] DATE NOT NULL,
    [Этап_выполнения] NVARCHAR(50) NOT NULL,
    [Заказчик] NVARCHAR(100) NOT NULL,
    [Менеджер] NVARCHAR(100) NULL,
    [Стоимость] DECIMAL(18,2) NULL,
    FOREIGN KEY ([Заказчик]) REFERENCES dbo.[Пользователь]([Логин]),
    FOREIGN KEY ([Менеджер]) REFERENCES dbo.[Пользователь]([Логин])
);

-- Заказанные изделия
CREATE TABLE dbo.[Заказанные_изделия] (
    [Номер_заказа] INT NOT NULL,
    [Артикул_изделия] NVARCHAR(50) NOT NULL,
    [Количество] INT NOT NULL,
    PRIMARY KEY ([Номер_заказа], [Артикул_изделия]),
    FOREIGN KEY ([Номер_заказа]) REFERENCES dbo.[Заказ]([Номер]),
    FOREIGN KEY ([Артикул_изделия]) REFERENCES dbo.[Изделие]([Артикул])
);
GO

-- Начальные данные: окантовка
INSERT INTO dbo.[Окантовка] ([Артикул], [Наименование], [Цвет], [Цена], [Изображение])
VALUES
    (N'OK-01', N'Окантовка хлопковая', N'Белый', 50.00, NULL),
    (N'OK-02', N'Окантовка синтетическая', N'Чёрный', 45.00, NULL);

-- Тестовые пользователи
INSERT INTO dbo.[Пользователь] ([Логин], [Пароль], [Роль], [Наименование])
VALUES
    (N'manager', N'Manager1!', N'Менеджер', N'Менеджер Иванов'),
    (N'warehouse', N'Warehouse1!', N'Кладовщик', N'Кладовщик Петрова'),
    (N'director', N'Director1!', N'Руководитель', N'Директор Сидорова'),
    (N'customer', N'Customer1!', N'Заказчик', N'Заказчик Тестов');

GO
PRINT N'База данных SewingProduction создана успешно.';
GO
