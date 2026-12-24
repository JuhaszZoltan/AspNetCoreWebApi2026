# Változásnapló

A formátum a [Keep a Changelog](https://keepachangelog.com/) ajánlását követi, a verziószámok a [Semantic Versioning](https://semver.org/lang/hu/) szerint változnak.

## [Kiadatlan]

### Javítva

- 3.2: a NuGet-csomagoknál a legfrissebb 10.0.x verzió választása; a konkrét verziószám csak példa.
- A.3: új sor az `NU1903` figyelmeztetésről.
- D.3: teendő, ha a JWT-csomag után `NU1903` figyelmeztetés jelenik meg.
- PDF: a függelékek három táblázatának fejsora eddig nem látszott.

## [0.1] – 2026-12-08

Az első változat.

### Hozzáadva

- Jegyzet (`aspnet-notes.md`): tizenegy fejezet az első Web API-tól a teljes vizsgafeladatsorokig: memóriás CRUD, database-first és code-first adatbázis, LINQ-lekérdezések, kapcsolódó táblák, rétegek és DI, egységes hibaválaszok, CORS és webes kliens, OpenAPI, integrációs tesztek xUnit-tal, MVC és Razor. Minden feladat felépítése: cél, végpontok, új elem, működés, ellenőrzőtáblázat, továbbfejlesztési lehetőségek; a fejezetek végén „Mi a hiba?” kérdések, gyakorló feladatok és „Vizsgaszemmel” összefoglaló. A kérések és a válaszok valódi futásból származnak.
- 11. fejezet: a helyszíni backend-feladat menete, ellenőrzőlista, tíz gyakori hiba, három teljes feladatsor („A”, „B”, „C”) adatbázis-szkripttel, mintaválaszokkal, pontozótáblával és önellenőrző táblázattal.
- Kiegészítők (`aspnet-appendices.md`): A – hibaelhárítás tünet szerint; B – MySQL és MariaDB (XAMPP); C – Minimal API; D – hitelesítés JWT-vel; E – közzététel.
- Adatbázis-szkriptek (SQL Server és egy MySQL-változat), a teremfoglaló kezdőadatai és kész webes kliense a `data` mappában, leírásuk a `data/README.md` fájlban.
- Képernyőképek (29 ábra) számozott jelölésekkel és jelmagyarázattal: a Visual Studio ablakai (új projekt, `.http` fájl és Endpoints Explorer, NuGet, migrációk és SQL Server Object Explorer, naplózás és indítási profilok, Test Explorer, MVC-sablon) és a kész weboldalak; a kiegészítőkben a hibakeresés és a `.http` fájl buktatói.
- PDF-építés: `tools/build.sh` (pandoc és Chromium).
