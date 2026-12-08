-- Kerékpárkölcsönző (BikeRental): a 11.4 „A” feladatsor MySQL/MariaDB-változata.
-- XAMPP (MariaDB) vagy MySQL 8 szkript: phpMyAdminban az Importálás fülön
-- vagy a parancssorból futtasd. Minden név és adat kitalált.

SET NAMES utf8mb4;

DROP DATABASE IF EXISTS bikerental;
CREATE DATABASE bikerental
    DEFAULT CHARACTER SET utf8mb4
    COLLATE utf8mb4_hungarian_ci;
USE bikerental;

CREATE TABLE stations (
    Id INT NOT NULL AUTO_INCREMENT,
    Name VARCHAR(50) NOT NULL,
    District VARCHAR(30) NOT NULL,
    PRIMARY KEY (Id)
) ENGINE=InnoDB;

CREATE TABLE bikes (
    Id INT NOT NULL AUTO_INCREMENT,
    Code VARCHAR(10) NOT NULL,
    BikeType VARCHAR(20) NOT NULL,
    StationId INT NOT NULL,
    HourlyPrice INT NOT NULL,
    IsAvailable TINYINT(1) NOT NULL,
    PRIMARY KEY (Id),
    UNIQUE KEY UQ_Bikes_Code (Code),
    CONSTRAINT FK_Bikes_Stations FOREIGN KEY (StationId)
        REFERENCES stations (Id)
) ENGINE=InnoDB;

INSERT INTO stations (Name, District) VALUES
('Főtér', 'belváros'),
('Vasútállomás', 'belváros'),
('Egyetem', 'Újváros'),
('Strand', 'Tópart'),
('Kórház', 'Újváros');

INSERT INTO bikes (Code, BikeType, StationId, HourlyPrice, IsAvailable) VALUES
('B-001', 'városi', 1, 400, 1),
('B-002', 'városi', 1, 400, 0),
('B-003', 'trekking', 1, 600, 1),
('E-001', 'elektromos', 1, 1200, 1),
('B-004', 'városi', 2, 400, 1),
('B-005', 'trekking', 2, 600, 0),
('E-002', 'elektromos', 2, 1200, 0),
('E-003', 'elektromos', 2, 1500, 1),
('B-006', 'városi', 3, 350, 1),
('B-007', 'városi', 3, 350, 1),
('B-008', 'trekking', 3, 550, 1),
('E-004', 'elektromos', 3, 1200, 1),
('B-009', 'városi', 4, 450, 0),
('B-010', 'trekking', 4, 650, 1),
('E-005', 'elektromos', 4, 1500, 0),
('E-006', 'elektromos', 4, 1500, 1);
