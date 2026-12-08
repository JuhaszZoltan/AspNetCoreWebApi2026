-- Iskolai könyvtár, 2. változat (SchoolLibrary): az 5. fejezethez. SQL Server (LocalDB) szkript.
-- A könyvek adatai a 3.6 feladat végi állapotot követik, a szerző külön táblába került.
-- Új táblák: Authors (szerzők), Members (tagok), Loans (kölcsönzések).
-- A kölcsönzések dátumai a futtatás napjához viszonyítottak, így a lejárt
-- kölcsönzések száma mindig ugyanannyi. Minden tag és kölcsönzés kitalált.

USE master;
GO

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

CREATE TABLE Authors (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(60) NOT NULL,
    BirthYear INT NULL,
    Nationality NVARCHAR(30) NULL
);
GO

CREATE TABLE Books (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(100) NOT NULL,
    AuthorId INT NOT NULL,
    PublishedYear INT NOT NULL,
    Genre NVARCHAR(30) NOT NULL,
    Pages INT NOT NULL,
    Copies INT NOT NULL,
    IsCompulsory BIT NOT NULL,
    ShelfCode NVARCHAR(10) NULL,
    PurchasePrice INT NULL,
    CONSTRAINT FK_Books_Authors FOREIGN KEY (AuthorId) REFERENCES Authors (Id)
);
GO

CREATE TABLE Members (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(60) NOT NULL,
    ClassName NVARCHAR(10) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    CONSTRAINT UQ_Members_Email UNIQUE (Email)
);
GO

CREATE TABLE Loans (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    BookId INT NOT NULL,
    MemberId INT NOT NULL,
    LoanDate DATE NOT NULL,
    DueDate DATE NOT NULL,
    ReturnDate DATE NULL,
    CONSTRAINT FK_Loans_Books FOREIGN KEY (BookId) REFERENCES Books (Id),
    CONSTRAINT FK_Loans_Members FOREIGN KEY (MemberId) REFERENCES Members (Id)
);
GO

INSERT INTO Authors (Name, BirthYear, Nationality) VALUES
(N'Gárdonyi Géza', 1863, N'magyar'),
(N'Molnár Ferenc', 1878, N'magyar'),
(N'Móricz Zsigmond', 1879, N'magyar'),
(N'Madách Imre', 1823, N'magyar'),
(N'Arany János', 1817, N'magyar'),
(N'Jókai Mór', 1825, N'magyar'),
(N'Szabó Magda', 1917, N'magyar'),
(N'Kosztolányi Dezső', 1885, N'magyar'),
(N'Örkény István', 1912, N'magyar'),
(N'Kertész Imre', 1929, N'magyar'),
(N'Móra Ferenc', 1879, N'magyar'),
(N'Katona József', 1791, N'magyar'),
(N'Petőfi Sándor', 1823, N'magyar'),
(N'William Shakespeare', 1564, N'angol'),
(N'J. R. R. Tolkien', 1892, N'angol'),
(N'J. K. Rowling', 1965, N'angol'),
(N'George Orwell', 1903, N'angol'),
(N'Isaac Asimov', 1920, N'amerikai'),
(N'Frank Herbert', 1920, N'amerikai'),
(N'Stanisław Lem', 1921, N'lengyel'),
(N'Agatha Christie', 1890, N'angol'),
(N'Arthur Conan Doyle', 1859, N'skót'),
(N'Antoine de Saint-Exupéry', 1900, N'francia'),
(N'Suzanne Collins', 1962, N'amerikai'),
(N'Robert C. Martin', 1952, N'amerikai'),
(N'Andrew Hunt, David Thomas', NULL, NULL),
(N'Stephen Hawking', 1942, N'angol');
GO

