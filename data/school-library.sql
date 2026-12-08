-- Iskolai könyvtár (SchoolLibrary), 1. változat: egyetlen tábla
-- A 03. és a 04. fejezethez. SQL Server (LocalDB) szkript.
-- Az adatok egy része (oldalszám, példányszám) kitalált.

USE master;
GO

-- Ha már létezik, előbb töröljük (a nyitott kapcsolatokat lezárva).
IF DB_ID(N'SchoolLibrary') IS NOT NULL
BEGIN
    ALTER DATABASE SchoolLibrary SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE SchoolLibrary;
END
GO

CREATE DATABASE SchoolLibrary;
GO

USE SchoolLibrary;
GO

CREATE TABLE Books (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(100) NOT NULL,
    Author NVARCHAR(60) NOT NULL,
    PublishedYear INT NOT NULL,
    Genre NVARCHAR(30) NOT NULL,
    Pages INT NOT NULL,
    Copies INT NOT NULL,
    IsCompulsory BIT NOT NULL
);
GO

INSERT INTO Books (Title, Author, PublishedYear, Genre, Pages, Copies, IsCompulsory) VALUES
(N'Egri csillagok', N'Gárdonyi Géza', 1899, N'regény', 560, 12, 1),
(N'A Pál utcai fiúk', N'Molnár Ferenc', 1906, N'ifjúsági', 224, 15, 1),
(N'Légy jó mindhalálig', N'Móricz Zsigmond', 1920, N'regény', 312, 10, 1),
(N'Úri muri', N'Móricz Zsigmond', 1928, N'regény', 280, 4, 0),
(N'Az ember tragédiája', N'Madách Imre', 1861, N'dráma', 248, 8, 1),
(N'Toldi', N'Arany János', 1847, N'vers', 120, 14, 1),
(N'A kőszívű ember fiai', N'Jókai Mór', 1869, N'regény', 520, 9, 1),
(N'Az arany ember', N'Jókai Mór', 1872, N'regény', 480, 7, 1),
(N'Fekete gyémántok', N'Jókai Mór', 1870, N'regény', 432, 3, 0),
(N'Abigél', N'Szabó Magda', 1970, N'ifjúsági', 368, 11, 1),
(N'Az ajtó', N'Szabó Magda', 1987, N'regény', 288, 5, 0),
(N'Édes Anna', N'Kosztolányi Dezső', 1926, N'regény', 256, 8, 1),
(N'Esti Kornél', N'Kosztolányi Dezső', 1933, N'novella', 240, 3, 0),
(N'Tóték', N'Örkény István', 1967, N'dráma', 152, 6, 1),
(N'Egyperces novellák', N'Örkény István', 1968, N'novella', 320, 7, 1),
(N'Sorstalanság', N'Kertész Imre', 1975, N'regény', 288, 6, 1),
(N'Kincskereső kisködmön', N'Móra Ferenc', 1918, N'ifjúsági', 192, 10, 1),
(N'Bánk bán', N'Katona József', 1820, N'dráma', 168, 8, 1),
(N'János vitéz', N'Petőfi Sándor', 1845, N'vers', 96, 16, 1),
(N'A helység kalapácsa', N'Petőfi Sándor', 1844, N'vers', 64, 2, 0),
(N'Rómeó és Júlia', N'William Shakespeare', 1597, N'dráma', 176, 10, 1),
(N'Hamlet', N'William Shakespeare', 1603, N'dráma', 208, 9, 1),
(N'A hobbit', N'J. R. R. Tolkien', 1937, N'fantasy', 320, 6, 0),
(N'A Gyűrű Szövetsége', N'J. R. R. Tolkien', 1954, N'fantasy', 528, 4, 0),
(N'Harry Potter és a bölcsek köve', N'J. K. Rowling', 1997, N'fantasy', 336, 8, 0),
(N'1984', N'George Orwell', 1949, N'regény', 352, 5, 1),
(N'Állatfarm', N'George Orwell', 1945, N'regény', 112, 6, 0),
(N'Alapítvány', N'Isaac Asimov', 1951, N'sci-fi', 256, 3, 0),
(N'Én, a robot', N'Isaac Asimov', 1950, N'sci-fi', 272, 2, 0),
(N'Dűne', N'Frank Herbert', 1965, N'sci-fi', 704, 3, 0),
(N'Solaris', N'Stanisław Lem', 1961, N'sci-fi', 240, 2, 0),
(N'Gyilkosság az Orient expresszen', N'Agatha Christie', 1934, N'krimi', 256, 4, 0),
(N'És aztán nem maradt egy sem', N'Agatha Christie', 1939, N'krimi', 272, 4, 0),
(N'A sátán kutyája', N'Arthur Conan Doyle', 1902, N'krimi', 224, 3, 0),
(N'A kis herceg', N'Antoine de Saint-Exupéry', 1943, N'ifjúsági', 96, 7, 0),
(N'Az éhezők viadala', N'Suzanne Collins', 2008, N'ifjúsági', 384, 5, 0),
(N'Tiszta kód', N'Robert C. Martin', 2008, N'ismeretterjesztő', 464, 2, 0),
(N'A pragmatikus programozó', N'Andrew Hunt, David Thomas', 1999, N'ismeretterjesztő', 352, 1, 0),
(N'Az idő rövid története', N'Stephen Hawking', 1988, N'ismeretterjesztő', 256, 3, 0),
(N'Rövid válaszok a nagy kérdésekre', N'Stephen Hawking', 2018, N'ismeretterjesztő', 256, 2, 0);
GO
