-- Kerékpárkölcsönző (BikeRental): a 11.4 „A” feladatsorhoz.
-- SQL Server (LocalDB) szkript. Minden név és adat kitalált.

USE master;
GO

IF DB_ID(N'BikeRental') IS NOT NULL
BEGIN
    ALTER DATABASE BikeRental SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE BikeRental;
END
GO

CREATE DATABASE BikeRental;
GO

USE BikeRental;
GO

CREATE TABLE Stations (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL,
    District NVARCHAR(30) NOT NULL
);
GO

CREATE TABLE Bikes (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Code NVARCHAR(10) NOT NULL,
    BikeType NVARCHAR(20) NOT NULL,
    StationId INT NOT NULL,
    HourlyPrice INT NOT NULL,
    IsAvailable BIT NOT NULL,
    CONSTRAINT UQ_Bikes_Code UNIQUE (Code),
    CONSTRAINT FK_Bikes_Stations FOREIGN KEY (StationId) REFERENCES Stations (Id)
);
GO

INSERT INTO Stations (Name, District) VALUES
(N'Főtér', N'belváros'),
(N'Vasútállomás', N'belváros'),
(N'Egyetem', N'Újváros'),
(N'Strand', N'Tópart'),
(N'Kórház', N'Újváros');
GO

INSERT INTO Bikes (Code, BikeType, StationId, HourlyPrice, IsAvailable) VALUES
(N'B-001', N'városi', 1, 400, 1),
(N'B-002', N'városi', 1, 400, 0),
(N'B-003', N'trekking', 1, 600, 1),
(N'E-001', N'elektromos', 1, 1200, 1),
(N'B-004', N'városi', 2, 400, 1),
(N'B-005', N'trekking', 2, 600, 0),
(N'E-002', N'elektromos', 2, 1200, 0),
(N'E-003', N'elektromos', 2, 1500, 1),
(N'B-006', N'városi', 3, 350, 1),
(N'B-007', N'városi', 3, 350, 1),
(N'B-008', N'trekking', 3, 550, 1),
(N'E-004', N'elektromos', 3, 1200, 1),
(N'B-009', N'városi', 4, 450, 0),
(N'B-010', N'trekking', 4, 650, 1),
(N'E-005', N'elektromos', 4, 1500, 0),
(N'E-006', N'elektromos', 4, 1500, 1);
GO
