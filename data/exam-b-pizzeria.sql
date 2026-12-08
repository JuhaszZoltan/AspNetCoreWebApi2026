-- Pizzéria (Pizzeria): a 11.5 „B” feladatsorhoz.
-- SQL Server (LocalDB) szkript. Minden név és adat kitalált.

USE master;
GO

IF DB_ID(N'Pizzeria') IS NOT NULL
BEGIN
    ALTER DATABASE Pizzeria SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE Pizzeria;
END
GO

CREATE DATABASE Pizzeria;
GO

USE Pizzeria;
GO

CREATE TABLE Pizzas (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(40) NOT NULL,
    Price INT NOT NULL,
    IsVegetarian BIT NOT NULL
);
GO

CREATE TABLE Orders (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CustomerName NVARCHAR(60) NOT NULL,
    Address NVARCHAR(100) NOT NULL,
    OrderedAt DATETIME2(0) NOT NULL,
    IsDelivered BIT NOT NULL
);
GO

CREATE TABLE OrderItems (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    OrderId INT NOT NULL,
    PizzaId INT NOT NULL,
    Quantity INT NOT NULL,
    CONSTRAINT FK_OrderItems_Orders FOREIGN KEY (OrderId) REFERENCES Orders (Id),
    CONSTRAINT FK_OrderItems_Pizzas FOREIGN KEY (PizzaId) REFERENCES Pizzas (Id)
);
GO

INSERT INTO Pizzas (Name, Price, IsVegetarian) VALUES
(N'Margherita', 2490, 1),
(N'Sonkás', 2790, 0),
(N'Szalámis', 2890, 0),
(N'Gombás', 2690, 1),
(N'Hawaii', 3090, 0),
(N'Négysajtos', 3190, 1),
(N'Csípős kolbászos', 3290, 0),
(N'Zöldséges', 2890, 1);
GO

INSERT INTO Orders (CustomerName, Address, OrderedAt, IsDelivered) VALUES
(N'Kovács Lili', N'Petőfi utca 12.', '2027-03-01 18:05', 1),
(N'Szabó Márk', N'Kossuth tér 3.', '2027-03-01 18:40', 1),
(N'Tóth Eszter', N'Ady Endre utca 45/B', '2027-03-02 12:15', 1),
(N'Varga Bence', N'Rákóczi út 8.', '2027-03-02 19:30', 0),
(N'Kovács Lili', N'Petőfi utca 12.', '2027-03-03 17:50', 0),
(N'Nagy Ádám', N'Jókai utca 21.', '2027-03-03 20:10', 1);
GO

INSERT INTO OrderItems (OrderId, PizzaId, Quantity) VALUES
(1, 1, 2),
(1, 2, 1),
(2, 5, 1),
(3, 6, 2),
(3, 4, 1),
(3, 1, 1),
(4, 7, 3),
(4, 2, 2),
(5, 1, 1),
(5, 8, 1),
(6, 2, 2),
(6, 5, 1);
GO
