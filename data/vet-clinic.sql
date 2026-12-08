-- Állatorvosi rendelő (VetClinic): a 3.7 feladathoz. SQL Server (LocalDB) szkript.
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

CREATE TABLE Patients (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(40) NOT NULL,
    Species NVARCHAR(20) NOT NULL,
    BirthDate DATE NOT NULL,
    WeightKg DECIMAL(5, 2) NOT NULL,
    OwnerName NVARCHAR(60) NOT NULL,
    OwnerPhone NVARCHAR(20) NULL,
    IsVaccinated BIT NOT NULL
);
GO

INSERT INTO Patients (Name, Species, BirthDate, WeightKg, OwnerName, OwnerPhone, IsVaccinated) VALUES
(N'Bodri', N'kutya', '2019-04-12', 24.50, N'Kiss Andrea', N'+36 30 123 4567', 1),
(N'Cirmi', N'macska', '2021-08-03', 4.20, N'Horváth Péter', N'+36 20 765 4321', 1),
(N'Füles', N'nyúl', '2023-02-27', 1.85, N'Molnár Zsófia', NULL, 0),
(N'Morzsa', N'kutya', '2012-11-30', 8.75, N'Balogh István', N'+36 70 111 2222', 1),
(N'Pamacs', N'macska', '2024-06-15', 2.10, N'Kiss Andrea', N'+36 30 123 4567', 0),
(N'Rex', N'kutya', '2016-01-09', 38.00, N'Szűcs Gábor', N'+36 30 999 8888', 1),
(N'Csőrike', N'papagáj', '2020-09-21', 0.35, N'Lakatos Éva', NULL, 0),
(N'Tappancs', N'macska', '2018-03-05', 5.60, N'Fekete Márton', N'+36 20 444 5555', 1),
(N'Gombóc', N'tengerimalac', '2023-10-01', 0.95, N'Molnár Zsófia', NULL, 1),
(N'Villám', N'kutya', '2022-07-18', 19.30, N'Oláh Kitti', N'+36 70 333 6666', 0);
GO