INSERT INTO Books (Title, AuthorId, PublishedYear, Genre, Pages, Copies, IsCompulsory, ShelfCode, PurchasePrice) VALUES
(N'Egri csillagok', 1, 1899, N'regény', 560, 12, 1, N'R-001', 6990),
(N'A Pál utcai fiúk', 2, 1906, N'ifjúsági', 224, 15, 1, N'I-002', 3990),
(N'Légy jó mindhalálig', 3, 1920, N'regény', 312, 10, 1, N'R-003', 4990),
(N'Úri muri', 3, 1928, N'regény', 280, 4, 0, N'R-004', 3990),
(N'Az ember tragédiája', 4, 1861, N'dráma', 248, 8, 1, N'D-005', 3990),
(N'Toldi', 5, 1847, N'vers', 120, 14, 1, N'V-006', 2990),
(N'A kőszívű ember fiai', 6, 1869, N'regény', 520, 9, 1, N'R-007', 6990),
(N'Az arany ember', 6, 1872, N'regény', 480, 7, 1, N'R-008', 5990),
(N'Fekete gyémántok', 6, 1870, N'regény', 432, 3, 0, N'R-009', 5990),
(N'Abigél', 7, 1970, N'ifjúsági', 368, 11, 1, N'I-010', 4990),
(N'Az ajtó', 7, 1987, N'regény', 288, 5, 0, N'R-011', 3990),
(N'Édes Anna', 8, 1926, N'regény', 256, 8, 1, N'R-012', 3990),
(N'Esti Kornél', 8, 1933, N'novella', 240, 3, 0, N'N-013', 3990),
(N'Tóték', 9, 1967, N'dráma', 152, 6, 1, N'D-014', 2990),
(N'Egyperces novellák', 9, 1968, N'novella', 320, 7, 1, N'N-015', 4990),
(N'Sorstalanság', 10, 1975, N'regény', 288, 6, 1, N'R-016', 3990),
(N'Kincskereső kisködmön', 11, 1918, N'ifjúsági', 192, 10, 1, N'I-017', 2990),
(N'Bánk bán', 12, 1820, N'dráma', 168, 8, 1, N'D-018', 2990),
(N'János vitéz', 13, 1845, N'vers', 96, 16, 1, N'V-019', 1990),
(N'A helység kalapácsa', 13, 1844, N'vers', 64, 2, 0, N'V-020', 1990),
(N'Rómeó és Júlia', 14, 1597, N'dráma', 176, 10, 1, N'D-021', 2990),
(N'Hamlet', 14, 1603, N'dráma', 208, 9, 1, N'D-022', 3990),
(N'A hobbit', 15, 1937, N'fantasy', 320, 6, 0, N'F-023', 4990),
(N'A Gyűrű Szövetsége', 15, 1954, N'fantasy', 528, 4, 0, N'F-024', 6990),
(N'Harry Potter és a bölcsek köve', 16, 1997, N'fantasy', 336, 8, 0, N'F-025', 4990),
(N'1984', 17, 1949, N'regény', 352, 5, 1, N'R-026', 4990),
(N'Állatfarm', 17, 1945, N'regény', 112, 6, 0, N'R-027', 2990),
(N'Alapítvány', 18, 1951, N'sci-fi', 256, 3, 0, N'S-028', 3990),
(N'Én, a robot', 18, 1950, N'sci-fi', 272, 2, 0, N'S-029', 3990),
(N'Dűne', 19, 1965, N'sci-fi', 704, 3, 0, N'S-030', 8990),
(N'Solaris', 20, 1961, N'sci-fi', 240, 2, 0, N'S-031', 3990),
(N'Gyilkosság az Orient expresszen', 21, 1934, N'krimi', 256, 4, 0, N'K-032', 3990),
(N'És aztán nem maradt egy sem', 21, 1939, N'krimi', 272, 4, 0, N'K-033', 3990),
(N'A sátán kutyája', 22, 1902, N'krimi', 224, 3, 0, N'K-034', 3990),
(N'A kis herceg', 23, 1943, N'ifjúsági', 96, 7, 0, N'I-035', 1990),
(N'Az éhezők viadala', 24, 2008, N'ifjúsági', 384, 5, 0, N'I-036', 4990),
(N'Tiszta kód', 25, 2008, N'ismeretterjesztő', 464, 2, 0, N'T-037', 5990),
(N'A pragmatikus programozó', 26, 1999, N'ismeretterjesztő', 352, 1, 0, N'T-038', 4990),
(N'Az idő rövid története', 27, 1988, N'ismeretterjesztő', 256, 3, 0, N'T-039', 3990),
(N'Rövid válaszok a nagy kérdésekre', 27, 2018, N'ismeretterjesztő', 256, 2, 0, N'T-040', 3990);
GO

INSERT INTO Members (Name, ClassName, Email) VALUES
(N'Kovács Bence', N'9.A', N'bence.kovacs@diak.example'),
(N'Nagy Lili', N'9.A', N'lili.nagy@diak.example'),
(N'Tóth Ádám', N'10.B', N'adam.toth@diak.example'),
(N'Szabó Réka', N'10.B', N'reka.szabo@diak.example'),
(N'Horváth Máté', N'11.A', N'mate.horvath@diak.example'),
(N'Varga Emma', N'11.A', N'emma.varga@diak.example'),
(N'Kiss Dominik', N'11.C', N'dominik.kiss@diak.example'),
(N'Molnár Hanna', N'12.B', N'hanna.molnar@diak.example'),
(N'Németh Olivér', N'12.B', N'oliver.nemeth@diak.example'),
(N'Farkas Zsófi', N'9.C', N'zsofi.farkas@diak.example'),
(N'Balogh Levente', N'10.A', N'levente.balogh@diak.example'),
(N'Papp Noémi', N'12.A', N'noemi.papp@diak.example'),
(N'Takács Bálint', N'9.B', N'balint.takacs@diak.example'),
(N'Fodor Petra', N'11.B', N'petra.fodor@diak.example');
GO

