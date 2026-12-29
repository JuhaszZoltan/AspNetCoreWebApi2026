# ASP.NET Core Web API: kiegészítők

<!-- pdf-cover-begin -->
<!-- pdf-only
<div class="cover-school">
<img src="img/school-logo.png" alt="logó">
<p>Nógrád Megyei Szakképzési Centrum<br><strong><a href="https://szentgyorgyi-nmszc.hu/">Szent-Györgyi Albert Technikum</a></strong></p>
</div>
<p class="cover-title">ASP.NET Core Web API</p>
<p class="cover-sub">Kiegészítők a jegyzethez: hibaelhárítás, MySQL, Minimal API, JWT, közzététel, munkahelyi API</p>
-->

<div class="credits">

Összeállította: [Juhász Zoltán](https://www.linkedin.com/in/juhaszzoltan/)

Licenc: [CC BY-NC-SA 4.0](https://creativecommons.org/licenses/by-nc-sa/4.0/deed.hu)

</div>

<!-- pdf-only
<p class="cover-year">2026</p>
-->
<!-- pdf-cover-end -->

## A kiegészítőkről

Ez a dokumentum az *ASP.NET Core Web API* jegyzet folytatása. A hat függelék nem újabb fejezet: akkor nyúlj hozzájuk, amikor szükséged van rájuk.

| Függelék | Mikor olvasd? | Mire jó? |
|---|---|---|
| A – Ha valami nem megy | bármikor, ha hibaüzenetet kapsz | a leggyakoribb hibák tünete, oka és javítása, csoportosítva |
| B – MySQL és MariaDB | ha a feladathoz MySQL-szkriptet kapsz, vagy XAMPP-ot használsz | ugyanaz a database-first és code-first menet MySQL-adatbázissal |
| C – Minimal API | a 02. fejezet után | ugyanaz az API controller nélkül; ipari kitekintés |
| D – Hitelesítés JWT-vel | a 07–09. fejezet után | bejelentkezés és jogosultságok a vizsgaremekhez |
| E – Közzététel | amikor a vizsgaremek elkészült | futtatás Visual Studio nélkül, a „működés műszaki feltételei” a dokumentációba |
| F – Ami egy munkahelyi API-ban még lesz | a vizsga után, a D függelékre építve | frissítő token, sebességkorlát, verziózás, képfeltöltés, `ETag`; ipari kitekintés |

A felépítés a jegyzetével azonos: a **Kérés:** és a **Válasz:** blokkok valódi futásból származnak, az **Ellenőrizd** táblázatok tesztesetek, a `← nálad más lesz` jelölés futásonként változó értéket jelöl. A minták a jegyzet projektjeire épülnek (koncertnaptár, teremfoglaló, kerékpárkölcsönző), ezért érdemes azokat megírni előbb. A függelékek kész programja is a jegyzet [`samples`](samples) mappájában van, megjegyzésekkel.

A függelékekben szereplő nevek és adatok kitaláltak.

---

# A – Ha valami nem megy

Ez a függelék kézikönyv: nem kell végigolvasni. Ha hibát kapsz, keresd meg a tünetet a megfelelő táblázatban. Az üzenetek szövegét a jegyzet programjainak futtatásakor gyűjtöttük; ahol a táblázat a jegyzet egy feladatára hivatkozik, ott részletesebb magyarázat és kipróbálható példa is van.

## A.1 Hogyan olvasd a hibát?

**Hol keresd?**

| Hol? | Mit látsz ott? |
|---|---|
| a `.http` fájl válaszablaka | a státuszkód és a válasz törzse: `400`-nál az `errors`, `409`-nél a `detail` megmondja, mi a baj |
| a szerver konzolja (a Visual Studio által nyitott fekete ablak) | `500`-nál a kivétel: a `fail:` sor alatt a típusa és az üzenete |
| az *Error List* ablak | fordítási hibák (`CS…` kóddal) és figyelmeztetések |
| a böngésző konzolja (F12, *Console*) | a JavaScript-kliens hibái: CORS, elérhetetlen szerver, hibás JSON |

**A kivétel első sora a fontos.** Egy `500`-as hibánál a konzolban hosszú szöveg jelenik meg. Az első sor a kivétel típusa és üzenete, az `at …` sorok a hívási lánc: abból a saját kódod sorait keresd (a projekt nevével kezdődő sorokat). Ha az üzenet `See the inner exception for details.`-re végződik, a valódi ok lejjebb, a `--->` jellel kezdődő sorban van. Egy `DbUpdateException` alatt például ott az SQL Server üzenete (5.5).

**Hibakeresés közben megáll a Visual Studio.** Ha F5-tel indítod a programot, és egy actionben kivétel keletkezik, a Visual Studio megállítja a futást a hibás sornál (*Exception User-Unhandled*), és a `.http` fájl addig nem kap választ. Az F5 vagy a *Continue* gomb továbbengedi: a válasz `500` lesz, vagy ha a kivételt a 7.3 kivételkezelője alakítja válasszá, annak a státuszkódja (például `409`). Ha csak a válaszra vagy kíváncsi, indítsd a programot hibakeresés nélkül: Ctrl + F5.

**Képernyőkép:** a Visual Studio megállt egy saját kivételnél (F5-tel indítva, ütköző foglalásnál).

<p class="figure"><img class="shot" src="img/shot_vs_exception.png" alt="A BookingService.cs a throw new ConflictException sornál, alatta az Exception User-Unhandled ablak" width="620"></p>

① a sor, ahol a kivétel keletkezett\
② *Exception User-Unhandled*: a kivétel típusa és üzenete\
③ *Continue*: továbbengedi a futást

**Egyszerre egy hibát.** Javíts ki egy hibát, fordíts, próbáld újra. Ha a hibaüzenetet nem érted, másold ki az első sorát, és keress rá: a Microsoft Learn és a Stack Overflow szinte mindegyikre ad magyarázatot.

## A.2 Fordítás és indítás

| Tünet | Ok | Javítás |
|---|---|---|
| `Failed to bind to address http://127.0.0.1:5057: address already in use.` | a program már fut (egy másik ablakban vagy a háttérben), vagy egy másik program foglalja a portot | zárd be a futó példányt (a konzolablakát, vagy *Debug → Stop Debugging*); végső esetben írj más portot a `launchSettings.json`-ba |
| fordításkor `MSB3027: Could not copy … The file is locked by: "LibraryApi (…)"` | a program még fut, ezért a Visual Studio nem tudja felülírni a fájljait | állítsd le, és fordíts újra |
| `Failed to determine the https port for redirect.` figyelmeztetés a konzolban | a `UseHttpsRedirection` HTTPS-portot keres, de a program csak `http`-n figyel (`http` profil) | nem hiba, a kérések működnek; a `http` profilnál figyelmen kívül hagyható (E.3) |
| a böngésző figyelmeztet, hogy a kapcsolat nem biztonságos (`https` profilnál) | a fejlesztői tanúsítvány nincs megbízhatónak jelölve | a Visual Studio első indításkor felajánlja, fogadd el; vagy parancssorból: `dotnet dev-certs https --trust` |
| `Unhandled exception. System.InvalidOperationException: Nincs DefaultConnection kapcsolati szöveg.` | a `GetConnectionString` neve nem egyezik az `appsettings.json` kulcsával, vagy a program nem találja a fájlt | egyezzen a név; a közzétett programot a saját mappájából indítsd (E.3) |
| indításkor `InvalidOperationException` a `UseExceptionHandler` miatt | az `AddProblemDetails()` kimaradt | 7.3, és a 07. fejezet **Mi a hiba?** D része |
| indításkor `Cannot consume scoped service …` | singleton service-be scoped (például a `DbContext`) került | a service is legyen `AddScoped` (7.2) |
| `CS0246: The type or namespace name '…' could not be found` | hiányzik a `using`, vagy a NuGet-csomag | kattints a névre, Ctrl + . és a felajánlott `using`; csomagnál *Manage NuGet Packages* |

## A.3 Adatbázis és Entity Framework Core

| Tünet | Ok | Javítás |
|---|---|---|
| `A network-related or instance-specific error occurred while establishing a connection to SQL Server.` | a LocalDB nem fut, vagy rossz a szerver neve a kapcsolati szövegben | `Server=(localdb)\\MSSQLLocalDB` (a JSON-ben két `\`); parancssorban `sqllocaldb info`, majd `sqllocaldb start MSSQLLocalDB` |
| `Cannot open database "…" requested by the login.` | az adatbázis nem létezik ezen a szerveren, vagy elírtad a nevét | a szkript a kapcsolati szöveg szerverén fusson; a `Database=` neve egyezzen (11.3) |
| `Invalid object name 'Bikes'.` | a kapcsolati szöveg létező, de rossz adatbázisra mutat (például `master`) | javítsd a `Database=` részt |
| `Invalid column name 'Floor'.` | code-first: az entitás új tulajdonságot kapott, de a migráció nem futott le | `Add-Migration`, `Update-Database` (6.2) |
| `Update-Database`: `… has pending changes. Add a new migration …` | a modell változott, de nincs hozzá migráció | előbb `Add-Migration «Név»` (6.2) |
| `The migration '…' has already been applied to the database.` | lefutott migrációt próbáltál a `Remove-Migration`-nel törölni | előbb vissza: `Update-Database «előző migráció»` (6.2) |
| `Scaffold-DbContext`: `The following file(s) already exist …` | az osztályok már megvannak | a parancs végére `-Force` (3.6) |
| `Scaffold-DbContext`: `Build failed.` | a projekt nem fordul le, például mert a kód már az új, még nem generált oszlopra hivatkozik | előbb javítsd a fordítási hibákat (*Error List*), utána generálj újra (3.6) |
| a NuGet-csomag telepítése `NU1202: Package Microsoft.EntityFrameworkCore.SqlServer 11.0.0 is not compatible with net10.0` hibával leáll | a csomag újabb .NET-hez készült (a *Version* lista alapértéke a legújabb) | a legfrissebb 10.0.x verziót válaszd (3.2) |
| fordításkor vagy csomagtelepítéskor `NU1903: Package '…' … has a known high severity vulnerability` figyelmeztetés | egy csomagban, vagy egy általa magával hozott másik csomagban azóta biztonsági hibát találtak; az üzenet sokszor ez utóbbit nevezi meg, amelyet nem te telepítettél | frissítsd a saját csomagjaidat a legfrissebb 10.0.x verzióra (NuGet-ablak, *Updates* fül), az EF-csomagokat egyszerre, azonos verzióra (3.2) |
| a *Package Manager Console* nem ismeri a `Scaffold-DbContext` parancsot | hiányzik a `Microsoft.EntityFrameworkCore.Tools` csomag | telepítsd (3.2), a verziója egyezzen a többi EF-csomagéval |
| `A connection was successfully established with the server, but then an error occurred …` (tanúsítványhiba) | SQL Server Express vagy teljes SQL Server, titkosított kapcsolattal | a kapcsolati szöveg végére `;TrustServerCertificate=True` (E.4) |
| `DbUpdateException: … See the inner exception for details.` | az adatbázis elutasította a mentést: idegen kulcs, egyedi index, `CHECK` megkötés | nézd meg a belső kivételt; ellenőrizd az adatot mentés előtt, és adj `400`-at vagy `409`-et (5.5, 6.4) |
| `The association between entity types … has been severed` | szülőt törölsz, amelynek vannak gyerekei | előbb a gyerekek (`RemoveRange`), vagy `409` (11.3) |
| `A possible object cycle was detected.` | entitást adsz vissza `Include`-dal | DTO-t adj vissza (5.2) |
| `NullReferenceException` a DTO-készítésnél | a kapcsolódó entitás nincs betöltve | `Include`, vagy `Select`-tel DTO (5.1) |
| a keresés nem talál olyat, amit kellene (`zab` → `Szabó`) | az adatbázis `Hungarian_CI_AS` rendezési szabállyal készült: a `LIKE` a kettős betűket (`sz`, `cs` …) egy betűnek veszi | tudj róla, és a teszteset ehhez igazodjon (4.1); MySQL-ben a rendezési szabály másképp viselkedik (B.4) |
| az API ékezetes szövegei hibásak (`FÅ‘tÃ©r`) | a szkript rossz karakterkódolással futott (MySQL) | `SET NAMES utf8mb4;` a szkript elejére, és futtasd újra (B.2) |

## A.4 Kérések és válaszok

| Tünet | Ok | Javítás |
|---|---|---|
| `404` minden kérésre | elírt útvonal, hiányzó `[Route]`, vagy kimaradt az `app.MapControllers()` sor | ellenőrizd az útvonalat a controller `[Route]`-jával és a `Program.cs`-t (1.1) |
| `404` egy `/api/books/abc` kérésre | az `{id:int}` megkötés csak számot enged | ez a helyes működés |
| `405 Method Not Allowed`, `Allow: GET` | az útvonal létezik, de más metódussal | nézd meg a metódust a `.http` fájlban és az actionön (2.5) |
| `415 Unsupported Media Type` | hiányzik a `Content-Type: application/json` fejléc, vagy `[FromQuery]` nélküli lekérdező objektum | a fejléc a kérés URL-je alá, üres sor előtt (2.2); `[FromQuery]` (4.2) |
| `400`, az `errors`-ban `"$.hourlyPrice": ["The JSON value could not be converted to …"]` és `"input": ["The input field is required."]` | a JSON egy értéke rossz típusú (szöveg szám helyett) | javítsd az értéket; az `input` hiba csak következmény |
| `400`, `"$": ["… trailing comma …"]` vagy más JSON-hiba | hibás JSON: vessző az utolsó elem után, hiányzó idézőjel vagy zárójel | javítsd a törzset |
| `400`, `"from": ["The value 'március' is not valid."]` | a query string értéke nem alakítható át (dátum `ÉÉÉÉ-HH-NN` alakban kell) | javítsd a kérést |
| a query stringben küldött `21,5`-ből `215` lesz, hibaüzenet nélkül | a szerver tizedespontot vár, a vessző ezres elválasztó | `21.5` |
| `500`, `AmbiguousMatchException: The request matched multiple endpoints.` | két action ugyanarra az útvonalra és metódusra illeszkedik | az egyik útvonalát írd át; az üzenet felsorolja mindkettőt |
| `500`, `Unable to resolve service for type '…' while attempting to activate '…Controller'.` | a controller olyan service-t kér, amely nincs regisztrálva | `AddDbContext`, `AddScoped<IRoomService, RoomService>()` … a `Program.cs`-ben (3.2, 7.1) |
| `200` jön `201` helyett, és nincs `Location` | `Ok(…)` a `CreatedAtAction` helyett | `CreatedAtAction(nameof(GetX), new { id = x.Id }, dto)` (2.2) |
| a válaszban `PascalCase` mezőnevek, vagy nem azok a mezők, amiket a feladat kér | entitást adsz vissza, vagy a DTO mezőnevei eltérnek | DTO a kért mezőkkel (3.5); a JSON-nevek magától `camelCase`-ek (1.3) |
| `401` érvényes tokennel | a `UseAuthorization` a `UseAuthentication` előtt áll | fordítsd meg a sorrendet (D.3) |
| `401` és `403` (JWT) | nincs vagy lejárt a token; nincs meg a kellő szerepkör | D.5 |

## A.5 A `.http` fájl és az Endpoints Explorer

| Tünet | Ok | Javítás |
|---|---|---|
| nem jelenik meg a *Send request* link | a fájl kiterjesztése nem `.http` | *Add → New Item → HTTP File* (1.1) |
| két kérés összefolyik | hiányzik közöttük a `###` sor | minden kérés közé `###` |
| a *Generate Request* kérése az előző kérés törzsébe kerül | a Visual Studio a generált kérés után tesz `###` sort, elé nem, és a fájl nem `###` sorral végződött | a fájl mindig `###` sorral végződjön; a jegyzet `.http` fájljai így végződnek |
| a *Generate Request* után a kérések nem jutnak el a `http` profillal futó szerverig | a Visual Studio a `@…_HostAddress` változót a `https` címre írta át | indítsd `https` profillal, vagy írd vissza a változót a `http` címre |
| a kérés nem jut el a szerverig (`connection refused`, időtúllépés) | nem fut a szerver, vagy a változóban (`@…_HostAddress`) más port áll, mint a `launchSettings.json`-ban | indítsd el; a port egyezzen a futó profiléval |
| a szerver nem kapja meg a törzset | nincs üres sor a fejlécek és a JSON között | üres sor a `Content-Type` után (2.2) |
| az Endpoints Explorer egy végpontot kétszer mutat, egyszer `{id:int}`-tel, egyszer `{id}`-vel és nagybetűs controllernévvel | az ablak a végpontokat a forráskódból is, a futó programból is összegyűjti, és a kettő szövege nem egyezik | a `{id:int}`-es bejegyzésből generálj kérést: a másikból az azonosító a query stringbe kerül (`?id=1`), és a kérés `404`/`405` lesz |
| az Endpoints Explorer üres | a projekt még nem fordult le, vagy nem az API projekt van kijelölve | fordíts (Ctrl + Shift + B), majd frissítsd az ablakot |

**Képernyőkép:** a generált kérés (93. sor) előtt nincs `###`, ezért az 1.6 kérésének törzse lett.

<p class="figure"><img class="shot" src="img/shot_vs_no_separator.png" alt="A .http fájl vége: az Accept sor után üres sor, majd a generált GET kérés ### nélkül" width="420"></p>

① a generált kérés: az előző kérés törzseként küldi el a Visual Studio

**Képernyőkép:** ugyanaz a végpont kétszer az Endpoints Explorerben.

<p class="figure"><img class="shot" src="img/shot_vs_endpoints_duplicates.png" alt="Endpoints Explorer: a lunches és a numbers végpont kétszer, egyszer :int megkötéssel, egyszer nagybetűs controllernévvel" width="400"></p>

① `/api/lunches/{day:int}` és `/api/Lunches/{day}`: ugyanaz a végpont; a `{day:int}`-es sorból generálj kérést\
② ugyanígy a `numbers` végpont

## A.6 A kliens és a böngésző

| Tünet (a böngésző konzoljában) | Ok | Javítás |
|---|---|---|
| `… has been blocked by CORS policy: No 'Access-Control-Allow-Origin' header …` | az API nem engedi a kliens eredetét | `AddCors` + `UseCors`, a cím pontosan, perjel nélkül (8.1); élesben a beállításból (E.5) |
| `… Request header field content-type is not allowed …` (a `POST` előtti `OPTIONS` kérésnél) | a CORS-házirendből hiányzik az `AllowAnyHeader()` | 8.1 |
| `TypeError: Failed to fetch` és `net::ERR_CONNECTION_REFUSED` | nem fut az API, vagy rossz az `API_BASE` címe/portja | indítsd el az API-t; az `API_BASE` egyezzen a futó címmel |
| `404` a `favicon.ico`-ra | a böngésző magától kér egy ikont | nem hiba, figyelmen kívül hagyható |
| a táblázat egyik oszlopa üres, hibaüzenet nincs | a JavaScript más mezőnevet olvas, mint amit az API küld (`booking.RoomName` a `roomName` helyett) | a mezőnév `camelCase`, mint a válaszban (08. fejezet, **Mi a hiba?** E) |
| a módosított JavaScript nem érvényesül | a böngésző a régi fájlt használja | Ctrl + F5 (frissítés gyorsítótár nélkül) |
| a telefonon vagy az emulátorban nem éri el az API-t | a `localhost` ott a telefont jelenti | emulátorból `10.0.2.2`, telefonról a gép IP-címe és `0.0.0.0` (8.3) |

## A.7 Tesztek

| Tünet | Ok | Javítás |
|---|---|---|
| `SqlException`: `Cannot drop database …` vagy `… already exists` | a tesztosztályok párhuzamosan futnak, és ugyanazt az adatbázist törlik és hozzák létre | `[assembly: CollectionBehavior(DisableTestParallelization = true)]` (9.3) |
| a tesztek után eltűntek vagy megváltoztak a fejlesztői adataid | a teszt a saját gyár nélkül a fejlesztői adatbázisba írt | saját `WebApplicationFactory` külön adatbázissal (9.3) |
| `HttpRequestException` a `GetFromJsonAsync`-ban | a válasz nem `2xx` (például `404`) | a hibás esetet `GetAsync`-kal kérd, és a státuszkódot vizsgáld (9.2) |
| `xUnit2000` figyelmeztetés | felcserélted az `Assert.Equal` paramétereit | előbb az elvárt érték, utána a tényleges |
| az API projekt nem fordul le: `CS0246: The type or namespace name 'Fact' could not be found` (a hibás fájl a tesztprojektben van) | a tesztprojekt az API mappájába került, és az API projekt a tesztek `.cs` fájljait is lefordítaná | a tesztprojektet vedd ki a megoldásból, a mappáját tedd az API mappája mellé, és add hozzá újra (*Add → Existing Project*, 9.1) |
| a `POST` tesztek `401`-et kapnak | a végpont `[Authorize]`-t kapott | tokenes kliens a tesztben (D.7) |

## A.8 Szerveroldali nézetek (MVC)

| Tünet | Ok | Javítás |
|---|---|---|
| `InvalidOperationException: The view 'Index' was not found.` | a nézet nem a `Views\«Controller»` mappában van, vagy más a neve | a fájl helye és neve (10.1, 10. fejezet **Mi a hiba?** A) |
| `The model item passed into the ViewDataDictionary is of type …` | a nézet `@model`-je más típust vár, mint amit a controller ad | egyezzen a típus (**Mi a hiba?** B) |
| `400` az űrlap elküldésekor | hiányzik az antiforgery-token (például kézzel írt `action="…"` miatt) | `<form asp-action="…" method="post">`: így a token magától belekerül (10.4) |
| az ékezetek `&#xE9;` alakban jelennek meg a forrásban | a Razor alapból kódolja a nem ASCII karaktereket | nem hiba; ha zavar: `WebEncoderOptions` (10.1) |
| a legördülő lista üres | a `ViewBag`/`SelectList` nem került kitöltésre ebben az actionben (például a hibás `POST` után) | minden ágban töltsd ki (**Mi a hiba?** D) |

---

# B – MySQL és MariaDB

| | |
|---|---|
| **Témakör** | a database-first és a code-first menet MySQL- vagy MariaDB-adatbázissal: XAMPP és phpMyAdmin, a `MySql.EntityFrameworkCore` szolgáltató, kapcsolati szöveg, típusmegfeleltetés, eltérések az SQL Servertől |
| **Előfeltétel** | 03. fejezet (database-first), 11.4 („A” feladatsor); a B.5-höz a 06–09. fejezet |
| **Emlékeztető** | [MySQL-szintaxis](https://dev.mysql.com/doc/refman/8.4/en/sql-statements.html), [phpMyAdmin dokumentáció](https://docs.phpmyadmin.net/en/latest/) |
| **Becsült idő** | 2 óra, a B.5 még 1 óra |
| **Mintakód** | [`samples/APPENDIX-B`](samples/APPENDIX-B): a kerékpárkölcsönző és a teremfoglaló MySQL-lel, a tesztekkel |

A jegyzet SQL Serverrel dolgozik, mert a Visual Studióval együtt települ (LocalDB). Ha a feladathoz MySQL-szkriptet kapsz, vagy a gépen XAMPP fut (a webes tárgyakból ismered), az API ugyanúgy elkészíthető: a controllerek, a DTO-k és a LINQ-lekérdezések nem változnak, csak az adatbázis-szolgáltató, a kapcsolati szöveg és néhány típus.

A **XAMPP** valójában **MariaDB**-t telepít: ez a MySQL nyílt forrású testvére, ugyanazt a nyelvet beszéli, és a vezérlőpulton is *MySQL* néven szerepel. A függelék mindkettővel működik. A példákat MariaDB 10.11-gyel próbáltam ki.

**Olvasnivaló:** [MySQL Connector/NET: Entity Framework Core](https://dev.mysql.com/doc/connector-net/en/connector-net-entityframework-core.html) (MySQL-dokumentáció, angolul).

## B.1 Mi változik?

| | SQL Server (a jegyzetben) | MySQL / MariaDB |
|---|---|---|
| szerver | LocalDB, a Visual Studióval települ | XAMPP vezérlőpult: *MySQL* modul, *Start* |
| kezelőfelület | SQL Server Object Explorer, SSMS | phpMyAdmin: `http://localhost/phpmyadmin` (az *Apache* modul is fusson) |
| automatikus azonosító | `INT IDENTITY(1,1)` | `INT AUTO_INCREMENT` |
| szöveg | `NVARCHAR(n)` | `VARCHAR(n)` (`utf8mb4` kódolású táblában minden szöveg Unicode) |
| logikai érték | `BIT` | `TINYINT(1)` vagy `BOOLEAN` |
| név idézése | `[Name]` | `` `Name` `` |
| NuGet-csomag | `Microsoft.EntityFrameworkCore.SqlServer` | `MySql.EntityFrameworkCore` |
| regisztráció | `options.UseSqlServer(…)` | `options.UseMySQL(…)` |

A kapcsolati szöveg XAMPP alapbeállításával (`root` felhasználó, jelszó nélkül, 3306-os port):

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Port=3306;Database=bikerental;User=root;Password="
}
```

## B.2 Az adatbázis létrehozása

**Cél:** a 11.4 „A” feladatsor (kerékpárkölcsönző) adatbázisa MySQL-ben. A szkript: [`data/exam-a-bike-rental-mysql.sql`](data/exam-a-bike-rental-mysql.sql).

**Működés:**

1. Indítsd el a XAMPP vezérlőpultján az *Apache* és a *MySQL* modult.
2. Nyisd meg a böngészőben a phpMyAdmint: `http://localhost/phpmyadmin`.
3. Felül válaszd az *Importálás* fület, tallózd be a szkriptet, és indítsd el az importálást. A szkript maga hozza létre az adatbázist, ezért előtte semmit nem kell kijelölni.
4. A bal oldali listában megjelenik a `bikerental` adatbázis a `stations` és a `bikes` táblával.

> **Figyeld meg:** a szkript első parancsa a `SET NAMES utf8mb4;`. Ez mondja meg a szervernek, hogy a szkript szövegei UTF-8 kódolásúak. A phpMyAdmin magától is így küldi, de parancssorból (`mysql < szkript.sql`) e sor nélkül az ékezetek elromolhatnak: az API ilyenkor `"vÃ¡rosi"` és `"FÅ‘tÃ©r"` szöveget ad vissza a `"városi"` és a `"Főtér"` helyett. Ha ilyet látsz, futtasd újra a szkriptet ezzel a sorral.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| phpMyAdmin, *SQL* fül: `SELECT COUNT(*) FROM bikes;` | `16` |
| `SELECT Name FROM stations ORDER BY Name;` | Egyetem, Főtér, Kórház, Strand, Vasútállomás, ékezethelyesen |

## B.3 A projekt MySQL-lel

**Cél:** a `BikeRentalApi` projekt a MySQL-adatbázisból generált osztályokkal.

> **Új elem: a `MySql.EntityFrameworkCore` szolgáltató**
>
> A MySQL-hez az EF Core-nak más szolgáltató (provider) kell. A `MySql.EntityFrameworkCore` csomagot a MySQL fejlesztői (Oracle) adják ki, és van .NET 10-hez és EF Core 10-hez illő változata (10.0.x). A csomag licencét telepítéskor el kell fogadnod: a Visual Studio egy *License Acceptance* ablakot mutat.
>
> Sok internetes leírás a `Pomelo.EntityFrameworkCore.MySql` csomagot használja (`UseMySql(…, ServerVersion.AutoDetect(…))`). Ennek a legfrissebb kiadása (9.0.0, 2026 decemberében) csak EF Core 9-cel működik: az EF Core 10-es `Tools` csomag mellé telepítve a NuGet hibával leáll (`NU1107: Version conflict detected for Microsoft.EntityFrameworkCore.Relational`). Ha egy leírás a Pomelót mutatja, a parancsokban csak a csomag nevét és a `UseMySql` sort kell kicserélned.

**Működés:**

1. Új projekt: `BikeRentalApi` (a beállítások a jegyzet 1.1 feladata szerint).
2. NuGet: `MySql.EntityFrameworkCore` (10.0.x) és `Microsoft.EntityFrameworkCore.Tools` (10.0.x). Fogadd el a licencet.
3. Írd be a kapcsolati szöveget az `appsettings.json`-ba (B.1).
4. A *Package Manager Console*-ban (egy sorba írva):

```powershell
Scaffold-DbContext "Name=ConnectionStrings:DefaultConnection"
  MySql.EntityFrameworkCore -OutputDir Models
  -Context ApplicationDbContext -ContextDir Data -DataAnnotations
  -NoOnConfiguring
```

5. A `Program.cs`-ben a regisztráció (figyelj a nagy `SQL`-re a metódus nevében):

```csharp
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySQL(connectionString));
```

6. Másold át a 11.4 megoldásod controllereit és DTO-it. Ha a projekt neve ugyanaz, a névterek is egyeznek, és semmit nem kell átírnod.

A generált entitások neve a táblanév egyes számú, nagybetűs alakja: a `bikes` táblából `Bike` osztály és `Bikes` `DbSet` lesz, ahogy SQL Serveren a `Bikes` táblából. A `[Table("bikes")]` attribútum őrzi meg a valódi táblanevet.

A MySQL-típusok és a generált C#-típusok párjai (a `MySql.EntityFrameworkCore` 10.0.12-es változatával kipróbálva):

| MySQL / MariaDB | C# | Megjegyzés |
|---|---|---|
| `INT` | `int` | `[Column(TypeName = "int(11)")]` |
| `VARCHAR(n)`, `TEXT` | `string` | `[StringLength(n)]` |
| `TINYINT(1)`, `BOOLEAN` | `bool` | |
| `BIT(1)` | `ulong` | nem `bool`: ha ilyet látsz, kérj `TINYINT(1)`-et, vagy alakítsd át a DTO-ban |
| `DATE` | `DateTime` | nem `DateOnly`, mint SQL Serveren: a JSON-ben `"2027-03-15T00:00:00"` lesz |
| `DATETIME` | `DateTime` | |
| `TIME` | `TimeSpan` | |
| `DECIMAL(p, s)` | `decimal` | |
| `ENUM('a','b')` | `string` | |

> **Figyeld meg:** ha egy dátumot napként szeretnél a válaszban (`"2027-03-15"`), a DTO-ban legyen `DateOnly`, és a leképezésnél alakítsd át: `Date = DateOnly.FromDateTime(v.Date)`.

**Ellenőrizd:** a 11.4 feladatsor **Önellenőrzés** táblázatának minden sora ugyanazt adja, mint SQL Serverrel. Néhány próba:

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `GET /api/bikes` | 16 kerékpár, az elején `B-001` (Főtér) |
| `GET /api/stations/summary` | öt állomás névsorban, a Kórháznál `"bikeCount": 0` |
| `POST /api/bikes` az `E-007` kóddal kétszer | előbb `201`, `"id": 17`, aztán `409` |

## B.4 Eltérések, amikre figyelj

**Kis- és nagybetű, ékezet.** Az SQL Server alapbeállítása (`SQL_Latin1_General_CP1_CI_AS`) a kis- és nagybetűt nem, az ékezetet viszont megkülönbözteti. A MySQL-szkriptek gyakori magyar rendezési szabálya (`utf8mb4_hungarian_ci`) MariaDB-n **a hosszú és a rövid magánhangzót sem**: az `a`–`á`, `e`–`é`, `o`–`ó`, `u`–`ú`, `ö`–`ő` és `ü`–`ű` pár egyenlő, ezért a `LIKE '%ter%'` megtalálja a `Főtér`-t. Az `ö` és az `ü` viszont külön betű, nem az `o` és az `u` ékezetes változata: a `'tor' = 'tör'` hamis. (A másik két gyakori szabály, a `utf8mb4_general_ci` és a `utf8mb4_unicode_ci` ezeket is egyenlőnek veszi.) Egy keresővégpont (`Contains`) ezért MySQL-ben több találatot adhat, mint SQL Serveren.

A rendezés a `utf8mb4_hungarian_ci` szabállyal a magyar ábécét követi: Oxford, Ózd, Örs, Ötvös. Az SQL Server alapbeállítása az `Ö`-t az `O`, az `Ü`-t az `U` közé keveri: Örs, Ötvös, Oxford, Ózd. Ha SQL Serveren magyar sorrend kell, `Hungarian_CI_AS` rendezési szabályt adj meg.

| Feltétel | SQL Server (`CI_AS`) | MariaDB (`utf8mb4_hungarian_ci`) |
|---|---|---|
| `'Főtér' LIKE '%ter%'` | hamis | igaz |
| `'Főtér' LIKE '%fo%'` | hamis | hamis |
| `'Újváros' = 'újváros'` | igaz | igaz |
| `'Szabó' LIKE '%zab%'` | igaz (`Hungarian_CI_AS`-sel hamis, 4.1) | igaz |

**Táblanevek.** Windowson a MySQL a táblaneveket kisbetűsen tárolja, ezért a szkriptekben is kisbetűs nevek szerepelnek (`stations`, `bikes`). Az osztályok neve ettől még `Station` és `Bike`.

**Hibaüzenetek.** A gyakori kapcsolódási hibák (a `fail:` sor alatt, a konzolban):

| Üzenet | Ok | Javítás |
|---|---|---|
| `Unable to connect to any of the specified MySQL hosts` | nem fut a MySQL, vagy rossz a port | XAMPP: *MySQL* → *Start*; nézd meg a portot a vezérlőpulton |
| `Unknown database 'bikerentl'` | elírt adatbázisnév | javítsd a kapcsolati szövegben |
| `Access denied for user 'root'@'localhost' (using password: YES)` | rossz jelszó | XAMPP-ban alapból üres: `Password=` |

## B.5 Code-first MySQL-lel

**Cél:** a 06–09. fejezet teremfoglaló API-ja MySQL-adatbázissal, a saját osztályaidból készülő táblákkal.

A controllerek, a service-ek és a DTO-k itt sem változnak. Hat helyen viszont hozzá kell nyúlni a projekthez, és a hibák egy része csak futás közben derül ki. A lépéseket MariaDB 10.4-gyel és MySQL 8.4-gyel próbáltam ki, a `MySql.EntityFrameworkCore` 10.0.12-es változatával; egy későbbi kiadással némelyik fölöslegessé válhat.

**Működés:**

1. **Csomagok.** Távolítsd el a `Microsoft.EntityFrameworkCore.SqlServer`-t, és telepítsd a `MySql.EntityFrameworkCore`-t meg a `Microsoft.EntityFrameworkCore.Relational`-t (mindkettőből a legfrissebb 10.0.x). A második azért kell, mert a MySQL-csomag egy régebbi EF Core-t kér, és ettől a tesztprojekt nem fordulna le.
2. **Kapcsolati szöveg**, a végén a kódolással:

```json
"DefaultConnection": "Server=localhost;Port=3306;Database=room_booking;User=root;Password=;CharSet=utf8mb4"
```

3. **Ellenőrző megszorítás** (6.3). A szögletes zárójel csak az SQL Serveré, nélküle mindkét adatbázis érti: `t.HasCheckConstraint("CK_Bookings_EndAfterStart", "EndTime > StartTime")`.
4. **Dátum és idő.** A csomag `DateTime`-ot és `TimeSpan`-t olvas, `DateOnly`-t és `TimeOnly`-t nem. Az entitás maradhat a régi, ha megmondod, hogyan alakítsa át. Új fájl: `Data\MySqlConverters.cs`:

```csharp
public class DateOnlyConverter() : ValueConverter<DateOnly, DateTime>(
    date => date.ToDateTime(TimeOnly.MinValue),
    value => DateOnly.FromDateTime(value));

public class TimeOnlyConverter() : ValueConverter<TimeOnly, TimeSpan>(
    time => time.ToTimeSpan(),
    value => TimeOnly.FromTimeSpan(value));
```

A contextben egyszer kell beállítani, minden entitásra érvényes:

```csharp
protected override void ConfigureConventions(
    ModelConfigurationBuilder configurationBuilder)
{
    configurationBuilder.Properties<DateOnly>()
        .HaveConversion<DateOnlyConverter>().HaveColumnType("date");
    configurationBuilder.Properties<TimeOnly>()
        .HaveConversion<TimeOnlyConverter>().HaveColumnType("time");
}
```

5. **Regisztráció.** A MariaDB-hez (tehát a XAMPP-hoz is) egy interceptor is kell, a kódja lejjebb van. MySQL mellett sem zavar:

```csharp
options.UseMySQL(connectionString)
    .AddInterceptors(new MariaDbLockInterceptor())
```

6. **Migrációk.** Az SQL Serverhez készültek itt le sem fordulnak: a `Migrations` mappa helyett új kell (`Add-Migration InitialCreate`). Az `Up` metódus **első** utasítása elé írd be:

```csharp
// A táblák innen öröklik a kódolást és a magyar rendezést.
migrationBuilder.Sql("ALTER DATABASE CHARACTER SET utf8mb4 "
    + "COLLATE utf8mb4_hungarian_ci;");
```

7. `Update-Database`. Közben megjelenhet egy `fail: … An error occurred using a transaction.` sor; ha az utolsó sor `Done.`, a táblák és a kezdőadatok is elkészültek.

> **Új elem: interceptor**
>
> Olyan osztály, amely az EF Core és az adatbázis közé áll, és elküldés előtt beleszólhat az SQL-parancsba. A migráció előtt az EF Core zárolást kér, hogy ketten ne módosítsák egyszerre az adatbázist. A csomag ehhez `-1` várakozási időt ad meg: MySQL-ben ez azt jelenti, hogy „bármeddig”, a MariaDB-ben hibás érték.

```csharp
public class MariaDbLockInterceptor : DbCommandInterceptor
{
    public override InterceptionResult<object> ScalarExecuting(
        DbCommand command, CommandEventData eventData,
        InterceptionResult<object> result)
    {
        if (IsLock(command))
        {
            command.CommandText =
                command.CommandText.Replace(",-1)", ",60)");
        }
        return result;
    }

    // A MariaDB válasza int, a csomag viszont long értéket vár.
    public override object? ScalarExecuted(
        DbCommand command, CommandExecutedEventData eventData,
        object? result)
    {
        return IsLock(command) && result is int value
            ? (long)value
            : result;
    }

    private static bool IsLock(DbCommand command)
    {
        return command.CommandText.StartsWith(
            "SELECT GET_LOCK(", StringComparison.Ordinal);
    }
}
```

**Melyik lépés maradt ki?**

| Mit látsz? | Lépés |
|---|---|
| `CS1705: Assembly 'RoomBookingApi' … uses 'Microsoft.EntityFrameworkCore, Version=10.0.16.0 …'` a tesztprojekt fordításakor | 1. |
| `Szűts Anna` helyett `Szuts Anna` az adatbázisban, hibaüzenet nélkül | 2. és 6. |
| `You have an error in your SQL syntax; … near '[EndTime] > [StartTime])'` | 3. |
| `500`, a konzolban `Unable to cast object of type 'System.DateTime' to type 'System.DateOnly'` | 4. |
| `Unable to cast object of type 'System.DBNull' to type 'System.Int64'` az `Update-Database`-nél | 5. |
| `Table 'Equipment' already exists` | egy korábbi migráció félbemaradt, lásd lejjebb |

> **Figyeld meg: a félbemaradt migráció.** SQL Serveren egy hibás migráció nyomtalanul visszavonódik. A MySQL minden `CREATE TABLE` után magától véglegesít: ami a hibáig elkészült, az ott marad, és a következő `Update-Database` abba ütközik bele. Fejlesztéskor töröld az adatbázist (`Drop-Database`), és kezdd elölről.

> **Figyeld meg: az elveszett ékezet.** A XAMPP mai változatai alapból `utf8mb4` kódolással indulnak, egy régebbi vagy másképp beállított szerver viszont `latin1`-gyel. Abban nincs `ő` és `ű`, és a szerver szó nélkül `o`-t és `u`-t ír helyettük. A kapcsolat és a tábla kódolása két külön dolog, mindkettőnek jónak kell lennie.

**Ellenőrizd:** a 09. fejezet tesztprojektjében csak a tesztadatbázis kapcsolati szövegét írd át (`Database=room_booking_tests`), majd *Run All*: mind a 17 teszt zöld.

> **Vizsgaszemmel.** Ha a feladathoz SQL Server- és MySQL-szkript is jár, azzal dolgozz, amelyikkel gyakoroltál: a parancsok, a csomagnevek és a tipikus hibák a kezedben legyenek. Ha MySQL-t választasz, a 11. fejezet ellenőrzőlistájában csak a csomag nevét, a `UseMySQL` sort és a kapcsolati szöveget kell másképp kipipálnod.

**Gyakorló feladat:** írd át a 11.5 („B”, pizzéria) szkriptjét MySQL-re a B.1 táblázata alapján (`DATETIME2(0)` helyett `DATETIME`, `DECIMAL` marad), és oldd meg a feladatsort MySQL-adatbázissal. Az Önellenőrzés táblázat minden sorának ugyanazt kell adnia.

---

# C – Minimal API

| | |
|---|---|
| **Témakör** | végpontok controller nélkül: `MapGet`, `MapPost` …; a kezelőfüggvény paraméterei; `Results` és `TypedResults`; `MapGroup`; ellenőrzés `AddValidation`-nel; összehasonlítás a controllerekkel |
| **Előfeltétel** | 02. fejezet (koncertnaptár) |
| **Emlékeztető** | [Lambdakifejezések](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/lambda-expressions), [bővítő metódusok](https://learn.microsoft.com/dotnet/csharp/programming-guide/classes-and-structs/extension-methods) (C#-dokumentáció) |
| **Becsült idő** | 2 óra |
| **Mintakód** | [`samples/APPENDIX-C`](samples/APPENDIX-C): a koncertnaptár a C.2 után |

A jegyzet controllerekkel dolgozik: egy végpont egy osztály egy metódusa, az útvonalat attribútumok adják. A **Minimal API** ugyanezt controller nélkül írja le: a `Program.cs`-ben (vagy egy külön fájlban) egy sor köt össze egy útvonalat egy függvénnyel. A Microsoft dokumentációja új projektekhez ezt ajánlja, a Visual Studio *ASP.NET Core Web API* sablonja is ilyen kódot ad, ha a *Use controllers* jelölőnégyzet nincs bekapcsolva.

A függelék a 02. fejezet koncertnaptárát írja át. Az adatok (`Concert`, `ConcertStore`) változatlanok, csak a controller helyett lesz más.

**Olvasnivaló:** [APIs overview](https://learn.microsoft.com/aspnet/core/fundamentals/apis?view=aspnetcore-10.0), [Minimal APIs quick reference](https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis?view=aspnetcore-10.0) és [Tutorial: Create a Minimal API](https://learn.microsoft.com/aspnet/core/tutorials/min-web-api?view=aspnetcore-10.0) (Microsoft Learn, angolul).

## C.1 Az első végpontok

**Cél:** új projekt: `ConcertsMinimalApi`. Négy végpont controller nélkül: a lista, egy koncert, új koncert felvétele és törlése.

**Végpontok:**

| Metódus | Útvonal | Mit csinál? | Siker | Hiba |
|---|---|---|---|---|
| `GET` | `/api/concerts` | a koncertek időrendben | 200 | |
| `GET` | `/api/concerts/{id}` | egy koncert | 200 | 404 |
| `POST` | `/api/concerts` | új koncert | 201 | 400 |
| `DELETE` | `/api/concerts/{id}` | a koncert törlése | 204 | 404 |

> **Új elem: `MapGet`, `MapPost`, `MapDelete` és a kezelőfüggvény**
>
> Egy végpont egy sor: a metódus (`MapGet`), az útvonal és a **kezelőfüggvény** (handler), amely lefut, ha kérés érkezik:
>
> ```csharp
> app.MapGet("/api/concerts/{id:int}", (int id, ConcertStore store) =>
> {
>     Concert? concert = store.Concerts.FirstOrDefault(c => c.Id == id);
>     return concert is null ? Results.NotFound() : Results.Ok(concert);
> });
> ```
>
> A függvény paramétereit az ASP.NET Core tölti ki, a controller actionjéhez hasonlóan:
>
> - ami az útvonalban szerepel (`{id}`), az onnan jön;
> - ami regisztrált szolgáltatás (`ConcertStore`), azt a függőséginjektálás adja: a controller konstruktora helyett itt kéri a függvény;
> - az összetett típus (`Concert`) a kérés törzséből, JSON-ből jön;
> - a többi egyszerű típus (`string? venue`) a query stringből.
>
> A válaszokat a `Results` osztály metódusai adják: `Results.Ok(…)`, `Results.NotFound()`, `Results.Created(cím, elem)`, `Results.NoContent()`, ahogy a controllerben az `Ok()`, a `NotFound()` és társaik. Ha a függvény egyszerűen egy objektumot ad vissza, az `200 OK` és JSON lesz.

**Működés:**

1. Új projekt az *ASP.NET Core Web API* sablonnal: `ConcertsMinimalApi`. A beállításoknál a *Use controllers* jelölőnégyzet **ne** legyen bekapcsolva, az *Enable OpenAPI support* most se.
2. A sablon `Program.cs`-éből töröld az időjárásos részt (a `summaries` tömböt, a `MapGet("/weatherforecast", …)` hívást és a `WeatherForecast` recordot).
3. Másold át a 02. fejezetből a `Models\Concert.cs`-t és a `Services\ConcertStore.cs`-t, és írd át bennük a névteret `ConcertsMinimalApi`-ra.
4. A `Program.cs`:

```csharp
using ConcertsMinimalApi.Models;
using ConcertsMinimalApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ConcertStore>();
// A [Required], [Range] … ellenőrzése a végpontokon.
builder.Services.AddValidation();
// A hibaválaszok ProblemDetails formában (application/problem+json).
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseHttpsRedirection();

// GET: api/concerts
app.MapGet("/api/concerts", (ConcertStore store) =>
    store.Concerts.OrderBy(c => c.Date).ToList());

// GET: api/concerts/3   (a fenti dobozból)

// POST: api/concerts
app.MapPost("/api/concerts", (Concert concert, ConcertStore store) =>
{
    concert.Id = store.NextId();
    store.Concerts.Add(concert);
    return Results.Created($"/api/concerts/{concert.Id}", concert);
});

// DELETE: api/concerts/3   (a GET mintájára: keresés, NotFound,
//                          Remove, Results.NoContent())

app.Run();
```

5. Egészítsd ki a két hiányzó végponttal, indítsd el, és nézd meg az Endpoints Explorerben: a végpontok ugyanúgy megjelennek, mint a controlleresek.

**Kérés:**

```http
POST {{ConcertsMinimalApi_HostAddress}}/api/concerts
Content-Type: application/json

{
  "performer": "",
  "venue": "Rockkert",
  "date": "2027-04-10",
  "ticketPrice": 60000
}
```

**Válasz:**

```text
HTTP/1.1 400 Bad Request
Content-Type: application/problem+json

{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Performer": [
      "Az előadó megadása kötelező."
    ],
    "TicketPrice": [
      "A jegyár 0 és 50 000 Ft között lehet."
    ]
  },
  "traceId": "00-5e360ac80528e1c332622248051f6832-e64a3f6f25ee702f-00"   ← nálad más lesz
}
```

> **Figyeld meg:** a controllernél az `[ApiController]` attribútum magától ellenőrzi a `[Required]` és a `[Range]` szabályokat. A Minimal API-nál ezt az `AddValidation()` sor kapcsolja be. Nélküle a fenti kérés is `201 Created` választ kap, és üres előadónévvel kerül be a koncert. Az `AddProblemDetails()` nélkül a `400` válasz törzsében csak a `title` és az `errors` szerepel.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `GET /api/concerts` | `200`, hat koncert időrendben |
| `GET /api/concerts/3`, majd `/api/concerts/99` | `200` a Szélmalom Kvartettel, majd `404` |
| `GET /api/concerts/abc` | `404`: az `{id:int}` megkötés itt is működik |
| `POST` érvényes koncerttel | `201`, `"id": 7`, `Location: /api/concerts/7` |
| `POST` a fenti hibás adatokkal | `400`, a `Performer` és a `TicketPrice` hibája |
| `DELETE /api/concerts/7` kétszer | `204`, majd `404` |

## C.2 Rendezett kód: csoport és külön fájl

**Cél:** a végpontok egy külön osztályba kerülnek, és elkészül a 02. fejezet többi végpontja is (szűrés, módosítás, `PATCH`).

> **Új elem: `MapGroup`, `TypedResults`, `Results<…>`**
>
> - A `MapGroup("/api/concerts")` egy közös előtagú csoportot ad: a csoport végpontjainál már csak az útvonal vége kell (`"/{id:int}"`), ahogy a controllernél a `[Route]` és a `[HttpGet("{id:int}")]` együtt.
> - A kezelőfüggvény lehet egy nevesített, statikus metódus is: a `Program.cs` így rövid marad, és egy végpont egy metódus, mint a controllerben.
> - A `TypedResults` a `Results` típusos párja. A metódus visszatérési típusa felsorolja, milyen válaszok lehetségesek: a `Results<Ok<Concert>, NotFound>` „vagy 200 egy koncerttel, vagy 404”. A fordító ellenőrzi, hogy mást ne adj vissza, és az OpenAPI-leírás (8.4) is ebből tudja a lehetséges státuszkódokat.

**Működés:**

1. Új mappa: `Endpoints`, benne a `ConcertEndpoints.cs`:

```csharp
using ConcertsMinimalApi.Models;
using ConcertsMinimalApi.Services;
using Microsoft.AspNetCore.Http.HttpResults;

namespace ConcertsMinimalApi.Endpoints;

public static class ConcertEndpoints
{
    // A Program.cs-ben: app.MapConcertEndpoints();
    public static void MapConcertEndpoints(this WebApplication app)
    {
        RouteGroupBuilder group = app.MapGroup("/api/concerts");

        group.MapGet("/", GetConcerts);
        group.MapGet("/{id:int}", GetConcert);
        group.MapPost("/", CreateConcert);
        group.MapPut("/{id:int}", UpdateConcert);
        group.MapPatch("/{id:int}/sold-out", MarkSoldOut);
        group.MapDelete("/{id:int}", DeleteConcert);
    }

    // GET: api/concerts/3
    static Results<Ok<Concert>, NotFound> GetConcert(int id,
        ConcertStore store)
    {
        Concert? concert = store.Concerts.FirstOrDefault(c => c.Id == id);
        if (concert is null)
        {
            return TypedResults.NotFound();
        }
        return TypedResults.Ok(concert);
    }

    // POST: api/concerts
    static Created<Concert> CreateConcert(Concert concert,
        ConcertStore store)
    {
        concert.Id = store.NextId();
        store.Concerts.Add(concert);
        return TypedResults.Created($"/api/concerts/{concert.Id}", concert);
    }

    // … a többi metódus
}
```

2. A `MapConcertEndpoints` egy **bővítő metódus** (a `this` miatt): úgy hívod, mintha a `WebApplication` saját metódusa volna. A `Program.cs`-ből töröld a `MapGet`/`MapPost` sorokat, és a helyükre ez kerül:

```csharp
using ConcertsMinimalApi.Endpoints;
// …
app.MapConcertEndpoints();
```

3. Írd meg a többi metódust a 02. fejezet controllerének actionjei alapján. A törzsük szinte szó szerint ugyanaz, csak `return NotFound();` helyett `return TypedResults.NotFound();` áll. A visszatérési típusok:

| Metódus | Visszatérési típus |
|---|---|
| `GetConcerts(ConcertStore store, string? venue, DateOnly? from, DateOnly? to, bool available = false)` | `Results<Ok<List<Concert>>, ValidationProblem>` |
| `UpdateConcert(int id, Concert concert, ConcertStore store)` | `Results<NoContent, NotFound, BadRequest>` |
| `MarkSoldOut(int id, ConcertStore store)` | `Results<NoContent, NotFound>` |
| `DeleteConcert(int id, ConcertStore store)` | `Results<NoContent, NotFound>` |

4. A dátumhiba a listánál (`from` későbbi, mint `to`) a `ModelState` helyett szótárral készül:

```csharp
return TypedResults.ValidationProblem(new Dictionary<string, string[]>
{
    ["from"] = ["A kezdő dátum nem lehet későbbi a záró dátumnál."]
});
```

**Ellenőrizd:** a 2.4–2.6 feladat **Ellenőrizd** táblázatának sorai ugyanazt adják. Néhány próba:

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `GET /api/concerts?venue=rockkert&available=true` | a Délibáb Expressz és a Neonlepke |
| `GET /api/concerts?from=2027-03-01&to=2027-01-01` | `400`, a `from` kulcsnál a magyar hibaüzenet |
| `PATCH /api/concerts/1/sold-out`, majd `GET /api/concerts/1/sold-out` | `204`, majd `405 Method Not Allowed`, `Allow: PATCH` |
| `PUT /api/concerts/3` a törzsben `"id": 4`-gyel | `400` |

## C.3 Controller vagy Minimal API?

Ugyanaz az API, a legtöbb esetben ugyanazok a válaszok. A két koncertnaptár futtatásakor látható különbségek:

| | Controller (`[ApiController]`) | Minimal API |
|---|---|---|
| hol a végpont? | osztály, action, attribútumok | `Map…` hívás és kezelőfüggvény |
| `[Required]`, `[Range]` ellenőrzése | magától | `builder.Services.AddValidation()` kell |
| `Location` fejléc | `CreatedAtAction`: teljes cím (`http://localhost:5053/api/concerts/7`) | `Created(cím, …)`: amit megadsz (`/api/concerts/7`) |
| hibás érték a query stringben (`?from=március`) | `400`, `"from": ["The value 'március' is not valid."]` | `400`, fejlesztéskor `Failed to bind parameter "Nullable<DateOnly> from" from "március".`, élesben (Production) üres törzs |
| hibás JSON a törzsben | `400`, a hiba a `$.date` kulcsnál | `400`, fejlesztéskor `Failed to read parameter "Concert concert" from the request body as JSON.`, élesben üres törzs |
| kisbetűs `Location` | csak `LowercaseUrls = true` esetén | az kerül bele, amit a `Created`-be írsz |
| integrációs teszt | `WebApplicationFactory<Program>` | ugyanúgy (09. fejezet) |

Mikor melyik? A Microsoft új projektekhez a Minimal API-t ajánlja, sok meglévő vállalati kód viszont controlleres. Kis, néhány végpontos API-nál a Minimal API rövidebb. Sok végpontnál és közös szabálynál (szűrők, jogosultság) a controller áttekinthetőbb lehet, bár a `MapGroup` és a külön fájl is rendet ad.

> **Vizsgaszemmel.** A jegyzet és a 11. fejezet feladatsorai controllerekkel készülnek, és a vizsgán is egy módszert érdemes biztosan tudni. Ha a Minimal API-t választod, ellenőrizd, hogy az `AddValidation()` és az `AddProblemDetails()` a `Program.cs`-ben van, különben a hibás kérések is `201`-et kapnak.

**Gyakorló feladat:** írd át a 02. fejezet 2.7 feladatát (futóverseny-nevezések) Minimal API-ra, `MapGroup`-pal és külön fájllal.

---

# D – Hitelesítés JWT-vel

| | |
|---|---|
| **Témakör** | hitelesítés és jogosultság; `401` és `403`; a JWT felépítése; jelszó tárolása hash-ként (`PasswordHasher`); regisztráció és bejelentkezés; `[Authorize]`, szerepkörök; a token a `.http` fájlban, a JavaScript-kliensben és az integrációs tesztekben |
| **Előfeltétel** | 06–09. fejezet (a teremfoglaló API a migrációkkal, a service réteggel, a klienssel és a tesztekkel) |
| **Emlékeztető** | [`localStorage`](https://developer.mozilla.org/docs/Web/API/Window/localStorage), [`fetch` fejlécekkel](https://developer.mozilla.org/docs/Web/API/Fetch_API/Using_Fetch#setting_headers) (MDN) |
| **NuGet** | `Microsoft.AspNetCore.Authentication.JwtBearer` (10.0.x) |
| **Becsült idő** | 4–6 óra |
| **Mintakód** | [`samples/APPENDIX-D`](samples/APPENDIX-D): a teremfoglaló bejelentkezéssel, a tesztekkel; a kiinduló állapota: [`samples/CH09`](samples/CH09) |

A jegyzet API-jait bárki használhatja, aki eléri a címüket. Egy valódi alkalmazásban ez ritkán elég: foglalni csak bejelentkezett felhasználó tudjon, termet felvenni csak az adminisztrátor. A KKK és a PTT nem kéri a hitelesítést, a vizsgaremekben mégis sokszor kell, mert az alkalmazás egy valódi problémát old meg (KKK 8.4.2).

Ez a függelék a teremfoglaló API-t (06–09. fejezet) bővíti: felhasználók táblája, regisztráció, bejelentkezés, és a végpontok egy része csak tokennel érhető el.

**Olvasnivaló:** [Configure JWT bearer authentication](https://learn.microsoft.com/aspnet/core/security/authentication/configure-jwt-bearer-authentication?view=aspnetcore-10.0), [Simple authorization](https://learn.microsoft.com/aspnet/core/security/authorization/simple?view=aspnetcore-10.0) és [Role-based authorization](https://learn.microsoft.com/aspnet/core/security/authorization/roles?view=aspnetcore-10.0) (Microsoft Learn, angolul).

## D.1 Fogalmak

| Fogalom | Jelentés | Ha nem sikerül |
|---|---|---|
| **hitelesítés** (authentication) | ki vagy? A szerver megállapítja, melyik felhasználó küldte a kérést. | `401 Unauthorized`: nincs token, vagy érvénytelen |
| **jogosultság** (authorization) | mit tehetsz? A szerver eldönti, hogy az adott felhasználó elvégezheti-e a műveletet. | `403 Forbidden`: tudjuk, ki vagy, de ehhez nincs jogod |
| **token** | a bejelentkezéskor kapott szöveg, amelyet a kliens minden védett kéréshez elküld: `Authorization: Bearer «token»` | |
| **szerepkör** (role) | a felhasználó csoportja, például `admin` vagy `user`; a jogosultság ehhez köthető | |

> **Új elem: a JWT**
>
> A **JWT** (JSON Web Token) három, ponttal elválasztott részből áll: `fejléc.adatok.aláírás`. Az első kettő Base64URL-kódolású JSON, bárki visszafejtheti. A D.4 feladat egyik tokenjének első két része visszafejtve:
>
> ```json
> {"alg":"HS256","typ":"JWT"}
> {"aud":"RoomBookingClient","iss":"RoomBookingApi","exp":1796702670,
>  "sub":"1","name":"admin","role":"admin","iat":1796699070,"nbf":1796699070}
> ```
>
> Az adatok (claimek): `sub` a felhasználó azonosítója, `name` a neve, `role` a szerepköre, `exp` a lejárat ideje (másodpercben, 1970 óta), `iss` a kiadó, `aud` a címzett. A harmadik rész az **aláírás**: a szerver a saját titkos kulcsával számolja ki az első két részből. Ha valaki átírja a tokenben a `"role": "user"`-t `"admin"`-ra, az aláírás nem egyezik, és a szerver elutasítja.
>
> A token tehát **nem titkosított, csak aláírt**: jelszót és más titkot soha ne tegyél bele. A szerver nem tárolja a kiadott tokeneket, minden kérésnél csak az aláírást és a lejáratot ellenőrzi; ez illik a REST állapotmentes (stateless) elvéhez.

## D.2 Felhasználók az adatbázisban

**Cél:** új `Users` tábla, benne egy `admin` felhasználó. A jelszó nem kerül az adatbázisba, csak a belőle számolt **hash**.

> **Új elem: jelszó-hash a `PasswordHasher`-rel**
>
> A jelszót soha nem tároljuk úgy, ahogy a felhasználó beírta: ha az adatbázis kiszivárog, minden fiók veszélyben van. A **hash** egy egyirányú függvény eredménye: a jelszóból kiszámolható, de visszafelé nem. Belépéskor a beírt jelszóból újra kiszámoljuk, és összevetjük a tárolttal.
>
> Az ASP.NET Core-ban kész osztály van rá, külön csomag nélkül (`using Microsoft.AspNetCore.Identity;`):
>
> ```csharp
> PasswordHasher<AppUser> hasher = new();
> user.PasswordHash = hasher.HashPassword(user, "Admin123!");
> PasswordVerificationResult result =
>     hasher.VerifyHashedPassword(user, user.PasswordHash, "Admin123!");
> ```
>
> A `HashPassword` minden hívásnál más szöveget ad (véletlen „sóval” keveri a jelszót), ezért két azonos jelszó hash-e sem egyezik. Az ellenőrzés eredménye `Success` vagy `Failed`.

**Működés:**

1. Új entitás: `Models\AppUser.cs`.

```csharp
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace RoomBookingApi.Models;

// Nem User a neve: a ControllerBase-nek már van User tulajdonsága.
[Index(nameof(UserName), IsUnique = true)]
public class AppUser
{
    public int Id { get; set; }

    [StringLength(30)]
    public string UserName { get; set; } = "";

    [StringLength(200)]
    public string PasswordHash { get; set; } = "";

    [StringLength(10)]
    public string Role { get; set; } = "user";
}
```

2. Az `ApplicationDbContext`-be: `public DbSet<AppUser> Users { get; set; }`.
3. A `SeedData.Fill` elejére (a `Rooms.Any()` ellenőrzés **elé**, hogy a már feltöltött adatbázisba is bekerüljön):

```csharp
if (!context.Users.Any())
{
    AppUser admin = new() { UserName = "admin", Role = "admin" };
    admin.PasswordHash = new PasswordHasher<AppUser>()
        .HashPassword(admin, "Admin123!");
    context.Users.Add(admin);
    context.SaveChanges();
}
```

4. *Package Manager Console*: `Add-Migration AddUsers`, majd `Update-Database`.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Megnézed a migrációt | `CreateTable` a `Users` táblára, `CreateIndex` az `IX_Users_UserName` egyedi indexre |
| SQL Server Object Explorer: a `Users` tábla adatai | egy sor: `admin`, `admin` szerepkör, a `PasswordHash` `AQAAAA…` kezdetű, 84 karakteres szöveg |
| A többi tábla | a termek és a foglalások megmaradtak |

## D.3 A JWT beállítása

**Cél:** az API ellenőrzi a kérésekben érkező tokeneket, és maga is tud tokent kiadni.

**Működés:**

1. NuGet: `Microsoft.AspNetCore.Authentication.JwtBearer`, a 10.0.x verzió. Ha a fordítás ezután `NU1903` figyelmeztetést ad a `Microsoft.Bcl.Cryptography` csomagra (a jegyzet készítésekor így volt), telepítsd azt is külön, szintén a legfrissebb 10.0.x verzióban: ezzel a javított változat kerül a projektbe a JWT-csomag által hozott régebbi helyett.
2. Az `appsettings.json`-ba új szakasz:

```json
"Jwt": {
  "Issuer": "RoomBookingApi",
  "Audience": "RoomBookingClient",
  "ExpiryMinutes": 60
}
```

3. A titkos kulcs **nem** kerül az `appsettings.json`-ba, mert az a repóval együtt bárkihez eljut. Fejlesztéskor az `appsettings.Development.json`-ba írj egy külön fejlesztői kulcsot. Ez a fájl is a repóba kerül, ezért ezt a kulcsot bárki láthatja, és élesben sosem használható: ott egy másik kulcs jön környezeti változóból (E függelék):

```json
"Jwt": {
  "Key": "fejlesztoi-kulcs-csak-sajat-gepre-0123456789"
}
```

4. Új osztály a `Services` mappába, a beállítások olvasásához (mint a 7.5 `BookingOptions`-e):

```csharp
namespace RoomBookingApi.Services;

// Az appsettings.json "Jwt" szakasza.
public class JwtOptions
{
    public string Issuer { get; set; } = "";
    public string Audience { get; set; } = "";
    public string Key { get; set; } = "";
    public int ExpiryMinutes { get; set; } = 60;
}
```

5. A `Program.cs`-ben, a service-ek regisztrálása után:

```csharp
JwtOptions jwt = builder.Configuration.GetSection("Jwt").Get<JwtOptions>()
    ?? throw new InvalidOperationException("Nincs Jwt szakasz.");
if (jwt.Key.Length < 32)
{
    throw new InvalidOperationException(
        "A Jwt:Key beállítás hiányzik, vagy rövidebb 32 karakternél.");
}
builder.Services.Configure<JwtOptions>(
    builder.Configuration.GetSection("Jwt"));
builder.Services.AddSingleton<TokenService>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // A claimek neve marad: sub, name, role.
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = jwt.Issuer,
            ValidAudience = jwt.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwt.Key)),
            NameClaimType = "name",
            RoleClaimType = "role"
        };
    });
builder.Services.AddAuthorization();
```

6. A middleware-ek közé, a `UseCors` után, **ebben a sorrendben**:

```csharp
app.UseAuthentication();
app.UseAuthorization();
```

> **Figyeld meg:** a sorrend számít. Ha a `UseAuthorization` áll elöl, a jogosultság-ellenőrzés még nem tudja, ki küldte a kérést, és érvényes tokennel is `401` a válasz. A kulcs hosszát a program indításkor ellenőrzi: ha hiányzik (például élesben nincs beállítva), a szerver el sem indul, és a konzolban ott a magyar üzenet. Ellenőrzés nélkül minden kérés `500`-at kapna (`IDX10703: … key length is zero`).

7. A token kiadása: `Services\TokenService.cs`.

```csharp
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using RoomBookingApi.Dtos;
using RoomBookingApi.Models;

namespace RoomBookingApi.Services;

public class TokenService(IOptions<JwtOptions> options)
{
    private readonly JwtOptions jwt = options.Value;

    public TokenDto CreateToken(AppUser user)
    {
        DateTime expiresAt = DateTime.UtcNow.AddMinutes(jwt.ExpiryMinutes);
        SymmetricSecurityKey key = new(Encoding.UTF8.GetBytes(jwt.Key));
        SecurityTokenDescriptor descriptor = new()
        {
            Issuer = jwt.Issuer,
            Audience = jwt.Audience,
            Expires = expiresAt,
            Subject = new ClaimsIdentity(
            [
                new Claim("sub", user.Id.ToString()),
                new Claim("name", user.UserName),
                new Claim("role", user.Role)
            ]),
            SigningCredentials = new SigningCredentials(key,
                SecurityAlgorithms.HmacSha256)
        };
        return new TokenDto
        {
            Token = new JsonWebTokenHandler().CreateToken(descriptor),
            ExpiresAt = expiresAt,
            UserName = user.UserName,
            Role = user.Role
        };
    }
}
```

A `TokenDto` a `Dtos` mappába kerül: `Token`, `ExpiresAt` (`DateTime`), `UserName`, `Role`.

## D.4 Regisztráció és bejelentkezés

**Cél:** új `AuthController` három végponttal.

**Végpontok:**

| Metódus | Útvonal | Mit csinál? | Siker | Hiba |
|---|---|---|---|---|
| `POST` | `/api/auth/register` | új felhasználó `user` szerepkörrel | 204 | 400, 409 |
| `POST` | `/api/auth/login` | bejelentkezés: tokent ad | 200 | 400, 401 |
| `GET` | `/api/auth/me` | a bejelentkezett felhasználó neve és szerepköre | 200 | 401 |

**Működés:**

1. Két új DTO. A `RegisterDto`: `UserName` (kötelező, 3–30 karakter), `Password` (kötelező, legalább 8 karakter, `[StringLength(100, MinimumLength = 8, …)]`). A `LoginDto` ugyanez, de csak `[Required]`-del: belépéskor nem a jelszó hosszát kell számon kérni, hanem azt, hogy jó-e.
2. Az `AuthController`:

```csharp
[Route("api/[controller]")]
[ApiController]
public class AuthController(ApplicationDbContext context,
    TokenService tokenService) : ControllerBase
{
    private readonly PasswordHasher<AppUser> hasher = new();

    // POST: api/auth/register
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto input)
    {
        if (await context.Users.AnyAsync(u => u.UserName == input.UserName))
        {
            throw new ConflictException("Ez a felhasználónév már foglalt.");
        }
        AppUser user = new() { UserName = input.UserName };
        user.PasswordHash = hasher.HashPassword(user, input.Password);
        context.Users.Add(user);
        await context.SaveChangesAsync();
        return NoContent();
    }

    // POST: api/auth/login: lásd lent

    // GET: api/auth/me
    [HttpGet("me")]
    [Authorize]
    public ActionResult<object> Me()
    {
        return new
        {
            UserName = User.Identity!.Name,
            Role = User.FindFirst("role")?.Value
        };
    }
}
```

3. A bejelentkezés. Rossz felhasználónévre és rossz jelszóra **ugyanaz** a válasz, hogy a belépésnél ne lehessen kipróbálni, mely nevek léteznek (a regisztráció `409`-es válasza ezt továbbra is elárulja, itt ezt elfogadjuk):

```csharp
[HttpPost("login")]
public async Task<ActionResult<TokenDto>> Login(LoginDto input)
{
    AppUser? user = await context.Users
        .FirstOrDefaultAsync(u => u.UserName == input.UserName);
    if (user is null || hasher.VerifyHashedPassword(user,
            user.PasswordHash, input.Password)
            == PasswordVerificationResult.Failed)
    {
        return Problem(statusCode: StatusCodes.Status401Unauthorized,
            detail: "Hibás felhasználónév vagy jelszó.");
    }
    return tokenService.CreateToken(user);
}
```

> **Figyeld meg:** a controllerben a `User` tulajdonság a kérés küldője, ahogy a tokenből kiderül: a `User.Identity!.Name` a `name` claim (mert a D.3-ban `NameClaimType = "name"`), a `User.FindFirst("role")` a szerepkör. Ezért nem lehet az entitás neve `User`.

**Kérés:**

```http
POST {{RoomBookingApi_HostAddress}}/api/auth/login
Content-Type: application/json

{
  "userName": "admin",
  "password": "Admin123!"
}
```

**Válasz:**

```text
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8

{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJhdWQiOiJSb29tQm9…",
  "expiresAt": "2026-12-08T04:04:30.8023826Z",        ← nálad más lesz
  "userName": "admin",
  "role": "admin"
}
```

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `POST /api/auth/login` rossz jelszóval | `401`, `"detail": "Hibás felhasználónév vagy jelszó."` |
| `POST /api/auth/login` üres névvel és jelszóval | `400`, a `UserName` és a `Password` kulcs |
| `POST /api/auth/register` `kovacs.anna` névvel, `Tanterem2027` jelszóval | `204` |
| Ugyanez még egyszer | `409`, „Ez a felhasználónév már foglalt.” |
| `POST /api/auth/register` `ab` névvel, `123` jelszóval | `400`: „A jelszó legalább 8 karakter.”, „A felhasználónév 3–30 karakter.” |
| `POST /api/auth/login` `kovacs.anna` adataival | `200`, `"role": "user"` |
| A kapott token közepét (a második részt) visszafejted, például a [jwt.io](https://www.jwt.io/) oldalon | `"name": "kovacs.anna"`, `"role": "user"`, a `sub` a felhasználó azonosítója |

## D.5 Végpontok védelme

**Cél:** foglalni csak bejelentkezve lehet, termet felvenni, felszerelést módosítani és foglalást törölni csak `admin` szerepkörrel. A lekérdezések továbbra is mindenkinek nyitottak.

> **Új elem: `[Authorize]`**
>
> Az `[Authorize]` attribútum egy actionre vagy egy egész controllerre tehető:
>
> | Attribútum | Ki érheti el? |
> |---|---|
> | (nincs) | bárki |
> | `[Authorize]` | aki érvényes tokent küld |
> | `[Authorize(Roles = "admin")]` | akinek a tokenjében `"role": "admin"` áll |
> | `[AllowAnonymous]` | bárki, akkor is, ha a controlleren `[Authorize]` van |
>
> Az `[Authorize]` a modellellenőrzés **előtt** fut: token nélkül hibás adatokkal is `401` a válasz, nem `400`.

**Működés:**

1. A `BookingsController`-ben a `CreateBooking` fölé `[Authorize]`, a `DeleteBooking` fölé `[Authorize(Roles = "admin")]` kerül.
2. A `RoomsController` három módosító actionje (`POST /api/rooms`, felszerelés hozzáadása és elvétele) fölé `[Authorize(Roles = "admin")]`.
3. A `.http` fájlban a bejelentkezés válaszából a token egy **kérésváltozóba** kerülhet. Nevezd el a bejelentkezést, és hivatkozz a válaszára:

```http
# @name login
POST {{RoomBookingApi_HostAddress}}/api/auth/login
Content-Type: application/json

{
  "userName": "admin",
  "password": "Admin123!"
}

###

GET {{RoomBookingApi_HostAddress}}/api/auth/me
Authorization: Bearer {{login.response.body.$.token}}
```

Előbb a bejelentkezést küldd el, utána a többi kérés a legutóbbi válaszából veszi a tokent. Ha a kérésváltozó nem működik, másold ki a tokent egy sima változóba: `@token = eyJhbGci…`, és `Authorization: Bearer {{token}}`.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `GET /api/rooms`, `GET /api/bookings` token nélkül | `200`, ahogy eddig |
| `POST /api/bookings` token nélkül | `401`, `WWW-Authenticate: Bearer` fejléc, üres törzs |
| `POST /api/bookings` a `kovacs.anna` tokenjével | `201` |
| `DELETE /api/bookings/1` a `kovacs.anna` tokenjével | `403 Forbidden` |
| `POST /api/rooms` a `kovacs.anna` tokenjével | `403` |
| `DELETE /api/bookings/1` az `admin` tokenjével | `204` |
| A token utolsó betűjét átírod | `401`, `WWW-Authenticate: Bearer error="invalid_token", error_description="The signature key was not found"` |
| Lejárt tokennel küldesz kérést | `401`, `error_description="The token expired at '…'"` |

> **Jó tudni:** a lejárat ellenőrzése 5 perc türelmi időt ad (a szerverek órája eltérhet): egy perce lejárt tokent még elfogad, hat percnél régebben lejártat már nem. Kipróbáláshoz állítsd az `ExpiryMinutes` értékét 1-re.

## D.6 A kliens oldalán

A 08. fejezet webes kliense a tokent a böngésző **`localStorage`**-ában tartja, és minden védett kéréshez hozzáteszi az `Authorization` fejlécet. A CORS-házirend `AllowAnyHeader()` hívása miatt ez a fejléc más eredetről is mehet (8.1).

```javascript
// Bejelentkezés: a tokent a böngésző tárolja.
async function login(userName, password) {
    const response = await fetch(`${API_BASE}/api/auth/login`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ userName, password })
    });
    if (!response.ok) {
        const problem = await response.json();
        throw new Error(problem.detail ?? problem.title);
    }
    const data = await response.json();
    localStorage.setItem("token", data.token);
    return data;
}

// A védett kérésekhez: Authorization fejléc, ha van token.
function authHeaders() {
    const token = localStorage.getItem("token");
    return token ? { Authorization: `Bearer ${token}` } : {};
}

function logout() {
    localStorage.removeItem("token");
}
```

Egy védett kérés: `headers: { "Content-Type": "application/json", ...authHeaders() }`. A `...` (spread) a két objektum mezőit egybefűzi. Ha egy kérés `401`-et kap, a token lejárt vagy hiányzik: töröld, és mutasd újra a bejelentkezést.

**Ellenőrizd** (a böngésző konzoljában, a 8.1 szerint futó klienssel):

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Foglalás bejelentkezés nélkül | `401` |
| `login("kovacs.anna", "rossz-jelszo")` | hiba: „Hibás felhasználónév vagy jelszó.” |
| Jó jelszóval belépsz, és foglalsz | `201`; F12, *Application → Local Storage*: ott a `token` |
| `logout()`, majd újra foglalsz | `401` |

> **Jó tudni:** a `localStorage`-ot az oldal minden JavaScriptje olvashatja. Ha az oldalra kártékony szkript kerül (például ellenőrizetlenül kiírt felhasználói szövegből, ezért kell a `textContent`), az a tokent is ellophatja. Iskolai projektben ez elfogadható; nagy rendszerekben a tokent `HttpOnly` sütiben tartják, amelyhez a JavaScript nem fér hozzá (F.1).

## D.7 A tesztek tokennel

A 09. fejezet tesztjei a védett végpontokra token nélkül küldenek kérést. A D.5 után 17-ből 6 elbukik: a `POST` és a `DELETE` tesztek `401`-et kapnak, a hibás adatos tesztek is (`400` helyett `401`, mert az `[Authorize]` előbb fut).

A megoldás egy segédmetódus, amely az API saját `TokenService`-ével készít tokent, bejelentkezés és adatbázis nélkül:

```csharp
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using RoomBookingApi.Dtos;
using RoomBookingApi.Models;
using RoomBookingApi.Services;

namespace RoomBookingApi.Tests;

public static class TestTokens
{
    // A kliens minden kérése egy ilyen szerepkörű felhasználó tokenjét viszi.
    public static HttpClient CreateClientWithRole(
        this WebApplicationFactory<Program> factory, string role)
    {
        HttpClient client = factory.CreateClient();
        TokenDto token = factory.Services
            .GetRequiredService<TokenService>()
            .CreateToken(new AppUser { Id = 1, UserName = "teszt",
                Role = role });
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token.Token);
        return client;
    }
}
```

A tesztosztályokban a `factory.CreateClient()` helyére `factory.CreateClientWithRole("admin")` kerül (a 9.5 hamis service-es osztályában a `.CreateClient()` helyére `.CreateClientWithRole("admin")`). A tesztek a `Development` környezetben futnak, ezért az `appsettings.Development.json` kulcsát kapják.

Két új teszt a védelemre:

```csharp
[Fact]
public async Task CreateBooking_WithoutToken_ReturnsUnauthorized()
{
    HttpClient anonymous = factory.CreateClient();
    BookingInputDto input = NewBooking("2027-04-02", "10:00", "11:00");

    HttpResponseMessage response =
        await anonymous.PostAsJsonAsync("/api/bookings", input);

    Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
}

[Fact]
public async Task DeleteBooking_UserRole_ReturnsForbidden()
{
    HttpClient user = factory.CreateClientWithRole("user");

    HttpResponseMessage response =
        await user.DeleteAsync("/api/bookings/1");

    Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
}
```

**Ellenőrizd:** *Test Explorer*, *Run All*: 19 teszt, mind zöld.

## D.8 Mire elég, és mire nem?

| Ez a megoldás tudja | Ehhez már több kell |
|---|---|
| regisztráció, bejelentkezés, hash-elt jelszó | elfelejtett jelszó, e-mailes megerősítés |
| lejáró token, szerepkörök | token visszavonása kilépéskor (a kiadott token a lejáratig érvényes), frissítő token (*refresh token*): F.1 |
| tetszőleges számú belépési kísérlet | korlát a jelszópróbálgatás ellen: F.2 |
| egy szerver, saját kulcs | több szolgáltatás közös bejelentkezése, külső belépés (Google, Microsoft) |
| fejlesztés `http`-n | éles futtatás **csak HTTPS-en**: a token a kérésben utazik, titkosítatlan kapcsolaton bárki elolvashatja |

A teljes felhasználókezeléshez az ASP.NET Core **Identity** könyvtára való ([Introduction to Identity](https://learn.microsoft.com/aspnet/core/security/authentication/identity?view=aspnetcore-10.0)), vagy egy külső bejelentkezési szolgáltatás. A fejlesztői tokenek gyors kipróbálására a `dotnet user-jwts` parancssori eszköz is jó ([Generate tokens with dotnet user-jwts](https://learn.microsoft.com/aspnet/core/security/authentication/jwt-authn?view=aspnetcore-10.0)).

> **Vizsgaszemmel.** A bemutatón a működés mellett a forráskódot is ismertetni kell (KKK 8.4.2). Ha az alkalmazásodban van bejelentkezés, tudd megmondani: mi a különbség a `401` és a `403` között, mit tartalmaz a token, miért nem a jelszót tárolod, és hol van a titkos kulcs.

**Továbbfejlesztési lehetőségek:**

- A foglalás `BookedBy` mezőjét ne a kliens küldje, hanem a tokenből jöjjön (`User.Identity!.Name`).
- A saját foglalását mindenki törölhesse, a másokét csak az admin. Ehhez a foglaláshoz el kell tárolni, ki hozta létre (`UserId`).
- `PUT /api/auth/password`: jelszócsere a régi jelszó megadásával.

---

# E – Közzététel

| | |
|---|---|
| **Témakör** | fejlesztői és éles környezet; `dotnet publish` és a Visual Studio *Publish* ablaka; futtatás Visual Studio nélkül; beállítások környezeti változóból; az adatbázis a célgépen; a működés műszaki feltételei a dokumentációban |
| **Előfeltétel** | 06–08. fejezet (a teremfoglaló API és kliense); a D függelék nem kötelező, de a példák a kulcsát is beállítják |
| **Emlékeztető** | [Környezeti változók a Windowsban](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_environment_variables) (PowerShell-dokumentáció) |
| **Becsült idő** | 2 óra |
| **Mintakód** | [`samples/APPENDIX-E`](samples/APPENDIX-E): a D függelék programja, közzétételre előkészítve |

Eddig a programot mindig a Visual Studio indította (F5). A vizsgaremek bemutatóján, egy iskolai szerveren vagy egy társad gépén viszont Visual Studio nélkül kell futnia. A **közzététel** (publish) előállítja azt a mappát, amelyből a program önállóan elindul. A PTT a backend-tárgy első témakörében említi is: „Alkalmazás hosztolása (pl.: Heroku segítségével)”.

**Olvasnivaló:** [Host and deploy ASP.NET Core](https://learn.microsoft.com/aspnet/core/host-and-deploy/?view=aspnetcore-10.0) és [ASP.NET Core runtime environments](https://learn.microsoft.com/aspnet/core/fundamentals/environments?view=aspnetcore-10.0) (Microsoft Learn, angolul).

## E.1 Fejlesztés és éles futás

Az ASP.NET Core minden indításkor tudja, milyen **környezetben** (environment) fut. A Visual Studio a `Properties\launchSettings.json` alapján `Development`-et állít be; ha senki nem mondja meg, a környezet `Production`.

| | `Development` | `Production` |
|---|---|---|
| ki állítja be? | a `launchSettings.json` (`ASPNETCORE_ENVIRONMENT`) | ez az alapérték |
| `appsettings.Development.json` | betöltődik | **nem** töltődik be |
| `500`-as hiba törzse `UseExceptionHandler` nélkül (7.3) | a kivétel teljes szövege | üres |
| OpenAPI-leírás (8.4) | `/openapi/v1.json` | nincs (`404`) |
| port | a `launchSettings.json`-ból (például 5194) | `http://localhost:5000`, ha mást nem adsz meg |

A `launchSettings.json` **csak a fejlesztéshez** tartozik: a Visual Studio és a `dotnet run` olvassa, a közzétett program nem.

## E.2 Közzététel egy mappába

**Cél:** a teremfoglaló API futtatható példánya egy mappában.

**Működés (Visual Studio):**

1. Jobb kattintás a projekten, *Publish…*.
2. Cél (*Target*): *Folder*, a helye maradhat az ajánlott `bin\Release\net10.0\publish\`. *Finish*.
3. A megjelenő összefoglalóban *Publish*. A *Show all settings* alatt a *Deployment mode* (*Framework-dependent* vagy *Self-contained*) és a *Target runtime* (*Portable*, `win-x64` …) állítható.

**Működés (parancssorból):** a projekt mappájában `dotnet publish`. A .NET 8 óta ez magától `Release` módban fordít, a kimenet a `bin\Release\net10.0\publish\` mappa.

A mappa tartalma (a teremfoglalónál):

| Fájl | Mi ez? |
|---|---|
| `RoomBookingApi.dll` | a programod |
| `RoomBookingApi.exe` | indítófájl Windowsra (ugyanazt a `.dll`-t futtatja) |
| `appsettings.json`, `appsettings.Development.json` | a beállítások (a második élesben nem töltődik be) |
| `Microsoft.EntityFrameworkCore….dll` stb. | a NuGet-csomagok |
| `runtimes\…` | a csomagok gépfüggő (natív) részei, operációs rendszerenként |
| `web.config` | az IIS webszervernek (E.5) |
| `wwwroot\` | a kliens, ha a 8.2 szerint az API szolgálja ki |

Két alapvető mód:

| Mód | Mi kell a célgépen? | Méret (a teremfoglaló, D függelékkel) |
|---|---|---|
| **framework-dependent** (alapértelmezett) | az **ASP.NET Core Runtime 10.0** telepítve | 81 MB minden platformra (*Portable*), 20 MB csak `win-x64`-re |
| **self-contained** (`-r win-x64 --self-contained`) | semmi: a futtatókörnyezet is a mappában van | 126 MB, 384 fájl |

A célgépen a `dotnet --list-runtimes` parancs mutatja, mi van fent; a framework-dependent módhoz ez a sor kell: `Microsoft.AspNetCore.App 10.0.…`.

## E.3 Futtatás Visual Studio nélkül

**Működés:**

1. Lépj be a közzétett mappába, és indítsd el (PowerShellben):

```powershell
cd bin\Release\net10.0\publish
$env:Jwt__Key = "eles-kulcs-ami-legalabb-harmincket-karakter-hosszu"
dotnet RoomBookingApi.dll
```

2. A konzolban:

```text
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Production
```

3. Próbáld ki: a `.http` fájlban írd át a címet `http://localhost:5000`-re, és küldj egy `GET /api/rooms` kérést.

> **Új elem: beállítások környezeti változóból és parancssorból**
>
> Az `appsettings.json` minden értéke felülírható indításkor, a fájl módosítása nélkül:
>
> | Honnan? | Alak | Példa |
> |---|---|---|
> | környezeti változó | a szakaszokat `__` (két aláhúzás) választja el | `ConnectionStrings__DefaultConnection`, `Jwt__Key`, `ASPNETCORE_ENVIRONMENT` |
> | parancssori paraméter | `--Szakasz:Kulcs=érték` | `--Jwt:Key=…`, `--urls http://0.0.0.0:5080` |
>
> PowerShellben a környezeti változó `$env:Név = "érték"`, a parancssorban (`cmd`) `set Név=érték`; mindkettő csak abban az ablakban él. Egy tömb egyes elemeit sorszámmal írod felül: `Cors__Origins__0` a tömb első elemét cseréli, a többi marad.
>
> Így a titkos adatok (kapcsolati szöveg jelszóval, JWT-kulcs) nem kerülnek a repóba.

> **Figyeld meg:** a program a beállításfájlokat abban a mappában keresi, **ahonnan indítod**, nem ott, ahol a `.dll` van. Ha egy másik mappából indítod (`dotnet publish\RoomBookingApi.dll`), nem talál `appsettings.json`-t, és a 3.2 óta ismert hibával leáll: `Nincs DefaultConnection kapcsolati szöveg.` Ezért előbb mindig lépj be a mappába. Az `.exe`-re duplán kattintva ez rendben van.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Indítás a `Jwt__Key` beállítása nélkül (D függelékkel) | azonnal leáll: `Unhandled exception. System.InvalidOperationException: A Jwt:Key beállítás hiányzik, vagy rövidebb 32 karakternél.` |
| Indítás a kulccsal | `Now listening on: http://localhost:5000`, `Hosting environment: Production` |
| `GET /api/rooms` | `200`, a termek |
| `GET /openapi/v1.json` | `404`: élesben nincs OpenAPI-leírás |
| Indítás `--urls http://0.0.0.0:5080` paraméterrel | `Now listening on: http://0.0.0.0:5080`; a hálózat más gépeiről is elérhető, ha a tűzfal engedi (8.3) |
| Indítás `$env:ASPNETCORE_ENVIRONMENT = "Development"` után | `Hosting environment: Development`, az OpenAPI-leírás is elérhető (csak próbára!) |

> **Jó tudni:** a konzolban élesben is megjelenhet a `Failed to determine the https port for redirect.` figyelmeztetés: a `UseHttpsRedirection` HTTPS-portot keres, de csak `http`-n figyel a program. Iskolai hálózaton, bemutatóra ez rendben van. Éles, nyilvános szolgáltatás csak HTTPS-en fusson; ezt általában a webszerver vagy a tárhely adja (E.5).

## E.4 Az adatbázis a célgépen

A LocalDB fejlesztői eszköz: a Visual Studióval települ, és a bejelentkezett Windows-felhasználóhoz tartozik. A saját laptopodon tartott bemutatóhoz elég; egy másik gépen vagy szerveren a **SQL Server Express** (ingyenes) való. A kapcsolati szöveg Express esetén:

```text
Server=.\SQLEXPRESS;Database=RoomBooking;Trusted_Connection=True;TrustServerCertificate=True
```

A `TrustServerCertificate=True` azért kell, mert a kliens alapból titkosított kapcsolatot kér, az Express pedig saját aláírású tanúsítványt használ. Nélküle ez a hiba jön: `A connection was successfully established with the server, but then an error occurred …`, a végén a tanúsítványra (certificate) utaló szöveggel.

Az adatbázis létrehozása a célgépen:

| Módszer | Mit kapsz? | Mikor? |
|---|---|---|
| a **dump** lefuttatása (6.6: SSMS, *Generate Scripts*, *Schema and data*) | szerkezet és adatok | a vizsgaremekhez úgyis elkészül; a legegyszerűbb |
| `Update-Database -Connection "«a célgép kapcsolati szövege»"` a fejlesztői gépről | szerkezet, migrációk és a kezdőadatok (`UseSeeding`) | ha a fejlesztői gép eléri a célgép adatbázisát |
| `Script-Migration -Idempotent` szkriptje | csak a szerkezet, a kezdőadatok **nem** | ha a célgépen csak szkriptet futtathatsz; utána az admin felhasználót is fel kell venni |
| database-first: a kapott SQL-szkript | szerkezet és adatok | a 03–05. és a 11. fejezet projektjeinél |

## E.5 Hol fusson?

| Hely | Mi kell hozzá? | Olvasnivaló |
|---|---|---|
| a saját laptopod a bemutatón | a közzétett mappa, SQL Server (LocalDB vagy Express), a kliens | ez a függelék |
| iskolai Windows-szerver, **IIS** webszerverrel | a *.NET Hosting Bundle* telepítése, a mappa és a `web.config` | [Host ASP.NET Core on Windows with IIS](https://learn.microsoft.com/aspnet/core/host-and-deploy/iis/?view=aspnetcore-10.0) |
| **Docker**-konténer | Docker; a `dotnet publish /t:PublishContainer` képet (image) készít | [Containerize an app with dotnet publish](https://learn.microsoft.com/dotnet/core/containers/sdk-publish) |
| felhőszolgáltató (például Azure App Service; a PTT a Herokut említi) | regisztráció, a szolgáltató leírása szerint | [Deploy to Azure App Service](https://learn.microsoft.com/azure/app-service/quickstart-dotnetcore) |

A felhős tárhelyek ingyenes kerete és ára gyakran változik: mielőtt egy csapat erre építené a bemutatót, nézzétek meg a szolgáltató aktuális feltételeit, és legyen tartalék (a saját laptop).

**A kliens.** Ha a kliens külön fut (8.1), két helyen kell átírni az éles címet: a JavaScriptben az `API_BASE`-t, a szerveren a CORS-engedélyt. Az engedélyezett címeket érdemes beállításba tenni, ahogy a kulcsot:

```csharp
// A kliens címei az appsettings.json "Cors:Origins" tömbjéből.
string[] origins =
    builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins(origins)
            .AllowAnyHeader()
            .AllowAnyMethod()));
```

```json
"Cors": {
  "Origins": [ "http://127.0.0.1:5500", "http://localhost:5500" ]
}
```

Ha a kliens a `wwwroot`-ból jön (8.2), egy eredetről érkezik minden, és se CORS, se másik cím nem kell.

## E.6 A működés műszaki feltételei

A KKK 8.4.2 szerint a vizsgaremek dokumentációja tartalmazza a szoftver „működésének műszaki feltételeit”. A közzététel után ezeket pontosan tudod; egy táblázat a `README.md`-be:

| Feltétel | A teremfoglalónál |
|---|---|
| futtatókörnyezet | ASP.NET Core Runtime 10.0 (`dotnet --list-runtimes`) |
| adatbázis | SQL Server 2022 Express vagy LocalDB; adatbázis: `RoomBooking`; létrehozás: `database.sql` (dump) |
| beállítások | `ConnectionStrings__DefaultConnection`, `Jwt__Key` (legalább 32 karakter), `Cors__Origins__0` |
| indítás | `dotnet RoomBookingApi.dll --urls http://0.0.0.0:5080` a közzétett mappában |
| kezdő felhasználó | `admin` (a jelszót a csapat külön adja át, ne a repóban) |
| kliens | `API_BASE` a `wwwroot\app.js`-ben; böngésző: Chrome, Edge vagy Firefox friss változata |
| hálózat | az 5080-as port engedélyezve a Windows tűzfalon, ha más gépről is elérik |

**Ellenőrizd** (a csapattárs gépén vagy egy másik Windows-felhasználóval):

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Csak a `README.md` alapján telepítesz és indítasz | a program elindul, a kliens betölt, a bejelentkezés működik |
| Megnézed, mi hiányzott a leírásból | a hiányzó lépés bekerül a `README.md`-be |

> **Vizsgaszemmel.** A bemutató előtti napon próbáljátok ki a teljes indítást azon a gépen, amelyen bemutattok, Visual Studio nélkül, a közzétett mappából. A leggyakoribb meglepetés: másik port, hiányzó adatbázis, elfelejtett környezeti változó és a CORS-cím.

---

# F – Ami egy munkahelyi API-ban még lesz

| | |
|---|---|
| **Témakör** | frissítő token (*refresh token*) `HttpOnly` sütiben; sebességkorlát; verziózás; kép feltöltése és kiszolgálása; `ETag`, `If-Match` és `If-None-Match` |
| **Előfeltétel** | D függelék (a teremfoglaló API bejelentkezéssel); az F.4 és az F.5 a 07–09. fejezet után is elvégezhető |
| **Emlékeztető** | sütik: [Using HTTP cookies](https://developer.mozilla.org/docs/Web/HTTP/Guides/Cookies), feltételes kérések: [HTTP conditional requests](https://developer.mozilla.org/docs/Web/HTTP/Guides/Conditional_requests) (MDN) |
| **NuGet** | F.3: `Asp.Versioning.Mvc`, `Asp.Versioning.OpenApi`; a többihez semmi |
| **Becsült idő** | szakaszonként 1–2 óra |
| **Mintakód** | [`samples/APPENDIX-F`](samples/APPENDIX-F): a teremfoglaló mind az öt kiegészítéssel, a tesztekkel; a kiinduló állapota: [`samples/APPENDIX-D`](samples/APPENDIX-D) |

A vizsgához egyik sem kell, és a vizsgaremekbe is csak akkor tedd be, ha el is tudod magyarázni. Egy valódi projektben viszont mindegyikkel találkozol: a kliens percek alatt lejáró tokennel dolgozik, a régi mobilapp nem frissül, és két ember egyszerre szerkeszti ugyanazt a sort. A szakaszok **függetlenek egymástól**, tetszőleges sorrendben veheted őket.

**Olvasnivaló:** [Rate limiting middleware](https://learn.microsoft.com/aspnet/core/performance/rate-limit?view=aspnetcore-10.0), [Upload files](https://learn.microsoft.com/aspnet/core/mvc/models/file-uploads?view=aspnetcore-10.0) (Microsoft Learn, angolul), [ASP.NET API Versioning](https://dotnet.github.io/aspnet-api-versioning/) (angolul).

## F.1 Kijelentkezés, ami tényleg kijelentkeztet

**Cél:** a felhasználó két hétig ne lépjen be újra, egy ellopott token mégse legyen tíz percnél tovább jó, és a kijelentkezés után ne lehessen újat kérni.

A D függelék egyórás tokenje mindkét irányban kényelmetlen. A felhasználónak óránként be kell lépnie, a kiadott tokent viszont egy órán át senki nem tudja visszavonni. A megoldás **két token**:

| | Hozzáférési token (*access token*) | Frissítő token (*refresh token*) |
|---|---|---|
| Mire jó? | minden védett kéréshez | csak új hozzáférési token kérésére |
| Meddig él? | 10 perc | 14 nap, minden használatkor újraindul |
| Mi van benne? | JWT: név, szerepkör | véletlen szöveg, semmit nem jelent |
| Hol van a kliensnél? | egy JavaScript-változóban | `HttpOnly` sütiben, a JavaScript nem látja |
| Tárolja a szerver? | nem | igen, a hash-ét |
| Visszavonható? | nem, lejár | igen, azonnal |

**Végpontok:**

| Metódus | Útvonal | Mit csinál? | Siker | Hiba |
|---|---|---|---|---|
| `POST` | `/api/auth/login` | mint eddig, és beállítja a sütit | 200 | 400, 401 |
| `POST` | `/api/auth/refresh` | a sütiért új hozzáférési token és új süti | 200 | 401 |
| `POST` | `/api/auth/logout` | megszünteti a bejelentkezést | 204 | |

**Működés:**

1. Új entitás: `Models\LoginSession.cs`, a contextbe `public DbSet<LoginSession> Sessions { get; set; }`, majd `Add-Migration AddSessions` és `Update-Database`. Egy sor egy bejelentkezés egy eszközön:

```csharp
// Egy bejelentkezés egy eszközön. A tokennek csak a hash-e van itt.
public class LoginSession
{
    public Guid Id { get; set; }

    public int UserId { get; set; }

    public AppUser User { get; set; } = null!;

    [StringLength(64)]
    public string SecretHash { get; set; } = "";

    public DateTime ExpiresAt { get; set; }
}
```

2. A `Services\SessionService.cs` három dolgot tud: elindít, megújít, megszüntet. A token két részből áll: a sor azonosítója és egy 32 bájtos véletlen szám (`{Id}.{titok}`). A sima SHA-256 itt elég, mert ezt a titkot, egy jelszóval ellentétben, nem lehet kitalálni:

```csharp
private static string CreateSecret()
{
    return Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
}

private static string Hash(string secret)
{
    return Convert.ToHexString(
        SHA256.HashData(Encoding.UTF8.GetBytes(secret)));
}
```

3. A megújítás a lényeg. A régi titok helyére új kerül, ezért **minden frissítő token egyszer használható**:

```csharp
// Egyetlen utasítás: két egyszerre érkező kérésből csak egy nyerhet.
int updated = await context.Sessions
    .Where(s => s.Id == id && s.SecretHash == oldHash
        && s.ExpiresAt > now)
    .ExecuteUpdateAsync(set => set
        .SetProperty(s => s.SecretHash, newHash)
        .SetProperty(s => s.ExpiresAt, now + Lifetime));
if (updated == 0)
{
    // Lejárt, vagy valaki már felhasználta: a bejelentkezés megszűnik.
    await EndAsync(refreshToken);
    return null;
}
```

4. A süti beállításai az `AuthController`-ben. Törölni is ugyanezekkel kell, különben a böngésző másik sütinek nézi:

```csharp
private static CookieOptions CreateCookieOptions() => new()
{
    HttpOnly = true,                // a JavaScript nem látja
    Secure = true,                  // csak HTTPS-en (és a localhoston)
    SameSite = SameSiteMode.Strict, // más oldal kérése nem viszi magával
    Path = "/api/auth"              // a többi végpont nem kapja meg
};
```

5. A `refresh` végpont az adatbázisból olvassa a felhasználót, így a megváltozott szerepkör is legkésőbb tíz perc múlva érvényes:

```csharp
// POST: api/auth/refresh
[HttpPost("refresh")]
public async Task<ActionResult<TokenDto>> Refresh()
{
    RenewedSession? session =
        await sessions.RenewAsync(Request.Cookies[CookieName]);
    if (session is null)
    {
        return Problem(statusCode: StatusCodes.Status401Unauthorized,
            detail: "Jelentkezz be újra.");
    }
    SetCookie(session.RefreshToken);
    return tokenService.CreateToken(session.User);
}
```

6. Az `ExpiryMinutes` legyen 10, és a `TokenValidationParameters`-be kerüljön be a `ClockSkew = TimeSpan.FromSeconds(30)`. Az alapértelmezett öt perc türelmi idő (D.5) egy tízperces tokennél már sok.

**A kliens** (`wwwroot\session.js`): a védett kérések a `fetch` helyett az `api` függvényt hívják. Ha a válasz `401`, frissít, és **egyszer** újra próbálja:

```javascript
let accessToken = null;
let refreshing = null;

// Öt egyszerre lejárt kérés is csak egy frissítést indít,
// a zár miatt két lap is egymás után.
function refresh() {
  refreshing ??= navigator.locks
    .request("refresh", async () => {
      const response = await fetch(`${API_BASE}/api/auth/refresh`, {
        method: "POST",
        credentials: "include"
      });
      accessToken = response.ok ? (await response.json()).token : null;
      return response.ok;
    })
    .finally(() => { refreshing = null; });
  return refreshing;
}

async function api(path, options = {}) {
  const send = () => fetch(`${API_BASE}${path}`, {
    ...options,
    headers: {
      ...options.headers,
      ...(accessToken ? { Authorization: `Bearer ${accessToken}` } : {})
    }
  });
  const response = await send();
  if (response.status === 401 && await refresh()) {
    return await send();
  }
  return response;
}
```

A `login` is `credentials: "include"` beállítással küldi a kérést, és a tokent a `localStorage` helyett az `accessToken` változóba teszi. Ha a kliens másik eredetről fut (8.1), a CORS-házirendbe `.AllowCredentials()` is kell.

**A bejelentkezés válaszának új fejléce** (egy sor, itt tördelve):

```text
Set-Cookie: refresh=4be7acc1-675a-4c70-a7b9-8208eb9c0f8c.B0C1238B…;
    max-age=1209600; path=/api/auth; secure; samesite=strict; httponly
```

**Ellenőrizd** (a böngészőben, `http://localhost:5194`, F12, *Console*):

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `await login("admin", "Admin123!")`, majd `document.cookie` | üres szöveg: a süti ott van (*Application → Cookies*), de a szkript nem látja |
| Az oldal frissítése (F5), majd `(await api("/api/auth/me")).status` | `200`, a *Network* lapon egy `401`, egy `refresh` és egy `200` |
| `await logout()`, majd ugyanez | `401` |
| *Run All* a tesztekkel (`SessionTests`) | minden zöld |

> **Figyeld meg: a lopás kiderül.** Ha valaki megszerzi a sütit, és felhasználja, a gazdája legközelebb egy már elhasznált tokennel jön. A szerver nem tudja, melyikük a tolvaj, ezért **mindkettőt** kijelentkezteti. A tulajdonosnak ez egy fölösleges belépés, a tolvajnak a hozzáférés vége.

> **Figyeld meg: két lap, egy süti.** Ugyanez a szabály a jóhiszemű felhasználót is büntetheti. Ha két nyitott lapon egyszerre jár le a token, mindkettő ugyanazzal a sütivel indul, és a lassabbat a szerver tolvajnak nézi. Zár nélkül a próbán tízből **tízszer** dobott ki mindenkit. A `navigator.locks` a böngésző összes lapja között egy: a második lap megvárja az elsőt, és már az új sütit viszi.

> **Figyeld meg: a `localhost` és a `127.0.0.1` két külön oldal.** A Live Server alapból a `http://127.0.0.1:5500` címet nyitja meg, az API pedig a `localhost:5194`-en fut. A bejelentkezés sikerül, frissítés után mégis `401`: a `SameSite=Strict` süti egy másik oldalról indított kéréssel nem megy el. Nyisd meg a klienst `http://localhost:5500` címen (a port nem számít). Élesben ugyanígy: `app.example.com` és `api.example.com` egy oldal, két külön domain nem.

> **Jó tudni:** ha a frissítés válasza útközben elvész (alagút, gyenge térerő), a kliensnél a régi token marad, és a következő kérés kijelentkezteti. Mobilnál ezért néhány másodpercig a régi tokent is el szokták fogadni.

## F.2 Sebességkorlát

**Cél:** percenként legfeljebb öt bejelentkezési kísérlet egy címről, és egy elszabadult kliens se tudja megfogni a szervert.

> **Új elem: `AddRateLimiter`**
>
> Beépített, csomag nem kell hozzá. A korlát **részekre** (partition) vonatkozik: megmondod, mi alapján számoljon külön, például IP-cím vagy felhasználó szerint. Két gyakori fajta:
>
> | Fajta | Hogyan számol? | Mire jó? |
> |---|---|---|
> | rögzített ablak (*fixed window*) | percenként 5, a perc végén nulláz | bejelentkezés |
> | zsetonos vödör (*token bucket*) | 100 zseton, másodpercenként 10 jön vissza | általános: egy löketet elbír, a folyamatos terhelést nem |

**Működés:**

1. A `Program.cs`-be:

```csharp
int loginsPerMinute =
    builder.Configuration.GetValue("Limits:LoginsPerMinute", 5);
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    // Bejelentkezés: IP-címenként.
    options.AddPolicy("login", context =>
        RateLimitPartition.GetFixedWindowLimiter(GetAddress(context),
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = loginsPerMinute,
                Window = TimeSpan.FromMinutes(1)
            }));
});
```

Ugyanebbe a blokkba, az `AddPolicy` alá az általános korlát:

```csharp
// Minden kérés: felhasználónként, token nélkül IP-címenként.
options.GlobalLimiter =
    PartitionedRateLimiter.Create<HttpContext, string>(context =>
        RateLimitPartition.GetTokenBucketLimiter(
            context.User.FindFirst("sub")?.Value ?? GetAddress(context),
            _ => new TokenBucketRateLimiterOptions
            {
                TokenLimit = 100,
                TokensPerPeriod = 10,
                ReplenishmentPeriod = TimeSpan.FromSeconds(1)
            }));
```

A `GetAddress` a fájl végére kerülő segédfüggvény: `context.Connection.RemoteIpAddress?.ToString() ?? ""`.

2. Az elutasítás is `ProblemDetails` legyen, és mondja meg, mennyit kell várni. Az `AddRateLimiter` blokkjának végére:

```csharp
options.OnRejected = async (rejected, cancellationToken) =>
{
    HttpContext context = rejected.HttpContext;
    if (rejected.Lease.TryGetMetadata(
        MetadataName.RetryAfter, out TimeSpan wait))
    {
        context.Response.Headers.RetryAfter = Math.Ceiling(
            wait.TotalSeconds).ToString(CultureInfo.InvariantCulture);
    }
    await Results.Problem(detail: "Túl sok kérés. Várj egy kicsit.",
        statusCode: StatusCodes.Status429TooManyRequests)
        .ExecuteAsync(context);
};
```

3. A `Login` fölé `[EnableRateLimiting("login")]`, a middleware-ek közé pedig:

```csharp
app.UseAuthentication();
// A hitelesítés után, hogy a felhasználót is lássa.
app.UseRateLimiter();
app.UseAuthorization();
```

**A hatodik próbálkozás válasza:**

```text
HTTP/1.1 429 Too Many Requests
Content-Type: application/problem+json; charset=utf-8
Retry-After: 60

{
  "title": "Too Many Requests",
  "status": 429,
  "detail": "Túl sok kérés. Várj egy kicsit.",
  "traceId": "00-cd548693e4f683275a98a3cb198c370c-…"        ← nálad más lesz
}
```

> **Figyeld meg:** egy iskolában az egész gépterem egyetlen IP-címről jön ki. Ha ott egyszerre harmincan lépnek be, a hatodiktól mindenki `429`-et kap. Ezért beállítás a szám, és ezért nem elég önmagában: a felhasználónévre is lehet külön korlátot tenni. Fordított proxy mögött pedig minden kérés a proxy címéről érkezik, ott előbb a `ForwardedHeaders` middleware kell.

> **Figyeld meg: a tesztek is korlát alá esnek.** Az integrációs tesztek egyetlen címről, egymás után sokszor jelentkeznek be. A `RoomBookingApiFactory`-ban `builder.UseSetting("Limits:LoginsPerMinute", "1000")` állítja át, és egyetlen teszt ellenőrzi ötösre visszaállítva, hogy a korlát működik.

## F.3 Verziózás: ha a szerződés változik

**Cél:** a termek felszerelésének azonosítója is legyen a válaszban, úgy, hogy a tavaly kiadott mobilapp is működjön tovább.

A 8.2 kliensét az API-val együtt cseréled. Egy telefonos alkalmazást viszont a felhasználó frissít, amikor akar, egy másik cég programját pedig sosem te. Ami nekik megváltozik, az nekik elromlik.

| Nem töri el a régi klienst | Eltöri |
|---|---|
| új végpont | végpont vagy mező törlése, átnevezése |
| új mező a **válaszban** | mező típusának változása (szövegből objektum) |
| új, **elhagyható** mező a kérésben | új kötelező mező |
| | más állapotkód ugyanarra |

Új verzió csak a jobb oldali oszlophoz kell. Most ez történik: az `"equipment": ["projektor"]` helyett `[{ "id": 1, "name": "projektor" }]` jön.

**Működés:**

1. NuGet: `Asp.Versioning.Mvc` és `Asp.Versioning.OpenApi`. A `Program.cs`-be, az eddigi `AddOpenApi()` sor **helyett**:

```csharp
builder.Services.AddApiVersioning(options =>
{
    // A verzió nélküli, régi címek az 1-est jelentik.
    options.DefaultApiVersion = new ApiVersion(1);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
    options.Policies.Sunset(1)
        .Effective(new DateTimeOffset(2027, 8, 31, 0, 0, 0, TimeSpan.Zero));
}).AddMvc().AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'V";
    options.SubstituteApiVersionInUrl = true;
}).AddOpenApi();
```

Az OpenAPI-leírásból is kettő lesz (`/openapi/v1.json`, `/openapi/v2.json`): `app.MapOpenApi().WithDocumentPerVersion();`

2. A service mostantól az **új** alakot adja (`RoomV2Dto`), a régi ebből készül. Így a szabály és a lekérdezés egy helyen marad, a régi verzió csak csomagolás:

```csharp
// Az 1-es verzió csak egy régi alak: ugyanaz az adat, átcsomagolva.
public static RoomDto From(RoomV2Dto room) => new()
{
    Id = room.Id,
    Name = room.Name,
    Floor = room.Floor,
    Capacity = room.Capacity,
    HomeroomClass = room.HomeroomClass,
    Equipment = room.Equipment.Select(e => e.Name).ToList()
};
```

3. A `RoomsController`:

```csharp
[Route("api/[controller]", Order = 1)]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion(1, Deprecated = true)]
[ApiVersion(2)]
[ApiController]
public class RoomsController(IRoomService roomService) : ControllerBase
{
    // GET: api/v1/rooms/5
    [HttpGet("{id:int}")]
    [MapToApiVersion(1)]
    public async Task<ActionResult<RoomDto>> GetRoomV1(int id)
    {
        return RoomDto.From(await roomService.GetRoomAsync(id));
    }

    // GET: api/v2/rooms/5
    [HttpGet("{id:int}")]
    [MapToApiVersion(2)]
    public async Task<ActionResult<RoomV2Dto>> GetRoom(int id)
    {
        return await roomService.GetRoomAsync(id);
    }
    // …
```

A lista és a felvétel ugyanígy két actiont kap. A felszerelés hozzáadása és elvétele nem változott, azon nincs `[MapToApiVersion]`, ezért mindkét verzióban él.

4. Az `AuthController`, a `BookingsController` és az `EquipmentController` `[ApiVersionNeutral]`: egyik verzióhoz sem kötődik, mindkét leírásban benne van.

**A régi verzió válaszának új fejlécei:**

```text
api-supported-versions: 2.0
api-deprecated-versions: 1.0
Sunset: Tue, 31 Aug 2027 00:00:00 GMT
```

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `GET /api/rooms/1` és `GET /api/v1/rooms/1` | a régi alak: `"equipment": ["hangosítás", "projektor", "zongora"]` |
| `GET /api/v2/rooms/1` | az új: `"equipment": [{ "id": 2, "name": "hangosítás" }, …]` |
| `GET /api/v3/rooms/1` | `404` |
| `POST /api/v2/rooms` az `admin` tokenjével | `201`, a `Location` is `/api/v2/rooms/…` |

> **Figyeld meg: a `Location` melyik verzióra mutat?** Az `Order = 1` nélkül a `POST /api/v2/rooms` válasza `Location: /api/rooms/12` volt, vagyis az új kliens a **régi** alakra kapott címet. A `CreatedAtAction` az első illeszkedő útvonalból készít linket, ezért a verzió nélkülit hátrébb kell sorolni. Olyan hiba, amelyet a kliens vesz észre, nem te.

> **Jó tudni:** a verzió fejlécben vagy a query stringben is utazhat (`?api-version=2.0`). Az útvonalban lévő a legkevésbé „REST-es”, de ezt lehet böngészőbe beírni, naplóban keresni és leírásba másolni, ezért ez a leggyakoribb. A régi verziót pedig ki is kell vezetni: a `Sunset` fejléc a gépnek szól, az embereknek írj levelet, és a naplóból nézd meg, ki hívja még.

## F.4 Kép feltöltése

**Cél:** minden teremhez tartozhasson egy fénykép.

**Végpontok:**

| Metódus | Útvonal | Mit csinál? | Siker | Hiba |
|---|---|---|---|---|
| `PUT` | `/api/rooms/{roomId}/photo` | a terem képének feltöltése vagy cseréje (`admin`) | 204 | 400, 401, 403, 404 |
| `GET` | `/api/rooms/{roomId}/photo` | maga a kép | 200 | 404 |

> **Új elem: fájl a kérésben**
>
> A JSON szöveg, a kép bináris. A fájl ezért nem JSON-ban megy, hanem `multipart/form-data` törzsben, ahogy egy HTML-űrlap küldené. A controllerben egy `IFormFile` paraméter fogadja, a neve a mező neve. Van benne méret (`Length`), adatfolyam (`OpenReadStream`), és két olyan adat, amelynek **nem hihetsz**, mert a küldő írja: a `FileName` és a `ContentType`.

**Működés:**

1. A `Room` új tulajdonsága: `[StringLength(40)] public string? PhotoName { get; set; }`, majd `Add-Migration AddRoomPhoto`. Az adatbázisba csak a név kerül, a kép az `App_Data\photos` mappába (a `.gitignore`-ba: `App_Data/`).
2. Új controller, rövid actionökkel:

```csharp
// PUT: api/rooms/5/photo (multipart/form-data, a mező neve: file)
[HttpPut]
[Authorize(Roles = "admin")]
[RequestSizeLimit(PhotoService.MaxBytes + 10_000)]
public async Task<IActionResult> PutPhoto(int roomId, IFormFile file)
{
    await photos.SaveAsync(roomId, file);
    return NoContent();
}

// GET: api/rooms/5/photo
[HttpGet]
public async Task<IActionResult> GetPhoto(int roomId)
{
    PhotoFile photo = await photos.GetAsync(roomId);
    return PhysicalFile(photo.Path, photo.ContentType);
}
```

3. A `PhotoService` a fájl **első bájtjaiból** dönti el, hogy kép-e:

```csharp
byte[] start = new byte[8];
await input.ReadAtLeastAsync(start, start.Length,
    throwOnEndOfStream: false);
input.Position = 0;
return start switch
{
    [0xFF, 0xD8, 0xFF, ..] => ".jpg",
    [0x89, 0x50, 0x4E, 0x47, ..] => ".png",
    _ => null
};
```

4. Ha nem kép, vagy 2 MB-nál nagyobb, `InvalidInputException` (7.3), tehát `400`. A mentett név a miénk: `$"{Guid.NewGuid():N}{extension}"`. A régi képet csak az adatbázis mentése **után** töröljük: ha a mentés nem sikerül, a régi kép még megvan.

**A kliens oldalán:**

```javascript
const form = new FormData();
form.append("file", document.getElementById("photo").files[0]);
await api("/api/rooms/2/photo", { method: "PUT", body: form });
```

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Egy fénykép feltöltése, majd `/api/rooms/2/photo` a böngészőben | a kép |
| Egy szövegfájl `terem.png` néven | `400`, „Csak JPEG- vagy PNG-kép tölthető fel.” |
| A 2 MB-ot épp átlépő kép | `400`, „A kép legfeljebb 2 MB lehet.” |
| Egy 5 MB-os fájl | `400`, `"Failed to read the request form. Request body too large. …"`: a szerver be sem olvassa |

> **Figyeld meg:** a `Content-Type` fejlécet a kliensben **nem** te állítod be. A `multipart/form-data` mellé egy elválasztó szöveg is kell (`boundary`), ezt a böngésző teszi hozzá. Ha kézzel írod be, a szerver nem találja a részek határát.

> **Figyeld meg: miért nem a `wwwroot`?** Onnan a szerver mindent kérdés nélkül kiad, a feltöltött `.html` fájlt is, a te címedről futó szkripttel. Az SVG ugyanezért nincs a megengedettek között: képnek látszik, de JavaScript is lehet benne. Nyilvános oldalnál a képet újra is rajzolják kisebb méretben, mert a fénykép a készítés helyét is tartalmazhatja (EXIF).

## F.5 Két szerkesztő, egy sor: `ETag`

**Cél:** ha ketten szerkesztik ugyanazt a foglalást, a lassabbik ne írja felül észrevétlenül a gyorsabbik munkáját. Mellékesen: ami nem változott, azt ne kelljen újra elküldeni.

> **Új elem: `ETag`**
>
> Az **entity tag** a válasz egy változatának azonosítója, a szerver küldi fejlécben. Hogy mi van benne, a klienst nem érdekli, csak visszaküldi:
>
> | Fejléc a kérésben | Jelentése | Válasz, ha nem teljesül |
> |---|---|---|
> | `If-None-Match: "…"` | küldd el, ha **megváltozott** | `304 Not Modified`, törzs nélkül |
> | `If-Match: "…"` | módosítsd, ha **nem** változott meg | `412 Precondition Failed` |

**Végpontok:**

| Metódus | Útvonal | Mit csinál? | Siker | Hiba |
|---|---|---|---|---|
| `GET` | `/api/bookings/{id}` | mint eddig, `ETag` fejléccel | 200, 304 | 404 |
| `PUT` | `/api/bookings/{id}` | a foglalás módosítása (`admin`), `If-Match` kötelező | 200 | 400, 401, 403, 404, 409, 412, 428 |

**Működés:**

1. Az SQL Server `rowversion` típusa pont erre való: minden módosításkor magától új értéket kap. A `Booking`-ba, majd `Add-Migration AddBookingVersion`:

```csharp
// Az SQL Server minden módosításkor új értéket ad neki.
[Timestamp]
public byte[] RowVersion { get; set; } = [];
```

2. A `BookingDto`-ba is bekerül, `[JsonIgnore]` attribútummal, mert nem a törzsben megy ki. Az ETag szövege: `$"\"{Convert.ToBase64String(rowVersion)}\""`, az idézőjel is a része.
3. A lekérdezés:

```csharp
BookingDto booking = await bookingService.GetBookingAsync(id);
string etag = EntityTag.Create(booking.RowVersion);
Response.Headers.ETag = etag;
if (Request.Headers.IfNoneMatch == etag)
{
    return StatusCode(StatusCodes.Status304NotModified);
}
return booking;
```

4. A módosítás actionje a fejlécet paraméterként kapja: `[FromHeader(Name = "If-Match")] string? etag`. Ha hiányzik, `428 Precondition Required`: aki nem mondja meg, melyik változatot látta, az nem módosíthat.
5. A service összeveti, módosít, ment:

```csharp
if (EntityTag.Create(booking.RowVersion) != etag)
{
    throw new PreconditionFailedException();
}
await CheckAsync(input, ownId: id);
```

```csharp
try
{
    await context.SaveChangesAsync();
}
catch (DbUpdateConcurrencyException)
{
    // Az összevetés és a mentés között változott meg.
    throw new PreconditionFailedException();
}
```

A `CheckAsync` a 7.4 ellenőrzései (nyitvatartás, ütközés) külön metódusban, hogy a felvétel és a módosítás is ezt hívja. Az ütközésnél a foglalás saját magát hagyja ki: `b.Id != ownId`. A `PreconditionFailedException`-ből az `ApiExceptionHandler` készít `412`-t.

**Kérés:**

```http
PUT {{RoomBookingApi_HostAddress}}/api/bookings/1002
Authorization: Bearer {{login.response.body.$.token}}
If-Match: "AAAAAAAAB9s="
Content-Type: application/json

{
  "roomId": 2, "date": "2027-05-03", "startTime": "10:00",
  "endTime": "11:30", "title": "Olvasókör", "bookedBy": "Kiss Kata"
}
```

**Válasz** (először, majd ugyanez a kérés még egyszer):

```text
HTTP/1.1 200 OK
ETag: "AAAAAAAAB9w="                                        ← nálad más lesz
```

```text
HTTP/1.1 412 Precondition Failed
Content-Type: application/problem+json

{
  "title": "Precondition Failed",
  "status": 412,
  "detail": "Közben valaki módosította. Kérd le újra az adatokat."
}
```

> **Figyeld meg: `409` vagy `412`?** Mindkettő ütközés. A `409` azt mondja: *a terem akkor foglalt*, válassz másik időpontot. A `412` azt: *nem a legfrissebb adatot láttad*, kérd le újra, és döntsd el, még mindig akarod-e. A kliens mást tesz a kettőnél, ezért más a kód.

> **Figyeld meg: az ETag annyit lát, amennyit a sor.** A termekhez csábító lenne ugyanígy `rowversion`-t tenni. A terem válaszában viszont a felszerelések listája is ott van, az pedig **másik táblából** jön: új projektornál a `Rooms` sora nem változik, az ETag marad, és a kliens a régi listát mutatja `304`-gyel. Összetett válaszhoz a kész JSON-ból számolt hash való.

> **Jó tudni:** a böngésző az `If-None-Match`-et magától is küldi, ha a választ eltárolta, és a `304`-ből a szkriptednek `200`-at mutat a tárolt törzzsel. A megtakarítás a hálózaton van: az adatbázis-lekérdezés ettől még lefut.

## F.6 Mi van még?

| Mi az? | Mikor kell? | Hol kezdd? |
|---|---|---|
| **API-kulcs** | nem ember, hanem egy másik szerver hív | saját `AuthenticationHandler`; a kulcsnak is csak a hash-ét tárold |
| **Idempotencia-kulcs** | a kliens nem tudja, megérkezett-e a `POST`, és újraküldi (fizetés, rendelés) | a kliens küld egy véletlen azonosítót fejlécben, a szerver egyedi indexszel tárolja, és másodszorra a régi választ adja |
| **Gyorsítótár** | sokan kérik ugyanazt | `HybridCache` a service-ben, vagy `AddOutputCache` a teljes válaszra |
| **Háttérmunka, e-mail** | a válasznak nem kell megvárnia | `BackgroundService` |
| **Külső API hívása** | időjárás, árfolyam, fizetés | `AddHttpClient`, `Microsoft.Extensions.Http.Resilience` |
| **Webhook** | te szólsz a másik rendszernek, vagy ő neked | aláírt törzs, gyors `200`, ismétlés |
| **Élő frissítés** | a kliens frissítés nélkül lássa a változást | SignalR |
| **Állapotjelzés** (*health check*) | konténer, terheléselosztó | `AddHealthChecks`, `/health` |
| **GraphQL**, **gRPC** | sokféle kliens más-más mezőt kér; két szerver gyorsan beszél egymással | előbb legyen egy jó REST API-d |

A gyorsítótárat, a háttérmunkát, a külső szolgáltatásokat, a webhookot, a SignalR-t, a Dockert és az üzemeltetést az [ASP.NET Core MVC jegyzet](https://github.com/JuhaszZoltan/AspNetCoreMvc2026) II. része mutatja be. Ott a kliens egy weboldal, de ezek a szerveren vannak, és egy Web API-ban ugyanígy működnek.

**Továbbfejlesztési lehetőségek:**

- `GET /api/auth/sessions`: hol vagyok bejelentkezve? Az eszköz nevét a `User-Agent` fejlécből tárold el. `DELETE /api/auth/sessions/{id}`: kijelentkeztetés egy másik eszközről.
- Jelszócserénél minden **más** bejelentkezés szűnjön meg.
- Az `ExpiresAt` szerint lejárt sorokat naponta egyszer töröld egy `BackgroundService`-ben.
