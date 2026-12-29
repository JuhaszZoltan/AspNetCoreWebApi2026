# ASP.NET Core Web API

Jegyzet és feladatgyűjtemény a szoftverfejlesztő és -tesztelő technikusi vizsga backend-részeihez: REST API ASP.NET Core-ral és Entity Framework Core-ral, az első végponttól az adatbázison, a rétegeken, a klienseken és az automatikus teszteken át a teljes vizsgafeladatsorokig. Egy fejezet egy-két hét anyaga.

**Verzió:** [0.11.4](https://github.com/JuhaszZoltan/AspNetCoreWebApi2026/releases/tag/v0.11.4) (lásd [CHANGELOG.md](CHANGELOG.md)) · **Licenc:** [CC BY-NC-SA 4.0](LICENSE)

**Legfrissebb verzió:** <https://github.com/JuhaszZoltan/AspNetCoreWebApi2026/releases/latest> (a jegyzet és a kiegészítők PDF-ben, a feladatok fájljai és a kész programok egy-egy zipben)

## Jegyzet

[aspnet-notes.md](aspnet-notes.md)

| Fejezet | Téma | Állapot |
|---|---|---|
| 01 | HTTP, REST és az első Web API | lektorálásra vár |
| 02 | Adatok memóriában: az első CRUD API | lektorálásra vár |
| 03 | Adatbázis: database-first | lektorálásra vár |
| 04 | Lekérdező végpontok LINQ-kel | lektorálásra vár |
| 05 | Több tábla: kapcsolatok | lektorálásra vár |
| 06 | Code-first és migráció | lektorálásra vár |
| 07 | Rétegek és jó gyakorlat | lektorálásra vár |
| 08 | A kliens oldaláról nézve | lektorálásra vár |
| 09 | Integrációs tesztek xUnit-tal | lektorálásra vár |
| 10 | Szerveroldali renderelés: MVC és Razor | lektorálásra vár |
| 11 | Vizsgafelkészítés: teljes feladatsorok | lektorálásra vár |

A célokat és az alapelveket (mire épít, milyen eszközökkel, melyik feladathoz van kész program) a jegyzet elején „A jegyzetről: célok és elvek” rész foglalja össze. A HTML, a CSS, a JavaScript és a Bootstrap alapjait a jegyzet nem tanítja újra: a fejezetek elején és a feladatokban linkek vezetnek a dokumentációhoz.

## Kiegészítők

[aspnet-appendices.md](aspnet-appendices.md)

| Függelék | Tartalom | Állapot |
|---|---|---|
| A – Ha valami nem megy | hibaüzenetek és tünetek szerinti táblázatok, fejezetenkénti hivatkozással | lektorálásra vár |
| B – MySQL és MariaDB | a 11.4 feladatsor XAMPP-pal, a `MySql.EntityFrameworkCore` csomaggal | lektorálásra vár |
| C – Minimal API | a 02. fejezet koncertnaptára controllerek nélkül | lektorálásra vár |
| D – Hitelesítés JWT-vel | regisztráció, bejelentkezés, szerepkörök, tokenes kliens és tesztek | lektorálásra vár |
| E – Közzététel | futtatás Visual Studio nélkül, környezetek, adatbázis a célgépen | lektorálásra vár |
| F – Ami egy munkahelyi API-ban még lesz | frissítő token, sebességkorlát, verziózás, képfeltöltés, `ETag` | lektorálásra vár |

A kiegészítők nem kötelező fejezetek: akkor kellenek, amikor valami elakad (A), vagy amikor a vizsgaremekhez szükség van rájuk (D, E); az F a vizsga utánra szól.

## Mappaszerkezet

```text
AspNetCoreWebApi2026/
├── aspnet-notes.md           a jegyzet (a forrás, ebből készül a PDF)
├── aspnet-appendices.md      a kiegészítők (A–F függelék)
├── img/
│   ├── school-logo.png       az iskola logója a fedőlaphoz
│   └── shot_*.png            képernyőképek számozott jelölésekkel
├── data/                     adatbázis-szkriptek és kész fájlok (kitalált adatok)
│   ├── README.md             melyik fájl melyik feladathoz kell, és mire jó
│   └── ROOM-BOOKING-CLIENT/  a 08. fejezet kész webes kliense
├── samples/                  a vezetett feladatok kész programjai, megjegyzésekkel
│   ├── README.md             melyik mappa melyik fejezet, adatbázis, port, indítás
│   ├── CH01/ … CH11/         a fejezetek végállapota; a CH11 a három feladatsor megoldása
│   └── APPENDIX-B/ … F/      a függelékek programjai
├── tools/
│   ├── build.sh              mindkét PDF újraépítése egy lépésben
│   ├── release.sh            a kiadás csatolt fájljai: a két PDF, a feladatok és a minták zipje
│   └── pdf/
│       ├── build_collection.sh       Markdown → HTML (pandoc) → PDF (Chromium)
│       ├── collection_preprocess.py  PDF-előkészítés: fedőlap, oldaltörések, összetartozó blokkok
│       ├── build_pdf.js              HTML → PDF Playwrighttal, lábléccel
│       ├── test_sheet.css            alapstílus
│       ├── task_collection.css       fedőlap, dobozok, tördelés
│       ├── notes.css                 a jegyzetek közös kiegészítései
│       └── aspnet.css                ennek a jegyzetnek a saját kiegészítései
├── CHANGELOG.md
├── LICENSE                   CC BY-NC-SA 4.0, teljes szöveg
└── README.md
```

A `<!-- pdf-… -->` megjegyzések csak a PDF-építést vezérlik, a Markdown nézetben nem látszanak. A kérésekben és a válaszokban a `«…»` jelek közötti részt neked kell kitöltened.

## A feladatok kipróbálása

Kell hozzá: Visual Studio 2026 az *ASP.NET and web development* munkacsomaggal, .NET 10 SDK (vagy újabb SDK és .NET 10 runtime), és a Visual Studióval települő SQL Server LocalDB. A jegyzet NuGet-csomagjai: az Entity Framework Core (`Microsoft.EntityFrameworkCore.SqlServer` és `.Tools`), a 8.4-ben a `Microsoft.AspNetCore.OpenApi`, a 09. fejezetben a `Microsoft.AspNetCore.Mvc.Testing` (az xUnit tesztprojekt sablonja mellé). További csomag csak a kiegészítőkben fordul elő. A kész programok indítása: [samples/README.md](samples/README.md). A végpontokat a Visual Studio `.http` fájljával és az Endpoints Explorer ablakkal próbáljuk ki.

## A PDF elkészítése

Kell hozzá: Python 3, [pandoc](https://pandoc.org/), Node.js és [Playwright](https://playwright.dev/) (Chromiummal), valamint az [Inter](https://rsms.me/inter/) betűtípus.

```sh
sh tools/build.sh
```

Az eredmény az `aspnet-notes.pdf` és az `aspnet-appendices.pdf`, amelyeket a `.gitignore` kihagy a repóból.

## Verziószámozás

A verziószám a [Semantic Versioning](https://semver.org/lang/hu/) szerkezetét követi (MAJOR.MINOR.PATCH), egy jegyzetre alkalmazva:

- **MAJOR:** az 1.0 akkor jelenik meg, amikor mind a tizenegy fejezet és a hat függelék lektorált. Utána akkor nő, ha a jegyzet felépítése alapjaiban változik (például a fejezetek sorrendje vagy beosztása).
- **MINOR:** az 1.0 előtt az elkészült fejezetek száma (tizenegy fejezet: 0.11); utána új fejezet, függelék vagy feladat, illetve olyan átrendezés, amely megváltoztatja a feladatok számozását.
- **PATCH:** javítás, pontosítás, tördelés, a mintaprogramok, illetve a meglévő feladatok módszerének igazítása, új feladat és átszámozás nélkül.

A változások részletei a [CHANGELOG.md](CHANGELOG.md) fájlban vannak.

## Közreműködők

Összeállította: [Juhász Zoltán](https://www.linkedin.com/in/juhaszzoltan/).

Készült az [NMSZC Szent-Györgyi Albert Technikum](https://szentgyorgyi-nmszc.hu/) számára.

## Licenc

[Creative Commons Nevezd meg! – Ne add el! – Így add tovább! 4.0 Nemzetközi](https://creativecommons.org/licenses/by-nc-sa/4.0/deed.hu) (CC BY-NC-SA 4.0). Szabadon felhasználható és átdolgozható nem kereskedelmi célra, a szerzők megnevezésével, és az átdolgozás is csak ugyanezzel a licenccel adható tovább. A teljes szöveg a [LICENSE](LICENSE) fájlban van.
