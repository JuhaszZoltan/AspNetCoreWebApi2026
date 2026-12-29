# Változásnapló

A formátum a [Keep a Changelog](https://keepachangelog.com/) ajánlását követi, a verziószámok a [Semantic Versioning](https://semver.org/lang/hu/) szerint változnak.

## [Kiadatlan]

### Javítva

- `samples/README.md`: a D–F függelék `admin` felhasználója az `Update-Database` után van meg, nem az első indítás után.

## [0.11.4] – 2026-12-29

A feladatok változatlanok; a vezetett feladatok kész programja mostantól letölthető.

### Hozzáadva

- `samples`: a vezetett feladatok kész programja fejezetenként (1–11. fejezet, B–F függelék), magyarázó megjegyzésekkel; a 11. fejezetben a három feladatsor megoldása. A kiadás mellett külön zipben is megvan.
- Minden fejezet és függelék fejlécében a hozzá tartozó mintakód és a kiinduló állapot; a 11.4–11.6 végén a megoldás helye.

### Módosítva

- „A jegyzetről”: melyik feladathoz van kész program, és melyikhez nincs.
- A `data` mappa fájljainak neve a szövegben hivatkozás.

### Javítva

- PDF: a jegyzet fájljaira mutató hivatkozások a kiadáshoz tartozó változatot nyitják meg a GitHubon.
- README: az F függelék a táblázatban.

## [0.11.3] – 2026-12-28

A tizenegy fejezet változatlan, a kiegészítők bővültek: új függelék a munkahelyi API-król, és a teremfoglaló MySQL-lel.

### Hozzáadva

- F függelék: ami egy munkahelyi API-ban még lesz. Frissítő token `HttpOnly` sütiben, sebességkorlát, verziózás, kép feltöltése, `ETag` és `If-Match`.
- B.5: a teremfoglaló API code-first módon MySQL- és MariaDB-adatbázissal.
- 10. fejezet: hivatkozás az ASP.NET Core MVC jegyzetre.

### Javítva

- PDF: jóval kevesebb félig üres oldal; a pipálós listák négyzetei nem vágódnak le; a JSON-részletek nem jelennek meg pirossal.

## [0.11.2] – 2026-12-25

Javító kiadás. Aki a 0.11.1-es PDF-et használja, cserélje le: abban a 10. és a 11. fejezet több kódrészlete egy sorba folyt össze.

### Hozzáadva

- 11.2: doboz arról, mit tegyél, ha a feladat a ProblemDetails helyett saját alakú hibaüzenetet kér; a 11.3 ellenőrzőlistája is utal rá.
- A feladatokhoz kellő fájlok (`data`) egy zipben is letölthetők a kiadás mellől.

### Javítva

- PDF: a felsorolásokban és a dobozokban álló Razor-, HTTP- és szöveges kódrészletek egy sorba folytak össze (főleg a 10. és a 11. fejezetben); most a sortörések és a behúzás is megmarad.
- PDF: a számozott lépés egy oldalra kerül a hozzá tartozó kóddal (öt helyen a kód a következő oldalra csúszott).
- 1–7., 9. és 10. fejezet: a gyakorló feladatok pontosabb szöveggel, a megoldásukkor előkerült buktatókkal (tizedesvessző a query stringben, rögzített idő a tesztekben, lapozás közös service mellett).
- 3.6 és A.3: mit jelent a `Build failed.` az osztályok újragenerálásakor.
- C.3: rövidebb megfogalmazás, változatlan tartalommal.
- A példakódokban és a `data/room-booking-seed-data.cs` fájlban a változók típusa ki van írva; `var` csak LINQ-eredménynél és a sablon `builder`, `app` sorában maradt.
- 2.6, 4.1, 4. fejezet „Mi a hiba?”: a szövegkeresés `OrdinalIgnoreCase` összehasonlítással, mert a nyelvi összehasonlítás a magyar kettős betűknél nem talált meg minden szót.

## [0.11.1] – 2026-12-24

Javító kiadás a 0.1 után. A verziószám második tagja mostantól az elkészült fejezetek száma, ezért ugrik 0.1-ről 0.11.1-re.

### Javítva

- 3.2: a NuGet-csomagoknál a legfrissebb 10.0.x verzió választása; a konkrét verziószám csak példa.
- A.3: új sor az `NU1903` figyelmeztetésről.
- D.3: teendő, ha a JWT-csomag után `NU1903` figyelmeztetés jelenik meg.
- PDF: a függelékek három táblázatának fejsora eddig nem látszott.
- B.4: mit tekint egyenlőnek a `utf8mb4_hungarian_ci`, és hogyan rendez a két adatbázis az ékezetes betűknél.
- C.3: a Minimal API részletes hibaszövege csak fejlesztéskor jelenik meg.
- D.3, D.4, E.3: a fejlesztői kulcs szerepe, a foglalt felhasználónév, ékezet nélküli mintakulcs.
- 5.3, 5.6, 6. fejezet gyakorló feladatai, 10.2, 10.7: pontatlan megfogalmazások; a rendelési díj felső határa mindenhol 500 000 Ft.

### Hozzáadva

- 4.4: a statisztika üres táblánál.
- 6.5: egyszerre érkező foglalások.

## [0.1] – 2026-12-08

Az első változat.

### Hozzáadva

- Jegyzet (`aspnet-notes.md`): tizenegy fejezet az első Web API-tól a teljes vizsgafeladatsorokig: memóriás CRUD, database-first és code-first adatbázis, LINQ-lekérdezések, kapcsolódó táblák, rétegek és DI, egységes hibaválaszok, CORS és webes kliens, OpenAPI, integrációs tesztek xUnit-tal, MVC és Razor. Minden feladat felépítése: cél, végpontok, új elem, működés, ellenőrzőtáblázat, továbbfejlesztési lehetőségek; a fejezetek végén „Mi a hiba?” kérdések, gyakorló feladatok és „Vizsgaszemmel” összefoglaló. A kérések és a válaszok valódi futásból származnak.
- 11. fejezet: a helyszíni backend-feladat menete, ellenőrzőlista, tíz gyakori hiba, három teljes feladatsor („A”, „B”, „C”) adatbázis-szkripttel, mintaválaszokkal, pontozótáblával és önellenőrző táblázattal.
- Kiegészítők (`aspnet-appendices.md`): A – hibaelhárítás tünet szerint; B – MySQL és MariaDB (XAMPP); C – Minimal API; D – hitelesítés JWT-vel; E – közzététel.
- Adatbázis-szkriptek (SQL Server és egy MySQL-változat), a teremfoglaló kezdőadatai és kész webes kliense a `data` mappában, leírásuk a `data/README.md` fájlban.
- Képernyőképek (29 ábra) számozott jelölésekkel és jelmagyarázattal: a Visual Studio ablakai (új projekt, `.http` fájl és Endpoints Explorer, NuGet, migrációk és SQL Server Object Explorer, naplózás és indítási profilok, Test Explorer, MVC-sablon) és a kész weboldalak; a kiegészítőkben a hibakeresés és a `.http` fájl buktatói.
- PDF-építés: `tools/build.sh` (pandoc és Chromium).

[0.11.3]: https://github.com/JuhaszZoltan/AspNetCoreWebApi2026/compare/v0.11.2...v0.11.3
[0.11.2]: https://github.com/JuhaszZoltan/AspNetCoreWebApi2026/compare/v0.11.1...v0.11.2
[0.11.1]: https://github.com/JuhaszZoltan/AspNetCoreWebApi2026/compare/v0.1...v0.11.1
[0.1]: https://github.com/JuhaszZoltan/AspNetCoreWebApi2026/releases/tag/v0.1
