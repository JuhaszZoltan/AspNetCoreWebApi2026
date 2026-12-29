# Mintaprogramok

A jegyzet vezetett feladatainak kész programjai, fejezetenként a fejezet végállapotában, magyarázó megjegyzésekkel. A megjegyzések elején a szám a jegyzet feladatára utal (például `7.3:`). Kétféleképpen használd:

- **Elakadtál?** Vesd össze a sajátoddal azt az egy fájlt, amelyik nem működik.
- **Kihagytál egy fejezetet?** Másold ki az előző fejezet mappáját, és onnan folytasd.

A fejezetek záró feladatához (2.7, 3.7, 4.6, 5.6, 6.7, 7.6, 8.5, 9.7, 10.7) és a „Gyakorló feladatok”-hoz szándékosan nincs megoldás: ezek mutatják meg, hogy egyedül is megy.

## Melyik mappa mi?

| Mappa | Projekt | Feladatok | Port | Adatbázis | Létrehozása |
|---|---|---|---|---|---|
| [`CH01`](CH01) | `FirstApi` | 1.1–1.6 | 5263 | – | – |
| [`CH02`](CH02) | `ConcertsApi` | 2.1–2.6 | 5053 | – (memória) | – |
| [`CH03`](CH03) | `LibraryApi` | 3.1–3.6 | 5082 | `SchoolLibrary` | [`school-library.sql`](../data/school-library.sql), utána [`school-library-update.sql`](../data/school-library-update.sql) |
| [`CH04`](CH04) | `LibraryApi` | 4.1–4.5 | 5082 | `SchoolLibrary` | ugyanez a két szkript |
| [`CH05`](CH05) | `LibraryApi` | 5.1–5.5 | 5082 | `SchoolLibrary` | [`school-library-v2.sql`](../data/school-library-v2.sql) |
| [`CH06`](CH06) | `RoomBookingApi` | 6.1–6.6 | 5194 | `RoomBooking` | `Update-Database` |
| [`CH07`](CH07) | `RoomBookingApi` | 7.1–7.5 | 5194 | `RoomBooking` | `Update-Database` |
| [`CH08`](CH08) | `RoomBookingApi` | 8.1–8.4 | 5194 | `RoomBooking` | `Update-Database` |
| [`CH09`](CH09) | `RoomBookingApi` és `RoomBookingApi.Tests` | 9.1–9.6 | 5194 | `RoomBooking`, a teszteké `RoomBookingTests` | `Update-Database`; a tesztekét maguk a tesztek |
| [`CH10`](CH10) | `LibraryWeb` | 10.1–10.6 | 5271 | `SchoolLibrary` | [`school-library-v2.sql`](../data/school-library-v2.sql) |
| [`CH11`](CH11) | `BikeRentalApi` | 11.4 („A” feladatsor) | 5057 | `BikeRental` | [`exam-a-bike-rental.sql`](../data/exam-a-bike-rental.sql) |
| [`CH11`](CH11) | `PizzeriaApi` | 11.5 („B” feladatsor) | 5247 | `Pizzeria` | [`exam-b-pizzeria.sql`](../data/exam-b-pizzeria.sql) |
| [`CH11`](CH11) | `SportsDayApi` | 11.6 („C” feladatsor) | 5110 | `SportsDay` | [`exam-c-sports-day.sql`](../data/exam-c-sports-day.sql) |
| [`APPENDIX-B`](APPENDIX-B) | `BikeRentalApi` | B.2–B.3 | 5063 | `bikerental` (MySQL) | [`exam-a-bike-rental-mysql.sql`](../data/exam-a-bike-rental-mysql.sql), phpMyAdminban |
| [`APPENDIX-B`](APPENDIX-B) | `RoomBookingApi` és `.Tests` | B.5 | 5194 | `room_booking`, a teszteké `room_booking_tests` (MySQL) | `Update-Database` |
| [`APPENDIX-C`](APPENDIX-C) | `ConcertsMinimalApi` | C.1–C.2 | 5267 | – (memória) | – |
| [`APPENDIX-D`](APPENDIX-D) | `RoomBookingApi` és `.Tests` | D.2–D.7 | 5194 | `RoomBookingAuth`, a teszteké `RoomBookingTests` | `Update-Database` |
| [`APPENDIX-E`](APPENDIX-E) | `RoomBookingApi` | E.1–E.4 | 5194 | `RoomBookingAuth` | `Update-Database` |
| [`APPENDIX-F`](APPENDIX-F) | `RoomBookingApi` és `.Tests` | F.1–F.5 | 5194 | `RoomBookingAuth`, a teszteké `RoomBookingTests` | `Update-Database` |

## Indítás

1. Nyisd meg a projekt mappájában lévő `.slnx` fájlt a Visual Studióban. A tesztprojekt az API mellett van, és annak a megoldásába tartozik.
2. Hozd létre az adatbázist a táblázat szerint. A szkripteket a 3.1 feladat módján futtasd, az `Update-Database` parancsot a *Package Manager Console*-ban add ki.
3. Indítsd el a `http` profillal, és küldd el a `.http` fájl kéréseit: szakaszonként ott vannak az Ellenőrizd táblázatok törzs nélküli sorai, a címsorukban az elvárt eredménnyel. Az eredmények a fejezet sorrendjében érvényesek, mert egy törlés után a következő lekérdezés már mást ad.

A kapcsolati szövegek LocalDB-re mutatnak (`(localdb)\MSSQLLocalDB`), az `APPENDIX-B` projektjeié a XAMPP alapbeállítására (3306-os port, `root`, jelszó nélkül). A csomagok a 10.0.16-os verzióval mennek; a *NuGet* ablak *Updates* fülén bátran frissítsd őket a legfrissebb 10.0.x-re.

## Tudnivalók

- **Közös adatbázis.** Ugyanazt az adatbázist több fejezet is használja, és a későbbi szkript lecseréli a korábbit. Ha visszalépsz egy korábbi fejezetre, futtasd újra annak a szkriptjét. A 6–9. fejezet adatbázisa ugyanaz.
- **A tesztek adatbázisa** a `CH09`, az `APPENDIX-D` és az `APPENDIX-F` mappában azonos nevű: ne futtasd őket egyszerre.
- **Számláló (7.2).** A `CounterController` és a `CallCounter` csak a `CH07`-ben van meg, a kísérlethez.
- **Bejelentkezés (D–F).** Az `Update-Database` után van egy `admin` felhasználó, a jelszava `Admin123!`. A JWT-kulcs csak az `appsettings.Development.json`-ban van, ezért Production környezetben a program indításkor hibát jelez: ez a szándék (E.1).
- **Süti (F.1).** A klienst `http://localhost:5194` címen nyisd meg; a `127.0.0.1` a böngészőnek másik oldal, oda a süti nem megy át. A feltöltött képek az `App_Data\photos` mappába kerülnek.
- **Sablonfájlok.** A `LibraryWeb` `wwwroot\lib` mappájából csak a használt fájlok maradtak meg. A Bootstrap, a jQuery és a jQuery Validation MIT licencű, a licencük a mappájukban van. A többi fájlra a jegyzet licence érvényes ([CC BY-NC-SA 4.0](../LICENSE)).