-- A dátumok a mai naphoz képest: LoanDate = ma - N nap, DueDate = LoanDate + 21 nap.
DECLARE @today DATE = CAST(GETDATE() AS DATE);

INSERT INTO Loans (BookId, MemberId, LoanDate, DueDate, ReturnDate) VALUES
(19, 9, DATEADD(DAY, -160, @today), DATEADD(DAY, -139, @today), DATEADD(DAY, -153, @today)),
(1, 2, DATEADD(DAY, -150, @today), DATEADD(DAY, -129, @today), DATEADD(DAY, -129, @today)),
(2, 4, DATEADD(DAY, -140, @today), DATEADD(DAY, -119, @today), DATEADD(DAY, -128, @today)),
(23, 7, DATEADD(DAY, -130, @today), DATEADD(DAY, -109, @today), DATEADD(DAY, -114, @today)),
(1, 3, DATEADD(DAY, -120, @today), DATEADD(DAY, -99, @today), DATEADD(DAY, -102, @today)),
(2, 5, DATEADD(DAY, -110, @today), DATEADD(DAY, -89, @today), DATEADD(DAY, -95, @today)),
(25, 2, DATEADD(DAY, -100, @today), DATEADD(DAY, -79, @today), DATEADD(DAY, -86, @today)),
(10, 3, DATEADD(DAY, -95, @today), DATEADD(DAY, -74, @today), DATEADD(DAY, -75, @today)),
(1, 12, DATEADD(DAY, -90, @today), DATEADD(DAY, -69, @today), DATEADD(DAY, -60, @today)),
(26, 8, DATEADD(DAY, -85, @today), DATEADD(DAY, -64, @today), DATEADD(DAY, -66, @today)),
(25, 4, DATEADD(DAY, -80, @today), DATEADD(DAY, -59, @today), DATEADD(DAY, -60, @today)),
(7, 10, DATEADD(DAY, -75, @today), DATEADD(DAY, -54, @today), DATEADD(DAY, -54, @today)),
(2, 6, DATEADD(DAY, -70, @today), DATEADD(DAY, -49, @today), DATEADD(DAY, -61, @today)),
(10, 11, DATEADD(DAY, -65, @today), DATEADD(DAY, -44, @today), DATEADD(DAY, -51, @today)),
(25, 6, DATEADD(DAY, -60, @today), DATEADD(DAY, -39, @today), DATEADD(DAY, -35, @today)),
(12, 2, DATEADD(DAY, -55, @today), DATEADD(DAY, -34, @today), DATEADD(DAY, -42, @today)),
(23, 12, DATEADD(DAY, -50, @today), DATEADD(DAY, -29, @today), DATEADD(DAY, -28, @today)),
(25, 11, DATEADD(DAY, -45, @today), DATEADD(DAY, -24, @today), DATEADD(DAY, -35, @today)),
(10, 8, DATEADD(DAY, -40, @today), DATEADD(DAY, -19, @today), NULL),
(21, 4, DATEADD(DAY, -35, @today), DATEADD(DAY, -14, @today), DATEADD(DAY, -25, @today)),
(1, 5, DATEADD(DAY, -30, @today), DATEADD(DAY, -9, @today), NULL),
(28, 6, DATEADD(DAY, -28, @today), DATEADD(DAY, -7, @today), DATEADD(DAY, -16, @today)),
(26, 7, DATEADD(DAY, -25, @today), DATEADD(DAY, -4, @today), NULL),
(36, 10, DATEADD(DAY, -21, @today), DATEADD(DAY, 0, @today), NULL),
(32, 5, DATEADD(DAY, -20, @today), DATEADD(DAY, 1, @today), DATEADD(DAY, -14, @today)),
(23, 1, DATEADD(DAY, -12, @today), DATEADD(DAY, 9, @today), NULL),
(25, 1, DATEADD(DAY, -10, @today), DATEADD(DAY, 11, @today), NULL),
(2, 9, DATEADD(DAY, -7, @today), DATEADD(DAY, 14, @today), NULL),
(38, 3, DATEADD(DAY, -5, @today), DATEADD(DAY, 16, @today), NULL),
(30, 1, DATEADD(DAY, -3, @today), DATEADD(DAY, 18, @today), NULL);
GO
