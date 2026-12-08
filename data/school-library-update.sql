-- Iskolai könyvtár: két új oszlop a Books táblában (3.6 feladat)
-- ShelfCode: a polc jelzete (nyilvános), PurchasePrice: beszerzési ár (belső adat)

USE SchoolLibrary;
GO

ALTER TABLE Books ADD
    ShelfCode NVARCHAR(10) NULL,
    PurchasePrice INT NULL;
GO

UPDATE Books SET
    ShelfCode = CASE Genre
            WHEN N'regény' THEN N'R'
            WHEN N'ifjúsági' THEN N'I'
            WHEN N'dráma' THEN N'D'
            WHEN N'vers' THEN N'V'
            WHEN N'novella' THEN N'N'
            WHEN N'fantasy' THEN N'F'
            WHEN N'sci-fi' THEN N'S'
            WHEN N'krimi' THEN N'K'
            ELSE N'T'
        END + N'-' + RIGHT(N'00' + CAST(Id AS NVARCHAR(3)), 3),
    PurchasePrice = (Pages / 100 + 2) * 1000 - 10
WHERE Id <= 40;
GO
