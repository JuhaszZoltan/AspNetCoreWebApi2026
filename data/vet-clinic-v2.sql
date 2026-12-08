-- Állatorvosi rendelő, 2. változat (VetClinic): az 5.6 feladathoz. SQL Server (LocalDB) szkript.
-- A gazdik külön táblába kerültek, és új tábla tárolja a rendelési alkalmakat.
-- Minden név és adat kitalált.

USE master;
GO

IF DB_ID(N'VetClinic') IS NOT NULL
BEGIN
    ALTER DATABASE VetClinic SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE VetClinic;
END
GO

CREATE DATABASE VetClinic;
GO

USE VetClinic;
GO

CREATE TABLE Owners (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(60) NOT NULL,
    Phone NVARCHAR(20) NULL
);
GO

CREATE TABLE Patients (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(40) NOT NULL,
    Species NVARCHAR(20) NOT NULL,
    BirthDate DATE NOT NULL,
    WeightKg DECIMAL(5, 2) NOT NULL,
    OwnerId INT NOT NULL,
    IsVaccinated BIT NOT NULL,
    CONSTRAINT FK_Patients_Owners FOREIGN KEY (OwnerId) REFERENCES Owners (Id)
);
GO

CREATE TABLE Visits (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    PatientId INT NOT NULL,
    VisitDate DATE NOT NULL,
    Reason NVARCHAR(100) NOT NULL,
    Fee INT NOT NULL,
    CONSTRAINT FK_Visits_Patients FOREIGN KEY (PatientId) REFERENCES Patients (Id)
);
GO

INSERT INTO Owners (Name, Phone) VALUES
(N'Kiss Andrea', N'+36 30 123 4567'),
(N'Horváth Péter', N'+36 20 765 4321'),
(N'Molnár Zsófia', NULL),
(N'Balogh István', N'+36 70 111 2222'),
(N'Szűcs Gábor', N'+36 30 999 8888'),
(N'Lakatos Éva', NULL),
(N'Fekete Márton', N'+36 20 444 5555'),
(N'Oláh Kitti', N'+36 70 333 6666'),
(N'Vass Dóra', N'+36 30 222 7777');
GO

INSERT INTO Patients (Name, Species, BirthDate, WeightKg, OwnerId, IsVaccinated) VALUES
(N'Bodri', N'kutya', '2019-04-12', 24.50, 1, 1),
(N'Cirmi', N'macska', '2021-08-03', 4.20, 2, 1),
(N'Füles', N'nyúl', '2023-02-27', 1.85, 3, 0),
(N'Morzsa', N'kutya', '2012-11-30', 8.75, 4, 1),
(N'Pamacs', N'macska', '2024-06-15', 2.10, 1, 0),
(N'Rex', N'kutya', '2016-01-09', 38.00, 5, 1),
(N'Csőrike', N'papagáj', '2020-09-21', 0.35, 6, 0),
(N'Tappancs', N'macska', '2018-03-05', 5.60, 7, 1),
(N'Gombóc', N'tengerimalac', '2023-10-01', 0.95, 3, 1),
(N'Villám', N'kutya', '2022-07-18', 19.30, 8, 0);
GO

INSERT INTO Visits (PatientId, VisitDate, Reason, Fee) VALUES
(1, '2026-01-15', N'éves oltás', 12000),
(4, '2026-01-28', N'vérvétel', 15000),
(2, '2026-02-10', N'éves oltás', 11000),
(3, '2026-03-05', N'körömvágás', 3000),
(8, '2026-03-22', N'éves oltás', 11000),
(4, '2026-04-14', N'kontroll', 5000),
(6, '2026-05-19', N'sántítás, röntgen', 24000),
(6, '2026-05-26', N'kontroll', 5000),
(1, '2026-06-02', N'fülgyulladás', 9500),
(9, '2026-06-25', N'éves vizsgálat', 6000),
(5, '2026-07-07', N'ivartalanítás', 35000),
(4, '2026-08-30', N'fogkőeltávolítás', 28000),
(10, '2026-09-01', N'féregtelenítés', 4000),
(3, '2026-09-12', N'fogvizsgálat', 7000),
(8, '2026-10-03', N'hasmenés', 8500),
(1, '2026-10-20', N'kontroll', 5000),
(4, '2026-11-18', N'éves oltás', 12000);
GO
