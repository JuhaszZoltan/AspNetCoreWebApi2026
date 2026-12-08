-- Iskolai sportnap (SportsDay): a 11.6 „C” feladatsorhoz.
-- SQL Server (LocalDB) szkript. Minden név és adat kitalált.

USE master;
GO

IF DB_ID(N'SportsDay') IS NOT NULL
BEGIN
    ALTER DATABASE SportsDay SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE SportsDay;
END
GO

CREATE DATABASE SportsDay;
GO

USE SportsDay;
GO

CREATE TABLE Teams (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ClassName NVARCHAR(10) NOT NULL
);
GO

-- HigherIsBetter: 1 = a nagyobb eredmény a jobb (méter), 0 = a kisebb (másodperc).
CREATE TABLE Events (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(40) NOT NULL,
    Unit NVARCHAR(5) NOT NULL,
    HigherIsBetter BIT NOT NULL
);
GO

CREATE TABLE Results (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    EventId INT NOT NULL,
    TeamId INT NOT NULL,
    StudentName NVARCHAR(60) NOT NULL,
    Score DECIMAL(6, 2) NOT NULL,
    CONSTRAINT FK_Results_Events FOREIGN KEY (EventId) REFERENCES Events (Id),
    CONSTRAINT FK_Results_Teams FOREIGN KEY (TeamId) REFERENCES Teams (Id)
);
GO

INSERT INTO Teams (ClassName) VALUES
(N'9.A'), (N'9.B'), (N'10.A'), (N'10.B');
GO

INSERT INTO Events (Name, Unit, HigherIsBetter) VALUES
(N'60 m síkfutás', N'mp', 0),
(N'Távolugrás', N'm', 1),
(N'Kislabdahajítás', N'm', 1),
(N'800 m futás', N'mp', 0),
(N'Súlylökés', N'm', 1);
GO

INSERT INTO Results (EventId, TeamId, StudentName, Score) VALUES
(1, 1, N'Balogh Dávid', 8.12),
(1, 2, N'Farkas Nóra', 9.05),
(1, 3, N'Kiss Bálint', 7.95),
(1, 4, N'Lakatos Réka', 8.74),
(1, 4, N'Mészáros Ákos', 8.12),
(2, 1, N'Fodor Panna', 4.21),
(2, 3, N'Kiss Bálint', 5.37),
(2, 2, N'Simon Levente', 4.88),
(2, 4, N'Tóth Zsófia', 4.05),
(3, 1, N'Balogh Dávid', 52.40),
(3, 3, N'Horváth Emma', 38.75),
(3, 2, N'Simon Levente', 55.10),
(3, 4, N'Varga Olivér', 47.30),
(3, 1, N'Fodor Panna', 36.20),
(4, 2, N'Farkas Nóra', 165.30),
(4, 4, N'Lakatos Réka', 158.90),
(4, 3, N'Németh Bence', 149.75);
GO
