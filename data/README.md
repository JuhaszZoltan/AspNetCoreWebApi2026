# Adatfájlok

A jegyzet és a kiegészítők feladataihoz tartozó adatbázis-szkriptek és kész fájlok. Minden név és adat kitalált.

## SQL Server-szkriptek (LocalDB)

A szkriptek maguk hozzák létre az adatbázist; ha már létezik, előbb törlik. Futtatás a Visual Studióban: *File → Open → File…*, a szkript megnyitása, majd a szerkesztő tetején *Connect* (`(localdb)\MSSQLLocalDB`) és *Execute* (Ctrl + Shift + E). Ugyanez megy az SQL Server Management Studióban is.

| Fájl | Adatbázis | Fejezet | Tartalom |
|---|---|---|---|
| `school-library.sql` | `SchoolLibrary` | 03–04 | 1. változat: egyetlen `Books` tábla, 40 könyv |
| `school-library-update.sql` | `SchoolLibrary` | 3.6, 04 | két új oszlop a `Books` táblában (`ShelfCode`, `PurchasePrice`); a 04. fejezet is erre az állapotra épül, ezért az 1. változat után ezt is futtasd |
| `school-library-v2.sql` | `SchoolLibrary` | 05, 10 | 2. változat: `Books`, `Authors`, `Members`, `Loans`; a kölcsönzések dátuma a futtatás napjához igazodik |
| `vet-clinic.sql` | `VetClinic` | 3.7, 4.6 | egyetlen `Patients` tábla |
| `vet-clinic-v2.sql` | `VetClinic` | 5.6, 10.7 | 2. változat: `Owners`, `Patients`, `Visits` |
| `exam-a-bike-rental.sql` | `BikeRental` | 11.4 | „A” feladatsor: `Stations`, `Bikes` |
| `exam-b-pizzeria.sql` | `Pizzeria` | 11.5 | „B” feladatsor: `Pizzas`, `Orders`, `OrderItems` |
| `exam-c-sports-day.sql` | `SportsDay` | 11.6 | „C” feladatsor: `Teams`, `Events`, `Results` |

A `v2` szkript ugyanazt az adatbázisnevet használja, mint az első változat, és lecseréli azt. Ha egy korábbi fejezet projektjét újra futtatnád, az első változatot futtasd újra.

## MySQL / MariaDB-szkript

| Fájl | Adatbázis | Hol? | Tartalom |
|---|---|---|---|
| `exam-a-bike-rental-mysql.sql` | `bikerental` | kiegészítők, B függelék | a 11.4 „A” feladatsor adatbázisa MySQL-hez; XAMPP-ban a phpMyAdmin *Importálás* fülén futtatható |

## Egyéb fájlok

| Fájl vagy mappa | Fejezet | Mire jó? |
|---|---|---|
| `room-booking-seed-data.cs` | 6.4 | a teremfoglaló kezdőadatai: a projekt `Data\SeedData.cs` fájljába másolandó |
| `ROOM-BOOKING-CLIENT\` (`index.html`, `app.js`) | 08 | a teremfoglaló kész webes kliense (Bootstrap 5.3); a 8.1-ben Live Serverrel, a 8.2-ben az API `wwwroot` mappájából fut |
