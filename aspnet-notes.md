# ASP.NET Core Web API

<!-- pdf-cover-begin -->
<!-- pdf-only
<div class="cover-school">
<img src="img/school-logo.png" alt="logó">
<p>Nógrád Megyei Szakképzési Centrum<br><strong><a href="https://szentgyorgyi-nmszc.hu/">Szent-Györgyi Albert Technikum</a></strong></p>
</div>
<p class="cover-title">ASP.NET Core Web API</p>
<p class="cover-sub">Jegyzet és feladatgyűjtemény a backend-vizsgarészekhez</p>
-->

<div class="credits">

Összeállította: [Juhász Zoltán](https://www.linkedin.com/in/juhaszzoltan/)

Licenc: [CC BY-NC-SA 4.0](https://creativecommons.org/licenses/by-nc-sa/4.0/deed.hu)

</div>

<!-- pdf-only
<p class="cover-year">2026</p>
-->
<!-- pdf-cover-end -->

## A jegyzetről: célok és elvek

**Mi a cél?** Aki végigdolgozza, meg tudja írni egy webalkalmazás szerveroldalát (backend): egy REST API-t, amely adatbázisból olvas és oda ír, és amelyet egy weboldal vagy egy mobilalkalmazás használ. A szoftverfejlesztő és -tesztelő technikusi vizsgán ez három helyen kerül elő: a központi interaktív vizsga egyik témaköre, a vizsgaremek szerveroldala és adatbázisa, valamint a helyszíni gyakorlati vizsgarész backend-feladata (15 pont), amely egy adatbázisból lekérdező, néhány végpontos REST API.

**Mire épít?** A C#-ra (osztály, tulajdonság, `List<T>`, LINQ), az SQL-re (`SELECT`, `JOIN`, `GROUP BY`) és arra, amit a frontendről tanultál (HTML, CSS, Bootstrap, JavaScript, JSON, `fetch`). Ezeket a jegyzet nem magyarázza el újra: a fejezetek elején az **Emlékeztető** sor, a feladatokban pedig a fogalom melletti link vezet a dokumentációhoz, ha fel kell frissítened valamit.

**Hogyan épül fel?**

- **Egy fejezet egy-két hét.** Az 01–05. fejezet a helyszíni backend-feladat eszközeit adja: HTTP, végpontok, adatbázis, lekérdezések, kapcsolódó táblák. A 06–09. fejezet a vizsgaremekhez kell: adatbázis kódból, rétegek, kliensek, automatikus tesztek. A 10. fejezet a szerveroldali nézeteket (MVC) mutatja be, ezt a tanterv kéri. A 11. fejezet teljes vizsgafeladatsorokkal zár.
- Minden feladat **egy-két új elemet** hoz, minden más már ismert.
- A fejezetek első feladatai **vezetettek**: az új elemhez kódminta is tartozik. A fejezet végi feladatokban és a „Gyakorló feladatok” között már csak a leírás van.
- A vezetett feladatok kész programja fejezetenként a [`samples`](samples) mappában van, magyarázó megjegyzésekkel. Akkor nyisd meg, ha elakadtál vagy kihagytál egy fejezetet. A záró és a gyakorló feladatokhoz nincs megoldás: a leírás, a minta válaszok és az **Ellenőrizd** táblázat megmutatja, mikor jó a program.

**Milyen eszközökkel?** Visual Studio 2026, .NET 10, SQL Server (a Visual Studióval települő LocalDB), és az Entity Framework Core. A .NET 10 hosszú távú támogatású (LTS) kiadás: 2028 őszéig kap javításokat, ezért egy iskolai évfolyam végig ugyanazzal dolgozhat. A végpontokat a Visual Studio saját eszközeivel próbáljuk ki: `.http` fájllal és az **Endpoints Explorer** ablakkal. Külső csomagot (NuGet) csak az adatbázis-kezeléshez és a tesztekhez telepítünk.

**Elnevezés, tiszta kód.** Az azonosítók angolok, a felhasználónak szóló szövegek (például a hibaüzenetek) magyarok. A nevek a Microsoft [elnevezési irányelveit](https://learn.microsoft.com/dotnet/standard/design-guidelines/naming-guidelines) követik: osztály, tulajdonság és metódus `PascalCase`, helyi változó és paraméter `camelCase`. A kétbetűsnél hosszabb rövidítést is így írjuk, ahogy a keretrendszer is: `ApiController`, `HttpGet`, `JsonSerializer`, ezért a saját osztályunk neve `BookDto`, nem `BookDTO`. Az URL-ekben kisbetűs, többes számú főnevek állnak: `/api/books`.

**Felkészítés a tesztelésre.** Minden feladat végén az **Ellenőrizd** táblázat tesztesetek (test case) listája: milyen kérést küldesz, és mi az elvárt válasz. Van köztük tipikus eset, határérték (boundary value) és hibás kérés is. A 09. fejezetben ugyanezeket az eseteket automatikus integrációs tesztekké alakítod.

<!-- pdf-page-break -->

## Fejezetek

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

Függelékek (külön dokumentum, *ASP.NET Core Web API: kiegészítők*): A – Ha valami nem megy, B – MySQL és MariaDB, C – Minimal API, D – Hitelesítés JWT-vel, E – Közzététel, F – Ami egy munkahelyi API-ban még lesz. Akkor nyúlj hozzájuk, amikor szükséged van rájuk: az A függelékben hibaüzenet szerint keresheted a javítást, a D a vizsgaremek bejelentkezéséhez, az E a bemutatóhoz kell, az F már a vizsga utánra szól.

## Hogyan használd?

Minden feladat **egy-két új dolgot** hoz. Ezeket az **„Új elem”** dobozban találod rövid magyarázattal és egy kis kódmintával. Ha előrébb jársz, mint az óra, olvasd el a dobozt, és már haladhatsz is.

Egy feladat felépítése:

1. **Cél**: mit tud majd az API.
2. **Végpontok**: a táblázat soronként egy végpontot ír le: a metódust, az útvonalat, azt, hogy mit csinál, és a sikeres válasz státuszkódját.
3. **Új elem**: amit ebben a feladatban tanulsz.
4. **Működés**: lépésről lépésre, mit csinálj.
5. **Ellenőrizd**: küldd el ezeket a kéréseket. Ha minden válasz az elvárt, kész vagy.
6. **Továbbfejlesztési lehetőségek**: ötletek a bővítésre, ha maradt időd.

A fejezetek végén három rövid rész van: a **Mit ad vissza?** (az első két fejezetben) és a **Mi a hiba?** kódolvasást gyakoroltat (előbb tippelj, utána próbáld ki), a **Gyakorló feladatok** önálló gyakorlásra valók, a **Vizsgaszemmel** doboz pedig megmutatja, mi a fejezetből a vizsgán fontos.

### A kérések és a válaszok jelölései

| Jelölés | Jelentés |
|---|---|
| **Kérés:** | ezt írod a `.http` fájlba, és innen küldöd el |
| **Válasz:** | ezt kapod vissza: a státuszsor, a fontos fejlécek és a törzs (body); a többi fejlécet (`Date`, `Server` stb.) elhagyjuk |
| `«valami»` | ezt **neked** kell kitöltened (a « » jeleket nem kell beírni) |
| `← megjegyzés` | magyarázat, nem része a kérésnek vagy a válasznak |
| `← nálad más lesz` | futásonként vagy gépenként változó érték: port, azonosító, dátum, `traceId` |

A feladatok fájljai (adatbázis-szkriptek, kész kliens) a [`data`](data), a kész programok a [`samples`](samples) mappában vannak, a [legfrissebb kiadásnál](https://github.com/JuhaszZoltan/AspNetCoreWebApi2026/releases/latest) zipben is. A nevek és az adatok kitaláltak: a saját programodban nyugodtan használj másokat.

---

# 01 – HTTP, REST és az első Web API

| | |
|---|---|
| **Témakör** | a HTTP kérés és válasz: metódus, URL, fejléc, törzs, státuszkód; `.http` fájl és Endpoints Explorer; az ASP.NET Core Web API projekt felépítése; controller, action, útvonal; route-paraméter és query string; `ActionResult<T>`, `NotFound()`, `BadRequest()`; a REST alapelvei |
| **Előfeltétel** | C#: osztály, tulajdonság, `List<T>`, LINQ (`Where`, `FirstOrDefault`); a JSON formátum |
| **Emlékeztető** | [A HTTP áttekintése](https://developer.mozilla.org/docs/Web/HTTP/Guides/Overview), [HTTP-státuszkódok](https://developer.mozilla.org/docs/Web/HTTP/Reference/Status), [JSON](https://developer.mozilla.org/docs/Learn_web_development/Core/Scripting/JSON) (MDN) |
| **Becsült idő** | 2 hét (kb. 8 óra) |
| **Mintakód** | [`samples/CH01`](samples/CH01): a `FirstApi` a fejezet végén |

A frontendről már ismered a másik oldalt: a böngészőben futó JavaScript `fetch`-csel kérést küld egy címre, és JSON-t kap vissza. Ebben a fejezetben megírod azt a programot, amelyik ezt a JSON-t adja: a webes API-t (web API). Előbb megnézed, miből áll egy HTTP kérés és válasz, aztán létrehozod az első projektedet, és lépésről lépésre saját végpontokat írsz hozzá. Az adatok ebben a fejezetben még a kódba vannak írva; adatbázis a 03. fejezettől lesz.

**Olvasnivaló a fejezethez:** [Create web APIs with ASP.NET Core](https://learn.microsoft.com/aspnet/core/web-api/?view=aspnetcore-10.0) és [Use .http files in Visual Studio](https://learn.microsoft.com/aspnet/core/test/http-files?view=aspnetcore-10.0) (Microsoft Learn, angolul).

---

## 1.1 Az első projekt

**Cél:** létrehozol egy ASP.NET Core Web API projektet, elindítod, és a Visual Studióból elküldöd neki az első kérést.

**Végpontok** (a sablon hozza, nem neked kell megírnod):

| Metódus | Útvonal | Mit csinál? | Siker |
|---|---|---|---|
| `GET` | `/weatherforecast` | öt napra kitalált időjárás-előrejelzés | 200 |

**Kérés:**

```http
GET {{FirstApi_HostAddress}}/weatherforecast/
Accept: application/json
```

**Válasz:**

```text
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8

[
  {
    "date": "2026-12-09",          ← nálad más lesz
    "temperatureC": -2,
    "temperatureF": 29,
    "summary": "Cool"
  },
  …                                ← még négy nap
]
```

> **Új elem: kérés és válasz**
>
> A kliens (böngésző, mobilalkalmazás, a Visual Studio) **kérést** (request) küld a szervernek, a szerver **választ** (response) ad. Mindkettő egyszerű szöveg, három részből áll:
>
> - **első sor**: a kérésben a **metódus** (method) és az **URL**, például `GET /weatherforecast`; a válaszban a **státuszkód** (status code) és a jelentése, például `200 OK`;
> - **fejlécek** (headers): `Név: érték` párok, soronként egy. Az `Accept: application/json` azt kéri, hogy a válasz JSON legyen; a `Content-Type` megmondja, milyen formátumú a törzs;
> - **törzs** (body): az üres sor utáni rész, itt utazik az adat. A `GET` kérésnek nincs törzse, a válasznak általában van.

> **Új elem: a `.http` fájl és az Endpoints Explorer**
>
> A `.http` fájl kérések listája, amelyeket a Visual Studióból egy kattintással elküldhetsz. A sablon létrehoz egyet a projekt nevével (`FirstApi.http`). A `@FirstApi_HostAddress` sor egy változó: a futó projekt címe, a kérésekben `{{FirstApi_HostAddress}}` alakban hivatkozol rá. A kéréseket `###` sor választja el egymástól, a `#` kezdetű sor megjegyzés.
>
> Az **Endpoints Explorer** ablak (*View → Other Windows → Endpoints Explorer*) kilistázza a projekt összes végpontját. Jobb kattintás egy végpontra, *Generate Request*: a kérés bekerül a `.http` fájlba, neked csak el kell küldened.

**Működés:**

1. Visual Studio 2026: *Create a new project*, a sablon az **ASP.NET Core Web API** (C#). A *Native AOT* változat nem kell.

**Képernyőkép:** a sablon kiválasztása (*Create a new project*).

<p class="figure"><img class="shot" src="img/shot_vs_new_project.png" alt="Create a new project ablak, a szűrt listában az ASP.NET Core Web API sablon" width="600"></p>

① a szűrők: *C#*, *All platforms*, *API*\
② az **ASP.NET Core Web API** sablon\
③ *Next*

2. A projekt neve `FirstApi`. A mappa legyen egy saját `aspnet` mappád `ch01` almappája. Pipáld be a *Place solution and project in the same directory* lehetőséget.

**Képernyőkép:** a projekt neve és helye (*Configure your new project*). A képen a Visual Studio alapértelmezett mappája látszik.

<p class="figure"><img class="shot" src="img/shot_vs_configure.png" alt="Configure your new project ablak: projektnév, hely, a megoldás ugyanabban a mappában" width="560"></p>

① *Project name*\
② *Location*: a `...` gombbal válaszd ki a saját `aspnet\ch01` mappádat\
③ *Place solution and project in the same directory*\
④ *Next*

3. A következő ablakban: *Framework*: **.NET 10.0 (Long Term Support)**; *Authentication type*: *None*; a *Configure for HTTPS* maradjon bepipálva; az *Enable OpenAPI support* elől vedd ki a pipát (a 8.4 feladatban kapcsoljuk vissza); a **Use controllers** legyen bepipálva. A többi jelölőnégyzet maradjon üresen.

**Képernyőkép:** a projekt további beállításai (*Additional information*).

<p class="figure"><img class="shot" src="img/shot_vs_additional.png" alt="Additional information ablak: .NET 10.0, HTTPS bepipálva, OpenAPI kikapcsolva, Use controllers bepipálva" width="560"></p>

① *Framework*: .NET 10.0 (Long Term Support); a listában a .NET 11.0 is szerepel, ne azt válaszd\
② *Configure for HTTPS*: bepipálva\
③ *Enable OpenAPI support*: üres\
④ *Use controllers*: bepipálva; nélküle Minimal API-s projekt készül (C függelék)\
⑤ *Create*

4. Indítsd el a projektet a zöld nyíllal (*https*), vagy a Ctrl + F5 billentyűkkel. Megnyílik egy konzolablak: ez maga a szerver. Ne zárd be, amíg kéréseket küldesz.

**Képernyőkép:** a szerver konzolablaka indítás után.

<p class="figure"><img class="shot" src="img/shot_vs_console.png" alt="Konzolablak: Now listening on https és http címen, Application started, Hosting environment: Development" width="600"></p>

① a két cím, amelyen a szerver figyel (nálad más a portszám)\
② a szerver fut; a Ctrl + C leállítja\
③ a környezet: `Development` (7.5)

5. Nyisd meg a `FirstApi.http` fájlt, és kattints a kérés fölötti *Send request* feliratra. A válasz a szerkesztő jobb oldalán jelenik meg.

**Képernyőkép:** a `.http` fájl és a válasz.

<p class="figure"><img class="shot" src="img/shot_vs_http_response.png" alt="A FirstApi.http fájl a kéréssel, jobb oldalon a 200 OK válasz JSON-törzse" width="650"></p>

① *Send request*: elküldi az alatta álló kérést\
② a státuszkód, a válaszidő és a válasz mérete\
③ a válasz fülei: a törzs (*Body*), a fejlécek (*Headers*) és a teljes válasz szövegként (*Raw*)\
④ a JSON-törzs; a hőmérséklet és a leírás véletlenszerű

6. Nyisd meg az Endpoints Explorert, és keresd meg benne a `/WeatherForecast` végpontot. Generálj belőle kérést, és küldd el ezt is.

**Képernyőkép:** az Endpoints Explorer megnyitása.

<p class="figure"><img class="shot" src="img/shot_vs_view_menu.png" alt="View menü, Other Windows almenü, benne az Endpoints Explorer" width="420"></p>

① *View → Other Windows*\
② *Endpoints Explorer*

**Képernyőkép:** kérés generálása (jobb kattintás a végponton).

<p class="figure"><img class="shot" src="img/shot_vs_generate_menu.png" alt="Endpoints Explorer, a végpont helyi menüjében a Generate Request" width="360"></p>

① a végpont\
② *Generate Request*

**Képernyőkép:** a generált kérés a `.http` fájl végén.

<p class="figure"><img class="shot" src="img/shot_vs_generated_request.png" alt="A FirstApi.http fájl, a végén a generált GET kérés és utána ### sor" width="420"></p>

① a Visual Studio a változót a `https` címre írta át (ha a `http` profillal indítottad, írd vissza)\
② a generált kérés\
③ a Visual Studio a generált kérés **után** tesz `###` sort, elé nem: a fájl mindig `###` sorral végződjön, különben az új kérés az előzőbe olvad (A.5)

7. Nézd meg a projekt fájljait (lásd a következő dobozt). Állítsd le a szervert: zárd be a konzolablakot, vagy a Visual Studióban *Debug → Stop Debugging* (Shift + F5).

> **Új elem: a projekt felépítése**
>
> - `Program.cs`: itt indul a program. A `builder.Services.AddControllers()` sor bekapcsolja a controllereket, az `app.MapControllers()` sor rájuk irányítja a kéréseket. A kettő között az `app.Use…` sorok a kérésfeldolgozás lépései (például a `UseHttpsRedirection` a `http` kérést `https`-re irányítja át).
> - `Controllers` mappa: a végpontokat tartalmazó osztályok. A sablon egyet hoz: `WeatherForecastController`.
> - `Properties\launchSettings.json`: indítási profilok. A `http` és a `https` profil megadja, melyik címen és porton figyel a szerver. A portszám gépenként más.
> - `appsettings.json`: beállítások. A 03. fejezetben ide kerül az adatbázis elérése.

**Képernyőkép:** a sablon fájljai a *Solution Explorer*ben.

<p class="figure"><img class="shot" src="img/shot_vs_solution_template.png" alt="Solution Explorer: Properties, Controllers, appsettings.json, FirstApi.http, Program.cs, WeatherForecast.cs" width="280"></p>

① `Properties\launchSettings.json`\
② `Controllers` mappa\
③ `appsettings.json`\
④ `FirstApi.http`\
⑤ `Program.cs`\
⑥ `WeatherForecast.cs`: a válasz egy elemének osztálya

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Elküldöd a `GET /weatherforecast/` kérést | `200 OK`, öt elemű JSON-tömb |
| Kétszer egymás után elküldöd | a hőmérsékletek és a leírások mások: a sablon véletlen adatot ad |
| Leállítod a szervert, és úgy küldöd el | nincs válasz, a Visual Studio hibát jelez (a szerver nem fut) |
| Az útvonal végére `x`-et írsz: `/weatherforecastx` | `404 Not Found`: nincs ilyen végpont |

**Továbbfejlesztési lehetőségek:**

- Írd át a `WeatherForecastController`-ben az `Enumerable.Range(1, 5)` hívást `Enumerable.Range(1, 7)`-re, indítsd újra a szervert, és küldd el ismét a kérést. Hány napot kapsz?
- Nézd meg a konzolablakot, miközben kéréseket küldesz. Mit ír ki a szerver induláskor?

---

## 1.2 Kérés egy nyilvános API-nak

**Cél:** egy valódi, bárki számára elérhető API-tól (az Open-Meteo időjárás-szolgáltatásától) kérdezed le Budapest mostani időjárását, és megnézed, mit válaszol hibás kérésre.

**Kérés** (a `FirstApi.http` fájl végére írd):

```http
### Budapest időjárása most
@lat = 47.50
@lon = 19.04
GET https://api.open-meteo.com/v1/forecast?latitude={{lat}}&longitude={{lon}}&current=temperature_2m,wind_speed_10m
Accept: application/json
```

**Válasz:**

```text
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8

{
  "latitude": 47.5,
  "longitude": 19.039999,
  "generationtime_ms": 0.03,          ← nálad más lesz
  "utc_offset_seconds": 0,
  "timezone": "GMT",
  "timezone_abbreviation": "GMT",
  "elevation": 106.0,
  "current_units": {
    "time": "iso8601",
    "interval": "seconds",
    "temperature_2m": "°C",
    "wind_speed_10m": "km/h"
  },
  "current": {
    "time": "2026-12-08T10:15",       ← nálad más lesz
    "interval": 900,
    "temperature_2m": 3.4,            ← nálad más lesz
    "wind_speed_10m": 11.2            ← nálad más lesz
  }
}
```

> **Új elem: az URL részei és a query string**
>
> `https://api.open-meteo.com/v1/forecast?latitude=47.50&longitude=19.04`
>
> - `https://` a **séma** (protokoll), `api.open-meteo.com` a **gép neve** (host). Ha nem az alapértelmezett porton fut a szerver, a host után jön: `localhost:7220`.
> - `/v1/forecast` az **útvonal** (path): melyik erőforrást kéred.
> - A `?` utáni rész a **query string**: `név=érték` párok, `&` jellel elválasztva. Ezek a kérés paraméterei; a sorrendjük nem számít.
>
> A `.http` fájlban a `@név = érték` sor **változót** ad meg, amelyet a kérésben `{{név}}` alakban használsz. Így egy helyen tudod átírni a koordinátákat.

A válasz első sorában álló **státuszkód** háromjegyű szám; az első számjegye megmondja, sikerült-e a kérés. Ezeket fogod a leggyakrabban látni:

| Kód | Jelentés | Mikor kapod? |
|---|---|---|
| 200 OK | rendben | sikeres lekérdezés |
| 201 Created | létrejött | sikeres felvétel (`POST`, 02. fejezet) |
| 204 No Content | rendben, nincs törzs | sikeres módosítás vagy törlés (02. fejezet) |
| 400 Bad Request | hibás kérés | rossz formátumú vagy érvénytelen adat |
| 404 Not Found | nincs ilyen | nem létező útvonal vagy elem |
| 405 Method Not Allowed | ez a metódus itt nem megy | például `POST` oda, ahol csak `GET` van |
| 409 Conflict | ütközés | az adat ellentmond a meglévőknek (05. fejezet) |
| 500 Internal Server Error | szerverhiba | kivétel történt a szerveren: ez mindig a te hibád |

A 2xx kódok a sikert, a 4xx kódok a kliens hibáját, az 5xx kódok a szerver hibáját jelzik.

**Működés:**

1. Írd be a kérést a `FirstApi.http` végére, és küldd el. Ehhez a saját szerverednek nem kell futnia: a kérés egyenesen az Open-Meteóhoz megy.
2. Keresd meg a válaszban a hőmérsékletet és a mértékegységét. Figyeld meg, hogy a mértékegységek egy külön objektumban (`current_units`) vannak.
3. Írd át a `lat` változó értékét `147.50`-re, és küldd el újra. Olvasd el a hibaüzenetet.
4. Kérd le a holnapi napot is: a query stringhez add hozzá a `&daily=temperature_2m_max,temperature_2m_min&forecast_days=2` részt. A paraméterek leírását az [Open-Meteo dokumentációjában](https://open-meteo.com/en/docs) találod.

> **Tipp:** ugyanezt sokan a **Postman** nevű programmal csinálják ([postman.com](https://www.postman.com/)): ott űrlapon adod meg a metódust, az URL-t és a fejléceket. A `.http` fájl előnye, hogy a projekt része: a kérések a kóddal együtt mentődnek, és bárki újra el tudja küldeni őket.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Elküldöd a kérést a Budapest-koordinátákkal | `200 OK`, a `current` objektumban hőmérséklet és szélsebesség |
| A szélességet 147.50-re írod | `400 Bad Request`, a `reason` mező elmondja, hogy a szélesség −90 és 90 között lehet |
| A `current` paraméterben elírod a változó nevét (`temperature_3m`) | `400 Bad Request`, hibaüzenettel |
| Hozzáadod a `daily` paramétereket | a válaszban megjelenik egy `daily` objektum két nap adataival |

**Továbbfejlesztési lehetőségek:**

- Készíts három kérést három városra (Debrecen, Szeged, Pécs), mindegyik a saját változóival.
- Add hozzá a `&timezone=Europe%2FBudapest` paramétert. Mi változik a válaszban? (A `%2F` a `/` jel kódolt alakja: az URL-ben a `/` az útvonal része lenne.)

---

## 1.3 A heti menü

**Cél:** az iskolai menza heti menüjét adod vissza JSON-ben. Ez az első saját végpontod.

**Végpontok:**

| Metódus | Útvonal | Mit csinál? | Siker |
|---|---|---|---|
| `GET` | `/api/lunches` | a hét öt napjának menüje | 200 |

**Kérés:**

```http
GET {{FirstApi_HostAddress}}/api/lunches
Accept: application/json
```

**Válasz:**

```text
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8

[
  {
    "day": 1,
    "dayName": "hétfő",
    "soup": "gulyásleves",
    "mainCourse": "rántott csirkemell, rizs",
    "price": 1850
  },
  {
    "day": 2,
    "dayName": "kedd",
    …                                ← és így tovább péntekig
  }
]
```

> **Új elem: controller és action**
>
> A végpontokat **controller** osztályok tartalmazzák, a controller egy-egy nyilvános metódusa az **action**:
>
> ```csharp
> [Route("api/[controller]")]
> [ApiController]
> public class LunchesController : ControllerBase
> {
>     [HttpGet]
>     public List<Lunch> GetLunches()
>     {
>         return lunches;
>     }
> }
> ```
>
> - A `[Route]` **attribútum** adja meg az útvonalat. A `[controller]` helyére az osztály neve kerül a `Controller` végződés nélkül: `api/lunches`. Az útvonalban a kis- és nagybetű nem számít.
> - Az `[ApiController]` a webes API-k szokásos viselkedését kapcsolja be (például hibás bemenetre automatikusan 400-at ad, lásd az 1.4 feladatot).
> - A `[HttpGet]` azt jelenti, hogy ez az action a `GET` kérésekre válaszol.
> - A visszaadott objektumot az ASP.NET Core **JSON-ná alakítja** (szerializálja). A tulajdonságnevek kis kezdőbetűvel kerülnek a JSON-be (camelCase): a `MainCourse`-ból `mainCourse` lesz, mert a JavaScriptben ez a szokás.

> **Új elem: a REST dióhéjban**
>
> A REST egy tervezési stílus webes API-khoz. A lényege:
>
> - Az API **erőforrásokat** (resource) tesz elérhetővé: menüket, könyveket, foglalásokat. Minden erőforrásnak saját URL-je van; az URL **főnév**, többes számban és kisbetűvel: `/api/lunches`, `/api/lunches/3`. Ige (`/api/getLunches`) nem kerül bele.
> - Hogy mit csinálsz az erőforrással, azt a **metódus** mondja meg: `GET` lekérdez, `POST` létrehoz, `PUT` módosít, `DELETE` töröl (02. fejezet).
> - **Állapotmentes** (stateless): minden kérés minden szükséges adatot magában hordoz, a szerver nem emlékszik az előző kérésre.
> - Az adat formátuma jellemzően **JSON**.

**Működés:**

1. Hozz létre egy `Models` mappát, benne egy `Lunch` osztályt ezekkel a tulajdonságokkal: `Day` (egész, a nap sorszáma 1-től 5-ig), `DayName`, `Soup`, `MainCourse` (szövegek), `Price` (egész, forintban). A szöveges tulajdonságok kezdőértéke legyen üres szöveg (`= "";`), különben a fordító figyelmeztet, hogy `null` maradhat bennük.
2. A `Controllers` mappába vegyél fel egy új osztályt: `LunchesController` (jobb kattintás a mappán, *Add → Class*). Írd meg az Új elem dobozban látható szerkezetet.
3. Az osztály elején legyen egy `private static readonly List<Lunch> lunches` mező az öt nap adataival. A `static` azért kell, mert minden kérés új controller-példányt kap; a statikus mező az összes kérésben ugyanaz a lista. Ezt másold be:

```csharp
private static readonly List<Lunch> lunches =
[
    new Lunch { Day = 1, DayName = "hétfő", Soup = "gulyásleves",
        MainCourse = "rántott csirkemell, rizs", Price = 1850 },
    new Lunch { Day = 2, DayName = "kedd", Soup = "paradicsomleves",
        MainCourse = "rakott krumpli", Price = 1650 },
    new Lunch { Day = 3, DayName = "szerda", Soup = "zöldborsóleves",
        MainCourse = "bolognai spagetti", Price = 1700 },
    new Lunch { Day = 4, DayName = "csütörtök", Soup = "húsleves",
        MainCourse = "paprikás csirke, galuska", Price = 1900 },
    new Lunch { Day = 5, DayName = "péntek", Soup = "gyümölcsleves",
        MainCourse = "túrós csusza", Price = 1550 },
];
```

4. Indítsd el a szervert. Az Endpoints Explorerben megjelenik az új végpont: generálj belőle kérést, és küldd el.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Elküldöd a `GET /api/lunches` kérést | `200 OK`, öt elemű tömb, hétfőtől péntekig |
| Megnézed a tulajdonságneveket | kis kezdőbetűsek: `dayName`, `mainCourse` |
| Megnézed az ékezetes szövegeket | olvashatók: `"hétfő"`, `"csütörtök"` |
| Az útvonalat így írod: `/api/Lunches` | ugyanaz a válasz: az útvonalban a kis- és nagybetű nem számít |
| `POST` metódussal küldöd ugyanoda | `405 Method Not Allowed`: az útvonal létezik, de csak `GET`-re válaszol |

**Továbbfejlesztési lehetőségek:**

- Egészítsd ki a `Lunch` osztályt egy `IsVegetarian` (logikai) tulajdonsággal, és töltsd ki az öt napra. Milyen néven jelenik meg a JSON-ben?

---

## 1.4 Egy nap menüje

**Cél:** egyetlen nap menüjét kérdezed le a nap sorszámával. Ha nincs ilyen nap, a válasz `404 Not Found`.

**Végpontok:**

| Metódus | Útvonal | Mit csinál? | Siker | Hiba |
|---|---|---|---|---|
| `GET` | `/api/lunches/{day}` | a megadott nap menüje | 200 | 404 |

**Kérés:**

```http
GET {{FirstApi_HostAddress}}/api/lunches/3
Accept: application/json
```

**Válasz:**

```text
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8

{
  "day": 3,
  "dayName": "szerda",
  "soup": "zöldborsóleves",
  "mainCourse": "bolognai spagetti",
  "price": 1700
}
```

**Kérés:**

```http
GET {{FirstApi_HostAddress}}/api/lunches/6
Accept: application/json
```

**Válasz:**

```text
HTTP/1.1 404 Not Found
Content-Type: application/problem+json; charset=utf-8

{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
  "title": "Not Found",
  "status": 404,
  "traceId": "00-e2747eeb5fe725a9d21cbd0434172779-2cd70a1fc9a6f471-00"   ← nálad más lesz
}
```

> **Új elem: route-paraméter és `ActionResult<T>`**
>
> Az útvonal kapcsos zárójeles része **route-paraméter**: az értéke az azonos nevű metódusparaméterbe kerül. A `:int` **útvonal-megkötés** ([route constraint](https://learn.microsoft.com/aspnet/core/fundamentals/routing?view=aspnetcore-10.0#route-constraints)): az útvonal csak akkor illeszkedik, ha ott egész szám áll.
>
> ```csharp
> [HttpGet("{day:int}")]
> public ActionResult<Lunch> GetLunch(int day)
> {
>     Lunch? lunch = lunches.FirstOrDefault(item => item.Day == day);
>     if (lunch is null)
>     {
>         return NotFound();
>     }
>     return lunch;
> }
> ```
>
> Az `ActionResult<Lunch>` visszatérési típus azt jelenti: vagy egy `Lunch` objektum (200), vagy egy másik státuszkódú válasz. A `NotFound()` a 404-et adja, a `ControllerBase` ősosztálytól kapjuk, a `BadRequest()`-tel együtt.

**Működés:**

1. Írd meg a `GetLunch` actiont a `LunchesController`-be a doboz alapján.
2. Küldd el a kéréseket az Ellenőrizd táblázat első öt sora szerint.
3. Most egy kísérlet: töröld a `:int` megkötést (`[HttpGet("{day}")]`), indítsd újra a szervert, és küldd el újra a `/api/lunches/hetfo` kérést. A válasz most `400 Bad Request`: az útvonal illeszkedik, de a `hetfo` szöveget nem lehet `int`-té alakítani, és ezt az `[ApiController]` automatikusan jelzi. A végén tedd vissza a `:int`-et.

> **Mikor 404 és mikor 400?** A `404 Not Found` azt jelenti, hogy amit kértél, az nincs meg: nincs ilyen útvonal, vagy az útvonal megvan, de nincs ilyen elem. A `400 Bad Request` azt jelenti, hogy a kérés maga hibás: rossz formátumú vagy szabálytalan adatot küldtél. A `:int` megkötéssel a szöveges azonosító 404-et ad, mert ilyen útvonal nincs. Ez így helyes, és a 03. fejezettől az összes azonosítós végponton így használjuk.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `GET /api/lunches/3` | `200 OK`, a szerdai menü |
| `GET /api/lunches/1` és `/api/lunches/5` (határértékek) | `200 OK`, a hétfői, illetve a pénteki menü |
| `GET /api/lunches/6` és `/api/lunches/0` | `404 Not Found`, ProblemDetails-törzzsel (`"title": "Not Found"`) |
| `GET /api/lunches/hetfo` | `404 Not Found`, **üres** törzzsel: ilyen útvonal nincs |
| `GET /api/lunches` | továbbra is mind az öt nap: a két végpont megfér egymás mellett |
| A `:int` nélkül: `GET /api/lunches/hetfo` | `400 Bad Request`, az `errors` objektumban: `The value 'hetfo' is not valid.` |

Figyeld meg a két 404 közti különbséget: ha az action lefutott, és ő adta a `NotFound()`-ot, a törzsben egy szabványos hibaleírás (ProblemDetails) van. Ha a kérés egyetlen útvonalra sem illett, a törzs üres.

**Továbbfejlesztési lehetőségek:**

- Írj egy `GET /api/lunches/cheapest` végpontot, amely a legolcsóbb nap menüjét adja vissza. Miért nem ütközik a `{day:int}` útvonallal?

---

## 1.5 Szűrés ár szerint

**Cél:** a menülista szűrhető: ha a kérésben megadod a legmagasabb árat, csak az annál nem drágább napok menüje jön vissza. Negatív árra a válasz `400 Bad Request`.

**Végpontok:**

| Metódus | Útvonal | Mit csinál? | Siker | Hiba |
|---|---|---|---|---|
| `GET` | `/api/lunches?maxPrice={ár}` | a legfeljebb ennyibe kerülő napok menüje | 200 | 400 |

A `maxPrice` elhagyható: nélküle a végpont úgy működik, mint eddig.

**Kérés:**

```http
GET {{FirstApi_HostAddress}}/api/lunches?maxPrice=1700
Accept: application/json
```

**Válasz:**

```text
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8

[
  {
    "day": 2,
    "dayName": "kedd",
    "soup": "paradicsomleves",
    "mainCourse": "rakott krumpli",
    "price": 1650
  },
  {
    "day": 3,
    …                                ← a szerdai (1700 Ft) és a pénteki (1550 Ft) menü
  }
]
```

**Kérés:**

```http
GET {{FirstApi_HostAddress}}/api/lunches?maxPrice=-5
Accept: application/json
```

**Válasz:**

```text
HTTP/1.1 400 Bad Request
Content-Type: application/json; charset=utf-8

"A legmagasabb ár nem lehet negatív."
```

> **Új elem: query-paraméter**
>
> Az action paramétere, amely nem szerepel az útvonalban, a **query stringből** kapja az értékét, azonos név alapján (a kis- és nagybetű itt sem számít). Ha a paraméter elhagyható, legyen **nullable**, és `null`-ra vizsgáld:
>
> ```csharp
> [HttpGet]
> public ActionResult<List<Lunch>> GetLunches(int? maxPrice)
> {
>     if (maxPrice is null)
>     {
>         return lunches;
>     }
>     …
> }
> ```
>
> A `BadRequest("üzenet")` 400-as választ ad, a törzsben az üzenettel.

**Működés:**

1. Bővítsd a `GetLunches` actiont: kapjon egy elhagyható `maxPrice` paramétert, és a visszatérési típusa legyen `ActionResult<List<Lunch>>`.
2. Ha a `maxPrice` hiányzik, a teljes listát add vissza. Ha negatív, `BadRequest`-et a fenti üzenettel. Különben a LINQ `Where` metódusával válogasd ki a napokat, és a `ToList()`-tel alakítsd listává.
3. Figyeld meg a hibás kérés válaszában, hogy az üzenet idézőjelek között jön vissza: a kérés `Accept: application/json` fejléce JSON-t kért, ezért a szöveg JSON-szövegként érkezik. Töröld ki ezt a fejlécet a kérésből, és küldd el újra: most `Content-Type: text/plain` a válasz, idézőjelek nélkül.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `GET /api/lunches?maxPrice=1700` | `200 OK`, a keddi, a szerdai és a pénteki menü: a pontosan 1700 forintos is benne van |
| `GET /api/lunches?maxPrice=1549` | `200 OK`, üres tömb: `[]`. Az üres eredmény nem hiba, nem 404 |
| `GET /api/lunches?maxPrice=5000` | `200 OK`, mind az öt nap |
| `GET /api/lunches` | `200 OK`, mind az öt nap |
| `GET /api/lunches?maxPrice=-5` | `400 Bad Request`, `"A legmagasabb ár nem lehet negatív."` |
| `GET /api/lunches?maxPrice=abc` | `400 Bad Request`, az `errors` objektumban a `maxPrice` mező hibája |

**Továbbfejlesztési lehetőségek:**

- Legyen egy `minPrice` paraméter is, és működjön a kettő együtt: `?minPrice=1600&maxPrice=1800`. Ha a `minPrice` nagyobb a `maxPrice`-nál, a válasz legyen 400.
- Legyen egy `soup` paraméter: csak azok a napok jöjjenek vissza, amelyek levesének nevében szerepel a megadott szövegrész (`?soup=leves` mindet, `?soup=hús` csak a csütörtököt adja).

---

## 1.6 Mozijegy-kalkulátor

**Cél:** a mozi jegyárát számolja ki a néző életkora, a hét napja és a vetítés típusa alapján. Ez a fejezet záró feladata: új elem nincs benne, a leírás alapján egyedül oldd meg.

**Végpontok:**

| Metódus | Útvonal | Mit csinál? | Siker | Hiba |
|---|---|---|---|---|
| `GET` | `/api/tickets/price?age={év}&weekday={nap}&is3D={igen/nem}` | kiszámolja a jegy árát | 200 | 400 |

A szabályok:

- A jegy alapára 2600 Ft, szerdán (mozinap) 1900 Ft. A 3D-s vetítés 600 Ft-tal drágább.
- Kedvezmény az alapár és a 3D-felár együttes összegéből: 14 év alatt 30%, 14 és 23 év között (a határokat is beleértve) 20%, 65 évtől 40%.
- A végső ár egész forint: `alapár * (100 - kedvezmény) / 100`, egész osztással.
- Az `age` 0 és 120, a `weekday` 1 (hétfő) és 7 (vasárnap) között lehet, különben `400 Bad Request` a lenti üzenetekkel. Az `is3D` elhagyható, alapértéke `false`.

**Kérés:**

```http
GET {{FirstApi_HostAddress}}/api/tickets/price?age=17&weekday=3&is3D=true
Accept: application/json
```

**Válasz:**

```text
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8

{
  "age": 17,
  "weekday": 3,
  "is3D": true,
  "basePrice": 2500,
  "discountPercent": 20,
  "finalPrice": 2000
}
```

**Működés:**

1. Új controller: `TicketsController`, `api/tickets` útvonallal. Az action útvonala `price`: `[HttpGet("price")]`.
2. A válasz osztálya a `Models` mappában: `TicketPrice`, a fenti JSON tulajdonságaival.
3. Az árakat és a felárat tedd **konstansokba** (`private const int`), hogy egy helyen lehessen módosítani őket.
4. Előbb ellenőrizd a bemenetet (két `BadRequest`), utána számolj.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `?age=40&weekday=5` | `basePrice: 2600`, `discountPercent: 0`, `finalPrice: 2600`, `is3D: false` |
| `?age=17&weekday=3&is3D=true` | `basePrice: 2500`, `discountPercent: 20`, `finalPrice: 2000` |
| `?age=13&weekday=1` és `?age=14&weekday=1` | 30%, `finalPrice: 1820`, illetve 20%, `finalPrice: 2080` |
| `?age=23&weekday=1` és `?age=24&weekday=1` | 20%, `finalPrice: 2080`, illetve 0%, `finalPrice: 2600` |
| `?age=64&weekday=1` és `?age=65&weekday=7&is3D=true` | 0%, `finalPrice: 2600`, illetve 40%, `basePrice: 3200`, `finalPrice: 1920` |
| `?age=130&weekday=1` | `400`, `"Az életkor 0 és 120 között lehet."` |
| `?age=20&weekday=8` | `400`, `"A nap 1 (hétfő) és 7 (vasárnap) között lehet."` |
| `?age=abc&weekday=1` | `400`, az `errors` objektumban az `age` mező hibája |

**Továbbfejlesztési lehetőségek:**

- Most ha az `age` kimarad a kérésből, a program 0 évesnek veszi, és kedvezményes árat számol. Tedd kötelezővé: legyen `int?`, és ha `null`, a válasz legyen 400 (`"Add meg az életkort!"`). Ugyanezt a következő fejezetben egyszerűbben is megtanulod.
- Csoportos jegy: egy `count` paraméterrel a darabszám (1–10) is megadható, és a válaszban a teljes ár (`totalPrice`) is szerepel. Tíz jegytől további 10% kedvezmény jár.

---

## Mit ad vissza?

Előbb írd le papírra, milyen státuszkódot és milyen törzset kapsz az egyes kérésekre, utána próbáld ki. A controller:

```csharp
[Route("api/[controller]")]
[ApiController]
public class NumbersController : ControllerBase
{
    private static readonly List<int> numbers = [4, 8, 15, 16, 23, 42];

    [HttpGet]
    public List<int> GetAll()
    {
        return numbers;
    }

    [HttpGet("{index:int}")]
    public ActionResult<int> GetAt(int index)
    {
        if (index < 0 || index >= numbers.Count)
        {
            return NotFound();
        }
        return numbers[index];
    }

    [HttpGet("sum")]
    public int GetSum(int from = 0)
    {
        return numbers.Where(n => n >= from).Sum();
    }
}
```

A kérések (mindegyikben `Accept: application/json`):

```http
A: GET /api/numbers
B: GET /api/numbers/2
C: GET /api/numbers/6
D: GET /api/numbers/-1
E: GET /api/numbers/sum
F: GET /api/numbers/sum?from=16
G: GET /api/Numbers/SUM
H: GET /api/numbers/two
I: GET /api/numbers/sum?from=x
J: POST /api/numbers
```

## Gyakorló feladatok

Mindegyiket egy új projektben vagy a `FirstApi` új controllerében oldd meg, és mindegyikhez írj kéréseket a `.http` fájlba: tipikus esetet, határértéket és hibás kérést is.

1. **Névjegy.** `GET /api/profile`: egy kitalált személy adatai (név, szak, kedvenc programozási nyelv, a tanult nyelvek listája) egy objektumban.
2. **Hőmérséklet-átváltó.** `GET /api/temperature?celsius=21.5`: a válasz `{ "celsius": 21.5, "fahrenheit": 70.7 }`. Az abszolút nulla fok (−273,15 °C) alatti érték 400. Próbáld ki `celsius=21,5`-tel is: hibaüzenet helyett 215 fokot kapsz. A query string számait a szerver mindig tizedesponttal várja, a vesszőt pedig ezres elválasztónak veszi, és átugorja.
3. **Idézetek.** Öt idézet egy listában (szerző, szöveg). `GET /api/quotes` mindet, `GET /api/quotes/{id:int}` egyet adja vissza (404, ha nincs), `GET /api/quotes/random` egy véletlenszerűt (`Random.Shared.Next()`).
4. **Órarend.** `GET /api/lessons?day=2`: a nap óráinak listája (óra sorszáma, tantárgy, terem). A `day` 1 és 5 között lehet, különben 400; ha a `day` hiányzik, az egész heti órarend jön vissza.
5. **Szótár.** Egy `Dictionary<string, string>` angol–magyar szópárokkal. `GET /api/words/{english}`: a magyar jelentés (404, ha nincs ilyen szó). Szöveges route-paraméterhez nem kell megkötés.
6. **Pénzváltó.** Rögzített árfolyamok egy `Dictionary`-ben. `GET /api/exchange?amount=100&currency=EUR`: a forintösszeg. Ismeretlen pénznemre 404, nem pozitív összegre 400.
7. **Testtömegindex.** `GET /api/bmi?heightCm=180&weightKg=75`: a BMI egy tizedesjegyre kerekítve és a besorolás szövegesen (sovány, normál, túlsúlyos, elhízott). Irreális magasságra vagy tömegre 400.
8. **Időjárás három városra.** Az 1.2 feladat `.http` fájljában kérd le Budapest, Debrecen és Pécs holnapi legmagasabb hőmérsékletét. Melyik a legmelegebb?

> **Vizsgaszemmel.** A helyszíni vizsgarész backend-feladata (15 pont) egy adatbázisból lekérdező, néhány végpontos REST API. A feladatleírás pontosan megadja a végpontok metódusát, útvonalát és a válaszok szerkezetét: ha ettől eltérsz (például `/api/lunch` a kért `/api/lunches` helyett, vagy `MainCourse` helyett `Main`), a végpont nem a leírás szerint működik. Szokj hozzá, hogy minden végpontot a `.http` fájlból kipróbálsz, a hibás kérésekkel együtt. A központi interaktív vizsgán a backend egy önálló témakör: ebből a fejezetből a HTTP-metódusok, a státuszkódok és a REST alapelvei tartoznak ide.

---

# 02 – Adatok memóriában: az első CRUD API

| | |
|---|---|
| **Témakör** | a négy alapművelet (CRUD) és a HTTP-metódusok: `GET`, `POST`, `PUT`, `PATCH`, `DELETE`; szolgáltatás és függőséginjektálás (`AddSingleton`, elsődleges konstruktor); a kérés törzse; `CreatedAtAction` és a `Location` fejléc; validáció attribútumokkal; ProblemDetails; `IActionResult`, `NoContent()`; több szűrőfeltétel a query stringben; `ValidationProblem()` |
| **Előfeltétel** | 01. fejezet; C#: `DateOnly` (dátum időpont nélkül), LINQ (`Where`, `OrderBy`), attribútum |
| **Emlékeztető** | [HTTP-metódusok](https://developer.mozilla.org/docs/Web/HTTP/Reference/Methods), [a `Location` fejléc](https://developer.mozilla.org/docs/Web/HTTP/Reference/Headers/Location), [a `fetch` használata](https://developer.mozilla.org/docs/Web/API/Fetch_API/Using_Fetch) (MDN) |
| **Becsült idő** | 2 hét (kb. 8 óra) |
| **Mintakód** | [`samples/CH02`](samples/CH02): a `ConcertsApi` a fejezet végén |

Egy webalkalmazás adataival négy dolgot lehet csinálni: létrehozni (create), lekérdezni (read), módosítani (update) és törölni (delete). Ez a **CRUD**, és a REST API-k legtöbb végpontja ezek valamelyike. Ebben a fejezetben egy koncertnaptár API-ját írod meg mind a négy művelettel. Az adatok még a memóriában vannak: a szerver újraindításakor visszaáll az eredeti állapot. A végpontok szerkezete viszont már pontosan olyan, mint az adatbázisos változaté lesz a 03. fejezetben.

**Olvasnivaló a fejezethez:** [Tutorial: Create a controller-based web API](https://learn.microsoft.com/aspnet/core/tutorials/first-web-api?view=aspnetcore-10.0), [Model validation](https://learn.microsoft.com/aspnet/core/mvc/models/validation?view=aspnetcore-10.0) és [Handle errors in ASP.NET Core APIs](https://learn.microsoft.com/aspnet/core/fundamentals/error-handling-api?view=aspnetcore-10.0) (Microsoft Learn, angolul).

A fejezet végpontjai egy helyen:

| Metódus | Útvonal | Mit csinál? | Siker | Hiba | Feladat |
|---|---|---|---|---|---|
| `GET` | `/api/concerts` | az összes koncert | 200 | | 2.1 |
| `GET` | `/api/concerts/{id}` | egy koncert | 200 | 404 | 2.1 |
| `POST` | `/api/concerts` | új koncert | 201 | 400 | 2.2, 2.3 |
| `PUT` | `/api/concerts/{id}` | egy koncert összes adatának módosítása | 204 | 400, 404 | 2.4 |
| `DELETE` | `/api/concerts/{id}` | egy koncert törlése | 204 | 404 | 2.4 |
| `PATCH` | `/api/concerts/{id}/sold-out` | a koncert megjelölése teltházasnak | 204 | 404 | 2.5 |
| `GET` | `/api/concerts?venue=…&from=…&to=…&available=…` | szűrés | 200 | 400 | 2.6 |

---

## 2.1 Koncertnaptár

**Cél:** új projekt: `ConcertsApi`. A koncerteket egy tároló osztály tartja a memóriában, a controller lekérdezi az összeset vagy egyet közülük.

**Végpontok:**

| Metódus | Útvonal | Mit csinál? | Siker | Hiba |
|---|---|---|---|---|
| `GET` | `/api/concerts` | az összes koncert, dátum szerint sorban | 200 | |
| `GET` | `/api/concerts/{id}` | a megadott azonosítójú koncert | 200 | 404 |

**Kérés:**

```http
GET {{ConcertsApi_HostAddress}}/api/concerts/3
Accept: application/json
```

**Válasz:**

```text
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8

{
  "id": 3,
  "performer": "Szélmalom Kvartett",
  "venue": "Ifjúsági Ház",
  "date": "2027-01-16",
  "ticketPrice": 3500,
  "isSoldOut": false
}
```

> **Új elem: szolgáltatás és függőséginjektálás**
>
> Az 1.3 feladatban a lista a controller statikus mezője volt. Ennél jobb, ha az adatokat egy külön osztály, egy **szolgáltatás** (service) kezeli, és a controller csak használja. A szolgáltatást a `Program.cs`-ben kell regisztrálni:
>
> ```csharp
> builder.Services.AddSingleton<ConcertStore>();
> ```
>
> Az `AddSingleton` azt jelenti, hogy az alkalmazás teljes futása alatt **egyetlen** `ConcertStore` példány lesz. A controller a konstruktorában kéri el, és az ASP.NET Core adja oda neki: ez a **függőséginjektálás** (dependency injection, DI).
>
> ```csharp
> public class ConcertsController(ConcertStore store) : ControllerBase
> ```
>
> Az osztálynév utáni zárójel az **elsődleges konstruktor** (primary constructor): a `store` paraméter az osztály minden metódusában elérhető. A 03. fejezetben ugyanígy kapja meg a controller az adatbázis-kapcsolatot.

**Működés:**

1. Új projekt: `ConcertsApi`, a beállítások az 1.1 feladat szerint. Töröld a sablon `WeatherForecast.cs` és `WeatherForecastController.cs` fájlját, és a `.http` fájlból a hozzájuk tartozó kérést.
2. `Models` mappa, benne a `Concert` osztály: `Id` (egész), `Performer`, `Venue` (szövegek, kezdőértékük `""`), `Date` (`DateOnly`), `TicketPrice` (egész, forintban), `IsSoldOut` (logikai).
3. `Services` mappa, benne a `ConcertStore` osztály. Ezt másold be:

```csharp
public class ConcertStore
{
    private int lastId = 6;

    public List<Concert> Concerts { get; } =
    [
        new Concert { Id = 1, Performer = "Délibáb Expressz",
            Venue = "Rockkert", Date = new DateOnly(2026, 12, 12),
            TicketPrice = 6900 },
        new Concert { Id = 2, Performer = "Vasvirág",
            Venue = "Városi Sportcsarnok", Date = new DateOnly(2026, 12, 19),
            TicketPrice = 9900, IsSoldOut = true },
        new Concert { Id = 3, Performer = "Szélmalom Kvartett",
            Venue = "Ifjúsági Ház", Date = new DateOnly(2027, 1, 16),
            TicketPrice = 3500 },
        new Concert { Id = 4, Performer = "Neonlepke",
            Venue = "Rockkert", Date = new DateOnly(2027, 2, 6),
            TicketPrice = 5900 },
        new Concert { Id = 5, Performer = "Kósa Dóra és a Hajnal",
            Venue = "Ifjúsági Ház", Date = new DateOnly(2027, 3, 13),
            TicketPrice = 4500, IsSoldOut = true },
        new Concert { Id = 6, Performer = "Bakony Brass Band",
            Venue = "Szabadtéri Színpad", Date = new DateOnly(2027, 5, 22),
            TicketPrice = 0 },
    ];

    // Az új koncert azonosítója: eggyel nagyobb az eddigi legnagyobbnál.
    public int NextId()
    {
        lastId++;
        return lastId;
    }
}
```

4. Regisztráld a tárolót a `Program.cs`-ben (`AddSingleton`, az `AddControllers` sor után).
5. `ConcertsController` a dobozban látható konstruktorral. A lista végpontja `store.Concerts`-ből dolgozik, és dátum szerint rendezve adja vissza a koncerteket (`OrderBy`, majd `ToList`). Az egy koncertet visszaadó végpont az 1.4 feladat mintáját követi, `{id:int}` útvonallal.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `GET /api/concerts` | `200 OK`, hat koncert, a decemberiekkel kezdve; a dátum `"2026-12-12"` alakú |
| `GET /api/concerts/3` | `200 OK`, a Szélmalom Kvartett koncertje |
| `GET /api/concerts/1` és `/api/concerts/6` | `200 OK`, az első és az utolsó koncert |
| `GET /api/concerts/99` | `404 Not Found` |

---

## 2.2 Új koncert felvétele

**Cél:** a kliens a kérés törzsében JSON-ként küldi el az új koncert adatait. A szerver azonosítót ad neki, eltárolja, és visszaküldi.

**Végpontok:**

| Metódus | Útvonal | Mit csinál? | Siker |
|---|---|---|---|
| `POST` | `/api/concerts` | felveszi a törzsben küldött koncertet | 201 |

**Kérés:**

```http
POST {{ConcertsApi_HostAddress}}/api/concerts
Content-Type: application/json

{
  "performer": "Hétfői Hangulat",
  "venue": "Rockkert",
  "date": "2027-04-10",
  "ticketPrice": 4900
}
```

**Válasz:**

```text
HTTP/1.1 201 Created
Content-Type: application/json; charset=utf-8
Location: http://localhost:5053/api/concerts/7       ← nálad más port lesz

{
  "id": 7,
  "performer": "Hétfői Hangulat",
  "venue": "Rockkert",
  "date": "2027-04-10",
  "ticketPrice": 4900,
  "isSoldOut": false
}
```

> **Új elem: a kérés törzse és a `201 Created`**
>
> A `POST` kérés törzsében érkező JSON-ból az ASP.NET Core objektumot készít (deszerializál), és átadja az actionnek. Az `[ApiController]` miatt az összetett típusú paraméter automatikusan a törzsből kapja az értékét. A `Content-Type: application/json` fejléc kötelező: nélküle a válasz `415 Unsupported Media Type`.
>
> ```csharp
> [HttpPost]
> public ActionResult<Concert> CreateConcert(Concert concert)
> {
>     concert.Id = store.NextId();
>     store.Concerts.Add(concert);
>     return CreatedAtAction(nameof(GetConcert), new { id = concert.Id },
>         concert);
> }
> ```
>
> A `CreatedAtAction` `201 Created` választ ad. A `Location` fejlécbe az új elem címe kerül, amelyet a `GetConcert` action útvonalából és az `id` értékéből rak össze; a törzsbe maga az új elem. A kliens így megtudja, milyen azonosítót kapott az új koncert.

**Működés:**

1. Írd meg a `CreateConcert` actiont a doboz alapján. A kliens által küldött `id` nem számít: mindig a szerver ad azonosítót.
2. A `Program.cs`-ben a controllerek regisztrálása után add hozzá ezt a sort, hogy a `Location` fejlécben kisbetűs legyen az útvonal (`/api/concerts/7`, nem `/api/Concerts/7`):

```csharp
builder.Services.AddRouting(options => options.LowercaseUrls = true);
```

3. Küldd el a kérést, utána kérdezd le a listát és az új koncertet is.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Elküldöd a fenti kérést | `201 Created`, `Location: …/api/concerts/7`, a törzsben `"id": 7` és `"isSoldOut": false` |
| Utána `GET /api/concerts/7` | `200 OK`, az új koncert |
| Még egy `POST` | `"id": 8`: minden új koncert új azonosítót kap |
| `POST` `"id": 2`-vel a törzsben | `201 Created`, de az `id` a következő szabad szám, nem 2 |
| `POST` a `Content-Type` sor nélkül | `415 Unsupported Media Type` |
| `POST` hibás JSON-nel (például hiányzik a záró `}`) | `400 Bad Request`, az `errors` objektumban a `$` kulcsnál a hiba helye |
| Újraindítod a szervert, és lekérdezed a listát | megint csak hat koncert van: a memória a szerverrel együtt törlődik |

---

## 2.3 Érvényes adatok

**Cél:** az API csak értelmes adatot fogad el: az előadó és a helyszín kötelező, legfeljebb 60 karakter, a jegyár 0 és 50 000 Ft között lehet. Hibás adatra `400 Bad Request` a válasz, magyar nyelvű hibaüzenetekkel.

**Kérés:**

```http
POST {{ConcertsApi_HostAddress}}/api/concerts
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
Content-Type: application/problem+json; charset=utf-8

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
  "traceId": "00-786f488b029d62f075936273e4b2ba3c-d2085e349d559b6d-00"   ← nálad más lesz
}
```

> **Új elem: validáció attribútumokkal**
>
> A szabályokat a modell tulajdonságaira írt **validációs attribútumok** írják le (`System.ComponentModel.DataAnnotations` névtér):
>
> ```csharp
> [Required(ErrorMessage = "Az előadó megadása kötelező.")]
> [StringLength(60, ErrorMessage = "Az előadó neve legfeljebb 60 karakter.")]
> public string Performer { get; set; } = "";
>
> [Range(0, 50000, ErrorMessage = "A jegyár 0 és 50 000 Ft között lehet.")]
> public int TicketPrice { get; set; }
> ```
>
> Az `[ApiController]` még az action előtt ellenőrzi őket, és ha valamelyik nem teljesül, az action le sem fut: a válasz automatikusan `400 Bad Request`. A `[Required]` a hiányzó, a `null` és az üres szöveget is elutasítja.

A hibás kérésre adott válasz egy szabványos hibaleírás, a **ProblemDetails** ([RFC 9457](https://www.rfc-editor.org/info/rfc9457/)): a `title` és a `status` mindig benne van, validációs hibánál az `errors` objektum is. Az `errors` kulcsai a C#-tulajdonságok nevei (`Performer`), az értéke tulajdonságonként a hibaüzenetek listája. A frontend ebből tudja kiírni a hibát az űrlap megfelelő mezője mellé.

**Működés:**

1. Írd fel az attribútumokat a `Concert` osztály `Performer`, `Venue` és `TicketPrice` tulajdonságára. A `Venue` szabályai és üzenetei az előadóéval azonosak, csak a „helyszín” szóval.
2. Küldd el a fenti kérést, majd az Ellenőrizd táblázat kéréseit. Az action kódjához nem kell hozzányúlnod.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A fenti kérés (üres előadó, 60 000 Ft) | `400`, két hiba: `Performer` és `TicketPrice` |
| A `performer` mező kimarad a törzsből | `400`, `"Az előadó megadása kötelező."` |
| A helyszín 61 karakter hosszú | `400`, `"A helyszín neve legfeljebb 60 karakter."` |
| `"ticketPrice": 0` és `"ticketPrice": 50000` (határértékek) | `201 Created` mindkettőre |
| `"ticketPrice": -1` | `400`, a `TicketPrice` hibája |
| `"date": "2027-13-10"` (nincs 13. hónap) | `400`, az `errors`-ban a `$.date` kulcsnál: `The JSON value could not be converted to System.DateOnly.` |

> **Figyeld meg:** ha a `date` mező kimarad, a koncert `"0001-01-01"` dátummal jön létre. Az értéktípus (`int`, `DateOnly`, `bool`) hiányzó értéke nem `null`, hanem az alapértéke, ezért a `[Required]` nem veszi észre a hiányát. A megoldás a bemenetre külön osztály, amelyben a dátum `DateOnly?` és `[Required]`: ez a 3.5 feladatban jön.

---

## 2.4 Módosítás és törlés

**Cél:** egy koncert összes adatát lecseréled (`PUT`), vagy törlöd a koncertet (`DELETE`). Sikeres művelet után a válasznak nincs törzse.

**Végpontok:**

| Metódus | Útvonal | Mit csinál? | Siker | Hiba |
|---|---|---|---|---|
| `PUT` | `/api/concerts/{id}` | a koncert összes adatát lecseréli a törzsben küldöttre | 204 | 400, 404 |
| `DELETE` | `/api/concerts/{id}` | törli a koncertet | 204 | 404 |

**Kérés:**

```http
PUT {{ConcertsApi_HostAddress}}/api/concerts/3
Content-Type: application/json

{
  "id": 3,
  "performer": "Szélmalom Kvartett",
  "venue": "Ifjúsági Ház",
  "date": "2027-01-23",
  "ticketPrice": 3900,
  "isSoldOut": false
}
```

**Válasz:**

```text
HTTP/1.1 204 No Content
```

> **Új elem: `IActionResult` és `NoContent()`**
>
> Ha az action sikeres esetben sem ad vissza adatot, a visszatérési típusa `IActionResult`. A `NoContent()` a `204 No Content` választ adja: „rendben, nincs mit visszaküldeni”.
>
> ```csharp
> [HttpPut("{id:int}")]
> public IActionResult UpdateConcert(int id, Concert concert)
> {
>     if (id != concert.Id)
>     {
>         return BadRequest();
>     }
>     Concert? existing = store.Concerts.FirstOrDefault(c => c.Id == id);
>     if (existing is null)
>     {
>         return NotFound();
>     }
>     existing.Performer = concert.Performer;
>     …                                        // a többi tulajdonság is
>     return NoContent();
> }
> ```
>
> Az `id` az útvonalból, a `concert` a törzsből érkezik. Ha a kettő nem egyezik, a kérés ellentmondásos: `400 Bad Request`.

**Működés:**

1. Írd meg az `UpdateConcert` actiont a doboz alapján: a meglévő koncert minden tulajdonságát (az `Id` kivételével) írd felül a törzsben kapott értékkel.
2. Írd meg a `DeleteConcert` actiont: `[HttpDelete("{id:int}")]`, ha nincs ilyen koncert, 404, különben töröld a listából (`Remove`), és adj `NoContent()`-et.
3. Minden módosítás után kérdezd le a koncertet, hogy lásd az eredményt.

> **`PUT` vagy `PATCH`?** A `PUT` a teljes erőforrást lecseréli: amit nem küldesz el, az az alapértékére áll (próbáld ki: hagyd ki a törzsből a `ticketPrice`-t). Ha csak egy-két adatot módosítanál, arra a `PATCH` való (2.5 feladat).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A fenti `PUT`, utána `GET /api/concerts/3` | `204`, majd a koncert dátuma `"2027-01-23"`, jegyára `3900` |
| `PUT /api/concerts/3`, a törzsben `"id": 4` | `400 Bad Request` (`"title": "Bad Request"`, `errors` nélkül) |
| `PUT /api/concerts/99`, a törzsben `"id": 99` | `404 Not Found` |
| `PUT /api/concerts/3` üres előadóval és −1 Ft jegyárral | `400`, a 2.3 feladat validációs hibái: az action le sem fut |
| `DELETE /api/concerts/6`, utána `GET /api/concerts/6` | `204`, majd `404` |
| Még egyszer `DELETE /api/concerts/6` | `404 Not Found`: már nincs mit törölni |

---

## 2.5 Telt ház

**Cél:** egyetlen kéréssel teltházasnak jelölhetsz egy koncertet, a többi adatának elküldése nélkül.

**Végpontok:**

| Metódus | Útvonal | Mit csinál? | Siker | Hiba |
|---|---|---|---|---|
| `PATCH` | `/api/concerts/{id}/sold-out` | az `isSoldOut` értéke `true` lesz | 204 | 404 |

**Kérés:**

```http
PATCH {{ConcertsApi_HostAddress}}/api/concerts/1/sold-out
```

**Válasz:**

```text
HTTP/1.1 204 No Content
```

> **Új elem: részleges módosítás**
>
> A `PATCH` metódus az erőforrás egy részét módosítja. Ennek a végpontnak nincs törzse: az útvonal (`/sold-out`) mondja meg, mi változik. Az útvonalsablonban a paraméter után szöveg is állhat:
>
> ```csharp
> [HttpPatch("{id:int}/sold-out")]
> public IActionResult MarkSoldOut(int id)
> ```

**Működés:**

1. Írd meg a `MarkSoldOut` actiont: ha nincs ilyen koncert, 404, különben az `IsSoldOut` legyen `true`, és a válasz `NoContent()`.
2. Nézd meg az Endpoints Explorerben az összes végpontot: most már mind az öt metódus szerepel.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `PATCH /api/concerts/1/sold-out`, utána `GET /api/concerts/1` | `204`, majd `"isSoldOut": true` |
| Még egyszer `PATCH /api/concerts/1/sold-out` | ismét `204`: a már teltházas koncert teltházas marad, ez nem hiba |
| `PATCH /api/concerts/99/sold-out` | `404 Not Found` |
| `GET /api/concerts/1/sold-out` | `405 Method Not Allowed`: ez az útvonal csak `PATCH`-re válaszol |

**Továbbfejlesztési lehetőségek:**

- Ha visszaküldenek jegyeket, a telt ház megszűnhet: írj egy `DELETE /api/concerts/{id}/sold-out` végpontot, amely az `IsSoldOut`-ot `false`-ra állítja.

---

## 2.6 Keresés a koncertek között

**Cél:** a lista szűrhető helyszínre (szövegrészlet, kis- és nagybetűtől függetlenül), dátumtartományra, és arra, hogy van-e még jegy. A feltételek tetszőlegesen kombinálhatók, az eredmény mindig dátum szerint rendezett.

**Végpontok:**

| Metódus | Útvonal | Mit csinál? | Siker | Hiba |
|---|---|---|---|---|
| `GET` | `/api/concerts?venue=…&from=…&to=…&available=…` | a feltételeknek megfelelő koncertek | 200 | 400 |

A paraméterek mind elhagyhatók: `venue` szövegrészlet a helyszín nevéből; `from` és `to` dátum `ÉÉÉÉ-HH-NN` alakban, a határnapok is beleszámítanak; `available=true` esetén csak azok a koncertek, amelyekre van még jegy. Ha a `from` későbbi a `to`-nál, a válasz 400.

**Kérés:**

```http
GET {{ConcertsApi_HostAddress}}/api/concerts?venue=rockkert&from=2027-01-01
Accept: application/json
```

**Válasz:**

```text
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8

[
  {
    "id": 4,
    "performer": "Neonlepke",
    "venue": "Rockkert",
    "date": "2027-02-06",
    "ticketPrice": 5900,
    "isSoldOut": false
  }
]
```

**Kérés:**

```http
GET {{ConcertsApi_HostAddress}}/api/concerts?from=2027-03-01&to=2027-01-01
Accept: application/json
```

**Válasz:**

```text
HTTP/1.1 400 Bad Request
Content-Type: application/problem+json; charset=utf-8

{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "from": [
      "A kezdő dátum nem lehet későbbi a záró dátumnál."
    ]
  },
  "traceId": "00-7a3f73c85d6ac42207a879cd1a532284-d2ac5883d2edae7e-00"   ← nálad más lesz
}
```

> **Új elem: feltételek egymás után, és saját validációs hiba**
>
> A szűrőket egymás után, feltételesen fűzd a lekérdezéshez. Az `IEnumerable<Concert>` típusú változó minden lépésben egy újabb `Where`-t kap:
>
> ```csharp
> IEnumerable<Concert> result = store.Concerts;
> if (venue is not null)
> {
>     result = result.Where(c => c.Venue.Contains(venue,
>         StringComparison.OrdinalIgnoreCase));
> }
> …
> return result.OrderBy(c => c.Date).ToList();
> ```
>
> Az `OrdinalIgnoreCase` betűről betűre hasonlít össze, csak a kis- és nagybetű különbségét nézi el. A nyelvi párja (`CurrentCultureIgnoreCase`) magyar beállításnál a kettős betűket egynek veszi, ezért a `kős` keresésre nem találná meg a „kőszívű” szót.
>
> Ha a hibát nem attribútum, hanem a saját kódod veszi észre, ugyanolyan formájú választ adhatsz, mint az automatikus validáció:
>
> ```csharp
> ModelState.AddModelError("from",
>     "A kezdő dátum nem lehet későbbi a záró dátumnál.");
> return ValidationProblem(ModelState);
> ```
>
> Így a kliens minden 400-as hibát ugyanúgy dolgozhat fel.

**Működés:**

1. Bővítsd a lista actiont: `GetConcerts(string? venue, DateOnly? from, DateOnly? to, bool available = false)`. A visszatérési típusa `ActionResult<List<Concert>>` legyen.
2. Elsőként ellenőrizd a dátumokat (ha mindkettő meg van adva), utána jöjjenek a szűrők, a végén a rendezés.
3. Írd meg a kéréseket az Ellenőrizd táblázat alapján. A `.http` fájlban az ékezetes paramétert is beírhatod (`?venue=ház`), a Visual Studio elküldéskor átalakítja.

**Ellenőrizd:**

Mindegyik kérés frissen indított szerverre menjen, hogy a hat eredeti koncert legyen a listában.

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `?venue=rockkert` | az 1-es és a 4-es koncert |
| `?venue=HÁZ` | a 3-as és az 5-ös (Ifjúsági Ház): a kis- és nagybetű nem számít |
| `?venue=Opera` | `200 OK`, üres tömb |
| `?from=2027-01-01&to=2027-03-31` | a 3-as, a 4-es és az 5-ös |
| `?from=2027-01-16&to=2027-02-06` (a határnapokon van koncert) | a 3-as és a 4-es: a határnapok beleszámítanak |
| `?available=true` | az 1-es, a 3-as, a 4-es és a 6-os: a 2-es és az 5-ös teltházas |
| `?venue=ház&available=true` | csak a 3-as |
| `?from=2027-03-01&to=2027-01-01` | `400`, a `from` kulcsnál a saját hibaüzeneted |
| `?from=2027-02-30` | `400`, `The value '2027-02-30' is not valid.` |

---

## 2.7 Futóverseny-nevezések

**Cél:** egy városi futóverseny nevezéseit kezelő API, mind az öt művelettel. A fejezet záró feladata: új elem nincs benne, a leírás alapján egyedül oldd meg.

Új projekt: `RaceApi`. A nevezés (`Registration`) adatai: `Id`, `Name` (a futó neve), `BirthYear` (születési év), `Distance` (táv kilométerben), `IsPaid` (befizette-e a nevezési díjat).

**Végpontok:**

| Metódus | Útvonal | Mit csinál? | Siker | Hiba |
|---|---|---|---|---|
| `GET` | `/api/registrations?distance=…&paid=…` | a nevezések név szerinti sorrendben, elhagyható szűrőkkel | 200 | |
| `GET` | `/api/registrations/{id}` | egy nevezés | 200 | 404 |
| `POST` | `/api/registrations` | új nevezés; az `isPaid` mindig `false` lesz, akármit küld a kliens | 201 | 400 |
| `PUT` | `/api/registrations/{id}` | a nevezés összes adatának módosítása | 204 | 400, 404 |
| `PATCH` | `/api/registrations/{id}/paid` | a nevezési díj befizetésének rögzítése | 204 | 404 |
| `DELETE` | `/api/registrations/{id}` | a nevezés törlése | 204 | 404 |

A szabályok: a név kötelező, legfeljebb 60 karakter; a születési év 1930 és 2018 között lehet; a táv 5, 10 vagy 21 km. Erre a `[Range]` nem jó, mert a 6 km-t is elfogadná: használd az `[AllowedValues(5, 10, 21)]` attribútumot. A hibaüzenetek magyarok.

A kezdő adatok (a tároló a 2.1 feladat mintájára készüljön):

| Id | Name | BirthYear | Distance | IsPaid |
|---|---|---|---|---|
| 1 | Szabó Lili | 2001 | 10 | igen |
| 2 | Kovács Bence | 1987 | 21 | igen |
| 3 | Tóth Ádám | 2009 | 5 | nem |
| 4 | Varga Eszter | 1964 | 10 | nem |
| 5 | Nagy Gergő | 1995 | 21 | igen |

**Kérés:**

```http
POST {{RaceApi_HostAddress}}/api/registrations
Content-Type: application/json

{
  "name": "Fehér Panna",
  "birthYear": 2003,
  "distance": 5,
  "isPaid": true
}
```

**Válasz:**

```text
HTTP/1.1 201 Created
Content-Type: application/json; charset=utf-8
Location: http://localhost:5276/api/registrations/6     ← nálad más port lesz

{
  "id": 6,
  "name": "Fehér Panna",
  "birthYear": 2003,
  "distance": 5,
  "isPaid": false
}
```

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `GET /api/registrations` | öt nevezés, Kovács Bence az első, Varga Eszter az utolsó |
| `?distance=10` | Szabó Lili és Varga Eszter |
| `?paid=false` | Tóth Ádám és Varga Eszter |
| `?distance=21&paid=true` | Kovács Bence és Nagy Gergő |
| `?distance=42` | üres tömb |
| `GET /api/registrations/9` | `404` |
| A fenti `POST` | `201`, `"id": 6`, `"isPaid": false` |
| `POST` üres névvel, 2020-as születési évvel és 42 km-es távval | `400`, három hiba: `Name`, `BirthYear`, `Distance` |
| `POST` 1930-as születési évvel (határérték) | `201` |
| `PATCH /api/registrations/3/paid`, utána `GET /api/registrations/3` | `204`, majd `"isPaid": true` |
| `PUT /api/registrations/4`, a törzsben `"id": 5` | `400` |
| `DELETE /api/registrations/2` kétszer egymás után | előbb `204`, aztán `404` |

**Továbbfejlesztési lehetőségek:**

- Legyen egy `GET /api/registrations/count` végpont, amely távonként megadja a nevezések számát (`{ "5": 1, "10": 2, "21": 2 }`). Tipp: `GroupBy` és `ToDictionary`.
- Ugyanazzal a névvel és születési évvel ne lehessen kétszer nevezni ugyanarra a távra: ilyenkor a válasz legyen `ValidationProblem` a `Name` kulcsnál.

---

## Mit ad vissza?

A `ConcertsApi` (2.1–2.6) frissen indított szerverének ezeket a kéréseket küldöd, **ebben a sorrendben**. Írd le mindegyikre a státuszkódot, a lista végpontoknál a visszakapott koncertek azonosítóit is. Utána próbáld ki.

```http
1: DELETE /api/concerts/2
2: GET /api/concerts/2
3: POST /api/concerts          (törzs: lent)
4: PATCH /api/concerts/7/sold-out
5: GET /api/concerts?available=true
6: PUT /api/concerts/7         (ugyanaz a törzs, de "id": 7,
                                "isSoldOut": true, "ticketPrice": 60000)
7: DELETE /api/concerts/2
8: GET /api/concerts?venue=rockkert
```

A 3. kérés törzse:

```json
{
  "performer": "Új Hullám",
  "venue": "Rockkert",
  "date": "2027-06-05",
  "ticketPrice": 5500
}
```

Milyen `Location` fejlécet kapsz a 3. kérésre? Miért nem 2-es azonosítót kap az új koncert, holott a 2-es hely felszabadult?

## Gyakorló feladatok

Mindegyik önálló projekt, memóriában tárolt adatokkal és legalább öt kezdő elemmel. Mindegyikhez írj kéréseket a `.http` fájlba, a hibás esetekre is.

1. **Bevásárlólista.** Tétel: név, mennyiség (1–99), megvan-e. Teljes CRUD, és `PATCH /api/items/{id}/bought`. A lista elején legyenek a még meg nem vett tételek.
2. **Filmtár.** Film: cím, rendező, megjelenés éve (1900-tól az idei évig), hossz percben, értékelés (1–10). Teljes CRUD, szűrés évtartományra és minimális értékelésre. Az idei év nem írható a `[Range]`-be (`CS0182`: attribútumban csak állandó érték állhat), ezért a felső határt az actionben ellenőrizd (2.6), a `POST`-ban és a `PUT`-ban is.
3. **Diákigazolványok.** Igazolvány: szám (pontosan 8 számjegy, `string`, hogy a kezdő nulla megmaradjon: `[RegularExpression("[0-9]{8}")]`), név, osztály, lejárati dátum, érvényes-e. `PATCH /api/cards/{id}/revoke` érvényteleníti. Lekérdezés: `?expiresBefore=2027-01-01`.
4. **Kölcsönzött eszközök.** Eszköz: megnevezés, kategória (laptop, kamera, mikrofon: `[AllowedValues]`), ki vitte el (elhagyható), kölcsönzés dátuma. `PATCH /api/devices/{id}/return` visszaveszi az eszközt (a kölcsönző és a dátum `null` lesz).
5. **Szavazás.** Lehetőségek névvel és szavazatszámmal. `POST /api/options/{id}/votes` eggyel növeli a szavazatot (`204`), `GET /api/options/winner` a legtöbb szavazatot kapottat adja vissza. Döntetlen esetén az összes győztest.
6. **Recepttár.** Recept: név, elkészítési idő percben, adag, vegetáriánus-e, hozzávalók listája (`List<string>`). Keresés hozzávalóra: `?ingredient=tojás` azokat adja, amelyek hozzávalói között szerepel.

> **Vizsgaszemmel.** A REST API-k legtöbb végpontja e fejezet öt műveletének valamelyike, és a helyszíni feladat leírása jellemzően a státuszkódokat is megadja: `201` és `Location` az új elemre, `204` a módosításra és a törlésre, `404` a nem létező azonosítóra, `400` a hibás adatra. Ezeket érdemes pontosan betartani, mert a kliens (és aki a megoldást ellenőrzi) ezekből tudja, mi történt. A vizsgaremekben a validáció és az egységes hibaformátum (ProblemDetails) a kódminőséget is mutatja.

---

# 03 – Adatbázis: database-first

| | |
|---|---|
| **Témakör** | SQL Server LocalDB; adatbázis létrehozása szkriptből; az Entity Framework Core (ORM); NuGet-csomag telepítése; kapcsolati szöveg (`appsettings.json`); `Scaffold-DbContext`; `DbContext`, `DbSet`, entitás; `AddDbContext`; aszinkron műveletek (`async`, `await`, `ToListAsync`, `FindAsync`, `SaveChangesAsync`); DTO; az adatbázis változása (`-Force`) |
| **Előfeltétel** | 02. fejezet; SQL: `CREATE TABLE`, `INSERT`, `SELECT`; JavaScript: `async` és `await` |
| **Emlékeztető** | [`async` és `await` a JavaScriptben](https://developer.mozilla.org/docs/Learn_web_development/Extensions/Async_JS/Promises), [SQL Server-adattípusok](https://learn.microsoft.com/sql/t-sql/data-types/data-types-transact-sql) |
| **Becsült idő** | 2 hét (kb. 8 óra) |
| **Mintakód** | [`samples/CH03`](samples/CH03): a `LibraryApi` a 3.6 után |

Eddig az adatok a memóriában voltak, és a szerver újraindításával elvesztek. Most egy valódi adatbázisba kerülnek. A C#-kód nem SQL-utasításokat küld, hanem egy **ORM** (object-relational mapper) végzi a fordítást: az **Entity Framework Core** (EF Core) a táblákat osztályokra, a sorokat objektumokra képezi le, a LINQ-lekérdezésekből pedig SQL-t készít. A vizsgán kész adatbázis-szkriptet kapsz, ezért abból indulunk ki: előbb létrehozzuk az adatbázist, aztán az EF Core legenerálja hozzá az osztályokat. Ez a **database-first** megközelítés. A fordítottja, amikor a kódból készül az adatbázis, a 06. fejezetben jön.

**Olvasnivaló a fejezethez:** [Entity Framework Core](https://learn.microsoft.com/ef/core/), [Scaffolding (Reverse Engineering)](https://learn.microsoft.com/ef/core/managing-schemas/scaffolding/) és [Asynchronous programming](https://learn.microsoft.com/dotnet/csharp/asynchronous-programming/) (Microsoft Learn, angolul).

---

## 3.1 Az iskolai könyvtár adatbázisa

**Cél:** a gépeden futó SQL Serveren létrehozod a `SchoolLibrary` adatbázist a mellékelt szkriptből, és lekérdezed a tartalmát.

> **Új elem: LocalDB**
>
> A **LocalDB** az SQL Server egyszerűsített, fejlesztői változata: a Visual Studióval együtt települ, és csak akkor fut, amikor egy program kapcsolódik hozzá. A neve: `(localdb)\MSSQLLocalDB`. A Visual Studióban a *View → SQL Server Object Explorer* ablakban látod: az *SQL Server* csomópont alatt kibontva az adatbázisai és a tábláik.

**Működés:**

1. Töltsd le a jegyzet `data` mappájából a [`school-library.sql`](data/school-library.sql) szkriptet. Nézd meg: létrehozza az adatbázist, benne a `Books` táblát, és feltölti 40 könyvvel.
2. A Visual Studióban: *File → Open → File*, nyisd meg a szkriptet. A szerkesztő fölötti eszköztáron kattints a *Connect* gombra, és válaszd a `(localdb)\MSSQLLocalDB` szervert.
3. Futtasd a szkriptet: *Execute* (Ctrl + Shift + E). Az üzenetek között a végén ezt kell látnod: `(40 rows affected)`.
4. Az *SQL Server Object Explorerben* frissítsd a listát: megjelenik a `SchoolLibrary` adatbázis. A `Books` táblán jobb kattintás, *View Data*: ott a 40 könyv.

A `Books` tábla oszlopai:

| Oszlop | Típus | Jelentés |
|---|---|---|
| `Id` | `INT IDENTITY` | elsődleges kulcs, az adatbázis adja |
| `Title` | `NVARCHAR(100)` | cím |
| `Author` | `NVARCHAR(60)` | szerző |
| `PublishedYear` | `INT` | az első kiadás éve |
| `Genre` | `NVARCHAR(30)` | műfaj |
| `Pages` | `INT` | oldalszám |
| `Copies` | `INT` | hány példánya van a könyvtárnak |
| `IsCompulsory` | `BIT` | kötelező olvasmány-e |

**Ellenőrizd:**

Nyiss egy új lekérdezést az adatbázison (jobb kattintás a `SchoolLibrary`-n, *New Query*), és futtasd le ezeket:

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `SELECT COUNT(*) FROM Books;` | `40` |
| `SELECT COUNT(*) FROM Books WHERE IsCompulsory = 1;` | `18` |
| `SELECT MIN(PublishedYear), MAX(PublishedYear) FROM Books;` | `1597` és `2018` |
| `SELECT Title FROM Books WHERE Pages = (SELECT MAX(Pages) FROM Books);` | `Dűne` |
| Még egyszer lefuttatod a teljes szkriptet | ugyanez az állapot: a szkript előbb törli a meglévő adatbázist, így bármikor visszaállíthatod vele a kiinduló adatokat |

---

## 3.2 Az osztályok legenerálása

**Cél:** új projekt: `LibraryApi`. Telepíted az EF Core csomagjait, megadod az adatbázis elérését, és az EF Core legenerálja a `Book` entitásosztályt és az adatbázis-kapcsolatot képviselő `ApplicationDbContext` osztályt.

> **Új elem: NuGet-csomag**
>
> A **NuGet** a .NET csomagkezelője: kész könyvtárakat (csomagokat, packages) tölt le és ad a projekthez, ahogy a JavaScriptben az `npm`. A Visual Studióban: jobb kattintás a projekten, *Manage NuGet Packages*, *Browse* fül. Erre a két csomagra lesz szükség:
>
> - `Microsoft.EntityFrameworkCore.SqlServer`: az EF Core és az SQL Serverhez való szolgáltató (provider);
> - `Microsoft.EntityFrameworkCore.Tools`: a generáláshoz és a migrációhoz szükséges parancsok.
>
> A csomag verziója a projektével egyezzen: a .NET 10-es projekthez a *Version* listában a **legfelső `10.0.`-val kezdődő** verziót válaszd, akkor is, ha a lista alapértéke (*Latest stable*) újabb. A jegyzet készítésekor ez a **10.0.16** volt, de ez csak példa: a Microsoft rendszeresen ad ki javított változatot, ezért a te listádban már újabb is lehet. Régebbi 10.0.x-et se válassz: a korábbi kiadásokban később ismert biztonsági hibát találhatnak, és ilyenkor a telepítés `NU1903` figyelmeztetést ad (A.3). A jegyzet további részeiben a **10.0.x** mindig ezt a legfrissebb 10.0-s verziót jelenti.

**Képernyőkép:** a csomag verziója a NuGet-ablakban.

<p class="figure"><img class="shot" src="img/shot_vs_nuget_versions.png" alt="NuGet csomagkezelő: a Version lenyíló listában Latest stable 11.0.0, 11.0.0, 10.0.15 és régebbiek" width="360"></p>

① *Version*\
② *Latest stable 11.0.0*: a .NET 11-hez való, .NET 10-es projektben a telepítés `NU1202` hibával leáll (A.3)\
③ a legfrissebb 10.0.x (a képernyőkép készítésekor 10.0.15): ezt válaszd

**Működés:**

1. Új projekt: `LibraryApi` (a beállítások az 1.1 szerint), a sablon időjárás-fájljai törölhetők.
2. Telepítsd a két NuGet-csomagot.
3. Az `appsettings.json`-ba írd be az adatbázis elérését, a **kapcsolati szöveget** (connection string). A JSON-ben a `\` jelet duplázni kell:

```json
{
  "Logging": { … },
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=SchoolLibrary;Trusted_Connection=True"
  },
  "AllowedHosts": "*"
}
```

4. Nyisd meg a *Package Manager Console*-t (*Tools → NuGet Package Manager → Package Manager Console*), és add ki ezt a parancsot. **Egyetlen sorba írd**, itt csak a hely miatt van több sorban:

```powershell
Scaffold-DbContext "Name=ConnectionStrings:DefaultConnection"
  Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models
  -Context ApplicationDbContext -ContextDir Data -DataAnnotations
  -NoOnConfiguring
```

A paraméterek:

| Paraméter | Jelentés |
|---|---|
| `"Name=ConnectionStrings:DefaultConnection"` | a kapcsolati szöveg neve az `appsettings.json`-ban |
| `Microsoft.EntityFrameworkCore.SqlServer` | az adatbázis-szolgáltató |
| `-OutputDir Models` | ebbe a mappába kerülnek az entitásosztályok |
| `-Context ApplicationDbContext` | a kapcsolatot képviselő osztály neve |
| `-ContextDir Data` | ebbe a mappába kerül a `DbContext` |
| `-DataAnnotations` | a megkötések (például a szöveg hossza) attribútumként kerülnek az entitásokba |
| `-NoOnConfiguring` | a kapcsolati szöveg ne kerüljön a kódba, a `Program.cs` adja át |

5. Regisztráld a `DbContext`-et a `Program.cs`-ben, az `AddControllers` sor elé:

```csharp
string connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Nincs DefaultConnection kapcsolati szöveg.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
```

A `using` sorokat (`LibraryApi.Data`, `Microsoft.EntityFrameworkCore`) a Visual Studio felajánlja: kattints a hibásnak jelölt névre, és nyomd meg a Ctrl + . billentyűket.

> **Új elem: `DbContext`, `DbSet`, entitás**
>
> A generált fájlok:
>
> - `Models\Book.cs`: az **entitásosztály**. Egy példánya a `Books` tábla egy sora, a tulajdonságai az oszlopok. A `[StringLength(100)]` az `NVARCHAR(100)`-ból jött, a `= null!` azt jelzi, hogy a szöveg nem lehet `null` (`NOT NULL` oszlop).
> - `Data\ApplicationDbContext.cs`: a **`DbContext`** az adatbázis-kapcsolatot képviseli. A `DbSet<Book> Books` tulajdonsága a `Books` tábla: rajta keresztül kérdezel le, veszel fel és törölsz.
>
> Az osztályok `partial` kulcsszava lehetővé teszi, hogy egy másik fájlban kiegészítsd őket. Ez azért fontos, mert a generált fájlokat **nem szabad kézzel módosítani**: újrageneráláskor felülíródnak (3.6 feladat).
>
> Az `AddDbContext` minden kéréshez **új** `ApplicationDbContext` példányt készít, és a kérés végén lezárja. A 02. fejezet `AddSingleton`-jával szemben itt ez a helyes: egy kapcsolat egy kérést szolgál ki.

Az SQL-típusok és a generált C#-típusok párjai:

| SQL Server | C# | Megjegyzés |
|---|---|---|
| `INT` | `int` | |
| `NVARCHAR(n)`, `VARCHAR(n)` | `string` | `[StringLength(n)]` |
| `BIT` | `bool` | |
| `DATE` | `DateOnly` | |
| `DATETIME2`, `DATETIME` | `DateTime` | |
| `DECIMAL(p, s)` | `decimal` | `[Column(TypeName = "decimal(p, s)")]` |
| `FLOAT` | `double` | |
| `NULL`-t megengedő oszlop | nullable típus: `int?`, `string?` | |

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Megnézed a `Models` és a `Data` mappát | `Book.cs` és `ApplicationDbContext.cs` |
| Megnézed a `Book` osztályt | nyolc tulajdonság, a táblával azonos nevekkel és a fenti típusokkal |
| Lefordítod a projektet (Ctrl + Shift + B) | hibátlan fordítás |
| Elindítod a szervert | elindul; végpont még nincs, ezért minden kérésre 404 a válasz |
| A kapcsolati szövegben elírod az adatbázis nevét, és újra kiadod a parancsot | hibaüzenet: nem tud kapcsolódni az adatbázishoz. Utána javítsd vissza |

---

## 3.3 Könyvek lekérdezése

**Cél:** a könyvek listáját és egy könyv adatait már az adatbázisból adod vissza.

**Végpontok:**

| Metódus | Útvonal | Mit csinál? | Siker | Hiba |
|---|---|---|---|---|
| `GET` | `/api/books` | az összes könyv cím szerinti sorrendben | 200 | |
| `GET` | `/api/books/{id}` | egy könyv | 200 | 404 |

**Kérés:**

```http
GET {{LibraryApi_HostAddress}}/api/books/7
Accept: application/json
```

**Válasz:**

```text
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8

{
  "id": 7,
  "title": "A kőszívű ember fiai",
  "author": "Jókai Mór",
  "publishedYear": 1869,
  "genre": "regény",
  "pages": 520,
  "copies": 9,
  "isCompulsory": true
}
```

> **Új elem: aszinkron lekérdezés**
>
> Az adatbázis egy másik program, a válasza ezredmásodpercekig vagy tovább tart. Közben a szerver kiszolgálhat más kéréseket, ha nem vár tétlenül: ezért az adatbázis-műveletek **aszinkronok**. Ugyanaz a gondolat, mint a JavaScriptben a `fetch` és az `await`:
>
> ```csharp
> [HttpGet]
> public async Task<ActionResult<List<Book>>> GetBooks()
> {
>     return await context.Books.OrderBy(b => b.Title).ToListAsync();
> }
> ```
>
> - Az `async` metódus visszatérési típusa `Task<…>`: a `Task` jelzi, hogy az eredmény később készül el.
> - Az `await` megvárja a művelet végét, de közben nem foglalja a szálat.
> - Az EF Core aszinkron metódusai `Async`-re végződnek: `ToListAsync()`, `FirstOrDefaultAsync()`, `FindAsync()`, `SaveChangesAsync()`.
>
> A `context.Books.OrderBy(…)` még nem fut le: csak leírja a lekérdezést. Az SQL akkor megy el az adatbázisnak, amikor a `ToListAsync()` elkéri az eredményt.

**Működés:**

1. Új controller: `BooksController`, amely a konstruktorában az `ApplicationDbContext`-et kapja (a 2.1 feladat mintájára: `BooksController(ApplicationDbContext context)`).
2. Írd meg a lista végpontját a doboz alapján.
3. Az egy könyvet visszaadó végpontban a `FindAsync(id)` az elsődleges kulcs alapján keres, és `null`-t ad, ha nincs ilyen sor: ekkor 404 a válasz.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `GET /api/books` | 40 könyv; az első az `1984`, utána `A Gyűrű Szövetsége` |
| `GET /api/books/7` | `A kőszívű ember fiai` |
| `GET /api/books/1` és `/api/books/40` | `Egri csillagok`, illetve `Rövid válaszok a nagy kérdésekre` |
| `GET /api/books/41` | `404 Not Found` |
| Az adatbázisban (*View Data*) átírod egy könyv példányszámát, és újra lekérdezed | a válaszban már az új szám áll: az adat az adatbázisból jön |

---

## 3.4 Felvétel, módosítás, törlés

**Cél:** a 02. fejezet `POST`, `PUT` és `DELETE` végpontjai, most adatbázissal.

**Végpontok:**

| Metódus | Útvonal | Mit csinál? | Siker | Hiba |
|---|---|---|---|---|
| `POST` | `/api/books` | új könyv | 201 | 400 |
| `PUT` | `/api/books/{id}` | a könyv összes adatának cseréje | 204 | 400, 404 |
| `DELETE` | `/api/books/{id}` | a könyv törlése | 204 | 404 |

**Kérés:**

```http
POST {{LibraryApi_HostAddress}}/api/books
Content-Type: application/json

{
  "title": "A Gyűrűk Ura: A két torony",
  "author": "J. R. R. Tolkien",
  "publishedYear": 1954,
  "genre": "fantasy",
  "pages": 448,
  "copies": 3,
  "isCompulsory": false
}
```

**Válasz:**

```text
HTTP/1.1 201 Created
Content-Type: application/json; charset=utf-8
Location: http://localhost:5082/api/books/41         ← nálad más port lesz

{
  "id": 41,
  "title": "A Gyűrűk Ura: A két torony",
  …
}
```

> **Új elem: változások mentése**
>
> Az EF Core figyeli a `DbContext`-ből kapott objektumokat (change tracking). A változások először csak a memóriában történnek, és a `SaveChangesAsync()` küldi el őket az adatbázisnak, egyetlen lépésben:
>
> ```csharp
> context.Books.Add(book);              // felvétel: INSERT
> context.Books.Remove(book);           // törlés: DELETE
> existing.Copies = book.Copies;        // módosítás: UPDATE
> await context.SaveChangesAsync();     // most megy el az SQL
> ```
>
> Felvételkor az `Id`-t az adatbázis adja (`IDENTITY`), és a mentés után az EF Core beírja az objektumba: ezért tudja a `CreatedAtAction` az új azonosítót.

**Működés:**

1. Írd meg a három végpontot a 2.2 és a 2.4 feladat mintájára, `async` metódusokkal. A módosításnál keresd meg a meglévő könyvet (`FindAsync`), írd át a tulajdonságait, és mentsd.
2. Küldd el a kéréseket, és minden lépés után nézd meg az adatbázisban is (*View Data*, frissítés).
3. Próbáld ki az Ellenőrizd táblázat utolsó három sorát is: ezek a következő feladat problémáit mutatják meg.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A fenti `POST` | `201 Created`, `"id": 41`; az adatbázisban is megjelenik |
| `PUT /api/books/20`, `"id": 20` és `"copies": 5` a törzsben | `204`; az adatbázisban a `Copies` értéke 5 |
| `PUT /api/books/20`, a törzsben `"id": 21` | `400 Bad Request` |
| `PUT /api/books/99` | `404 Not Found` |
| `DELETE /api/books/41`, majd újra ugyanez | `204`, majd `404` |
| Új `POST`, miután a 41-est törölted | az új könyv `"id": 42`: az `IDENTITY` nem ad ki újra egy már használt számot |
| `POST`, a törzsben `"id": 5` | `500 Internal Server Error`, a szövegben: `Cannot insert explicit value for identity column` |
| `POST` 101 karakteres címmel | `400`, de angol üzenettel: `The field Title must be a string with a maximum length of 100.` |
| `POST` az `author` mező nélkül | `400`, angol üzenettel: `The Author field is required.` |

> **Tipp:** a Visual Studio a teljes controllert le is tudja generálni: jobb kattintás a `Controllers` mappán, *Add → Controller → API Controller with actions, using Entity Framework*. A generált kód az entitást adja vissza és fogadja, ezért a fenti hibák abban is ott vannak. Ha a vizsgán ezzel indulsz, a következő feladat szerint alakítsd át.

---

## 3.5 Mit lát a kliens? DTO

**Cél:** a végpontok nem az entitást, hanem külön erre szolgáló osztályokat fogadnak és adnak vissza: a kliens nem küldhet azonosítót, a hibaüzenetek magyarok, és a hiányzó számadatot is észrevesszük.

**Végpontok:** ugyanazok, mint a 3.3 és a 3.4 feladatban, egy különbséggel: a `PUT` törzsében nincs `id`, az azonosító csak az útvonalban van.

**Kérés:**

```http
POST {{LibraryApi_HostAddress}}/api/books
Content-Type: application/json

{
  "title": "",
  "author": "Teszt",
  "genre": "regény",
  "pages": 0,
  "copies": 101
}
```

**Válasz:**

```text
HTTP/1.1 400 Bad Request
Content-Type: application/problem+json; charset=utf-8

{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Pages": [
      "Az oldalszám 1 és 5000 között lehet."
    ],
    "Title": [
      "A cím megadása kötelező."
    ],
    "Copies": [
      "A példányszám 0 és 100 között lehet."
    ],
    "PublishedYear": [
      "A kiadás évének megadása kötelező."
    ]
  },
  "traceId": "00-e5dbda71349b11acd4b384d56867284f-c446bcb60de8c4eb-00"   ← nálad más lesz
}
```

> **Új elem: DTO**
>
> A **DTO** (data transfer object) egy egyszerű osztály, amely azt írja le, milyen adat megy át a kliens és a szerver között. Az entitás az adatbázis szerkezetét követi, a DTO az API-ét, és a kettő nem mindig ugyanaz:
>
> - **Bemenő DTO** (`BookInputDto`): nincs benne `Id`, így a kliens nem tud azonosítót küldeni (*over-posting*). Itt vannak a magyar üzenetű validációs attribútumok: a generált entitásra nem írhatók, mert újrageneráláskor elvesznének. A kötelező számadat `int?` és `[Required]`, így a hiánya kiderül (2.3, „Figyeld meg”).
> - **Kimenő DTO** (`BookDto`): csak az kerül bele, amit a kliensnek látnia kell.
>
> A DTO és az entitás között te másolod át az adatokat:
>
> ```csharp
> private static BookDto ToDto(Book book) => new()
> {
>     Id = book.Id,
>     Title = book.Title,
>     …
> };
> ```
>
> A `book.PublishedYear = input.PublishedYear!.Value;` sorban a `!` azt jelzi a fordítónak, hogy itt az érték már nem lehet `null`: a `[Required]` miatt az action csak akkor fut le, ha van értéke.

**Működés:**

1. Új mappa: `Dtos`. Benne a `BookDto` (az entitás mind a nyolc tulajdonsága) és a `BookInputDto` (az `Id` kivételével ugyanezek). A DTO-k neve a .NET elnevezési szokása szerint `Dto`-ra végződik. A Microsoft Learn tutorialjában `TodoItemDTO` alak is előfordul: az is működik, csak más írásmód.
2. A `BookInputDto` szabályai: a cím, a szerző és a műfaj kötelező, legfeljebb 100, 60, illetve 30 karakter (a tábla oszlopaival egyezően); a kiadás éve kötelező, 1450 és 2030 között; az oldalszám kötelező, 1 és 5000 között; a példányszám 0 és 100 között. Minden üzenet magyar.
3. A controllerben írj két segédmetódust: `ToDto(Book)` és `CopyInput(BookInputDto, Book)`. Az actionök ezeket használják: a lista `Select(b => ToDto(b))`-vel alakít át, a `POST` új `Book`-ot készít és beletölti a bemenetet, a `PUT` a meglévőbe tölti.
4. A `PUT` már nem kap `id`-t a törzsben, így az ellenőrzése is kimarad.

> **Figyeld meg:** a `Select(b => ToDto(b))` metódushívását az EF Core nem tudja SQL-re fordítani, ezért a lekérdezés utolsó lépéseként, már a memóriában futtatja: az adatbázisból a teljes sor jön, és az átalakítás utána történik. A végső `Select`-nél ez megengedett és megszokott. A 05. fejezetben látod, mikor érdemes a `Select`-be közvetlenül `new BookDto { … }`-t írni.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A fenti hibás `POST` | `400`, négy hiba, mind magyarul |
| `POST`, a törzsben `"id": 5` | `201 Created`, az új könyv a következő szabad azonosítót kapja: az `id` mezőt figyelmen kívül hagyja |
| `POST` `"publishedYear": 1450`, `"pages": 1`, `"copies": 0` értékekkel | `201 Created` (határértékek) |
| `POST` `"publishedYear": 2031`, `"pages": 5001` értékekkel | `400`, a `PublishedYear` és a `Pages` hibája |
| `PUT /api/books/20` teljes törzzsel, `"copies": 5` | `204`, utána `GET`: `"copies": 5` |
| `PUT /api/books/20`, a `publishedYear` nélkül | `400`, `"A kiadás évének megadása kötelező."` |
| `PUT /api/books/99` | `404 Not Found` |
| `GET /api/books` | ugyanaz, mint a 3.3-ban: a kliens számára semmi sem változott |

---

## 3.6 Ha változik az adatbázis

**Cél:** az adatbázis két új oszlopot kap: a polc jelzetét (`ShelfCode`, nyilvános adat) és a beszerzési árat (`PurchasePrice`, belső adat). Újragenerálod az entitást, és csak a polc jelzetét teszed elérhetővé az API-ban.

**Kérés:**

```http
GET {{LibraryApi_HostAddress}}/api/books/7
Accept: application/json
```

**Válasz** (a feladat végén):

```text
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8

{
  "id": 7,
  "title": "A kőszívű ember fiai",
  "author": "Jókai Mór",
  "publishedYear": 1869,
  "genre": "regény",
  "pages": 520,
  "copies": 9,
  "isCompulsory": true,
  "shelfCode": "R-007"
}
```

> **Új elem: újragenerálás `-Force`-szal**
>
> Ha az adatbázis szerkezete megváltozik, az osztályokat újra kell generálni. Ha a fájlok már léteznek, a `Scaffold-DbContext` megtagadja a munkát: `The following file(s) already exist in directory …: … Use the Force flag to overwrite these files.` A parancs végére írt `-Force` felülírja őket.
>
> Ami a generált fájlokban kézzel módosult, az ilyenkor elvész. Ezért kerül a validáció a DTO-ba, a saját kiegészítés pedig külön fájlba, `partial` osztályba.
>
> **Előbb generálj, utána írd át a kódot.** A parancs először lefordítja a projektet. Ha az új oszlopra már hivatkozol a DTO-ban vagy a controllerben, a projekt nem fordul, és csak ennyit látsz: `Build failed.` Ilyenkor előbb a fordítási hibákat javítsd (vagy tedd megjegyzésbe az új sorokat), és utána add ki újra a parancsot.

**Működés:**

1. Futtasd le az adatbázison a [`school-library-update.sql`](data/school-library-update.sql) szkriptet (a 3.1 feladat módján). Két új, `NULL`-t megengedő oszlopot ad a `Books` táblához, és kitölti őket.
2. Add ki újra a 3.2 feladat `Scaffold-DbContext` parancsát, előbb `-Force` nélkül (nézd meg a hibaüzenetet), aztán `-Force`-szal.
3. Nézd meg a `Book` osztályt: megjelent benne a `string? ShelfCode` és az `int? PurchasePrice`. Küldj egy `GET` kérést: a válasz **nem** változott, mert a `BookDto`-ban nincsenek benne az új tulajdonságok. Ha a controller közvetlenül az entitást adná vissza, most a beszerzési ár is kikerülne a kliensekhez.
4. Vedd fel a `ShelfCode`-ot a `BookDto`-ba és a `BookInputDto`-ba (elhagyható, legfeljebb 10 karakter, magyar üzenettel), és egészítsd ki a két segédmetódust.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `GET /api/books/7` a 3. lépés után | ugyanaz a válasz, mint eddig: nincs benne sem `shelfCode`, sem `purchasePrice` |
| `GET /api/books/7` a feladat végén | `"shelfCode": "R-007"`, `purchasePrice` nincs |
| `POST` `shelfCode` nélkül | `201`, a válaszban `"shelfCode": null` |
| `POST` 11 karakteres `shelfCode`-dal | `400`, magyar üzenettel |

---

## 3.7 Állatorvosi rendelő

**Cél:** egy állatorvosi rendelő pácienseinek nyilvántartása, a mellékelt adatbázisból kiindulva. A fejezet záró feladata: új elem nincs benne, a leírás alapján egyedül oldd meg.

Hozd létre a `VetClinic` adatbázist a [`vet-clinic.sql`](data/vet-clinic.sql) szkriptből, és készíts egy új projektet: `VetClinicApi`. A `Patients` tábla oszlopai: `Id`, `Name` (az állat neve), `Species` (faj), `BirthDate` (`DATE`), `WeightKg` (`DECIMAL(5, 2)`), `OwnerName`, `OwnerPhone` (lehet `NULL`), `IsVaccinated` (`BIT`).

**Végpontok:**

| Metódus | Útvonal | Mit csinál? | Siker | Hiba |
|---|---|---|---|---|
| `GET` | `/api/patients?species=…` | a páciensek név szerinti sorrendben; a `species` elhagyható | 200 | |
| `GET` | `/api/patients/{id}` | egy páciens | 200 | 404 |
| `POST` | `/api/patients` | új páciens | 201 | 400 |
| `PUT` | `/api/patients/{id}` | a páciens adatainak cseréje | 204 | 400, 404 |
| `PATCH` | `/api/patients/{id}/vaccinated` | a beoltás rögzítése | 204 | 404 |
| `DELETE` | `/api/patients/{id}` | a páciens törlése | 204 | 404 |

Mindegyik végpont DTO-val dolgozzon (`PatientDto`, `PatientInputDto`). A bemenet szabályai: a név, a faj és a gazdi neve kötelező, legfeljebb 40, 20, illetve 60 karakter; a születési dátum kötelező; a testtömeg kötelező, 0,01 és 200 kg között (`[Range(0.01, 200.0)]`); a telefonszám elhagyható, legfeljebb 20 karakter. Minden üzenet magyar.

**Kérés:**

```http
GET {{VetClinicApi_HostAddress}}/api/patients/6
Accept: application/json
```

**Válasz:**

```text
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8

{
  "id": 6,
  "name": "Rex",
  "species": "kutya",
  "birthDate": "2016-01-09",
  "weightKg": 38.00,
  "ownerName": "Szűcs Gábor",
  "ownerPhone": "+36 30 999 8888",
  "isVaccinated": true
}
```

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `GET /api/patients` | tíz páciens, Bodri az első, Villám az utolsó |
| `?species=kutya` | Bodri, Morzsa, Rex, Villám |
| `?species=MACSKA` | Cirmi, Pamacs, Tappancs: az adatbázis nem különbözteti meg a kis- és nagybetűt |
| `?species=ló` | üres tömb |
| `GET /api/patients/3` | Füles, `"ownerPhone": null` |
| `POST` név, születési dátum nélkül, 0 kg-mal | `400`, a `Name`, a `BirthDate` és a `WeightKg` hibája |
| `POST` 0,01 kg-mal, illetve 200,01 kg-mal | `201`, illetve `400` |
| `PATCH /api/patients/3/vaccinated`, utána `GET` | `204`, majd `"isVaccinated": true` |
| `DELETE /api/patients/10` kétszer | `204`, majd `404` |

**Továbbfejlesztési lehetőségek:**

- A kimenő DTO-ban legyen egy `AgeYears` tulajdonság is: az állat életkora egész években, a mai dátumból számolva (`DateOnly.FromDateTime(DateTime.Today)`).
- `GET /api/patients/owners/{name}`: egy gazdi összes állata.

---

## Mi a hiba?

Mindegyik kódrészlet a `LibraryApi` egy-egy hibás változata. Előbb gondold végig, mi történik, ha elküldöd a kérést, utána próbáld ki, és javítsd ki.

**A)** `DELETE /api/books/40`, utána `GET /api/books/40`:

```csharp
[HttpDelete("{id:int}")]
public async Task<IActionResult> DeleteBook(int id)
{
    Book? book = await context.Books.FindAsync(id);
    if (book is null)
    {
        return NotFound();
    }
    context.Books.Remove(book);
    return NoContent();
}
```

**B)** Lefordítod a projektet:

```csharp
Book? book = context.Books.FindAsync(id);
```

**C)** `GET /api/books/5`, utána `GET /api/books/5?bookId=7`:

```csharp
[HttpGet("{id:int}")]
public async Task<ActionResult<Book>> GetBook(int bookId)
{
    Book? book = await context.Books.FindAsync(bookId);
    …
}
```

**D)** `POST /api/books` érvényes adatokkal:

```csharp
context.Books.Add(book);
await context.SaveChangesAsync();
return Ok(book);
```

**E)** Valaki kitörölte a `Program.cs`-ből az `AddDbContext` sort. `GET /api/books/5`.

## Gyakorló feladatok

1. **Kötelező olvasmányok.** `GET /api/books/compulsory`: a kötelező olvasmányok szerző, azon belül cím szerint rendezve.
2. **Véletlen ajánló.** `GET /api/books/random`: egy véletlenszerűen választott könyv. (Kérd le a darabszámot, sorsolj egy sorszámot, és `OrderBy(b => b.Id)` után a `Skip` és a `FirstAsync` metódussal kérd le az adott sort. Rendezés nélkül az EF Core figyelmeztet a konzolon: a sorok sorrendje nem rögzített.)
3. **Példányszám.** `PATCH /api/books/{id}/copies?change=-1`: a példányszámot a megadott értékkel növeli vagy csökkenti. Ha az eredmény 0 alá vagy 100 fölé kerülne, a válasz 400 (`ValidationProblem`).
4. **Saját adatbázis.** Írj egy SQL-szkriptet egy általad választott témához: egy tábla, legalább hat oszlop, legalább négyféle típus (köztük `DATE` vagy `DECIMAL`), tíz sor. Generáld le az osztályokat, és készíts hozzá teljes CRUD API-t DTO-kkal.
5. **Csipazonosító.** A rendelő adatbázisa új, elhagyható oszlopot kap: `MicrochipId NVARCHAR(15) NULL`. Írd meg az `ALTER TABLE` utasítást, generáld újra az osztályokat, és csak utána vedd fel az új adatot a DTO-kba.
6. **MySQL.** Ha a vizsgán a MySQL-változatot választanád, a függelékek B része leírja, mi a különbség. Oldd meg a 3.7 feladatot MySQL-adatbázissal is.

> **Vizsgaszemmel.** A helyszíni backend-feladatban a database-first a legrövidebb út: lefuttatod a kapott szkriptet, kiadod a `Scaffold-DbContext` parancsot, regisztrálod a `DbContext`-et, és máris írhatod a végpontokat. Ezt a négy lépést annyiszor gyakorold, hogy fejből menjen, a parancs paramétereivel együtt: a vizsgán ez az idő a végpontokra kell. A vizsgaremekben a DTO-k használata, a validáció és az `async` végpontok mind a kódminőséget mutatják.

---

# 04 – Lekérdező végpontok LINQ-kel

| | |
|---|---|
| **Témakör** | LINQ-lekérdezés az adatbázison; a generált SQL a konzolban; keresés (`Contains` → `LIKE`); a rendezési szabály (collation); lekérdező osztály `[FromQuery]`-vel; feltételek lépésenként (`IQueryable`); `switch` kifejezés; `OrderBy`, `ThenBy`; lapozás (`Skip`, `Take`) és az `X-Total-Count` fejléc; összesítés (`CountAsync`, `SumAsync`, `AverageAsync`, `MinAsync`, `MaxAsync`); `FirstOrDefaultAsync`; csoportosítás (`GroupBy`) |
| **Előfeltétel** | 03. fejezet; C#: LINQ (`Where`, `OrderBy`, `Select`, `GroupBy`, `Count`, `Average`); SQL: `WHERE`, `LIKE`, `ORDER BY`, `GROUP BY`, `HAVING` |
| **Emlékeztető** | [LINQ](https://learn.microsoft.com/dotnet/csharp/linq/), [a `LIKE` az SQL Serverben](https://learn.microsoft.com/sql/t-sql/language-elements/like-transact-sql), [a `GROUP BY` az SQL Serverben](https://learn.microsoft.com/sql/t-sql/queries/select-group-by-transact-sql), [a query string kezelése JavaScriptben: `URLSearchParams`](https://developer.mozilla.org/docs/Web/API/URLSearchParams) (MDN) |
| **Becsült idő** | 1,5 hét (kb. 6 óra) |
| **Mintakód** | [`samples/CH04`](samples/CH04): a `LibraryApi` a fejezet végén; a kiinduló állapota: [`samples/CH03`](samples/CH03) |

A 03. fejezet végpontjai az összes könyvet vagy egyetlen könyvet adták vissza. Egy valódi kliensnek ennél több kell: keresés, szűrés, rendezés, lapozás és statisztika. Ezt mind LINQ-kel írod meg, ugyanazokkal a metódusokkal, amelyeket a C#-ból már ismersz. A különbség az, hogy most nem a memóriában futnak le: az EF Core a lekérdezésből SQL-utasítást készít, és a munkát az adatbázis végzi el. A fejezet a `LibraryApi`-t bővíti tovább, a 3.6 feladat végén elért állapotból (a DTO-ban már ott a `ShelfCode`). A záró feladatban az állatorvosi rendelő API-ja kap lekérdező végpontokat.

**Olvasnivaló a fejezethez:** [Querying Data](https://learn.microsoft.com/ef/core/querying/), [Client vs. Server Evaluation](https://learn.microsoft.com/ef/core/querying/client-eval), [Complex Query Operators](https://learn.microsoft.com/ef/core/querying/complex-query-operators) és [Pagination](https://learn.microsoft.com/ef/core/querying/pagination) (Microsoft Learn, angolul).

A fejezet végpontjai egy helyen:

| Metódus | Útvonal | Mit csinál? | Siker | Hiba | Feladat |
|---|---|---|---|---|---|
| `GET` | `/api/books/search?q=…` | keresés a címben és a szerző nevében | 200 | 400 | 4.1 |
| `GET` | `/api/books?genre=…&sort=…` | szűrés és rendezés | 200 | 400 | 4.2 |
| `GET` | `/api/books?page=…&pageSize=…` | lapozás | 200 | 400 | 4.3 |
| `GET` | `/api/books/stats` | összesített adatok | 200 | | 4.4 |
| `GET` | `/api/books/longest` | a legtöbb oldalas könyv | 200 | 404 | 4.4 |
| `GET` | `/api/books/genres` | műfajonkénti statisztika | 200 | | 4.5 |
| `GET` | `/api/books/authors?minBooks=…` | szerzőnként a könyvek száma | 200 | | 4.5 |

---

## 4.1 Keresés

**Cél:** a `GET /api/books/search?q=…` végpont a könyvek címében vagy a szerző nevében keres egy szövegrészletre. A keresőszöveg a szélein lévő szóközök nélkül legalább 2 karakter, különben a válasz 400.

**Végpontok:**

| Metódus | Útvonal | Mit csinál? | Siker | Hiba |
|---|---|---|---|---|
| `GET` | `/api/books/search?q=…` | a találatok cím szerinti sorrendben | 200 | 400 |

**Kérés:**

```http
GET {{LibraryApi_HostAddress}}/api/books/search?q=zab
Accept: application/json
```

**Válasz:**

```text
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8

[
  {
    "id": 10,
    "title": "Abigél",
    "author": "Szabó Magda",
    "publishedYear": 1970,
    "genre": "ifjúsági",
    "pages": 368,
    "copies": 11,
    "isCompulsory": true,
    "shelfCode": "I-010"
  },
  {
    "id": 11,
    "title": "Az ajtó",
    "author": "Szabó Magda",
    "publishedYear": 1987,
    "genre": "regény",
    "pages": 288,
    "copies": 5,
    "isCompulsory": false,
    "shelfCode": "R-011"
  }
]
```

> **Új elem: a LINQ-ból SQL lesz**
>
> ```csharp
> string text = q.Trim();
> return await context.Books
>     .Where(b => b.Title.Contains(text) || b.Author.Contains(text))
>     .OrderBy(b => b.Title)
>     .Select(b => ToDto(b))
>     .ToListAsync();
> ```
>
> A kód ugyanolyan, mintha egy listán dolgoznál, de a `context.Books` nem lista: az EF Core a `Where` és az `OrderBy` feltételeiből SQL-utasítást készít, és csak a találatok jönnek vissza az adatbázisból. A `Contains`-ből `LIKE` lesz. Fejlesztés közben a szerver konzolablaka minden elküldött utasítást kiír (`Executed DbCommand`); a lényege:
>
> ```sql
> SELECT [b].[Id], [b].[Author], [b].[Copies], …
> FROM [Books] AS [b]
> WHERE [b].[Title] LIKE @text_contains ESCAPE N'\'
>    OR [b].[Author] LIKE @text_contains0 ESCAPE N'\'
> ORDER BY [b].[Title]
> ```
>
> A keresőszöveg nem kerül bele az utasítás szövegébe, hanem paraméterként (`@text_contains`) megy át. Így a kliens akármit küld, az adat marad, és sosem válik SQL-utasítássá: ez véd az SQL-befecskendezés (*SQL injection*) ellen.

Hogy a kis- és nagybetű, illetve az ékezet számít-e, azt nem a C#-kód dönti el, hanem az adatbázis **rendezési szabálya** (*collation*). A [`school-library.sql`](data/school-library.sql) az SQL Server alapértelmezését használja: `SQL_Latin1_General_CP1_CI_AS`. A `CI` (*case insensitive*) azt jelenti, hogy a kis- és nagybetű nem számít, az `AS` (*accent sensitive*) azt, hogy az ékezet igen.

> **Figyeld meg:** a 2.6 feladatban a `Contains`-nek megadtad, hogy ne figyeljen a kis- és nagybetűre (`StringComparison.OrdinalIgnoreCase`). Az adatbázis-lekérdezésben ez nem működik: az EF Core nem tudja SQL-re fordítani (a fejezet végén, a „Mi a hiba?” A része). Itt nincs is rá szükség, mert az adatbázis rendezési szabálya elvégzi.

**Működés:**

1. A 3.6 feladat végén elért `LibraryApi`-t bővíted.
2. Új action a `BooksController`-ben: `[HttpGet("search")]`, `SearchBooks(string? q)`. A `{id:int}` útvonallal nem ütközik, mert a `search` nem egész szám.
3. Elsőként ellenőrizd a keresőszöveget: ha `null`, vagy a `Trim()` után 2 karakternél rövidebb, a válasz `ValidationProblem` a `q` kulccsal, ahogy a 2.6 feladatban (az üzenet: „Legalább 2 karakteres keresőszöveget adj meg.”).
4. Utána jöjjön a lekérdezés a doboz alapján.
5. Küldj el egy keresést, és keresd meg a konzolablakban a `SELECT` utasítást.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `?q=zab` | Abigél, Az ajtó (Szabó Magda) |
| `?q=jókai`, utána `?q=JÓKAI` | mindkettőre ugyanaz a három könyv: A kőszívű ember fiai, Az arany ember, Fekete gyémántok |
| `?q=jokai` | üres tömb: az ékezet számít |
| `?q=an` | 10 találat |
| `?q=a`, illetve `q` nélkül | `400`, a `q` kulcsnál a saját hibaüzeneted |
| A konzolablakban a keresés SQL-je | a `WHERE` sorban `LIKE` áll, és a keresőszöveg helyett csak a paraméter neve |

**Továbbfejlesztési lehetőségek:**

- Több szóra keresés: `?q=magda szabó`. Bontsd szavakra a keresőszöveget, és minden szóhoz fűzz egy újabb `Where`-t: csak azok a könyvek maradnak, amelyekben minden szó szerepel.

> **Figyeld meg:** ha egy adatbázis magyar rendezési szabállyal készül (`Hungarian_CI_AS`), a `LIKE` a kettős betűket (`cs`, `sz`, `zs` …) egy betűnek tekinti: a `zab` nem találja meg a `Szabó`-t, mert abban `sz` és nem `z` áll. Ha a vizsgán kapott szkriptben ilyen szabály van, számíts erre (a függelékek A része).

---

## 4.2 Szűrés és rendezés

**Cél:** a `GET /api/books` lista paraméterekkel szűrhető és rendezhető. A paraméterek mind elhagyhatók, és tetszőlegesen kombinálhatók:

| Paraméter | Jelentés |
|---|---|
| `genre` | műfaj, pontos egyezéssel |
| `fromYear`, `toYear` | a kiadás éve legalább, illetve legfeljebb ennyi |
| `compulsory` | `true` vagy `false`: kötelező olvasmány-e |
| `sort` | a rendezés szempontja: `title` (ez az alapértelmezés), `author`, `year` vagy `pages`; más érték esetén 400 |
| `desc` | `true` esetén csökkenő sorrend |

Ha két könyv a rendezési szempontban egyezik, a cím dönt.

**Végpontok:**

| Metódus | Útvonal | Mit csinál? | Siker | Hiba |
|---|---|---|---|---|
| `GET` | `/api/books?genre=…&sort=…` | a feltételeknek megfelelő könyvek a kért sorrendben | 200 | 400 |

**Kérés:**

```http
GET {{LibraryApi_HostAddress}}/api/books?genre=vers&sort=year&desc=true
Accept: application/json
```

**Válasz:**

```text
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8

[
  {
    "id": 6,
    "title": "Toldi",
    "author": "Arany János",
    "publishedYear": 1847,
    "genre": "vers",
    "pages": 120,
    "copies": 14,
    "isCompulsory": true,
    "shelfCode": "V-006"
  },
  {
    "id": 19,
    "title": "János vitéz",
    "author": "Petőfi Sándor",
    "publishedYear": 1845,
    …
  },
  {
    "id": 20,
    "title": "A helység kalapácsa",
    "author": "Petőfi Sándor",
    "publishedYear": 1844,
    …
  }
]
```

**Kérés:**

```http
GET {{LibraryApi_HostAddress}}/api/books?sort=rating
Accept: application/json
```

**Válasz:**

```text
HTTP/1.1 400 Bad Request
Content-Type: application/problem+json; charset=utf-8

{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Sort": [
      "A rendezés lehetséges értékei: title, author, year, pages."
    ]
  },
  "traceId": "00-ed8d06dcf9ba688ca5f5fa7da2702f7e-70064fa1e1845ae5-00"   ← nálad más lesz
}
```

> **Új elem: lekérdező osztály**
>
> Öt paraméter már sok egy metódus fejlécében. Gyűjtsd őket egy osztályba a `Dtos` mappában: a tulajdonságok a query string paraméterei, és validációs attribútumot is kaphatnak, akárcsak egy bemenő DTO.
>
> ```csharp
> public class BookQuery
> {
>     public string? Genre { get; set; }
>
>     public int? FromYear { get; set; }
>
>     public int? ToYear { get; set; }
>
>     public bool? Compulsory { get; set; }
>
>     [AllowedValues("title", "author", "year", "pages", ErrorMessage =
>         "A rendezés lehetséges értékei: title, author, year, pages.")]
>     public string Sort { get; set; } = "title";
>
>     public bool Desc { get; set; }
> }
> ```
>
> Az action paramétere: `GetBooks([FromQuery] BookQuery query)`. A `[FromQuery]` kötelező: nélküle az `[ApiController]` egy osztály típusú paramétert a kérés törzséből olvasna (a „Mi a hiba?” F része). A `bool?` típusú `Compulsory` három állapotú: ha a paraméter hiányzik, `null`, és akkor nem szűrsz rá.

> **Új elem: feltételek lépésenként, rendezés `switch` kifejezéssel**
>
> A szűrőket ugyanúgy fűzöd egymás után, mint a 2.6 feladatban, csak a változó típusa `IQueryable<Book>`. A lekérdezés így még nem fut le: minden `Where` egy újabb feltétel az SQL `WHERE` részében, `AND`-del összekapcsolva.
>
> ```csharp
> IQueryable<Book> books = context.Books;
> if (query.Genre is not null)
> {
>     books = books.Where(b => b.Genre == query.Genre);
> }
> …
> IOrderedQueryable<Book> ordered = query.Sort switch
> {
>     "author" => query.Desc ? books.OrderByDescending(b => b.Author)
>                            : books.OrderBy(b => b.Author),
>     "year" => query.Desc ? books.OrderByDescending(b => b.PublishedYear)
>                          : books.OrderBy(b => b.PublishedYear),
>     "pages" => query.Desc ? books.OrderByDescending(b => b.Pages)
>                           : books.OrderBy(b => b.Pages),
>     _ => query.Desc ? books.OrderByDescending(b => b.Title)
>                     : books.OrderBy(b => b.Title),
> };
> books = ordered.ThenBy(b => b.Title);
> return await books.Select(b => ToDto(b)).ToListAsync();
> ```
>
> A **`switch` kifejezés** a `Sort` értéke alapján választ egyet a felsorolt eredmények közül; az `_` ág minden más esetre vonatkozik (itt a `title`-re, mert más értéket a validáció nem enged át). A `ThenBy` a második rendezési szempont, és csak rendezett lekérdezésen hívható: ezért `IOrderedQueryable<Book>` a változó típusa.

**Működés:**

1. Hozd létre a `BookQuery` osztályt a doboz alapján.
2. Írd át a lista actiont: `GetBooks([FromQuery] BookQuery query)`.
3. A négy szűrő mind `if`-be kerül: csak a megadott paraméterek szűrnek.
4. A rendezés a második doboz szerint készül, a végén a `ThenBy`.
5. A `.http` fájlba írd meg a kéréseket az Ellenőrizd táblázat alapján, és nézd meg a konzolban, hogyan változik a `WHERE` és az `ORDER BY`.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `GET /api/books` paraméterek nélkül | a 40 könyv cím szerint, ahogy eddig |
| `?genre=dráma` | 5 könyv |
| `?genre=DRÁMA&sort=year` | Rómeó és Júlia, Hamlet, Bánk bán, Az ember tragédiája, Tóték: a kisbetű és a nagybetű itt sem számít |
| `?fromYear=1900&toYear=1950&compulsory=true` | 1984, A Pál utcai fiúk, Édes Anna, Kincskereső kisködmön, Légy jó mindhalálig |
| `?sort=pages` | az első A helység kalapácsa (64 oldal), utána A kis herceg és János vitéz (96–96 oldal: a cím dönt) |
| `?sort=pages&desc=true` | Dűne, Egri csillagok, A Gyűrű Szövetsége … |
| `?sort=Title`, illetve `?sort=rating` | `400`, a `Sort` kulcsnál a saját üzeneted: az `[AllowedValues]` megkülönbözteti a kis- és nagybetűt |
| `?compulsory=igen` | `400`, `The value 'igen' is not valid for Compulsory.` |

---

## 4.3 Lapozás

**Cél:** a lista oldalanként is lekérhető. A `page` paraméter az oldal sorszáma (1-től), a `pageSize` az oldal mérete (alapértelmezés 10, legfeljebb 50). Ha a `page` hiányzik, a teljes lista jön, ahogy eddig. A válasz `X-Total-Count` fejlécében mindig ott áll, hány könyv felel meg a feltételeknek összesen, lapozás nélkül: ebből számolja ki a kliens, hány oldal van.

**Végpontok:**

| Metódus | Útvonal | Mit csinál? | Siker | Hiba |
|---|---|---|---|---|
| `GET` | `/api/books?page=…&pageSize=…` | a kért oldal; a 4.2 paraméterei mellé is írhatók | 200 | 400 |

**Kérés:**

```http
GET {{LibraryApi_HostAddress}}/api/books?genre=vers&page=2&pageSize=2
Accept: application/json
```

**Válasz:**

```text
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
X-Total-Count: 3

[
  {
    "id": 6,
    "title": "Toldi",
    "author": "Arany János",
    "publishedYear": 1847,
    "genre": "vers",
    "pages": 120,
    "copies": 14,
    "isCompulsory": true,
    "shelfCode": "V-006"
  }
]
```

A három vers közül az első oldalon kettő van, a második oldalra egy jut.

> **Új elem: `Skip`, `Take` és saját fejléc**
>
> ```csharp
> int totalCount = await books.CountAsync();
> Response.Headers["X-Total-Count"] = totalCount.ToString();
>
> if (query.Page is not null)
> {
>     books = books.Skip((query.Page.Value - 1) * query.PageSize)
>                  .Take(query.PageSize);
> }
> ```
>
> - A `Skip(n)` átugrik `n` elemet, a `Take(n)` legfeljebb `n` elemet vesz. A 3. oldalhoz 10-es oldalmérettel 20 elemet kell átugrani.
> - Az SQL-ben ebből `OFFSET @p ROWS FETCH NEXT @p1 ROWS ONLY` lesz: az adatbázis csak a kért oldalt küldi vissza.
> - A darabszámot a lapozás **előtt** kell lekérni, különben legfeljebb az oldalméretnyit kapnád. Ez egy külön `SELECT COUNT(*)` utasítás.
> - A `Response.Headers` a válasz fejlécei. Az `X-` előtag hagyományosan a nem szabványos, saját fejlécet jelöli.
>
> A lapozott lekérdezés sorrendjének egyértelműnek kell lennie. Az adatbázis rendezés nélkül semmilyen sorrendet nem garantál, és ha két sor minden rendezési szempontban egyezik, két lekérésnél más-más sorrendben jöhetnek: egy elem kimaradhat, egy másik két oldalon is megjelenhet. Ezért kell a 4.2 `ThenBy`-ja. Ha a cím sem lenne egyedi, egy utolsó `ThenBy(b => b.Id)` döntene.

**Működés:**

1. A `BookQuery` két új tulajdonsága: `int? Page` (`[Range(1, 1000)]`, „Az oldalszám 1 és 1000 között lehet.”) és `int PageSize = 10` (`[Range(1, 50)]`, „Az oldalméret 1 és 50 között lehet.”).
2. A rendezés után, a `return` előtt kérd le a darabszámot, írd be a fejlécbe, és ha van `Page`, lapozz a doboz alapján.
3. A `.http` fájl válaszpaneljén keresd meg a fejlécek között az `X-Total-Count`-ot.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `?page=1` | az első 10 könyv (1984 … Abigél), `X-Total-Count: 40` |
| `?page=4` | 10 könyv, Kincskereső kisködmön … Úri muri |
| `?page=5` | `200 OK`, üres tömb, `X-Total-Count: 40`: az oldal üres, de a kérés nem hibás |
| `?sort=pages&desc=true&page=1&pageSize=3` | Dűne, Egri csillagok, A Gyűrű Szövetsége |
| `?sort=year&desc=true&pageSize=5` (`page` nélkül) | mind a 40 könyv: oldalméret magában nem lapoz |
| `?genre=vers&page=2&pageSize=2` | csak Toldi, `X-Total-Count: 3` |
| `?page=0`, illetve `?pageSize=51` | `400`, a `Page`, illetve a `PageSize` hibája |

---

## 4.4 Statisztika

**Cél:** a `GET /api/books/stats` végpont egyetlen objektumban adja vissza a könyvtár összesített adatait: a könyvek számát, a példányok számát összesen, a kötelező olvasmányok számát, az átlagos oldalszámot egy tizedesjegyre kerekítve, a legrégebbi és a legújabb kiadás évét. A `GET /api/books/longest` a legtöbb oldalas könyvet adja vissza (üres adatbázisnál 404).

**Végpontok:**

| Metódus | Útvonal | Mit csinál? | Siker | Hiba |
|---|---|---|---|---|
| `GET` | `/api/books/stats` | összesített adatok | 200 | |
| `GET` | `/api/books/longest` | a legtöbb oldalas könyv | 200 | 404 |

**Kérés:**

```http
GET {{LibraryApi_HostAddress}}/api/books/stats
Accept: application/json
```

**Válasz:**

```text
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8

{
  "bookCount": 40,
  "totalCopies": 253,
  "compulsoryCount": 18,
  "averagePages": 291.8,
  "oldestYear": 1597,
  "newestYear": 2018
}
```

> **Új elem: összesítő metódusok**
>
> Az összesítő LINQ-metódusoknak is van `Async` változata. Mindegyik egy-egy `SELECT COUNT(*)`, `SUM`, `AVG`, `MIN` vagy `MAX` utasítás lesz, és egyetlen számot ad vissza:
>
> ```csharp
> return new LibraryStatsDto
> {
>     BookCount = await context.Books.CountAsync(),
>     TotalCopies = await context.Books.SumAsync(b => b.Copies),
>     CompulsoryCount = await context.Books.CountAsync(b => b.IsCompulsory),
>     AveragePages = Math.Round(
>         await context.Books.AverageAsync(b => b.Pages), 1),
>     OldestYear = await context.Books.MinAsync(b => b.PublishedYear),
>     NewestYear = await context.Books.MaxAsync(b => b.PublishedYear)
> };
> ```
>
> A `CountAsync` feltételt is kaphat: ekkor csak a feltételnek megfelelő sorokat számolja. Az `AverageAsync` egész számok átlagát is `double`-ként adja. A legnagyobb elem **egészét** (nem csak a legnagyobb értéket) rendezéssel kapod meg: `OrderByDescending(b => b.Pages).FirstOrDefaultAsync()`. Ha nincs egy sor sem, az eredmény `null`, és a válasz 404.

**Működés:**

1. Új DTO: `LibraryStatsDto`, hat tulajdonsággal (`BookCount`, `TotalCopies`, `CompulsoryCount`, `AveragePages`, `OldestYear`, `NewestYear`). Az `AveragePages` `double`, a többi `int`.
2. Új actionök: `[HttpGet("stats")]` a doboz alapján, és `[HttpGet("longest")]` a `FirstOrDefaultAsync` használatával.
3. Nézd meg a konzolban: a statisztika hat külön SQL-utasítás. Egy kis adatbázisnál ez semmit sem számít, és így a legkönnyebb megírni.

> **Figyeld meg:** üres `Books` táblánál a `stats` 500-at ad: `InvalidOperationException: Nullable object must have a value.` A `CountAsync` és a `SumAsync` ilyenkor 0, de nulla sornak nincs átlaga, legkisebb és legnagyobb értéke, az SQL eredménye `NULL`, és ez nem fér bele egy `int`-be. Ha az üres tábla előfordulhat, kérj `null`-t is megengedő értéket: `MinAsync(b => (int?)b.PublishedYear) ?? 0`, az `AverageAsync`-nél és a `MaxAsync`-nél ugyanígy.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `GET /api/books/stats` | a fenti válasz |
| `GET /api/books/longest` | Dűne, `"shelfCode": "S-030"` |
| Felveszel egy 900 oldalas könyvet 2024-es kiadási évvel, és újra lekéred mindkettőt | a `longest` az új könyv; a statisztikában `bookCount` 41, `averagePages` 306.6, `newestYear` 2024 |
| A szkriptek újrafuttatásával visszaállítod az adatbázist | ismét a fenti válasz |

---

## 4.5 Csoportosítás

**Cél:** a `GET /api/books/genres` végpont műfajonként adja meg a könyvek számát, a példányok számát és az átlagos oldalszámot (egy tizedesjegyre kerekítve), a könyvek száma szerint csökkenő sorrendben, holtverseny esetén a műfaj neve szerint. A `GET /api/books/authors?minBooks=…` szerzőnként adja meg a könyvek számát, de csak azokat a szerzőket, akiknek legalább `minBooks` könyvük van (az alapértelmezés 1).

**Végpontok:**

| Metódus | Útvonal | Mit csinál? | Siker | Hiba |
|---|---|---|---|---|
| `GET` | `/api/books/genres` | műfajonkénti statisztika | 200 | |
| `GET` | `/api/books/authors?minBooks=…` | szerzőnként a könyvek száma | 200 | |

**Kérés:**

```http
GET {{LibraryApi_HostAddress}}/api/books/genres
Accept: application/json
```

**Válasz** (az első két elem):

```text
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8

[
  {
    "genre": "regény",
    "bookCount": 11,
    "totalCopies": 75,
    "averagePages": 352.7
  },
  {
    "genre": "dráma",
    "bookCount": 5,
    "totalCopies": 41,
    "averagePages": 190.4
  },
  …
]
```

> **Új elem: `GroupBy` az adatbázisban**
>
> ```csharp
> return await context.Books
>     .GroupBy(b => b.Genre)
>     .Select(g => new GenreStatsDto
>     {
>         Genre = g.Key,
>         BookCount = g.Count(),
>         TotalCopies = g.Sum(b => b.Copies),
>         AveragePages = Math.Round(g.Average(b => b.Pages), 1)
>     })
>     .OrderByDescending(s => s.BookCount)
>     .ThenBy(s => s.Genre)
>     .ToListAsync();
> ```
>
> A `GroupBy` után minden `g` egy csoport: a `g.Key` a közös érték (itt a műfaj), a `g.Count()`, a `g.Sum()` és a `g.Average()` a csoport elemein számol. Itt a `Select` nem metódust hív, hanem közvetlenül hozza létre a DTO-t, így az egész lekérdezés egyetlen SQL-utasítás lesz:
>
> ```sql
> SELECT [b].[Genre], COUNT(*) AS [BookCount],
>     COALESCE(SUM([b].[Copies]), 0) AS [TotalCopies],
>     ROUND(AVG(CAST([b].[Pages] AS float)), 1) AS [AveragePages]
> FROM [Books] AS [b]
> GROUP BY [b].[Genre]
> ORDER BY COUNT(*) DESC, [b].[Genre]
> ```
>
> Ha a `GroupBy` után `Where` jön (`.Where(g => g.Count() >= minBooks)`), abból az SQL-ben `HAVING COUNT(*) >= @minBooks` lesz: a feltétel a csoportokra vonatkozik, nem az egyes sorokra.

**Működés:**

1. Két új DTO: `GenreStatsDto` (`Genre`, `BookCount`, `TotalCopies`, `AveragePages`) és `AuthorStatsDto` (`Author`, `BookCount`).
2. A `genres` végpont a doboz alapján készül.
3. Az `authors` végpont: `GetAuthorStats(int minBooks = 1)`. A `GroupBy` után a `Where` szűri a csoportokat, a rendezés a könyvek száma szerint csökkenő, azon belül a szerző neve szerint.
4. Keresd meg a konzolban a `GROUP BY` és a `HAVING` sort.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `GET /api/books/genres` | 9 műfaj; regény 11 könyv, 75 példány, 352.7 oldal; utána dráma (5) és ifjúsági (5): a holtversenyben az ábécé dönt |
| ugyanott a vége | fantasy, krimi és vers (3–3–3), végül novella: 2 könyv, 10 példány, 280 oldal |
| `GET /api/books/authors` | 27 szerző |
| `?minBooks=2` | 12 szerző: Jókai Mór 3 könyvvel, utána 11 szerző 2-vel, Agatha Christie-től William Shakespeare-ig |
| `?minBooks=3`, illetve `?minBooks=4` | csak Jókai Mór, illetve üres tömb |

---

## 4.6 A rendelő lekérdezései

**Cél:** a 3.7 feladat `VetClinicApi`-ja lekérdező végpontokat kap. A fejezet záró feladata: új elem nincs benne, a leírás alapján egyedül oldd meg.

**Végpontok:**

| Metódus | Útvonal | Mit csinál? | Siker | Hiba |
|---|---|---|---|---|
| `GET` | `/api/patients?…` | szűrés, rendezés, lapozás (a paramétereket lásd lent) | 200 | 400 |
| `GET` | `/api/patients/search?q=…` | keresés az állat és a gazdi nevében | 200 | 400 |
| `GET` | `/api/patients/species` | fajonkénti statisztika | 200 | |
| `GET` | `/api/patients/owners?minPatients=…` | gazdinként az állatok száma | 200 | |
| `GET` | `/api/patients/oldest` | a legidősebb páciens | 200 | 404 |

A lista paraméterei egy `PatientQuery` osztályban:

| Paraméter | Jelentés |
|---|---|
| `species` | faj, pontos egyezéssel (a 3.7 óta megvan) |
| `vaccinated` | `true` vagy `false` |
| `sort` | `name` (alapértelmezés), `birthdate` vagy `weight`; más érték esetén 400 |
| `desc` | `true` esetén csökkenő sorrend |
| `page`, `pageSize` | lapozás; az oldalméret alapértelmezése 5, legfeljebb 50 |

A holtversenyt az `Id` dönti el. Az `X-Total-Count` fejléc itt is jelzi a találatok számát. A keresés szabályai a 4.1 feladatéi. A `species` végpont fajonként adja meg az állatok számát (`patientCount`), a beoltottak számát (`vaccinatedCount`) és az átlagos testtömeget két tizedesjegyre (`averageWeightKg`), az állatok száma szerint csökkenő, azon belül a faj neve szerinti sorrendben. Az `owners` a 4.5 `authors` végpontjának mintájára készül.

**Kérés:**

```http
GET {{VetClinicApi_HostAddress}}/api/patients/species
Accept: application/json
```

**Válasz:**

```text
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8

[
  {
    "species": "kutya",
    "patientCount": 4,
    "vaccinatedCount": 3,
    "averageWeightKg": 22.64
  },
  {
    "species": "macska",
    "patientCount": 3,
    "vaccinatedCount": 2,
    "averageWeightKg": 3.97
  },
  {
    "species": "nyúl",
    "patientCount": 1,
    "vaccinatedCount": 0,
    "averageWeightKg": 1.85
  },
  …
]
```

Tipp: a beoltottakat a `g.Count(p => p.IsVaccinated)` számolja meg. Az átlagot `double`-ként számold: `g.Average(p => (double)p.WeightKg)`. A `decimal` oszlop átlagát az SQL Server hat tizedesjeggyel adja vissza, és a JSON ezt meg is tartja: kerekítve is `22.640000` lenne a válaszban.

**Ellenőrizd:**

Az adatbázis legyen a kiinduló állapotban (futtasd újra a [`vet-clinic.sql`](data/vet-clinic.sql) szkriptet).

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `GET /api/patients` | a tíz páciens név szerint, `X-Total-Count: 10` |
| `?page=2` | Morzsa, Pamacs, Rex, Tappancs, Villám |
| `?page=3` | üres tömb, `X-Total-Count: 10` |
| `?species=kutya&sort=weight&desc=true` | Rex, Bodri, Villám, Morzsa |
| `?vaccinated=false` | Csőrike, Füles, Pamacs, Villám |
| `?species=macska&vaccinated=true` | Cirmi, Tappancs, `X-Total-Count: 2` |
| `?sort=birthdate&desc=true&page=1&pageSize=3` | a három legfiatalabb: Pamacs, Gombóc, Füles |
| `?sort=age`, illetve `?vaccinated=nem` | `400`, a `Sort`, illetve a `Vaccinated` hibája |
| `/search?q=kiss` | Bodri és Pamacs (Kiss Andrea állatai) |
| `/search?q=mo` | Füles, Gombóc (Molnár Zsófia), Morzsa |
| `/search?q=a` | `400` |
| `/species` | a fenti válasz; a végén papagáj és tengerimalac, 1–1 állattal |
| `/owners?minPatients=2` | Kiss Andrea és Molnár Zsófia, 2–2 állattal |
| `/owners?minPatients=3` | üres tömb |
| `/oldest` | Morzsa, `"birthDate": "2012-11-30"` |
| Az adatbázisban kitörlöd az összes sort (`DELETE FROM Patients;`), és lekéred az `oldest` és a `species` végpontot | `404`, illetve üres tömb |

**Továbbfejlesztési lehetőségek:**

- `minWeight` és `maxWeight` szűrő a listán. Ha mindkettő meg van adva, és a minimum nagyobb, a válasz 400 (`ValidationProblem`).
- `GET /api/patients/unreachable`: a be nem oltott állatok közül azok, amelyek gazdájának nincs telefonszáma. (A `p.OwnerPhone == null` feltételből `IS NULL` lesz.)

---

## Mi a hiba?

Mindegyik kódrészlet egy-egy hibás vagy gyanús végpont a `LibraryApi`-ban. Előbb gondold végig, mi történik, ha elküldöd a kérést (lefordul-e, milyen státuszkódot kapsz, és mi látszik a konzolban), utána próbáld ki, és javítsd ki.

**A)** `GET /api/books/search?q=JÓKAI`:

```csharp
return await context.Books
    .Where(b => b.Title.Contains(q,
        StringComparison.OrdinalIgnoreCase))
    .ToListAsync();
```

**B)** `GET /api/books/long`:

```csharp
[HttpGet("long")]
public async Task<ActionResult<List<Book>>> GetLongBooks()
{
    return await context.Books.Where(b => IsLong(b)).ToListAsync();
}

private static bool IsLong(Book book) => book.Pages > 400;
```

**C)** `GET /api/books/long` egy másik megoldással. Működik, de mi a gond vele egy százezer soros táblánál?

```csharp
List<Book> all = await context.Books.ToListAsync();
return all.Where(b => b.Pages > 400).ToList();
```

**D)** A harmadik oldal ötösével. Mit ír ki a konzol?

```csharp
return await context.Books.Skip(10).Take(5).ToListAsync();
```

**E)** `GET /api/books/average?genre=opera`:

```csharp
[HttpGet("average")]
public async Task<ActionResult<double>> GetAveragePages(string genre)
{
    return await context.Books
        .Where(b => b.Genre == genre)
        .AverageAsync(b => b.Pages);
}
```

**F)** `GET /api/books?genre=vers`:

```csharp
[HttpGet]
public async Task<ActionResult<List<BookDto>>> GetBooks(BookQuery query)
```

## Gyakorló feladatok

1. **Évtizedek.** `GET /api/books/decades`: évtizedenként (1840, 1850 …) a könyvek száma, időrendben. A csoportosítás kulcsa: `b.PublishedYear / 10 * 10`.
2. **Példányszám-szűrő.** A `BookQuery` két új paramétere: `minCopies` és `maxCopies`. Ha a minimum nagyobb a maximumnál, a válasz 400.
3. **Kötelezők műfajonként.** A `genres` végpont válaszában legyen ott a kötelező olvasmányok száma is.
4. **Lapozott válasz objektumban.** Az `X-Total-Count` fejléc helyett a válasz egy objektum legyen: `{ "items": […], "totalCount": 40, "page": 2, "pageSize": 10, "totalPages": 4 }`. Írj hozzá egy `BookPageDto` osztályt. `page` nélkül az 1. oldal jöjjön.
5. **Szerző könyvei.** `GET /api/books/authors/{name}/books`: egy szerző könyvei kiadási év szerint. Ha a szerzőnek nincs könyve a könyvtárban, a válasz 404.
6. **SQL-párhuzam.** Írd meg kézzel SQL-ben a 4.5 két lekérdezését, futtasd le a Visual Studio lekérdezőablakában, és vesd össze az eredményt a végpontok válaszával és a konzolban látott, generált SQL-lel. Az `AVG(Pages)` egész számot ad, a végpont tizedeset: mit csinál másképp a generált SQL?

> **Vizsgaszemmel.** A backend-feladatok végpontjainak nagy része lekérdezés: szűrés egy mezőre, rendezés, darabszám, átlag, „a legnagyobb”, csoportosítás. A LINQ-metódusok ugyanazok, mint a C#-feladatokban, csak `await` és az `Async` végű lezáró metódus kerül melléjük. A feltételt mindig a `ToListAsync` előtt add meg: így az adatbázis szűr, és csak a kért adatok jönnek át. Olvasd el pontosan, mit kér a feladat hibás paraméterre és üres eredményre: a 400 (a kérés hibás), a 404 (nincs ilyen erőforrás) és az üres tömb (a kérés jó, csak nincs találat) három különböző válasz.

---

# 05 – Több tábla: kapcsolatok

| | |
|---|---|
| **Témakör** | idegen kulcs és kapcsolat: egy-a-többhöz (1:N), több-a-többhöz (N:N) kapcsolótáblával; navigációs tulajdonság; újragenerálás `-Force`-szal; `Include`; DTO-ra vetítés a `Select`-ben (`JOIN` és allekérdezés); a JSON-körhivatkozás; beágyazott útvonal (`/api/authors/{id}/books`); `AnyAsync`; validációs attribútum az action paraméterén; üzleti szabály és a `409 Conflict` (`Problem()`); törlés kapcsolódó adatokkal |
| **Előfeltétel** | 04. fejezet; SQL: `PRIMARY KEY`, `FOREIGN KEY`, `JOIN` |
| **Emlékeztető** | [elsődleges és idegen kulcs az SQL Serverben](https://learn.microsoft.com/sql/relational-databases/tables/primary-and-foreign-key-constraints), [`JOIN` az SQL Serverben](https://learn.microsoft.com/sql/relational-databases/performance/joins), [a 409-es státuszkód](https://developer.mozilla.org/docs/Web/HTTP/Reference/Status/409) (MDN) |
| **Becsült idő** | 2 hét (kb. 8 óra) |
| **Mintakód** | [`samples/CH05`](samples/CH05): a `LibraryApi` a fejezet végén; a kiinduló állapota: [`samples/CH04`](samples/CH04) |

Eddig minden adatbázis egyetlen táblából állt. A könyvtár adatbázisában például Jókai Mór neve három sorban is szerepelt: ha valaki egyszer elgépeli, a szerző „kettéválik”, és a szerzőnkénti statisztika hibás lesz. A megoldás a több tábla: a szerzők saját táblába kerülnek, a könyv pedig csak a szerzője azonosítóját tárolja (**idegen kulcs**). Ebben a fejezetben a könyvtár adatbázisa szerzőkkel, tagokkal és kölcsönzésekkel bővül. Egy szerzőnek több könyve is lehet (**egy-a-többhöz**, 1:N). Egy tag sok könyvet kölcsönözhet ki, és egy könyvet sok tag: ez **több-a-többhöz** (N:N) kapcsolat, amelyet egy harmadik tábla, a kölcsönzéseké köt össze, saját adatokkal (mikor vitte el, mikor hozta vissza).

**Olvasnivaló a fejezethez:** [Introduction to relationships](https://learn.microsoft.com/ef/core/modeling/relationships), [Eager Loading of Related Data](https://learn.microsoft.com/ef/core/querying/related-data/eager), [Related Data and Serialization](https://learn.microsoft.com/ef/core/querying/related-data/serialization) és [Cascade Delete](https://learn.microsoft.com/ef/core/saving/cascade-delete) (Microsoft Learn, angolul).

A fejezet végpontjai egy helyen:

| Metódus | Útvonal | Mit csinál? | Siker | Hiba | Feladat |
|---|---|---|---|---|---|
| `GET` | `/api/books/{id}` | egy könyv a szerző nevével | 200 | 404 | 5.1 |
| `POST` | `/api/books` | új könyv a szerző azonosítójával | 201 | 400 | 5.1 |
| `GET` | `/api/authors` | a szerzők a könyveik számával | 200 | | 5.2 |
| `GET` | `/api/authors/{id}` | egy szerző | 200 | 404 | 5.2 |
| `GET` | `/api/authors/{id}/books` | egy szerző könyvei | 200 | 404 | 5.2 |
| `POST` | `/api/authors` | új szerző | 201 | 400 | 5.2 |
| `GET` | `/api/members` | a tagok a kint lévő könyveik számával | 200 | | 5.3 |
| `GET` | `/api/loans?…` | kölcsönzések szűréssel | 200 | | 5.3 |
| `GET` | `/api/loans/{id}` | egy kölcsönzés | 200 | 404 | 5.3 |
| `GET` | `/api/books/most-borrowed?top=…` | a legtöbbször kölcsönzött könyvek | 200 | 400 | 5.3 |
| `POST` | `/api/loans` | kölcsönzés | 201 | 400, 409 | 5.4 |
| `PATCH` | `/api/loans/{id}/return` | a könyv visszahozása | 204 | 404, 409 | 5.4 |
| `DELETE` | `/api/books/{id}` | törlés, ha nincs kölcsönzése | 204 | 404, 409 | 5.5 |
| `DELETE` | `/api/authors/{id}` | törlés, ha nincs könyve | 204 | 404, 409 | 5.5 |

---

## 5.1 Szerzők külön táblában

**Cél:** a [`school-library-v2.sql`](data/school-library-v2.sql) szkript újraépíti a `SchoolLibrary` adatbázist: a szerzők külön táblába kerülnek, és megjelennek a tagok és a kölcsönzések. Újragenerálod az osztályokat, és a `LibraryApi` úgy működik tovább, hogy a kliens alig vesz észre valamit: a könyv válaszában továbbra is ott a szerző neve, mellette új adatként az azonosítója.

Az új adatbázis táblái:

| Tábla | Oszlopok | Kapcsolat |
|---|---|---|
| `Authors` | `Id`, `Name`, `BirthYear` és `Nationality` (mindkettő lehet `NULL`) | |
| `Books` | az eddigiek, de az `Author` szöveg helyett `AuthorId` | `AuthorId` → `Authors.Id` |
| `Members` | `Id`, `Name`, `ClassName` (osztály), `Email` (egyedi) | |
| `Loans` | `Id`, `BookId`, `MemberId`, `LoanDate`, `DueDate` (határidő), `ReturnDate` (`NULL`, amíg a könyv nincs visszahozva) | `BookId` → `Books.Id`, `MemberId` → `Members.Id` |

A könyvek adatai és azonosítói ugyanazok, mint a 3.6 feladat végén. A szkript 27 szerzőt, 14 tagot és 30 kölcsönzést tölt be. A kölcsönzések dátumait a szkript a futtatás napjához viszonyítva számolja ki, így a lejárt kölcsönzések száma bármikor futtatod, ugyanannyi.

**Végpontok:** a meglévő könyvvégpontok, változatlan útvonallal.

**Kérés:**

```http
GET {{LibraryApi_HostAddress}}/api/books/7
Accept: application/json
```

**Válasz:**

```text
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8

{
  "id": 7,
  "title": "A kőszívű ember fiai",
  "authorId": 6,
  "author": "Jókai Mór",
  "publishedYear": 1869,
  "genre": "regény",
  "pages": 520,
  "copies": 9,
  "isCompulsory": true,
  "shelfCode": "R-007"
}
```

> **Új elem: idegen kulcs és navigációs tulajdonság**
>
> Az újragenerált `Book` osztály kapcsolatokat leíró része:
>
> ```csharp
> public int AuthorId { get; set; }
> …
> [ForeignKey("AuthorId")]
> [InverseProperty("Books")]
> public virtual Author Author { get; set; } = null!;
>
> [InverseProperty("Book")]
> public virtual ICollection<Loan> Loans { get; set; } = new List<Loan>();
> ```
>
> - Az `AuthorId` az **idegen kulcs**: a táblában is ez az oszlop van.
> - Az `Author` **navigációs tulajdonság**: ilyen oszlop nincs, az EF Core a kapcsolat alapján tölti ki a szerző objektumával. Rajta keresztül a könyvből elérhető a szerző neve: `book.Author.Name`.
> - A `Loans` gyűjtemény-navigáció: a könyv összes kölcsönzése. Az `Author` osztályban ugyanígy van egy `Books` gyűjtemény.
>
> A navigációs tulajdonságot az EF Core **nem tölti ki magától**. Ha a lekérdezésben a feltétel vagy a rendezés használja (`Where(b => b.Author.Name.Contains(text))`), abból `JOIN` lesz az SQL-ben. Ha viszont a betöltött könyvön akarod elérni, kérned kell: ez az `Include`.

> **Új elem: `Include`**
>
> ```csharp
> Book? book = await context.Books
>     .Include(b => b.Author)
>     .FirstOrDefaultAsync(b => b.Id == id);
> ```
>
> Az `Include(b => b.Author)` a könyvvel együtt betölti a szerzőjét is: az SQL-ben `INNER JOIN [Authors] AS [a] ON [b].[AuthorId] = [a].[Id]` lesz belőle. Nélküle a `book.Author` értéke `null`, és a `ToDto` `book.Author.Name` sora `NullReferenceException`-nel 500-as hibát ad. A `FindAsync` mellé nem írható `Include`, ezért egy könyvet a `FirstOrDefaultAsync` kér le, a feltétellel együtt.

**Működés:**

1. Futtasd le a `school-library-v2.sql` szkriptet a 3.1 feladat lépései szerint. Előtte állítsd le a futó API-t. A szkript törli és újra létrehozza az adatbázist: a korábbi módosításaid elvesznek.
2. Generáld újra az osztályokat a 3.6 feladat parancsával (`-Force`). A `Models` mappában négy osztály lesz: `Author`, `Book`, `Loan`, `Member`; az `ApplicationDbContext` négy `DbSet`-et kap.
3. Fordítsd le a projektet. A hibalista megmutatja, hol használtad a szerző nevét szövegként. Javítsd őket:
   - `BookDto`: új `int AuthorId` tulajdonság az `Author` elé; a `ToDto`-ban `AuthorId = book.AuthorId` és `Author = book.Author.Name`.
   - `BookInputDto`: az `Author` szöveg helyére `int? AuthorId` kerül, `[Required]` attribútummal („A szerző azonosítójának megadása kötelező.”); a `CopyInput`-ban `book.AuthorId = input.AuthorId!.Value`.
   - a keresésben `b.Author.Name.Contains(text)`, a 4.5 szerzőstatisztikájában `GroupBy(b => b.Author.Name)`.
4. A fordító nem talál meg mindent. A 4.2 rendezésében az `OrderBy(b => b.Author)` hiba nélkül lefordul, de nem név szerint rendez (a „Mi a hiba?” A része). Írd át: `b.Author.Name`.
5. Ahol a `ToDto`-t hívod, ott a szerzőnek betöltve kell lennie: a lista (`context.Books.Include(b => b.Author)` legyen a kiinduló lekérdezés), a keresés és a `longest` kapja meg az `Include`-ot, az egy könyvet visszaadó végpont a doboz szerint készüljön.
6. Új könyvnél és módosításnál a szerzőnek léteznie kell. Kérd le: `Author? author = await context.Authors.FindAsync(input.AuthorId);`. Ha `null`, a válasz `ValidationProblem` az `AuthorId` kulccsal („Nincs ilyen azonosítójú szerző.”). Ha megvan, add át a könyvnek: `new Book { Author = author }`, illetve módosításnál `book.Author = author`. Így a válasz `ToDto`-ja eléri a szerző nevét.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `GET /api/books/7` | a fenti válasz, `"authorId": 6` és `"author": "Jókai Mór"` |
| `GET /api/books?sort=author&page=1&pageSize=3` | És aztán nem maradt egy sem, Gyilkosság az Orient expresszen (Agatha Christie), A pragmatikus programozó |
| `GET /api/books/search?q=magda` | Abigél, Az ajtó |
| `GET /api/books/stats` | ugyanaz, mint a 4.4 feladatban: a könyvek nem változtak |
| `POST /api/books`: `Egy magyar nábob`, `"authorId": 6`, 1853, regény, 448 oldal, 3 példány | `201`, a válaszban `"author": "Jókai Mór"` |
| `POST`, `"authorId": 99` | `400`, az `AuthorId` kulcsnál „Nincs ilyen azonosítójú szerző.” |
| `POST` a régi alakban: `"author": "Jókai Mór"`, `authorId` nélkül | `400`, „A szerző azonosítójának megadása kötelező.”: az ismeretlen `author` mezőt a szerver figyelmen kívül hagyja |
| Kiveszed az `Include`-ot az egy könyvet visszaadó végpontból, és lekéred a 7-es könyvet | `500`, `System.NullReferenceException` a `ToDto`-ban; utána tedd vissza |

> **Figyeld meg:** *A pragmatikus programozó* két szerző közös műve. Ebben az adatbázisban a szerzőpáros egyetlen sor az `Authors` táblában, születési év és nemzetiség nélkül (`NULL`). Ha egy könyvnek több szerzője is lehet, a könyv és a szerző között is több-a-többhöz kapcsolat van (Gyakorló feladatok, 5.).

---

## 5.2 A szerzők végpontjai

**Cél:** új controller a szerzőknek. A lista és az egy szerzőt visszaadó végpont mellett a szerző könyveinek száma is szerepel; a szerző könyvei beágyazott útvonalon kérhetők le.

**Végpontok:**

| Metódus | Útvonal | Mit csinál? | Siker | Hiba |
|---|---|---|---|---|
| `GET` | `/api/authors` | a szerzők név szerint, a könyveik számával | 200 | |
| `GET` | `/api/authors/{id}` | egy szerző | 200 | 404 |
| `GET` | `/api/authors/{id}/books` | a szerző könyvei kiadási év szerint | 200 | 404 |
| `POST` | `/api/authors` | új szerző | 201 | 400 |

A bemenet (`AuthorInputDto`): a név kötelező, legfeljebb 60 karakter; a születési év elhagyható, 1000 és 2020 között; a nemzetiség elhagyható, legfeljebb 30 karakter.

**Kérés:**

```http
GET {{LibraryApi_HostAddress}}/api/authors/6
Accept: application/json
```

**Válasz:**

```text
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8

{
  "id": 6,
  "name": "Jókai Mór",
  "birthYear": 1825,
  "nationality": "magyar",
  "bookCount": 3
}
```

> **Új elem: DTO a `Select`-ben**
>
> ```csharp
> private IQueryable<AuthorDto> AuthorDtos() =>
>     context.Authors.Select(a => new AuthorDto
>     {
>         Id = a.Id,
>         Name = a.Name,
>         BirthYear = a.BirthYear,
>         Nationality = a.Nationality,
>         BookCount = a.Books.Count
>     });
> ```
>
> Itt a `Select` nem metódust hív (mint a `ToDto`), hanem közvetlenül hozza létre a DTO-t. Így az EF Core látja, pontosan mely adatok kellenek, és az egészet SQL-re fordítja. Az `a.Books.Count`-ból allekérdezés lesz (`SELECT COUNT(*) FROM [Books] … WHERE [a].[Id] = [b].[AuthorId]`), a navigációs tulajdonsághoz nem kell `Include`.
>
> A metódus `IQueryable<AuthorDto>`-t ad vissza, tehát még nem fut le: a hívó tovább alakíthatja. A lista `AuthorDtos().OrderBy(a => a.Name).ToListAsync()`, egy szerző `AuthorDtos().FirstOrDefaultAsync(a => a.Id == id)`. Így a vetítést csak egyszer kell megírni.

> **Új elem: miért nem az entitást adjuk vissza?**
>
> Ha a végpont az `Author` entitást adja vissza a könyveivel együtt (`context.Authors.Include(a => a.Books)`), a válasz 500:
>
> ```text
> System.Text.Json.JsonException: A possible object cycle was detected. …
> Path: $.Books.Author.Books.Author.Books.Author.Books.Author…
> ```
>
> A szerzőnek vannak könyvei, minden könyvnek van szerzője, akinek vannak könyvei … A JSON-sorosító körbe járna, ezért megáll. `Include` nélkül pedig `"books": []` jön vissza, pedig a szerzőnek három könyve van: ez még rosszabb, mert hibát sem jelez. A DTO-ban te döntöd el, mi kerül a válaszba, ezért nincs benne kör.

> **Új elem: beágyazott útvonal**
>
> A szerző könyvei a szerző útvonala alatt érhetők el: `[HttpGet("{id:int}/books")]`, vagyis `/api/authors/6/books`. Két esetet kell megkülönböztetni: ha a szerző nem létezik, a válasz 404; ha létezik, de nincs könyve, üres tömb. Ezért előbb a szerzőt ellenőrizd:
>
> ```csharp
> if (!await context.Authors.AnyAsync(a => a.Id == id))
> {
>     return NotFound();
> }
> ```
>
> Az `AnyAsync` csak azt kérdezi meg, van-e ilyen sor (`EXISTS`), az adatait nem tölti be.

**Működés:**

1. Új DTO-k a `Dtos` mappában: `AuthorDto` (`Id`, `Name`, `BirthYear`, `Nationality`, `BookCount`) és `AuthorInputDto`. A `BirthYear` mindkettőben `int?`, a `Nationality` `string?`, mert az adatbázisban is lehetnek `NULL`-ok.
2. Új controller: `AuthorsController`, benne az `AuthorDtos()` segédmetódus és a lista, illetve egy szerző végpontja.
3. A szerző könyvei: az `AnyAsync` után `context.Books.Where(b => b.AuthorId == id)`, kiadási év szerint, a `Select`-ben `new BookDto { … }` a 3.5 feladat `ToDto` metódusának mintájára (`Author = b.Author.Name`).
4. `POST`: az új `Author` mentése után a válasz az `AuthorDtos().FirstAsync(a => a.Id == author.Id)` eredménye, `CreatedAtAction`-nel.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `GET /api/authors` | 27 szerző név szerint; az első Agatha Christie (2 könyv), utána Andrew Hunt, David Thomas (1 könyv, `"birthYear": null`) |
| `GET /api/authors/6` | a fenti válasz |
| `GET /api/authors/6/books` | A kőszívű ember fiai (1869), Fekete gyémántok (1870), Az arany ember (1872), és ha az 5.1-ben felvetted, Egy magyar nábob (1853) az elején |
| `GET /api/authors/99`, illetve `/api/authors/99/books` | `404` |
| `POST /api/authors`: `Rejtő Jenő`, 1905, magyar | `201`, `"bookCount": 0`, `Location` az új szerzőre |
| `GET` az új szerző könyveire | `200 OK`, üres tömb: a szerző létezik, csak nincs könyve |
| `POST`: `"name": ""`, `"birthYear": 2100` | `400`, a `Name` és a `BirthYear` hibája |

---

## 5.3 Tagok és kölcsönzések

**Cél:** a tagok és a kölcsönzések lekérdezése. A kölcsönzés válaszában a könyv címe és a tag neve is szerepel, és egy számított adat: lejárt-e a kölcsönzés (még nincs visszahozva, és a határidő elmúlt). A könyvekhez új statisztika jön: melyiket kölcsönözték ki a legtöbbször.

**Végpontok:**

| Metódus | Útvonal | Mit csinál? | Siker | Hiba |
|---|---|---|---|---|
| `GET` | `/api/members` | a tagok név szerint, a kint lévő könyveik számával (`activeLoanCount`) | 200 | |
| `GET` | `/api/loans?…` | kölcsönzések, a legújabb elöl | 200 | |
| `GET` | `/api/loans/{id}` | egy kölcsönzés | 200 | 404 |
| `GET` | `/api/books/most-borrowed?top=…` | a legtöbbször kölcsönzött könyvek; `top` 1 és 20 között, alapértelmezés 5 | 200 | 400 |

A kölcsönzések szűrői, mind elhagyhatók: `memberId` (egy tag kölcsönzései), `active=true` (csak a kint lévők), `overdue=true` (csak a lejártak). A kölcsönzés DTO-ja (`LoanDto`): `id`, `bookId`, `bookTitle`, `memberId`, `memberName`, `loanDate`, `dueDate`, `returnDate`, `isOverdue`.

**Kérés:**

```http
GET {{LibraryApi_HostAddress}}/api/books/most-borrowed
Accept: application/json
```

**Válasz:**

```text
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8

[
  {
    "id": 25,
    "title": "Harry Potter és a bölcsek köve",
    "author": "J. K. Rowling",
    "loanCount": 5
  },
  {
    "id": 2,
    "title": "A Pál utcai fiúk",
    "author": "Molnár Ferenc",
    "loanCount": 4
  },
  {
    "id": 1,
    "title": "Egri csillagok",
    "author": "Gárdonyi Géza",
    "loanCount": 4
  },
  …
]
```

> **Új elem: kapcsolt adatok a `Select`-ben**
>
> ```csharp
> private static IQueryable<LoanDto> ToDtos(IQueryable<Loan> loans)
> {
>     DateOnly today = DateOnly.FromDateTime(DateTime.Today);
>     return loans.Select(l => new LoanDto
>     {
>         Id = l.Id,
>         BookId = l.BookId,
>         BookTitle = l.Book.Title,
>         MemberId = l.MemberId,
>         MemberName = l.Member.Name,
>         LoanDate = l.LoanDate,
>         DueDate = l.DueDate,
>         ReturnDate = l.ReturnDate,
>         IsOverdue = l.ReturnDate == null && l.DueDate < today
>     });
> }
> ```
>
> A `l.Book.Title` és a `l.Member.Name` két `JOIN` lesz, a feltétel pedig az SQL-ben számolódik ki (`CASE WHEN …`). A mai dátum paraméterként megy át. A metódus egy már szűrt lekérdezést kap, és DTO-k lekérdezését adja vissza: a lista `ToDtos(loans).OrderByDescending(l => l.LoanDate)`, egy kölcsönzés `ToDtos(context.Loans).FirstOrDefaultAsync(l => l.Id == id)`.
>
> Gyűjtemény-navigáción feltétellel is lehet számolni: a tag kint lévő könyvei `m.Loans.Count(l => l.ReturnDate == null)`, egy könyv kölcsönzései `b.Loans.Count`. Rendezni is lehet szerinte: `OrderByDescending(b => b.LoanCount)` a vetítés után.

> **Új elem: validáció az action paraméterén**
>
> A query string egyetlen paraméteréhez nem kell külön osztály: a validációs attribútum a paraméter elé is írható.
>
> ```csharp
> [HttpGet("most-borrowed")]
> public async Task<ActionResult<List<BorrowedBookDto>>> GetMostBorrowed(
>     [Range(1, 20, ErrorMessage = "A top értéke 1 és 20 között lehet.")]
>     int top = 5)
> ```
>
> Hibás értéknél az automatikus 400-as válasz `errors` része a paraméter nevét kapja kulcsként: `"top"`.

**Működés:**

1. DTO-k: `MemberDto` (`Id`, `Name`, `ClassName`, `Email`, `ActiveLoanCount`), `LoanDto` a fenti mezőkkel (a `ReturnDate` `DateOnly?`), `BorrowedBookDto` (`Id`, `Title`, `Author`, `LoanCount`).
2. `MembersController` a listával: `Select`-ben `new MemberDto { … }`, név szerint rendezve.
3. `LoansController`: a szűrők `IQueryable<Loan>`-en, a 4.2 feladat mintájára, utána a `ToDtos` és a rendezés. A legújabb kölcsönzés legyen elöl, azonos napon az azonosító döntsön.
4. A `most-borrowed` végpont a `BooksController`-be kerül. A könyveket a kölcsönzések száma szerint csökkenő, azon belül cím szerint rendezd, és a `Take(top)` adja az első `top` darabot.

**Ellenőrizd:**

A dátumok a szkript futtatásának napjához igazodnak, ezért nálad mások lesznek; a darabszámoknak egyezniük kell.

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `GET /api/members` | 14 tag; Kovács Bence `"activeLoanCount": 3`, Takács Bálint 0 |
| `GET /api/loans` | 30 kölcsönzés, az első a 30-as (Dűne, Kovács Bence) |
| `?active=true` | 9 kölcsönzés |
| `?overdue=true` | 3 kölcsönzés: 1984 (Kiss Dominik), Egri csillagok (Horváth Máté), Abigél (Molnár Hanna) |
| `?memberId=3` | Tóth Ádám három kölcsönzése: A pragmatikus programozó (még nála van), Abigél, Egri csillagok |
| `?memberId=3&active=true` | csak A pragmatikus programozó |
| `?memberId=99` | üres tömb |
| `GET /api/loans/24` | Az éhezők viadala, Farkas Zsófi; a határidő ma van, ezért `"isOverdue": false` |
| `GET /api/books/most-borrowed` | Harry Potter (5), A Pál utcai fiúk (4), Egri csillagok (4), A hobbit (3), Abigél (3) |
| `?top=1` | csak a Harry Potter |
| `?top=0`, illetve `?top=21` | `400`, a `top` kulcsnál a saját üzeneted |

---

## 5.4 Kölcsönzés és visszahozás

**Cél:** új kölcsönzés és a könyv visszahozása, a könyvtár szabályai szerint:

- A kölcsönzés napja a mai nap, a határidő 21 nappal később van.
- A könyvnek és a tagnak léteznie kell. Ha nem létezik, a válasz 400 a `BookId`, illetve a `MemberId` kulccsal.
- Egy könyvből annyi lehet kint, ahány példánya van. Ha nincs szabad példány, a válasz 409.
- Egy tagnál egyszerre legfeljebb 3 könyv lehet. Ha már 3 van nála, a válasz 409.
- A visszahozás a mai napot írja a `ReturnDate`-be. Ha a könyvet már visszahozták, a válasz 409.

**Végpontok:**

| Metódus | Útvonal | Mit csinál? | Siker | Hiba |
|---|---|---|---|---|
| `POST` | `/api/loans` | új kölcsönzés; a törzsben `bookId` és `memberId` | 201 | 400, 409 |
| `PATCH` | `/api/loans/{id}/return` | a könyv visszahozása | 204 | 404, 409 |

**Kérés:**

```http
POST {{LibraryApi_HostAddress}}/api/loans
Content-Type: application/json
Accept: application/json

{
  "bookId": 26,
  "memberId": 13
}
```

**Válasz:**

```text
HTTP/1.1 201 Created
Content-Type: application/json; charset=utf-8
Location: http://localhost:5082/api/loans/31

{
  "id": 31,
  "bookId": 26,
  "bookTitle": "1984",
  "memberId": 13,
  "memberName": "Takács Bálint",
  "loanDate": "2026-12-08",   ← a mai nap
  "dueDate": "2026-12-29",   ← 21 nappal később
  "returnDate": null,
  "isOverdue": false
}
```

**Kérés:**

```http
POST {{LibraryApi_HostAddress}}/api/loans
Content-Type: application/json
Accept: application/json

{
  "bookId": 38,
  "memberId": 2
}
```

**Válasz:**

```text
HTTP/1.1 409 Conflict
Content-Type: application/problem+json; charset=utf-8

{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.10",
  "title": "Conflict",
  "status": 409,
  "detail": "Ebből a könyvből nincs szabad példány.",
  "traceId": "00-1435a352b472feddf5772215dd7452fd-9ce4c23a32246b5e-00"   ← nálad más lesz
}
```

> **Új elem: `409 Conflict` és a `Problem()` metódus**
>
> ```csharp
> int bookOut = await context.Loans
>     .CountAsync(l => l.BookId == book.Id && l.ReturnDate == null);
> if (bookOut >= book.Copies)
> {
>     return Problem(detail: "Ebből a könyvből nincs szabad példány.",
>         statusCode: StatusCodes.Status409Conflict);
> }
> ```
>
> A `Problem()` ugyanolyan ProblemDetails-választ készít, mint a `NotFound()` vagy a `ValidationProblem()`, de a státuszkódot és a magyarázatot (`detail`) te adod meg.
>
> Mikor 400 és mikor 409? A **400** azt jelenti, hogy a kérés maga hibás: hiányzik egy adat, rossz a formátuma, vagy nem létező dologra hivatkozik. Ugyanaz a kérés később is hibás lesz. A **409** azt jelenti, hogy a kérés rendben van, de az adatok **jelenlegi állapota** miatt nem teljesíthető: ha visszahoznak egy példányt, ugyanaz a kérés sikerülni fog.

**Működés:**

1. A bemenet: `LoanInputDto`, benne `int? BookId` és `int? MemberId`, mindkettő `[Required]`.
2. A szabályok értékei legyenek állandók a controller elején: `private const int LoanDays = 21;` és `private const int MaxActiveLoans = 3;`.
3. Az action sorrendje: a könyv (`FindAsync`, ha nincs: 400), a tag (ugyanígy), a szabad példány (409), a tag kölcsönzései (409), végül az új `Loan` mentése. A mai nap: `DateOnly.FromDateTime(DateTime.Today)`, a határidő: `today.AddDays(LoanDays)`.
4. A válasz a mentés után a `ToDtos(context.Loans).FirstAsync(l => l.Id == loan.Id)` eredménye, `CreatedAtAction`-nel (az 5.3 feladat `GetLoan` actionjére hivatkozva).
5. A visszahozás: `FindAsync`, 404, ha nincs; 409 („Ezt a könyvet már visszahozták.”), ha a `ReturnDate` már nem `null`; különben a mai nap, mentés, 204.

**Ellenőrizd:**

Az adatbázis legyen a kiinduló állapotban (futtasd újra a szkriptet), és a kéréseket ebben a sorrendben küldd el.

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `POST` 26-os könyv, 13-as tag | a fenti `201`-es válasz, a határidő 21 nap múlva |
| `POST` 38-as könyv, 2-es tag | `409`, nincs szabad példány: A pragmatikus programozó egyetlen példánya Tóth Ádámnál van |
| `POST` 6-os könyv, 1-es tag | `409`, „Egy tagnál egyszerre legfeljebb 3 könyv lehet.”: Kovács Bencénél már 3 van |
| `POST` 99-es könyv, 2-es tag | `400`, `BookId`: „Nincs ilyen azonosítójú könyv.” |
| `POST` 6-os könyv, 99-es tag | `400`, `MemberId`: „Nincs ilyen azonosítójú tag.” |
| `POST` csak `"memberId": 2` | `400`, „A könyv azonosítójának megadása kötelező.” |
| `PATCH /api/loans/29/return` | `204`; utána a `GET /api/loans/29` válaszában a `returnDate` a mai nap |
| Újra `POST` 38-as könyv, 2-es tag | `201`: most már van szabad példány |
| Újra `PATCH /api/loans/29/return` | `409`, „Ezt a könyvet már visszahozták.” |
| `PATCH /api/loans/99/return` | `404` |

---

## 5.5 Törlés, ha vannak kapcsolódó adatok

**Cél:** egy könyv csak akkor törölhető, ha nincs kölcsönzése, egy szerző csak akkor, ha nincs könyve. Különben a válasz 409, magyarázattal.

**Végpontok:**

| Metódus | Útvonal | Mit csinál? | Siker | Hiba |
|---|---|---|---|---|
| `DELETE` | `/api/books/{id}` | a könyv törlése | 204 | 404, 409 |
| `DELETE` | `/api/authors/{id}` | a szerző törlése | 204 | 404, 409 |

Előbb próbáld ki a 3.4 feladatban megírt törlést változatlanul, egy kölcsönzött könyvön (`DELETE /api/books/26`). A válasz 500, a szöveg eleje:

```text
Microsoft.EntityFrameworkCore.DbUpdateException: An error occurred while
saving the entity changes. See the inner exception for details.
 ---> Microsoft.Data.SqlClient.SqlException (0x80131904): The DELETE
statement conflicted with the REFERENCE constraint "FK_Loans_Books". …
```

> **Új elem: az idegen kulcs véd, de a hibát neked kell kezelned**
>
> Az adatbázis nem engedi törölni azt a könyvet, amelyre egy kölcsönzés hivatkozik: ezt az idegen kulcs megkötése (`FK_Loans_Books`) biztosítja. Az adat így biztonságban van, de a kliens egy 500-as hibát kap, amelyből nem derül ki, mit rontott el. Ezért a törlés előtt ellenőrizd a kapcsolatot:
>
> ```csharp
> if (await context.Loans.AnyAsync(l => l.BookId == id))
> {
>     return Problem(
>         detail: "A könyvnek vannak kölcsönzései, ezért nem törölhető.",
>         statusCode: StatusCodes.Status409Conflict);
> }
> ```
>
> Mi legyen a kapcsolódó adatokkal? Három szokásos megoldás van:
>
> - **Tiltás** (ezt választottuk): amíg van kapcsolódó adat, a törlés 409. A kölcsönzési előzmény fontos adat, nem veszhet el.
> - **Kaszkádolt törlés**: a könyvvel együtt a kölcsönzései is törlődnek (az SQL-ben `ON DELETE CASCADE`). Akkor jó, ha a kapcsolódó sorok a szülő nélkül értelmetlenek, például egy rendelés tételei.
> - **Logikai törlés**: a sor megmarad, csak egy jelző (például `IsWithdrawn`) mutatja, hogy már nem él, és a lekérdezések kihagyják (Gyakorló feladatok, 6.).

**Működés:**

1. A könyv törlésében a `FindAsync` és a 404 után jöjjön a doboz ellenőrzése, csak utána a `Remove`.
2. Ugyanígy a szerző törlése az `AuthorsController`-ben: ha van könyve (`context.Books.AnyAsync(b => b.AuthorId == id)`), 409 („A szerzőnek vannak könyvei, ezért nem törölhető.”).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `DELETE /api/books/26` a javítás előtt | `500`, `DbUpdateException` |
| `DELETE /api/books/26` a javítás után | `409`, a `detail`-ben a magyarázat |
| `DELETE /api/books/40` (nincs kölcsönzése) kétszer | `204`, majd `404` |
| `DELETE /api/authors/6` | `409`: Jókai Mórnak vannak könyvei |
| Felveszel egy szerzőt, és kétszer törlöd | `204`, majd `404` |

---

## 5.6 A rendelő gazdái és rendelési alkalmai

**Cél:** a rendelő adatbázisa is több táblás lesz: a gazdik külön táblába kerülnek, és új tábla tárolja a rendelési alkalmakat. A fejezet záró feladata: új elem nincs benne, a leírás alapján egyedül oldd meg.

Futtasd le a [`vet-clinic-v2.sql`](data/vet-clinic-v2.sql) szkriptet, és generáld újra a `VetClinicApi` osztályait (`-Force`). Az új táblák:

| Tábla | Oszlopok | Kapcsolat |
|---|---|---|
| `Owners` | `Id`, `Name`, `Phone` (lehet `NULL`) | |
| `Patients` | az eddigiek, de a gazdi neve és telefonszáma helyett `OwnerId` | `OwnerId` → `Owners.Id` |
| `Visits` | `Id`, `PatientId`, `VisitDate`, `Reason` (a rendelés oka), `Fee` (díj, forintban) | `PatientId` → `Patients.Id` |

A szkript 9 gazdit, 10 pácienst és 17 rendelési alkalmat tölt be. Igazítsd a meglévő kódot az új szerkezethez:

- `PatientDto`: `OwnerId`, `OwnerName` és `OwnerPhone`, az utóbbi kettő a kapcsolt gazditól.
- `PatientInputDto`: a gazdi neve és telefonszáma helyett `int? OwnerId`, kötelező; ha nincs ilyen gazdi, 400 az `OwnerId` kulccsal.
- A keresés a gazdi nevében: `p.Owner.Name.Contains(text)`.
- A `/api/patients/owners` végpontot töröld: a gazdik saját controllert kapnak.
- Páciens csak akkor törölhető, ha nincs rendelési alkalma, különben 409.

**Végpontok** (az új és a megváltozott végpontok):

| Metódus | Útvonal | Mit csinál? | Siker | Hiba |
|---|---|---|---|---|
| `GET` | `/api/owners` | a gazdik név szerint, az állataik számával (`patientCount`) és az összes rendelési díjjal (`totalFees`) | 200 | |
| `GET` | `/api/owners/{id}` | egy gazdi | 200 | 404 |
| `GET` | `/api/owners/{id}/patients` | a gazdi állatai név szerint | 200 | 404 |
| `POST` | `/api/owners` | új gazdi (név kötelező, legfeljebb 60 karakter; telefonszám legfeljebb 20) | 201 | 400 |
| `DELETE` | `/api/owners/{id}` | törlés, ha nincs állata | 204 | 404, 409 |
| `GET` | `/api/patients/{id}/visits` | a páciens rendelési alkalmai időrendben | 200 | 404 |
| `DELETE` | `/api/patients/{id}` | törlés, ha nincs rendelési alkalma | 204 | 404, 409 |
| `GET` | `/api/visits/{id}` | egy rendelési alkalom | 200 | 404 |
| `POST` | `/api/visits` | új rendelési alkalom | 201 | 400 |

A rendelési alkalom DTO-ja (`VisitDto`): `id`, `patientId`, `patientName`, `visitDate`, `reason`, `fee`. A bemenet szabályai: a páciens azonosítója kötelező, és ilyen páciensnek léteznie kell; a dátum kötelező, és nem lehet a jövőben; az ok kötelező, legfeljebb 100 karakter; a díj kötelező, 0 és 500 000 Ft között. Minden hiba 400, a megfelelő kulccsal.

**Kérés:**

```http
GET {{VetClinicApi_HostAddress}}/api/owners/1
Accept: application/json
```

**Válasz:**

```text
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8

{
  "id": 1,
  "name": "Kiss Andrea",
  "phone": "+36 30 123 4567",
  "patientCount": 2,
  "totalFees": 61500
}
```

Tipp: a gazdi összes díja két kapcsolaton át számolható: `o.Patients.SelectMany(p => p.Visits).Sum(v => v.Fee)`. A `SelectMany` a páciensek rendelési listáit egyetlen listává fűzi össze.

**Ellenőrizd:**

Az adatbázis legyen a kiinduló állapotban.

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `GET /api/owners` | 9 gazdi; az első Balogh István (1 állat, 60 000 Ft), az utolsó Vass Dóra (0 állat, 0 Ft); Lakatos Éva: 1 állat, 0 Ft |
| `/api/owners/1/patients` | Bodri, Pamacs |
| `/api/owners/9/patients` | üres tömb |
| `/api/owners/99/patients` | `404` |
| `/api/patients/4/visits` | Morzsa négy alkalma: vérvétel, kontroll, fogkőeltávolítás, éves oltás |
| `/api/patients/7/visits` | üres tömb: Csőrike még nem volt rendelésen |
| `GET /api/patients/6` | Rex, `"ownerName": "Szűcs Gábor"` |
| `/api/patients/search?q=kiss` | Bodri, Pamacs |
| `POST /api/visits`: Csőrike (7), mai vagy korábbi dátum, csőrvágás, 4500 Ft | `201`; utána a `/api/owners/6` válaszában `"totalFees": 4500` |
| `POST /api/visits` holnapi dátummal | `400`, `VisitDate`: „A dátum nem lehet a jövőben.” |
| `POST /api/visits` a 99-es pácienssel | `400`, `PatientId` |
| `DELETE /api/patients/7` (most már van rendelési alkalma) | `409` |
| `DELETE /api/owners/1` | `409` |
| `DELETE /api/owners/9` kétszer | `204`, majd `404` |
| `POST /api/patients` a 99-es gazdival | `400`, `OwnerId` |

**Továbbfejlesztési lehetőségek:**

- `GET /api/owners/{id}/visits`: a gazdi összes állatának összes rendelési alkalma, időrendben, az állat nevével.
- `GET /api/visits?from=…&to=…`: a rendelési alkalmak egy időszakban; a válasz `X-Total-Fees` fejlécében az időszak bevétele.

---

## Mi a hiba?

Mindegyik kódrészlet a `LibraryApi` egy-egy hibás változata, az 5. fejezet adatbázisán. Előbb gondold végig, mi történik, utána próbáld ki, és javítsd ki.

**A)** `GET /api/books?sort=author&pageSize=3&page=1`. Lefordul? Mit kapsz? (Nézd meg a konzolban az `ORDER BY` sort.)

```csharp
"author" => query.Desc ? books.OrderByDescending(b => b.Author)
                       : books.OrderBy(b => b.Author),
```

**B)** `GET /api/books/7`:

```csharp
Book? book = await context.Books.FindAsync(id);
if (book is null)
{
    return NotFound();
}
return ToDto(book);
```

**C)** `GET /api/authors/6/full`:

```csharp
[HttpGet("{id:int}/full")]
public async Task<ActionResult<Author>> GetAuthorWithBooks(int id)
{
    Author? author = await context.Authors
        .Include(a => a.Books)
        .FirstOrDefaultAsync(a => a.Id == id);
    …
    return author;
}
```

**D)** Ugyanez `Include` nélkül. Mit tartalmaz a válasz `books` része?

**E)** `DELETE /api/members/1`:

```csharp
Member? member = await context.Members.FindAsync(id);
if (member is null)
{
    return NotFound();
}
context.Members.Remove(member);
await context.SaveChangesAsync();
return NoContent();
```

**F)** `POST /api/books` érvényes adatokkal. Mit kapsz válaszul, és mi van utána az adatbázisban?

```csharp
if (!await context.Authors.AnyAsync(a => a.Id == input.AuthorId))
{
    …
}
Book book = new();
CopyInput(input, book);
context.Books.Add(book);
await context.SaveChangesAsync();
return CreatedAtAction(nameof(GetBook), new { id = book.Id },
    ToDto(book));
```

## Gyakorló feladatok

1. **Egy tag kölcsönzései.** `GET /api/members/{id}/loans`: beágyazott útvonal a tag kölcsönzéseihez, a legújabb elöl. Ha nincs ilyen tag, 404.
2. **Új tag.** `POST /api/members`. Az e-mail-cím egyedi: ha már van ilyen tag, a válasz 409. Próbáld ki az ellenőrzés nélkül is: mit válaszol a szerver, ha ugyanazt a címet kétszer küldöd el? A `201` `Location` fejlécéhez kell egy `GET /api/members/{id}` is.
3. **Késők.** `GET /api/members/late`: azok a tagok, akik valaha a határidő után hoztak vissza könyvet, a késések számával, csökkenő sorrendben.
4. **Hosszabbítás.** `PATCH /api/loans/{id}/extend`: a határidő 14 nappal kitolódik. Lejárt vagy már visszahozott kölcsönzésnél 409. Egy kölcsönzés csak egyszer hosszabbítható: ehhez új oszlop kell (`IsExtended BIT NOT NULL DEFAULT 0`), írd meg az `ALTER TABLE` utasítást, és generáld újra az osztályokat.
5. **Több szerző.** Írj szkriptet, amely a könyv és a szerző közötti kapcsolatot több-a-többhöz kapcsolattá alakítja: új `BookAuthors` tábla (`BookId`, `AuthorId`, a kettő együtt az elsődleges kulcs), a `Books` táblából pedig kikerül az `AuthorId`. A sorrend: új tábla, a meglévő párok átmásolása (`INSERT … SELECT`), az idegen kulcs törlése, végül az oszlopé. Az osztályokat egy új, üres projektbe generáld (a `LibraryApi` kódja az `AuthorId`-re épül, utána nem fordulna), és nézd meg, hogyan jelenik meg a kapcsolat a `Book` és az `Author` osztályban.
6. **Selejtezés.** A `Books` tábla új oszlopa: `IsWithdrawn BIT NOT NULL DEFAULT 0`. A könyv törlése ne töröljön, csak jelölje selejtezettnek, és a selejtezett könyvek ne jelenjenek meg a listákban és a keresésben. Döntsd el, és írd le: beleszámítanak-e a statisztikába és a szerző könyveinek számába, kölcsönözhetők-e, és selejtezhető-e olyan könyv, amelynek egy példánya kint van.

> **Vizsgaszemmel.** Több táblás adatbázisnál a végpontok legtöbbször a kapcsolt adatot is kérik: a könyv mellett a szerző nevét, a kölcsönzés mellett a könyv címét. Erre két eszközöd van: az `Include`, ha az entitással dolgozol tovább, és a `Select`-be írt DTO, ha az adat csak a válaszhoz kell. Az utóbbi a biztosabb: nem felejtheted le a kapcsolt adatot, és körhivatkozás sem lehet belőle. Az entitást ne add vissza közvetlenül. Minden végpontnál gondold végig a hibás eseteket is: nem létező azonosító (404 vagy 400), szabálysértés (409), és tudd megindokolni, melyik mikor jár.

---

# 06 – Code-first és migráció

| | |
|---|---|
| **Témakör** | code-first: entitásosztályok és `DbContext` kézzel; az EF Core konvenciói (kulcs, idegen kulcs, kapcsolat, oszloptípus); migráció (`Add-Migration`, `Update-Database`, `Remove-Migration`, `Drop-Database`); a `Migrations` mappa és a `__EFMigrationsHistory` tábla; egy-az-egyhez (1:1), egy-a-többhöz (1:N) és több-a-többhöz (N:N) kapcsolat konvencióval; egyedi index (`[Index]`); Fluent API (`OnModelCreating`, `HasCheckConstraint`, `OnDelete`); kezdőadatok (`UseSeeding`); N:N kapcsolat kezelése a navigáción át; a vizsgaremek adatbázis-mellékletei (`Script-Migration`, adatbázismodell-diagram, dump) |
| **Előfeltétel** | 05. fejezet; C#: osztály, `List<T>`, attribútum |
| **Emlékeztető** | [SQL Server-adattípusok](https://learn.microsoft.com/sql/t-sql/data-types/data-types-transact-sql), [`CHECK` megkötés](https://learn.microsoft.com/sql/relational-databases/tables/create-check-constraints), [egyedi index](https://learn.microsoft.com/sql/relational-databases/indexes/create-unique-indexes) |
| **Becsült idő** | 2 hét (kb. 8 óra) |
| **Mintakód** | [`samples/CH06`](samples/CH06): a `RoomBookingApi` a fejezet végén |

Az eddigi fejezetekben kész adatbázisból indultunk ki, és az EF Core generálta hozzá az osztályokat (database-first). Most fordítva dolgozunk: megírod a C#-osztályokat, és az EF Core készíti el belőlük az adatbázist. Ez a **code-first** megközelítés. Ha később változik egy osztály, az EF Core egy **migrációban** írja le, mit kell módosítani az adatbázison, és ezt a migrációt bármelyik gépen le lehet futtatni: így a csapat minden tagjának ugyanolyan adatbázisa lesz. A vizsgaremekhez ez kényelmes út, a helyszíni vizsgán viszont kész szkriptet kapsz, ott a database-first a gyorsabb.

A fejezet egy iskolai teremfoglaló API-t épít fel: termek, foglalások, felszerelések (projektor, interaktív tábla …) és az osztályok osztálytermei.

**Olvasnivaló a fejezethez:** [Migrations Overview](https://learn.microsoft.com/ef/core/managing-schemas/migrations/), [Creating and Configuring a Model](https://learn.microsoft.com/ef/core/modeling/), [Introduction to relationships](https://learn.microsoft.com/ef/core/modeling/relationships) és [Data Seeding](https://learn.microsoft.com/ef/core/modeling/data-seeding) (Microsoft Learn, angolul).

A migrációs parancsok egy helyen. A jegyzet a Visual Studio *Package Manager Console*-ját használja; a jobb oszlop ugyanaz parancssorból (ehhez egyszer telepíteni kell az eszközt: `dotnet tool install --global dotnet-ef`):

| Package Manager Console | .NET CLI | Mit csinál? |
|---|---|---|
| `Add-Migration Név` | `dotnet ef migrations add Név` | új migráció a modell változásaiból |
| `Update-Database` | `dotnet ef database update` | lefuttatja a még nem alkalmazott migrációkat |
| `Update-Database Név` | `dotnet ef database update Név` | visszaáll a megadott migráció utáni állapotra |
| `Remove-Migration` | `dotnet ef migrations remove` | törli az utolsó, még nem alkalmazott migrációt |
| `Drop-Database` | `dotnet ef database drop` | törli az adatbázist |
| `Script-Migration` | `dotnet ef migrations script` | SQL-szkript a migrációkból |

---

## 6.1 A modell

**Cél:** új projekt: `RoomBookingApi`. Megírod a terem (`Room`) és a foglalás (`Booking`) osztályát, és az `ApplicationDbContext`-et. Adatbázis még nincs: azt a 6.2 feladat hozza létre.

> **Új elem: az EF Core konvenciói**
>
> ```csharp
> public class Room
> {
>     public int Id { get; set; }
>
>     [StringLength(30)]
>     public string Name { get; set; } = "";
>
>     public int Capacity { get; set; }
>
>     public List<Booking> Bookings { get; set; } = [];
> }
>
> public class Booking
> {
>     public int Id { get; set; }
>     public int RoomId { get; set; }
>     public Room Room { get; set; } = null!;
>     public DateOnly Date { get; set; }
>     public TimeOnly StartTime { get; set; }
>     public TimeOnly EndTime { get; set; }
>     [StringLength(100)]
>     public string Title { get; set; } = "";
>     [StringLength(60)]
>     public string BookedBy { get; set; } = "";
> }
> ```
>
> Az EF Core külön beállítás nélkül, **konvenciók** alapján érti meg az osztályokat:
>
> | A C#-ban | Az adatbázisban |
> |---|---|
> | `Id` nevű `int` tulajdonság | elsődleges kulcs, `IDENTITY`: az adatbázis adja |
> | `RoomId` és mellette a `Room` navigáció | idegen kulcs a `Rooms` táblára |
> | `List<Booking> Bookings` a `Room`-ban | egy-a-többhöz kapcsolat (egy teremnek sok foglalása) |
> | `string` | `nvarchar(max) NOT NULL`; `[StringLength(30)]` mellett `nvarchar(30)` |
> | `string?`, `int?` | `NULL` is lehet |
> | `int`, `bool`, `decimal` | `int`, `bit`, `decimal(18,2)` |
> | `DateOnly`, `TimeOnly`, `DateTime` | `date`, `time`, `datetime2` |
> | `DbSet<Room> Rooms` a contextben | a tábla neve: `Rooms` |
>
> A `= null!` a `Room` navigáció mellett azt jelzi a fordítónak, hogy az értéket az EF Core adja majd, ezért ne figyelmeztessen a hiányára.

**Működés:**

1. Új projekt: `RoomBookingApi` (a beállítások az 1.1 szerint), a két NuGet-csomaggal a 3.2 feladatból.
2. A `Models` mappába írd meg a két osztályt a doboz alapján.
3. A `Data` mappába kerül a context. Most nem generálod, hanem megírod:

```csharp
public class ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Room> Rooms { get; set; }

    public DbSet<Booking> Bookings { get; set; }
}
```

4. Az `appsettings.json` kapcsolati szövege a 3.2 feladatéhoz hasonló, de az adatbázis neve `RoomBooking`. A `Program.cs`-ben ugyanúgy regisztráld a contextet, mint a 3.2 feladatban.
5. Fordítsd le a projektet. Hibának nem szabad lennie; az adatbázis még nem létezik.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Lefordítod a projektet | `0 Error(s)` |
| Megnézed a *SQL Server Object Explorerben* a LocalDB adatbázisait | `RoomBooking` még nincs: a fordítás nem hoz létre adatbázist |

---

## 6.2 Az első migráció

**Cél:** az EF Core a modellből létrehozza az adatbázist. Utána a teremhez új adat kerül, az emelet (`Floor`), és ezt egy második migráció viszi át az adatbázisba. Közben elkészül a termek controllere is.

**Végpontok:**

| Metódus | Útvonal | Mit csinál? | Siker | Hiba |
|---|---|---|---|---|
| `GET` | `/api/rooms` | a termek név szerint | 200 | |
| `GET` | `/api/rooms/{id}` | egy terem | 200 | 404 |
| `POST` | `/api/rooms` | új terem | 201 | 400 |

> **Új elem: migráció**
>
> A *Package Manager Console*-ban:
>
> ```powershell
> Add-Migration InitialCreate
> Update-Database
> ```
>
> Az `Add-Migration` összeveti a modellt az előző állapottal, és a különbséget egy C#-osztályba írja a `Migrations` mappában (`‹időbélyeg›_InitialCreate.cs`). Ennek `Up` metódusa elvégzi a változtatást, a `Down` visszacsinálja:
>
> ```csharp
> migrationBuilder.CreateTable(
>     name: "Rooms",
>     columns: table => new
>     {
>         Id = table.Column<int>(type: "int", nullable: false)
>             .Annotation("SqlServer:Identity", "1, 1"),
>         Name = table.Column<string>(type: "nvarchar(30)",
>             maxLength: 30, nullable: false),
>         Capacity = table.Column<int>(type: "int", nullable: false)
>     },
>     constraints: table =>
>     {
>         table.PrimaryKey("PK_Rooms", x => x.Id);
>     });
> ```
>
> Az `ApplicationDbContextModelSnapshot.cs` a modell aktuális állapota: a következő `Add-Migration` ehhez hasonlít. Az `Update-Database` lefuttatja a még nem alkalmazott migrációkat, és mindegyiket beírja az adatbázis `__EFMigrationsHistory` táblájába: ebből tudja, hol tart az adatbázis.
>
> A migráció a projekt része, ugyanúgy verziókezelésbe kerül, mint a többi forrásfájl. Kézzel csak akkor írd át, ha pontosan tudod, mit csinálsz.

**Működés:**

1. Add ki a két parancsot. Az `Update-Database` végén ezt kell látnod: `Applying migration '‹időbélyeg›_InitialCreate'.`, majd `Done.`
2. Az *SQL Server Object Explorerben* frissítsd a listát: megjelent a `RoomBooking` adatbázis, benne a `Rooms`, a `Bookings` és a `__EFMigrationsHistory` tábla.
3. DTO-k: `RoomDto` (`Id`, `Name`, `Capacity`) és `RoomInputDto` (a név kötelező, legfeljebb 30 karakter; a férőhely kötelező, 1 és 500 között). `RoomsController` a három végponttal, az eddigi minták szerint. Vegyél fel két termet: `Informatika 1` (16 fő) és `Díszterem` (120 fő).
4. Most bővítsd a `Room` osztályt egy `int Floor` tulajdonsággal (a `Capacity` elé). Indítsd el az API-t migráció nélkül, és kérd le a termeket. Mit kapsz? (a „Mi a hiba?” A része)
5. Add ki a következő migrációt: `Add-Migration AddRoomFloor`, majd `Update-Database`. Nézd meg a migrációs fájlt: a meglévő sorok `0`-t kapnak az új oszlopba (`defaultValue: 0`).
6. A DTO-kba is vedd fel az emeletet (`Floor`, a bemenetben `[Range(-1, 4)]`, „Az emelet -1 és 4 között lehet.”; nem kötelező, a 0 a földszint).

> **Figyeld meg:** a `Remove-Migration` csak a még nem alkalmazott migrációt törli. Ha az `AddRoomFloor` már lefutott, a parancs hibát ad:
>
> ```text
> The migration '…_AddRoomFloor' has already been applied to the
> database. Revert it and try again.
> ```
>
> Előbb állítsd vissza az adatbázist az előző migráció állapotára (`Update-Database InitialCreate`: ez a `Down` metódust futtatja), és utána törölheted. Ha egy migráció már a csapattársaid gépén is lefutott, ne töröld: a hibát egy újabb migrációval javítsd.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `Update-Database` az első migráció után | `Done.`; az adatbázisban a két tábla és a `__EFMigrationsHistory` |
| `POST /api/rooms`: `Informatika 1`, 16 fő | `201`, `Location: …/api/rooms/1` |
| `GET /api/rooms` | a két terem név szerint: Díszterem, Informatika 1 |
| A `Floor` felvétele után, migráció nélkül, `GET /api/rooms/1` | `500`, `Invalid column name 'Floor'.` |
| Migráció nélkül `Update-Database` | hiba: `… has pending changes. Add a new migration …` |
| `Add-Migration AddRoomFloor`, `Update-Database`, `GET /api/rooms` | a két terem `"floor": 0`-val |
| `SELECT * FROM __EFMigrationsHistory` | két sor: az `InitialCreate` és az `AddRoomFloor`, mellettük a `10.0.x` verzió |

---

## 6.3 Kapcsolatok és megkötések

**Cél:** a modell két új osztályt kap. A felszerelések (`Equipment`) és a termek között több-a-többhöz kapcsolat van: egy teremben több felszerelés lehet, egy felszerelésfajta több teremben is. Az osztályok (`SchoolClass`) és a termek között egy-az-egyhez kapcsolat van: egy osztálynak legfeljebb egy osztályterme van, és egy terem legfeljebb egy osztályé. Közben megkötések is kerülnek az adatbázisba: egyedi nevek, és a foglalás vége a kezdete után legyen.

> **Új elem: 1:1 és N:N kapcsolat konvencióval**
>
> ```csharp
> [Index(nameof(Name), IsUnique = true)]
> public class Equipment
> {
>     public int Id { get; set; }
>
>     [StringLength(40)]
>     public string Name { get; set; } = "";
>
>     public List<Room> Rooms { get; set; } = [];
> }
>
> [Index(nameof(Name), IsUnique = true)]
> public class SchoolClass
> {
>     public int Id { get; set; }
>
>     [StringLength(10)]
>     public string Name { get; set; } = "";
>
>     public int? HomeroomId { get; set; }
>
>     public Room? Homeroom { get; set; }
> }
> ```
>
> A `Room` osztály két új navigációt kap: `public List<Equipment> Equipment { get; set; } = [];` és `public SchoolClass? HomeroomClass { get; set; }`, és ugyanúgy `[Index(nameof(Name), IsUnique = true)]` attribútumot.
>
> - **N:N:** ha mindkét osztályban a másik listája szerepel, az EF Core magától létrehoz egy **kapcsolótáblát** (`EquipmentRoom`, oszlopai `EquipmentId` és `RoomsId`, a kettő együtt az elsődleges kulcs). Osztályt nem kell írnod hozzá.
> - **1:1:** a `SchoolClass` tárolja az idegen kulcsot (`HomeroomId`), a `Room` csak a visszafelé mutató navigációt (`HomeroomClass`). Az EF Core egyedi indexet tesz a `HomeroomId`-ra, így egy terem nem lehet két osztály osztályterme. Mivel a kulcs `int?`, olyan osztály is lehet, amelynek nincs saját terme.
> - **Egyedi index:** az `[Index(nameof(Name), IsUnique = true)]` miatt két terem (felszerelés, osztály) neve nem egyezhet.

> **Új elem: Fluent API**
>
> Amit attribútummal nem lehet leírni, azt a context `OnModelCreating` metódusában adod meg:
>
> ```csharp
> protected override void OnModelCreating(ModelBuilder modelBuilder)
> {
>     modelBuilder.Entity<Booking>(entity =>
>     {
>         entity.ToTable(t => t.HasCheckConstraint(
>             "CK_Bookings_EndAfterStart", "[EndTime] > [StartTime]"));
>         entity.HasOne(b => b.Room)
>             .WithMany(r => r.Bookings)
>             .OnDelete(DeleteBehavior.Restrict);
>     });
> }
> ```
>
> - A `HasCheckConstraint` egy SQL `CHECK` megkötést tesz a táblára: az adatbázis nem fogad el olyan foglalást, amelynek a vége nem a kezdete után van.
> - Az `OnDelete(DeleteBehavior.Restrict)` felülírja a konvenciót. Kötelező kapcsolatnál az EF Core alapból **kaszkádolt törlést** állít be (nézd meg az `InitialCreate`-ben: `onDelete: ReferentialAction.Cascade`): egy terem törlésével a foglalásai is törlődnének. Így viszont az adatbázis nem engedi törölni azt a termet, amelyhez foglalás tartozik (5.5).

**Működés:**

1. Írd meg az `Equipment` és a `SchoolClass` osztályt, és bővítsd a `Room`-ot a doboz szerint. Az `[Index]` attribútumhoz kell a `using Microsoft.EntityFrameworkCore;` sor.
2. A contextbe két új `DbSet`: `Equipment` és `SchoolClasses`, és az `OnModelCreating` a második doboz szerint.
3. `Add-Migration AddEquipmentAndClasses`. Nézd végig a migrációt, mielőtt lefuttatod: keresd meg benne az `EquipmentRoom` táblát, az egyedi indexeket (`unique: true`) és a `CHECK` megkötést.
4. `Update-Database`, majd nézd meg a táblákat az *SQL Server Object Explorerben*.

**Képernyőkép:** az `Update-Database` a *Package Manager Console*-ban. A képen üres adatbázison fut, ezért mindhárom migráció lefut; nálad csak az `AddEquipmentAndClasses`.

<p class="figure"><img class="shot" src="img/shot_vs_pmc_update.png" alt="Package Manager Console: Update-Database, Build succeeded, Applying migration sorok, Done." width="650"></p>

① a parancs\
② a migráció előtt az EF Core zárolja az adatbázist, hogy egyszerre csak egy migráció fusson\
③ a migrációk időrendben; minden üzenet kétszer jelenik meg, ez nem hiba\
④ `Done.`: kész

**Képernyőkép:** a `Migrations` mappa.

<p class="figure"><img class="shot" src="img/shot_vs_migrations_folder.png" alt="Solution Explorer: a Migrations mappában három migráció és a ModelSnapshot fájl" width="260"></p>

① a migrációk; a név eleje a létrehozás időpontja\
② a modell pillanatképe (`ApplicationDbContextModelSnapshot.cs`)

**Képernyőkép:** az adatbázis az *SQL Server Object Explorer*ben (*View → SQL Server Object Explorer*). A gép neve kitakarva.

<p class="figure"><img class="shot" src="img/shot_vs_ssox.png" alt="SQL Server Object Explorer: a LocalDB alatt a RoomBooking adatbázis táblái" width="320"></p>

① a LocalDB: `(localdb)\MSSQLLocalDB`\
② a `RoomBooking` adatbázis\
③ `__EFMigrationsHistory`: a lefuttatott migrációk listája\
④ a modell táblái; az `EquipmentRoom` a kapcsolótábla

**Képernyőkép:** az `__EFMigrationsHistory` tartalma (jobb kattintás a táblán, *View Data*).

<p class="figure"><img class="shot" src="img/shot_vs_migrations_history.png" alt="Az __EFMigrationsHistory tábla adatai: MigrationId és ProductVersion oszlop" width="360"></p>

① `MigrationId`: a lefuttatott migrációk neve\
② `ProductVersion`: az EF Core verziója, amellyel lefutottak

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az adatbázis táblái | `Bookings`, `Equipment`, `EquipmentRoom`, `Rooms`, `SchoolClasses`, `__EFMigrationsHistory` |
| Az `EquipmentRoom` tábla | két oszlop (`EquipmentId`, `RoomsId`), mindkettő idegen kulcs, együtt az elsődleges kulcs |
| A migrációban a `SchoolClasses` indexe | `IX_SchoolClasses_HomeroomId`, `unique: true`, `filter: "[HomeroomId] IS NOT NULL"`: a `NULL` többször is szerepelhet |
| A `Bookings` tábla idegen kulcsa a migrációban | `onDelete: ReferentialAction.Restrict` |
| `POST /api/rooms` a már meglévő `Díszterem` névvel | `500`, `Cannot insert duplicate key row …` (`IX_Rooms_Name`): az adatbázis véd, a 6.4 feladatban az API is ellenőrizni fogja |

---

## 6.4 Kezdőadatok és lekérdezések

**Cél:** az adatbázis kezdőadatokkal töltődik fel (10 terem, 6 felszerelésfajta, 7 osztály, 10 foglalás), a termek válaszában pedig ott a felszereléseik listája és az osztály, amelynek ez az osztályterme. A felszerelés a teremhez rendelhető és elvehető tőle.

**Végpontok:**

| Metódus | Útvonal | Mit csinál? | Siker | Hiba |
|---|---|---|---|---|
| `GET` | `/api/rooms?equipment=…&minCapacity=…` | a termek név szerint, szűrhetők felszerelésre és legkisebb férőhelyre | 200 | |
| `GET` | `/api/rooms/{id}` | egy terem | 200 | 404 |
| `POST` | `/api/rooms` | új terem; ha már van ilyen nevű, 409 | 201 | 400, 409 |
| `GET` | `/api/equipment` | a felszerelések név szerint, és hány teremben vannak | 200 | |
| `POST` | `/api/rooms/{id}/equipment/{equipmentId}` | a felszerelés hozzárendelése a teremhez | 204 | 404, 409 |
| `DELETE` | `/api/rooms/{id}/equipment/{equipmentId}` | a felszerelés elvétele | 204 | 404 |

**Kérés:**

```http
GET {{RoomBookingApi_HostAddress}}/api/rooms/1
Accept: application/json
```

**Válasz:**

```text
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8

{
  "id": 1,
  "name": "Díszterem",
  "floor": 0,
  "capacity": 120,
  "homeroomClass": null,
  "equipment": [
    "hangosítás",
    "projektor",
    "zongora"
  ]
}
```

> **Új elem: kezdőadatok a `UseSeeding`-gel**
>
> A kezdőadatokat egy statikus osztály tölti be (`Data/SeedData.cs`), ha az adatbázis még üres. A kapcsolatokat a navigációkon át adod meg, azonosítók nélkül: az EF Core kitalálja, milyen sorrendben kell beszúrni a sorokat.
>
> ```csharp
> public static void Fill(ApplicationDbContext context)
> {
>     if (context.Rooms.Any())
>     {
>         return;
>     }
>     Equipment projector = new() { Name = "projektor" };
>     …
>     Room hall = new() { Name = "Díszterem", Floor = 0, Capacity = 120,
>         Equipment = [projector, sound, piano] };
>     …
>     context.Rooms.AddRange(hall, library, gym, it1, it2, lab,
>         r101, r102, r201, r202);
>     context.SchoolClasses.AddRange(
>         new SchoolClass { Name = "9.A", Homeroom = r101 },
>         …);
>     context.Bookings.AddRange(…);
>     context.SaveChanges();
> }
> ```
>
> A `Program.cs`-ben a contextet regisztráló sor kiegészül:
>
> ```csharp
> builder.Services.AddDbContext<ApplicationDbContext>(options =>
>     options.UseSqlServer(connectionString)
>         .UseSeeding((context, _) =>
>             SeedData.Fill((ApplicationDbContext)context)));
> ```
>
> A `UseSeeding` az `Update-Database` végén fut le, akkor is, ha nem volt új migráció. Az `if` miatt csak egyszer tölt: ha már van terem, nem csinál semmit. Ez a módszer az EF Core dokumentációjának ajánlása. Sok leírásban a régebbi `HasData` szerepel: az a kezdőadatokat a migrációkba írja, ezért minden sornak kézzel kell azonosítót adni.

> **Új elem: N:N kapcsolat a navigáción át**
>
> A kapcsolótábla sorait nem kell kézzel kezelni: elég a navigáció listáját módosítani.
>
> ```csharp
> Room? room = await context.Rooms
>     .Include(r => r.Equipment)
>     .FirstOrDefaultAsync(r => r.Id == id);
> Equipment? equipment = await context.Equipment.FindAsync(equipmentId);
> …
> room.Equipment.Add(equipment);
> await context.SaveChangesAsync();
> ```
>
> A mentéskor az EF Core egy `INSERT INTO [EquipmentRoom]` utasítást küld; a `Remove` hatására `DELETE` lesz. Az `Include` kell, hogy a meglévő felszerelések a listában legyenek: így derül ki, ha a felszerelés már megvan (409). Lekérdezésben a kapcsolt lista a `Select`-ben is felhasználható: a szűrés `r.Equipment.Any(e => e.Name == equipment)`, a DTO listája `r.Equipment.OrderBy(e => e.Name).Select(e => e.Name).ToList()`.

**Működés:**

1. Hozz létre a `Data` mappában egy `SeedData.cs` fájlt, és másold bele a jegyzet `data` mappájában lévő [`room-booking-seed-data.cs`](data/room-booking-seed-data.cs) tartalmát. Nézd végig: melyik terembe milyen felszerelés kerül, és melyik osztálynak nincs osztályterme.
2. Egészítsd ki a `Program.cs`-t a doboz szerint.
3. A 6.2 feladatban felvett két terem miatt a `Fill` nem csinálna semmit (már van terem), és a nevük is ütközne. Ezért töröld az adatbázist (`Drop-Database`, majd erősítsd meg), és hozd létre újra: `Update-Database`. Ez mind a három migrációt lefuttatja, a végén a kezdőadatokat is betölti.
4. A `RoomDto` két új mezőt kap: `string? HomeroomClass` és `List<string> Equipment`. A `Select`-ben: `HomeroomClass = r.HomeroomClass == null ? null : r.HomeroomClass.Name`.
5. A `POST /api/rooms` ellenőrizze a név egyediségét (`AnyAsync`, 409: „Ilyen nevű terem már van.”), mielőtt az adatbázis 500-zal utasítaná el.
6. Új controller: `EquipmentController` a listával (`EquipmentDto`: `Id`, `Name`, `RoomCount`), és a `RoomsController`-be a hozzárendelés és az elvétel. Az elvételnél, ha a terem nem létezik, vagy nincs benne ez a felszerelés, a válasz 404.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `GET /api/rooms` | 10 terem; az első a `101` (osztályterme a 9.A-nak), az utolsó a `Tornaterem`; a `202`-ben nincs felszerelés |
| `GET /api/rooms/6` | Nyelvi labor, `"homeroomClass": "11.A"`, felszerelés: fejhallgatók, interaktív tábla, tanulói számítógépek |
| `GET /api/equipment` | 6 felszerelés; a `projektor` (azonosítója 1) 6 teremben van |
| `?equipment=projektor` | 101, 201, Díszterem, Informatika 1, Informatika 2, Könyvtár |
| `?equipment=projektor&minCapacity=30` | 101, 201, Díszterem, Könyvtár |
| `?equipment=lézer` | üres tömb |
| `POST /api/rooms/10/equipment/1` | `204`; a `GET /api/rooms/10` válaszában `"equipment": ["projektor"]` |
| ugyanez még egyszer | `409`, „A teremben már megvan ez a felszerelés.” |
| `DELETE /api/rooms/10/equipment/1` kétszer | `204`, majd `404` |
| `POST /api/rooms/99/equipment/1`, illetve `/api/rooms/10/equipment/99` | `404` |
| `POST /api/rooms`: `Díszterem`, 50 fő | `409`, „Ilyen nevű terem már van.” |
| `POST /api/rooms`: `Rajzterem`, 2. emelet, 24 fő | `201`, üres felszereléslistával |

---

## 6.5 Foglalás

**Cél:** a foglalások lekérdezése, felvétele és törlése. Egy terem egy időszakban csak egyszer foglalható: ha az új foglalás akár részben is átfedi egy meglévőt, a válasz 409. Ha az egyik ott kezdődik, ahol a másik véget ér, az nem ütközés.

**Végpontok:**

| Metódus | Útvonal | Mit csinál? | Siker | Hiba |
|---|---|---|---|---|
| `GET` | `/api/bookings?date=…&roomId=…` | a foglalások dátum, kezdés, azon belül terem neve szerint; mindkét szűrő elhagyható | 200 | 400 |
| `GET` | `/api/bookings/{id}` | egy foglalás | 200 | 404 |
| `POST` | `/api/bookings` | új foglalás | 201 | 400, 409 |
| `DELETE` | `/api/bookings/{id}` | a foglalás törlése | 204 | 404 |

A foglalás DTO-ja (`BookingDto`): `id`, `roomId`, `roomName`, `date`, `startTime`, `endTime`, `title`, `bookedBy`. A bemenet minden mezője kötelező; a cím legfeljebb 100, a foglaló neve legfeljebb 60 karakter; a terem létezzen (400, `RoomId`); a befejezés a kezdés után legyen (400, `EndTime`: „A befejezés a kezdés után legyen.”).

**Kérés:**

```http
POST {{RoomBookingApi_HostAddress}}/api/bookings
Content-Type: application/json
Accept: application/json

{
  "roomId": 1,
  "date": "2027-03-15",
  "startTime": "09:30",
  "endTime": "10:30",
  "title": "Fotózás",
  "bookedBy": "Bakos Irén"
}
```

**Válasz:**

```text
HTTP/1.1 201 Created
Content-Type: application/json; charset=utf-8
Location: http://localhost:5194/api/bookings/11

{
  "id": 11,
  "roomId": 1,
  "roomName": "Díszterem",
  "date": "2027-03-15",
  "startTime": "09:30:00",
  "endTime": "10:30:00",
  "title": "Fotózás",
  "bookedBy": "Bakos Irén"
}
```

A `TimeOnly` a JSON-ben szöveg: a kérésben `"09:30"` is elég, a válaszban másodpercekkel együtt jön vissza.

> **Új elem: átfedés vizsgálata**
>
> Két időszak akkor fedi át egymást, ha mindegyik azelőtt kezdődik, hogy a másik véget érne:
>
> ```csharp
> bool overlaps = await context.Bookings.AnyAsync(b =>
>     b.RoomId == input.RoomId
>     && b.Date == input.Date
>     && b.StartTime < input.EndTime
>     && input.StartTime < b.EndTime);
> ```
>
> A szigorú `<` miatt a 08:00–09:30 és a 09:30–10:30 foglalás nem ütközik. Rajzold le számegyenesen a lehetséges eseteket (az új foglalás a meglévő előtt, után, benne, körülötte, az elejét vagy a végét fedi): a feltétel mindegyikre jó választ ad.

> **Jó tudni:** az ellenőrzés és a mentés két külön lépés. Ha két kérés egyszerre érkezik, mindkettő szabadnak láthatja a termet, és mindkettő ment. Ahol a szabály egyedi indexszel leírható (például a terem neve), ott az adatbázis ezt megfogja. Az átfedésre nincs ilyen index: ott a két lépést egy `Serializable` szintű tranzakcióba kell zárni, és számítani kell arra, hogy az adatbázis az ütköző kérések egy részét hibával állítja le. Ebben a jegyzetben ezt nem oldjuk meg, de a vizsgaremek bemutatóján jó kérdés lehet.

**Működés:**

1. DTO-k: `BookingDto` és `BookingInputDto` (a dátum `DateOnly?`, az időpontok `TimeOnly?`, mind `[Required]`).
2. `BookingsController`: a lista a 4.2 feladat mintájára szűr, a `ToDtos` az 5.3 feladat mintájára vetít (`RoomName = b.Room.Name`).
3. A `POST` sorrendje: a terem létezik-e (400), a befejezés a kezdés után van-e (400), van-e átfedés (409), mentés, válasz `CreatedAtAction`-nel.
4. Próbáld ki a `POST`-ot a befejezés ellenőrzése nélkül is, fordított időpontokkal: az adatbázis `CHECK` megkötése megállítja a hibás adatot, de a kliens 500-at kap (a „Mi a hiba?” D része).

**Ellenőrizd:**

Az adatbázis legyen a kezdőadatok állapotában (`Drop-Database`, `Update-Database`).

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `GET /api/bookings` | 10 foglalás, az első a Szalagavató főpróba (2027-03-15, 08:00) |
| `?date=2027-03-16` | Próbavizsga (12.A) 08:00, utána 13:00-kor Iskolai kórus (Díszterem) és Angol szóbeli gyakorlás (Nyelvi labor) |
| `?roomId=1` | a Díszterem 4 foglalása |
| `?date=2027-02-30` | `400`, `The value '2027-02-30' is not valid.` |
| `POST` Díszterem, 2027-03-15, 09:00–10:00 | `409`, „A terem ebben az időszakban már foglalt.”: a 08:00–09:30-as főpróbába belelóg |
| `POST` ugyanoda 09:30–10:30 | a fenti `201`-es válasz |
| `POST` 12:00–11:00 | `400`, `EndTime` |
| `POST` a 99-es teremre | `400`, `RoomId` |
| `POST` `"startTime": "9 óra"` | `400`, a `$.startTime` kulcsnál: `The JSON value could not be converted to …TimeOnly…` |
| `DELETE /api/bookings/11` kétszer | `204`, majd `404` |

---

## 6.6 A vizsgaremek adatbázis-mellékletei

**Cél:** elkészíted azt a két mellékletet, amelyet a KKK 8.4.2 pontja a vizsgaremek megosztott anyagában előír: „az adatbázis adatbázismodell-diagramja” és „az adatbázis export fájlja (dump)”.

**Működés:**

1. **A séma SQL-ben.** A *Package Manager Console*-ban: `Script-Migration -Output database.sql`. Az eredmény az összes migráció SQL-utasítása egy fájlban: `CREATE TABLE`, indexek, megkötések. Ebből bármelyik SQL Serveren újra létrehozható az adatbázis szerkezete, de **adat nincs benne**: a `UseSeeding` nem migráció, ezért nem kerül bele a szkriptbe.
2. **A dump (szerkezet és adat).** Az SQL Server Management Studio (SSMS, ingyenes, külön telepíthető) ezt egy lépésben elkészíti: jobb kattintás az adatbázison, *Tasks → Generate Scripts*, válaszd ki az összes táblát, a mentés beállításainál *Advanced*, és ott *Types of data to script*: **Schema and data**. Az eredmény egyetlen `.sql` fájl `CREATE TABLE` és `INSERT` utasításokkal. Próbáld ki: futtasd le egy új, üres adatbázison, és indítsd el rajta az API-t.
3. **A diagram.** A legegyszerűbb, ha szövegből készül, és a repó `README.md`-jébe kerül: a GitHub a ` ```mermaid ` kódblokkot ábraként jeleníti meg. A teremfoglaló adatbázisa így néz ki:

````text
```mermaid
erDiagram
    Rooms ||--o{ Bookings : "RoomId"
    Rooms ||--o{ EquipmentRoom : "RoomsId"
    Equipment ||--o{ EquipmentRoom : "EquipmentId"
    Rooms |o--o| SchoolClasses : "HomeroomId"
    Rooms {
        int Id PK
        nvarchar Name UK
        int Floor
        int Capacity
    }
    Bookings {
        int Id PK
        int RoomId FK
        date Date
        time StartTime
        time EndTime
        nvarchar Title
        nvarchar BookedBy
    }
    Equipment {
        int Id PK
        nvarchar Name UK
    }
    EquipmentRoom {
        int EquipmentId PK, FK
        int RoomsId PK, FK
    }
    SchoolClasses {
        int Id PK
        nvarchar Name UK
        int HomeroomId FK
    }
```
````

A kapcsolatok jelölése a vonal két végén: `||` pontosan egy, `|o` nulla vagy egy, `o{` nulla vagy több. Az SSMS-ben is rajzolható diagram (*Database Diagrams*, *New Database Diagram*), ezt képként mentheted.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A `database.sql` | 5 tábla `CREATE TABLE`-je és a `__EFMigrationsHistory`, `INSERT` csak a migrációk naplójához |
| A dumpot lefuttatod egy új, üres adatbázison (`RoomBookingCopy`), és átírod rá a kapcsolati szöveget | az API ugyanazokat az adatokat adja vissza |
| A `README.md` a GitHubon | a diagram ábraként jelenik meg, öt táblával és négy kapcsolattal |

---

## 6.7 Edzőterem

**Cél:** egy edzőterem órarendje és a jelentkezések, code-firsttel, a leírás alapján. A fejezet záró feladata: új elem nincs benne, egyedül oldd meg.

Új projekt: `GymApi`, adatbázis: `Gym`. A modell:

| Osztály | Tulajdonságok | Kapcsolat |
|---|---|---|
| `Trainer` (edző) | `Id`, `Name` (legfeljebb 60), `Specialty` (szakterület, legfeljebb 40) | egy edzőnek több órája |
| `Session` (óra) | `Id`, `Title` (legfeljebb 60), `TrainerId`, `Date`, `StartTime`, `DurationMinutes`, `Capacity` | edző; a jelentkezett tagok |
| `Member` (tag) | `Id`, `Name` (legfeljebb 60), `Email` (legfeljebb 100, egyedi) | az órák, amelyekre jelentkezett |

Az óra és a tag között több-a-többhöz kapcsolat van (a jelentkezés), saját adat nélkül. Megkötések: a férőhely és az időtartam pozitív (`CHECK`); az edző nem törölhető, amíg órája van (`Restrict`). A kezdőadatokat (`UseSeeding`) te írod meg. Edzők: Fekete Anna (jóga), Lengyel Bence (erősítés), Sipos Dóra (spinning). Tagok, ebben a sorrendben: Antal Réka, Bíró Tamás, Csizmadia Eszter, Deák Márk, Erdős Vivien, Fazekas Gergő. Az e-mail-cím a keresztnév és a vezetéknév ékezet nélkül, ponttal elválasztva, `@example.com` végződéssel (`reka.antal@example.com`). A tagokat az órák előtt add a contexthez (`context.Members.AddRange(…)`), így kapják meg az 1–6. azonosítót. Az órák 2027 márciusában, ebben a sorrendben:

| # | Óra | Edző | Nap | Kezdés | Perc | Hely | Jelentkezők |
|---|---|---|---|---|---|---|---|
| 1 | Reggeli jóga | Fekete Anna | 03-15 | 07:00 | 60 | 10 | 1, 3, 5 |
| 2 | Funkcionális edzés | Lengyel Bence | 03-15 | 17:00 | 50 | 8 | 2, 4, 6 |
| 3 | Spinning | Sipos Dóra | 03-15 | 18:30 | 45 | 2 | 2, 6 |
| 4 | Esti jóga | Fekete Anna | 03-16 | 19:00 | 75 | 10 | 3 |
| 5 | Kettlebell | Lengyel Bence | 03-17 | 17:00 | 50 | 6 | 4 |
| 6 | Spinning | Sipos Dóra | 03-17 | 18:30 | 45 | 12 | 1, 2, 5 |
| 7 | Reggeli jóga | Fekete Anna | 03-18 | 07:00 | 60 | 10 | – |
| 8 | Funkcionális edzés | Lengyel Bence | 03-19 | 17:00 | 50 | 8 | 4, 6 |

A *Hely* a férőhely, a *Jelentkezők* a tagok azonosítója. A 3-as óra kétfős, és már tele van.

**Végpontok:**

| Metódus | Útvonal | Mit csinál? | Siker | Hiba |
|---|---|---|---|---|
| `GET` | `/api/trainers` | az edzők név szerint, az óráik számával | 200 | |
| `GET` | `/api/sessions?date=…&available=…` | az órák időrendben; `available=true`: csak ahol van szabad hely | 200 | 400 |
| `GET` | `/api/sessions/{id}` | egy óra | 200 | 404 |
| `POST` | `/api/sessions/{id}/members/{memberId}` | jelentkezés | 204 | 404, 409 |
| `DELETE` | `/api/sessions/{id}/members/{memberId}` | lejelentkezés | 204 | 404 |
| `GET` | `/api/members/{id}/sessions` | a tag órái időrendben | 200 | 404 |

Az óra DTO-ja (`SessionDto`): `id`, `title`, `trainer` (az edző neve), `date`, `startTime`, `durationMinutes`, `capacity`, `memberCount` (a jelentkezettek száma). Jelentkezésnél 409, ha a tag már jelentkezett („A tag már jelentkezett erre az órára.”), vagy ha az óra megtelt („Az óra megtelt.”).

**Kérés:**

```http
GET {{GymApi_HostAddress}}/api/sessions/3
Accept: application/json
```

**Válasz:**

```text
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8

{
  "id": 3,
  "title": "Spinning",
  "trainer": "Sipos Dóra",
  "date": "2027-03-15",
  "startTime": "18:30:00",
  "durationMinutes": 45,
  "capacity": 2,
  "memberCount": 2
}
```

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `GET /api/trainers` | Fekete Anna 3, Lengyel Bence 3, Sipos Dóra 2 órával |
| `GET /api/sessions?date=2027-03-15` | 3 óra: Reggeli jóga 07:00, Funkcionális edzés 17:00, Spinning 18:30 |
| `?available=true` | 7 óra: a 3-as kimarad |
| `GET /api/members/2/sessions` | Bíró Tamás 3 órája: Funkcionális edzés, Spinning (03-15), Spinning (03-17) |
| `POST /api/sessions/3/members/1` | `409`, „Az óra megtelt.” |
| `POST /api/sessions/1/members/1` | `409`, „A tag már jelentkezett erre az órára.” |
| `POST /api/sessions/7/members/1` | `204`; a 7-es óra `memberCount`-ja 1 |
| `POST /api/sessions/99/members/1`, illetve `/api/sessions/7/members/99` | `404` |
| `DELETE /api/sessions/3/members/2`, utána `POST /api/sessions/3/members/1` | `204`, `204`: felszabadult egy hely |
| `DELETE /api/sessions/3/members/2` még egyszer | `404` |
| `GET /api/members/99/sessions` | `404` |

**Továbbfejlesztési lehetőségek:**

- `POST /api/sessions`: új óra felvétele. Egy edzőnek nem lehet két, időben átfedő órája (409).
- Egy tag nem jelentkezhet két olyan órára, amelyek időben átfedik egymást.

---

## Mi a hiba?

Előbb gondold végig, mi történik, utána próbáld ki, és javítsd ki.

**A)** A `Room` osztály új tulajdonságot kapott (`public int Floor { get; set; }`). A fejlesztő elindítja az API-t, és lekéri a `GET /api/rooms/1` végpontot.

**B)** Ugyanez a helyzet, de a fejlesztő az `Update-Database` parancsot adja ki, `Add-Migration` nélkül.

**C)** A fejlesztő `Add-Migration`, majd `Update-Database` után észreveszi, hogy elírta az oszlop nevét, és kiadja a `Remove-Migration` parancsot.

**D)** `POST /api/bookings` fordított időpontokkal (`"startTime": "12:00"`, `"endTime": "11:00"`), ha a controller nem ellenőrzi őket:

```csharp
Booking booking = new() { … };
context.Bookings.Add(booking);
await context.SaveChangesAsync();
```

**E)** A 6.2 feladat után (két terem van az adatbázisban) a fejlesztő megírja a `SeedData` osztályt, beköti a `UseSeeding`-et, és kiadja az `Update-Database` parancsot. A kimenet: `No migrations were applied. The database is already up to date.` Hány felszerelés van az adatbázisban?

**F)** `DELETE /api/rooms/6` egy olyan törlő végponttal, amely nem ellenőriz semmit (`FindAsync`, `Remove`, `SaveChangesAsync`). A Nyelvi labor a 11.A osztályterme, és foglalása is van.

## Gyakorló feladatok

1. **Terem törlése.** `DELETE /api/rooms/{id}`: ha a teremnek van foglalása, vagy valamelyik osztály osztályterme, 409, a megfelelő magyarázattal.
2. **Osztályok.** `GET /api/classes` (név szerint, az osztályterem nevével) és `PUT /api/classes/{id}/homeroom/{roomId}`: új osztályterem. Ha a terem már egy másik osztályé, 409. A névsor eleje 10.A lesz, a vége 9.B: miért?
3. **Szabad termek.** `GET /api/rooms/free?date=…&start=…&end=…&minCapacity=…`: azok a termek, amelyeknek nincs átfedő foglalásuk a megadott időszakban. A dátum és a két időpont kötelező: `[Required] DateOnly? date`. Sima `DateOnly`-val a hiányzó paraméterből 0001-01-01 lenne, és minden terem szabadnak látszana.
4. **Új oszlop.** A foglalás kapjon egy elhagyható megjegyzést (`string? Note`, legfeljebb 200 karakter). Készíts hozzá migrációt, és nézd meg, mit ír a meglévő sorokba.
5. **Database-first újra.** Generáld le a `RoomBooking` adatbázisból az osztályokat egy új projektbe a 3.2 feladat parancsával, és vesd össze az eredményt a kézzel írt modellel. Mi lett a kapcsolótáblából és az egyedi indexekből? Az egyik szabály hiányozni fog a generált kódból: melyik?
6. **Saját vizsgaremek.** Tervezd meg a saját vizsgaremeked adatbázisát code-firsttel: legalább négy tábla, egy-a-többhöz és több-a-többhöz kapcsolat, egyedi index és kezdőadatok. Készítsd el hozzá a 6.6 feladat két mellékletét.

> **Vizsgaszemmel.** A vizsgaremek adatbázisa öt pontot ér (KKK 8.4.5), és a megosztott anyagnak tartalmaznia kell a diagramot és a dumpot (KKK 8.4.2). Code-firstnél a migrációk a forráskód részei: így a csapattársad egy `Update-Database` paranccsal ugyanazt az adatbázist kapja meg, a kezdőadatokkal együtt. A bemutatón tudd megindokolni a tervet: miért külön tábla a felszerelés, miért egyedi a terem neve, mi történik egy terem törlésekor. A helyszíni vizsgarészben viszont kész szkriptet kapsz: ott a database-first (03. fejezet) a gyorsabb út.

---

# 07 – Rétegek és jó gyakorlat

| | |
|---|---|
| **Témakör** | service réteg: interfész és megvalósítás; függőséginjektálás (DI) és élettartamok (`AddSingleton`, `AddScoped`, `AddTransient`); egységes hibaválaszok (`AddProblemDetails`, `UseExceptionHandler`, saját kivételosztályok, `IExceptionHandler`); naplózás (`ILogger<T>`, naplószintek); beállítások (`appsettings.json`, `IOptions<T>`); környezetek (Development, Production) |
| **Előfeltétel** | 06. fejezet (a `RoomBookingApi` és a `GymApi`); C#: osztály, öröklés (`: Form`), kivétel (`throw`, `try`–`catch`) |
| **Emlékeztető** | [Interfészek](https://learn.microsoft.com/dotnet/csharp/fundamentals/types/interfaces), [kivételek](https://learn.microsoft.com/dotnet/csharp/fundamentals/exceptions/), [kivétel dobása](https://learn.microsoft.com/dotnet/csharp/fundamentals/exceptions/creating-and-throwing-exceptions) |
| **Becsült idő** | 2 hét (kb. 8 óra) |
| **Mintakód** | [`samples/CH07`](samples/CH07): a `RoomBookingApi` a fejezet végén; a kiinduló állapota: [`samples/CH06`](samples/CH06) |

A teremfoglaló controllerei sok mindent csinálnak egyszerre: lekérdeznek, szabályokat ellenőriznek, mentenek, és eldöntik, milyen státuszkód menjen vissza. Amíg egy API néhány végpontból áll, ez rendben van. Egy vizsgaremekben viszont az API-t három kliens használja, automatikus tesztek futnak rajta, és többen dolgoznak rajta egyszerre: ott megéri szétválasztani a feladatokat. Ebben a fejezetben két rétegre bontjuk az API-t:

- a **controller** a HTTP-ért felel: útvonal, bemenet, státuszkód;
- a **service** (szolgáltatás) végzi a munkát: lekérdez, ellenőriz, ment. A service nem tud a HTTP-ről.

Az adatbázis-hozzáférés a `DbContext`, ezt a service használja. Sok leírás a service és a `DbContext` közé egy harmadik, *repository* réteget is tesz; az EF Core `DbContext`-je már maga is ilyen réteg, ezért ebben a jegyzetben nem írunk külön repositoryt.

A fejezet második felében az API „üzemeltetéséről” lesz szó: egységes hibaválaszok, napló és beállítások. A fejezet a 06. fejezet `RoomBookingApi` projektjét alakítja tovább; a záró feladat a `GymApi`.

**Olvasnivaló a fejezethez:** [Dependency injection in ASP.NET Core](https://learn.microsoft.com/aspnet/core/fundamentals/dependency-injection?view=aspnetcore-10.0), [Handle errors in ASP.NET Core APIs](https://learn.microsoft.com/aspnet/core/fundamentals/error-handling-api?view=aspnetcore-10.0), [Logging in .NET and ASP.NET Core](https://learn.microsoft.com/aspnet/core/fundamentals/logging/?view=aspnetcore-10.0), [Options pattern in ASP.NET Core](https://learn.microsoft.com/aspnet/core/fundamentals/configuration/options?view=aspnetcore-10.0) és [ASP.NET Core runtime environments](https://learn.microsoft.com/aspnet/core/fundamentals/environments?view=aspnetcore-10.0) (Microsoft Learn, angolul).

---

## 7.1 Az első service: a termek

**Cél:** a `RoomsController` lekérdezései és a terem felvétele egy service osztályba költöznek. Kívülről semmi sem változik: ugyanazok a végpontok, ugyanazok a válaszok. Az ilyen átalakítás neve **refaktorálás**.

> **Új elem: interfész és megvalósítás**
>
> Az **interfész** (interface) felsorolja, mit tud a service: a metódusok nevét, paramétereit és visszatérési típusát, törzs nélkül. A név elején az `I` a .NET elnevezési szokása.
>
> ```csharp
> public interface IRoomService
> {
>     Task<List<RoomDto>> GetRoomsAsync(string? equipment, int? minCapacity);
>
>     Task<RoomDto?> GetRoomAsync(int id);
>
>     Task<bool> NameExistsAsync(string name);
>
>     Task<RoomDto> CreateRoomAsync(RoomInputDto input);
> }
> ```
>
> A megvalósítás egy osztály, amely az interfész minden metódusát megírja (ha egy is hiányzik, nem fordul le). A kettőspont ugyanaz, mint az öröklésnél (`Form1 : Form`):
>
> ```csharp
> public class RoomService(ApplicationDbContext context) : IRoomService
> {
>     public async Task<RoomDto?> GetRoomAsync(int id)
>     {
>         return await ToDtos(context.Rooms)
>             .FirstOrDefaultAsync(r => r.Id == id);
>     }
>     …
> }
> ```
>
> A `Program.cs`-ben a regisztráció azt mondja: aki `IRoomService`-t kér, az egy `RoomService` példányt kapjon:
>
> ```csharp
> builder.Services.AddScoped<IRoomService, RoomService>();
> ```
>
> A controller a konstruktorában az interfészt kéri, nem az osztályt. Így nem tudja, és nem is kell tudnia, melyik osztály végzi a munkát: a 09. fejezet tesztjeiben ez még jól jön. A `RoomService` a `DbContext`-et ugyanígy, a konstruktorában kapja meg: a DI a teljes láncot összerakja (controller → service → context).

A controller ettől kezdve rövid:

```csharp
[Route("api/[controller]")]
[ApiController]
public class RoomsController(
    IRoomService roomService, ApplicationDbContext context) : ControllerBase
{
    // GET: api/rooms/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<RoomDto>> GetRoom(int id)
    {
        RoomDto? room = await roomService.GetRoomAsync(id);
        if (room is null)
        {
            return NotFound();
        }
        return room;
    }

    // POST: api/rooms
    [HttpPost]
    public async Task<ActionResult<RoomDto>> CreateRoom(RoomInputDto input)
    {
        if (await roomService.NameExistsAsync(input.Name))
        {
            return Problem(detail: "Ilyen nevű terem már van.",
                statusCode: StatusCodes.Status409Conflict);
        }
        RoomDto created = await roomService.CreateRoomAsync(input);
        return CreatedAtAction(nameof(GetRoom),
            new { id = created.Id }, created);
    }
    …
}
```

**Működés:**

1. Hozd létre a `Services` mappát (a 02. fejezetben a `ConcertStore` is ide került), benne az `IRoomService.cs` és a `RoomService.cs` fájlt.
2. A `RoomService`-be költözik a `GetRooms` szűrése és rendezése, a `GetRoom` lekérdezése, a névellenőrzés (`AnyAsync`), a terem felvétele (új `Room`, mentés, a DTO visszaolvasása) és a `ToDtos` segédmetódus. A service nem ad vissza `ActionResult`-ot, és nem hív `NotFound()`-ot: ha nincs ilyen terem, `null` a válasza.
3. Regisztráld a service-t a `Program.cs`-ben, az `AddDbContext` után.
4. A controller konstruktora megkapja az `IRoomService`-t, a három végpont a service-t hívja. A felszerelés két végpontja egyelőre marad, ezért a `context` is a konstruktorban marad. Ezeket a 7.3-ban költözteted: kétféle hibát kell jelezniük (404 és 409), és erre egy `null` nem elég.
5. Próbáld ki azt is, mi történik, ha a regisztráló sort kikommenteled (a „Mi a hiba?” A része).

**Ellenőrizd:**

Az adatbázis legyen a kezdőadatok állapotában (`Drop-Database`, `Update-Database`).

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A 6.4 feladat terem-sorai (`GET /api/rooms` a szűrőkkel, `GET /api/rooms/6`, a két `POST`) | ugyanazok a válaszok, mint a 6.4-ben |
| `GET /api/rooms/99` | `404` |
| A `RoomsController` | a két felszerelés-végponton kívül nincs benne `Where`, `Select`, `Add` és `SaveChangesAsync` |

---

## 7.2 Élettartamok

**Cél:** egy számlálóval kipróbálod a szolgáltatások három élettartamát, és megérted, miért kérésenként egy `DbContext` készül.

> **Új elem: `AddSingleton`, `AddScoped`, `AddTransient`**
>
> A regisztráció azt is megmondja, mikor készüljön új példány:
>
> | Regisztráció | Mikor készül új példány? | Példa |
> |---|---|---|
> | `AddSingleton` | egyszer, amikor először szükség van rá; utána mindenki ugyanazt kapja, amíg az API fut | a 02. fejezet `ConcertStore`-ja: ezért maradtak meg a koncertek a kérések között |
> | `AddScoped` | kérésenként egy; egy kérésen belül mindenki ugyanazt kapja | az `ApplicationDbContext` (az `AddDbContext` így regisztrálja), a service-ek |
> | `AddTransient` | mindig új, ahányszor csak kérik | kicsi, adatot nem tároló segédosztály |
>
> Egy kérés kiszolgálása a controller létrehozásától a válasz elküldéséig tart. A `DbContext` megjegyzi, mit töltött be és mit módosítottál (ezért tudja a `SaveChangesAsync`, mit kell menteni), és egyszerre csak egy műveletet végezhet. Ha az egész API egyetlen contextet használna, az egyik kérés a másik félkész módosításait is elmentené, két egyszerre érkező kérés pedig hibát okozna. Kérésenként egy context: minden kérés tiszta lappal indul. Amelyik service a contextet használja, annak is `Scoped`-nak kell lennie (a „Mi a hiba?” B része).

A kísérlethez egy számláló kell, és egy controller, amely **kétszer** kéri el:

```csharp
public class CallCounter
{
    private int count;

    public int Next()
    {
        return Interlocked.Increment(ref count);
    }
}
```

```csharp
[Route("api/[controller]")]
[ApiController]
public class CounterController(CallCounter first, CallCounter second)
    : ControllerBase
{
    // GET: api/counter
    [HttpGet]
    public IActionResult GetCounts()
    {
        return Ok(new { First = first.Next(), Second = second.Next() });
    }
}
```

Az `Interlocked.Increment` eggyel növeli a számot, és visszaadja az új értéket. A `count++` itt nem elég biztonságos: egy singletont egyszerre több kérés is használhat, és két egyidejű `count++` közül az egyik elveszhet.

**Működés:**

1. A `Services` mappába a `CallCounter`, a `Controllers` mappába a `CounterController`.
2. Regisztráld: `builder.Services.AddSingleton<CallCounter>();`. Indítsd el az API-t, és küldd el kétszer egymás után a `GET /api/counter` kérést.
3. Írd át `AddScoped`-ra, indítsd újra, és küldd el ismét kétszer. Utána ugyanez `AddTransient`-tel.
4. Magyarázd meg az eredményeket: hány `CallCounter` példány készült a két kérés alatt az egyes esetekben?
5. A kísérlet után a két fájl és a regisztráció törölhető.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `AddSingleton`, két kérés | `{"first":1,"second":2}`, majd `{"first":3,"second":4}` |
| `AddScoped`, két kérés | mindkétszer `{"first":1,"second":2}` |
| `AddTransient`, két kérés | mindkétszer `{"first":1,"second":1}` |
| A `RoomService` regisztrációja `AddSingleton`-nal | az API el sem indul (a „Mi a hiba?” B része) |

---

## 7.3 Egységes hibaválaszok

**Cél:** minden hiba ProblemDetails formában jusson el a klienshez: a váratlan hiba (500) is, és a service-ből jelzett 404, 409 és 400 is. A `RoomsController` végpontjai egy-két sorosak lesznek, és a felszerelés két végpontja is a service-be költözik.

> **Új elem: kezeletlen kivétel → 500-as ProblemDetails**
>
> Ha egy végpontban kivétel keletkezik, és senki nem kapja el, a kliens 500-as választ kap. Hogy milyet, az a környezettől függ (a környezetekről a 7.5-ben lesz szó): fejlesztés közben (Development) a válasz szövege maga a hibaüzenet és a hívási lánc (`text/plain`), élesben (Production) egy üres 500-as válasz. Egyik sem ProblemDetails, pedig a kliens a többi hibát ilyen formában kapja. Két sor egységessé teszi:
>
> ```csharp
> builder.Services.AddProblemDetails();
> …
> var app = builder.Build();
>
> app.UseExceptionHandler();
> ```
>
> Az `AddProblemDetails` bekapcsolja a ProblemDetails-válaszok készítését, a `UseExceptionHandler` elkapja a kezeletlen kivételeket. A `UseExceptionHandler` legyen az első az `app.Use…` sorok között: csak az utána következő lépések kivételeit tudja elkapni.
>
> ```text
> HTTP/1.1 500 Internal Server Error
> Content-Type: application/problem+json
>
> {
>   "type": "https://tools.ietf.org/html/rfc9110#section-15.6.1",
>   "title": "An error occurred while processing your request.",
>   "status": 500,
>   "traceId": "00-7d48fd50ca766d7a5876434f63249783-d332b95c0bb76a47-00"
> }
> ```
>
> A kliens nem látja, mi történt, és ez így van jól: a hibaüzenet és a hívási lánc a program belső felépítéséről árulkodik. A részletek a szerver konzolablakában vannak:
>
> ```text
> fail: Microsoft.AspNetCore.Diagnostics.ExceptionHandlerMiddleware[1]
>       An unhandled exception has occurred while executing the request.
>       System.Exception: Próba
> ```

> **Új elem: saját kivételosztályok és a kivételkezelő**
>
> A service nem tud a HTTP-ről, ezért nem adhat vissza `NotFound()`-ot. Ehelyett **kivételt dob**, ha nem tudja elvégezni a feladatát, és a kivétel típusa mondja meg, mi volt a baj. A három kivételosztály egy-egy sor (az `Exception` leszármazottai, az üzenetet az ősosztály konstruktora kapja):
>
> ```csharp
> public class NotFoundException(string message) : Exception(message);
>
> public class ConflictException(string message) : Exception(message);
>
> public class InvalidInputException(string field, string message)
>     : Exception(message)
> {
>     public string Field { get; } = field;
> }
> ```
>
> A `GetRoomAsync` a `return NotFound()` helyén kivételt dob:
>
> ```csharp
> public async Task<RoomDto> GetRoomAsync(int id)
> {
>     RoomDto? room = await ToDtos(context.Rooms)
>         .FirstOrDefaultAsync(r => r.Id == id);
>     if (room is null)
>     {
>         throw new NotFoundException($"Nincs {id} azonosítójú terem.");
>     }
>     return room;
> }
> ```
>
> Ugyanez rövidebben: a `??` jobb oldalán `throw` is állhat. Ilyet már láttál a `Program.cs`-ben a kapcsolati szövegnél:
>
> ```csharp
> Equipment equipment = await context.Equipment.FindAsync(equipmentId)
>     ?? throw new NotFoundException(
>         $"Nincs {equipmentId} azonosítójú felszerelés.");
> ```
>
> A kivétel a controlleren át a `UseExceptionHandler`-ig jut, az pedig megkérdezi a regisztrált **kivételkezelőt** (`IExceptionHandler`), mit kezdjen vele. Hogy melyik kivételből milyen válasz lesz, azt ez az egy osztály dönti el. Ha egy kivételt nem ismer (`false`), abból 500 lesz.

A kivételkezelő (`Exceptions/ApiExceptionHandler.cs`, a `using` sorok nélkül):

```csharp
public class ApiExceptionHandler(IProblemDetailsService problemDetailsService)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext,
        Exception exception, CancellationToken cancellationToken)
    {
        ProblemDetails? problem = exception switch
        {
            NotFoundException => new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Detail = exception.Message
            },
            ConflictException => new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Detail = exception.Message
            },
            InvalidInputException invalid => new ValidationProblemDetails(
                new Dictionary<string, string[]>
                {
                    [invalid.Field] = [invalid.Message]
                })
            {
                Status = StatusCodes.Status400BadRequest
            },
            _ => null
        };
        if (problem is null)
        {
            return false; // a többi kivételből 500 lesz
        }
        httpContext.Response.StatusCode = problem.Status!.Value;
        return await problemDetailsService.TryWriteAsync(
            new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = problem,
                Exception = exception
            });
    }
}
```

A `switch` kifejezést a 4.2 feladatban láttad; itt a kivétel típusa szerint választ. Az `InvalidInputException invalid` ág a típusvizsgálat mellett változóba is teszi a kivételt, így elérhető a `Field` tulajdonsága. A `ValidationProblemDetails` ugyanolyan választ ad, mint az automatikus modellellenőrzés: `errors` kulccsal, a mező nevével. A választ az `IProblemDetailsService` írja ki, ugyanúgy, mint a keretrendszer saját hibaválaszait (ettől kerül bele a `type`, a `title` és a `traceId`).

A regisztráció a `Program.cs`-ben:

```csharp
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddProblemDetails();
```

A controller végpontjai ezután egyszerűek:

```csharp
// GET: api/rooms/5
[HttpGet("{id:int}")]
public async Task<ActionResult<RoomDto>> GetRoom(int id)
{
    return await roomService.GetRoomAsync(id);
}

// POST: api/rooms/5/equipment/2
[HttpPost("{id:int}/equipment/{equipmentId:int}")]
public async Task<IActionResult> AddEquipment(int id, int equipmentId)
{
    await roomService.AddEquipmentAsync(id, equipmentId);
    return NoContent();
}
```

**Kérés:**

```http
GET {{RoomBookingApi_HostAddress}}/api/rooms/99
Accept: application/json
```

**Válasz:**

```text
HTTP/1.1 404 Not Found
Content-Type: application/problem+json

{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
  "title": "Not Found",
  "status": 404,
  "detail": "Nincs 99 azonosítójú terem.",
  "traceId": "00-51a7b65e64d5f5c4b1b27c0d9431106f-0b7d36a76fa10000-00"
}
```

A 404-es válasz most már azt is megmondja, mi nem található.

**Működés:**

1. Először nézd meg, milyen most egy 500-as válasz: írd ideiglenesen a `RoomService.GetRoomsAsync` elejére a `throw new Exception("Próba");` sort, és kérd le a termeket.
2. Új mappa: `Exceptions`, benne a három kivételosztály (fájlonként egy) és az `ApiExceptionHandler`.
3. A `Program.cs`-ben a két regisztráció, és az `app.UseExceptionHandler()` az `app.Use…` sorok elejére. Kérd le újra a termeket, nézd meg a választ és a konzolt, aztán töröld a próbasort.
4. Az `IRoomService` új változata: a `GetRoomAsync` visszatérési típusa `RoomDto` (nincs `?`), a `NameExistsAsync` megszűnik, és két új metódus kerül bele: `Task AddEquipmentAsync(int id, int equipmentId)` és `Task RemoveEquipmentAsync(int id, int equipmentId)`.
5. A `RoomService`-ben: a `GetRoomAsync` a fenti doboz szerint; a `CreateRoomAsync` maga ellenőrzi a nevet, és ha foglalt, `ConflictException`-t dob („Ilyen nevű terem már van.”); a felszerelés két művelete a controllerből költözik. Mindkettő a termet a felszereléseivel együtt tölti be: ezt egy privát segédmetódus végezze (`FindRoomWithEquipmentAsync`), amely `NotFoundException`-t dob, ha nincs ilyen terem. A hibaüzenetek az Ellenőrizd táblázatban vannak.
6. A controller konstruktorából kikerül a `context`, a `using` sorok közül az EF Core és a `Models`.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A próbasorral, az 1. lépésben | `500`, a válasz szövege `System.Exception: Próba` és a hívási lánc |
| A próbasorral, a 3. lépésben | `500`, ProblemDetails; a konzolon `fail:` és `System.Exception: Próba` |
| `GET /api/rooms/99` | a fenti `404`-es válasz |
| `POST /api/rooms`: `Díszterem`, 50 fő | `409`, „Ilyen nevű terem már van.” |
| `POST /api/rooms`: üres név, 10 fő | `400`, a `Name` kulcsnál „A terem nevének megadása kötelező.”: az automatikus ellenőrzés változatlanul működik |
| `POST /api/rooms/10/equipment/1` kétszer | `204`, majd `409`, „A teremben már megvan ez a felszerelés.” |
| `DELETE /api/rooms/10/equipment/1` kétszer | `204`, majd `404`, „A teremben nincs ilyen felszerelés.” |
| `POST /api/rooms/10/equipment/99` | `404`, „Nincs 99 azonosítójú felszerelés.” |
| A `RoomsController` | csak az `IRoomService`-t kapja meg; egyik végpontjában sincs `if` |

> **Figyeld meg:** kivételt dobni lassabb, mint egy értéket visszaadni, de egy hibás kérésnél ez nem számít. Cserébe a service-nek nem kell tudnia a HTTP-ről, a controller nincs tele `if`-ekkel, és minden hibaválasz egy helyen készül. A kivétel nem helyettesíti a modellellenőrzést: amit attribútummal (`[Required]`, `[Range]`) meg lehet fogalmazni, az maradjon a DTO-ban. Kivétel annak a szabálynak jár, amelyhez az adatbázisba kell nézni.

---

## 7.4 A foglalások service-e és a napló

**Cél:** a foglalások logikája is service-be költözik, és az API naplót ír a fontos eseményekről: új foglalás, törlés, ütközés.

> **Új elem: naplózás az `ILogger<T>`-vel**
>
> A naplózó (logger) is a DI-től jön: a konstruktorban kell elkérni. A típusparaméter a saját osztályod, ebből lesz a bejegyzés **kategóriája**.
>
> ```csharp
> public class BookingService(
>     ApplicationDbContext context, ILogger<BookingService> logger)
>     : IBookingService
> ```
>
> ```csharp
> logger.LogInformation("Új foglalás: {BookingId}, terem {RoomId}",
>     booking.Id, booking.RoomId);
> ```
>
> Az üzenet egy **sablon**: a kapcsos zárójeles helyekre sorban a további paraméterek kerülnek. Ez nem `$"…"` szövegbeillesztés, és ne is írd át arra: a napló külön eltárolja az értékeket a nevükkel együtt (`BookingId` = 11), így egy naplókezelő rendszerben később rájuk lehet keresni. A helyőrzőben formátum is megadható, például `{Date:yyyy-MM-dd}`: e nélkül a dátum amerikai formában (`03/15/2027`) jelenne meg.
>
> A naplószintek, a legrészletesebbtől a legsúlyosabbig:
>
> | Szint | Metódus | Mire való? |
> |---|---|---|
> | Trace | `LogTrace` | a legapróbb részletek, csak hibakereséshez |
> | Debug | `LogDebug` | fejlesztés közben hasznos információ |
> | Information | `LogInformation` | a normál működés eseményei: új foglalás, törlés |
> | Warning | `LogWarning` | szokatlan, de kezelt helyzet: ütköző foglalás |
> | Error | `LogError` | hiba, egy kérés nem sikerült |
> | Critical | `LogCritical` | az egész alkalmazás bajban van |
>
> Hogy melyik szint jelenjen meg, azt az `appsettings.json` `Logging` szakasza mondja meg. A `"Default": "Information"` azt jelenti, hogy az Information és a súlyosabb bejegyzések látszanak, a Debug és a Trace nem. Kategóriánként külön szint adható; a kategória elejére is lehet hivatkozni (a `"Microsoft.AspNetCore"` a keretrendszer összes ilyen nevű kategóriájára érvényes).

A konzolablakban egy bejegyzés két sor: a szint rövidítése és a kategória, alatta az üzenet.

```text
warn: RoomBookingApi.Services.BookingService[0]
      Ütközés: terem 1, 2027-03-15 09:00
info: RoomBookingApi.Services.BookingService[0]
      Új foglalás: 11, terem 1
```

**Működés:**

1. `IBookingService` négy metódussal: `GetBookingsAsync(DateOnly? date, int? roomId)`, `GetBookingAsync(int id)`, `CreateBookingAsync(BookingInputDto input)`, `DeleteBookingAsync(int id)`.
2. `BookingService`: ide költözik a `BookingsController` minden lekérdezése és a `ToDtos`. A hibák kivételek lesznek: nem létező terem `InvalidInputException("RoomId", …)`, rossz időpontsorrend `InvalidInputException("EndTime", …)`, ütközés `ConflictException`, nem létező foglalás `NotFoundException` („Nincs 11 azonosítójú foglalás.”). Az üzenetek a 6.5 feladatéi.
3. Napló: `LogWarning` az ütközésnél, a kivétel dobása előtt (`"Ütközés: terem {RoomId}, {Date:yyyy-MM-dd} {Start:HH:mm}"`); `LogInformation` a mentés után (új foglalás) és a törlés után (`"Foglalás törölve: {BookingId}"`).
4. Regisztráld a service-t (`AddScoped`), a `BookingsController` csak az `IBookingService`-t kapja meg.
5. A konzolon minden SQL-utasítás megjelenik (`Executed DbCommand`), és ezek elnyomják a saját bejegyzéseidet. Az `appsettings.json` `LogLevel` szakaszába vegyél fel egy sort: `"Microsoft.EntityFrameworkCore.Database.Command": "Warning"`. Ha később újra látni akarod az SQL-t (mint a 4.1 feladatban), írd vissza `Information`-re.

**Ellenőrizd:**

Az adatbázis legyen a kezdőadatok állapotában.

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A 6.5 feladat Ellenőrizd táblázata | ugyanazok a válaszok, a `404`-es válaszokban `detail` is van |
| `POST` Díszterem, 2027-03-15, 09:00–10:00 | `409`; a konzolon `warn:` és `Ütközés: terem 1, 2027-03-15 09:00` |
| `POST` ugyanoda 09:30–10:30 | `201`; a konzolon `info:` és `Új foglalás: 11, terem 1` |
| `DELETE /api/bookings/11` kétszer | `204` (a konzolon `Foglalás törölve: 11`), majd `404`, „Nincs 11 azonosítójú foglalás.” |
| A konzol | nincs benne `Executed DbCommand` |

---

## 7.5 Beállítások és környezetek

**Cél:** az iskola nyitvatartása (7:00–20:00) a beállítások közé kerül, nem a kódba: ha változik, elég az `appsettings.json`-t átírni. Közben megnézed, mi a különbség a fejlesztői és az éles környezet között.

> **Új elem: beállítások osztályba olvasva (`IOptions<T>`)**
>
> Az `appsettings.json`-be saját szakasz is írható:
>
> ```json
> "Booking": {
>   "OpeningTime": "07:00",
>   "ClosingTime": "20:00"
> },
> ```
>
> Ehhez egy osztály tartozik, a szakasz kulcsaival azonos nevű tulajdonságokkal:
>
> ```csharp
> public class BookingOptions
> {
>     public TimeOnly OpeningTime { get; set; }
>
>     public TimeOnly ClosingTime { get; set; }
> }
> ```
>
> A `Program.cs` összeköti a kettőt:
>
> ```csharp
> builder.Services.Configure<BookingOptions>(
>     builder.Configuration.GetSection("Booking"));
> ```
>
> A service a konstruktorában `IOptions<BookingOptions>`-t kér, és a `Value` tulajdonságából olvassa az értékeket:
>
> ```csharp
> TimeOnly opening = options.Value.OpeningTime;
> TimeOnly closing = options.Value.ClosingTime;
> if (input.StartTime < opening)
> {
>     throw new InvalidInputException("StartTime",
>         $"A foglalás legkorábban {opening:HH:mm}-kor kezdődhet.");
> }
> ```
>
> A szöveg `TimeOnly` lesz: a beolvasás átalakítja. Az értékek az első használatkor kerülnek az objektumba, ezért az `appsettings.json` módosítása után indítsd újra az API-t. A kapcsolati szöveg is ilyen beállítás, csak arra a 3.2 feladat óta a `GetConnectionString` rövidítést használod.

> **Új elem: környezetek**
>
> Az API mindig egy **környezetben** (environment) fut, a neve az `ASPNETCORE_ENVIRONMENT` környezeti változóban van. Fejlesztés közben ez `Development`: ezt a `Properties/launchSettings.json` állítja be minden indítási profilban. Ha a változó nincs megadva (például egy kiszolgálón), a környezet `Production`.
>
> A környezettől függ, mit olvas be az API: először az `appsettings.json`-t, utána az `appsettings.{környezet}.json`-t (Developmentben az `appsettings.Development.json`-t), és ez utóbbi felülírja az előbbi azonos kulcsait. A kódban az `app.Environment.IsDevelopment()` mondja meg, melyikben fut: a 08. fejezetben az API-leírást csak fejlesztés közben tesszük elérhetővé vele.
>
> Új indítási profil a `launchSettings.json` `profiles` részébe, a `http` mellé:
>
> ```json
> "production": {
>   "commandName": "Project",
>   "dotnetRunMessages": true,
>   "launchBrowser": false,
>   "applicationUrl": "http://localhost:5194",
>   "environmentVariables": {
>     "ASPNETCORE_ENVIRONMENT": "Production"
>   }
> },
> ```
>
> A Visual Studióban a profilt az indítógomb melletti lenyíló listában választhatod ki. A konzol első soraiban látszik, melyik környezetben fut az API: `Hosting environment: Production`.

**Működés:**

1. A `Booking` szakasz az `appsettings.json`-be, a `BookingOptions` osztály a `Services` mappába, a `Configure` sor a `Program.cs`-be.
2. A `BookingService` konstruktora harmadik paraméterként megkapja az `IOptions<BookingOptions> options`-t. A `CreateBookingAsync`-ben a befejezés ellenőrzése után jön a nyitvatartás: korábbi kezdés `StartTime`-hiba (a doboz szerint), későbbi befejezés `EndTime`-hiba („A foglalás legkésőbb 20:00-kor érhet véget.”).
3. A `GetBookingsAsync` elején egy `LogDebug` sor: `"Lekérdezés: dátum {Date:yyyy-MM-dd}, terem {RoomId}"`.
4. Az `appsettings.Development.json` `LogLevel` szakaszába: `"RoomBookingApi": "Debug"`. Így a saját kategóriáid Debug-bejegyzései fejlesztés közben megjelennek, élesben nem.
5. Vedd fel a `production` profilt, és indítsd el vele is az API-t.

**Képernyőkép:** az indítási profil kiválasztása.

<p class="figure"><img class="shot" src="img/shot_vs_profiles.png" alt="Az indítógomb melletti lista: https, http, production, WSL, IIS Express" width="340"></p>

① a legfelső sor a kiválasztott profillal indít\
② a `launchSettings.json` profiljai, köztük az új `production`; a *WSL* és az *IIS Express* nem kell

**Képernyőkép:** a konzol a `production` profillal.

<p class="figure"><img class="shot" src="img/shot_vs_console_production.png" alt="Konzolablak: Now listening on http://localhost:5194, Hosting environment: Production" width="620"></p>

① csak a profilban megadott `http` cím\
② `Hosting environment: Production`

**Képernyőkép:** a konzol a `http` profillal, néhány kérés után.

<p class="figure"><img class="shot" src="img/shot_vs_console_log.png" alt="Konzolablak: warn, info és dbug naplóbejegyzések" width="620"></p>

① `warn`: a `http` profilnak nincs `https` címe, ezért a `UseHttpsRedirection` nem tud átirányítani; ártalmatlan (A.2)\
② `warn`: ütköző foglalás (7.4)\
③ `info`: új foglalás, törlés (7.4)\
④ `dbug`: a 3. lépés bejegyzése; csak a `Development` környezetben látszik

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `POST` Könyvtár (2-es terem), 2027-03-20, 06:30–08:00 | `400`, a `StartTime` kulcsnál „A foglalás legkorábban 07:00-kor kezdődhet.” |
| ugyanoda 19:00–21:00 | `400`, az `EndTime` kulcsnál „A foglalás legkésőbb 20:00-kor érhet véget.” |
| ugyanoda 07:00–20:00 | `201` |
| `GET /api/bookings?roomId=2` a `http` profillal | a konzolon `dbug:` és `Lekérdezés: dátum (null), terem 2` |
| ugyanez a `production` profillal | a konzolon `Hosting environment: Production`, `dbug:` sor nincs |
| `"ClosingTime": "22:00"`, újraindítás, `POST` 19:00–21:00 | `201`; utána írd vissza `"20:00"`-ra |

---

## 7.6 Az edzőterem rétegei

**Cél:** a 6.7 feladat `GymApi`-ját alakítod át a fejezet mintái szerint, és egy új, beállítható szabállyal bővíted. A fejezet záró feladata: új elem nincs benne, egyedül oldd meg.

**Követelmények:**

- `ISessionService` és `SessionService`: az órák listája (`date`, `available` szűrővel), egy óra, egy tag órái, jelentkezés, lejelentkezés. A `SessionDto` vetítése egyetlen helyen, a service-ben legyen (a 6.7 megoldásában valószínűleg kétszer szerepel).
- A `SessionsController` és a `MembersController` csak a service-t kapja meg. A `TrainersController` maradhat így: egyetlen lekérdezés, szabály nélkül.
- A hibák kivételek, a 7.3 három kivételosztályával és kivételkezelőjével (a névteret írd át `GymApi.Exceptions`-re). Az üzenetek: „Nincs 99 azonosítójú óra.”, „Nincs 99 azonosítójú tag.”, „A tag már jelentkezett erre az órára.”, „Az óra megtelt.”, lejelentkezésnél „A tag nem jelentkezett erre az órára.”.
- Új szabály: egy tag egy napra legfeljebb két órára jelentkezhet (409, „Egy napra legfeljebb 2 órára lehet jelentkezni.”). A szám a beállításokból jön: `"Gym": { "MaxSessionsPerDay": 2 }`, osztálya a `GymOptions`.
- A jelentkezés ellenőrzéseinek sorrendje: az óra létezik (404), a tag létezik (404), még nem jelentkezett (409), van szabad hely (409), a napi korlát (409).
- Napló: `LogInformation` a jelentkezésnél (`Jelentkezés: óra {SessionId}, tag {MemberId}`) és a lejelentkezésnél, `LogWarning`, ha az óra megtelt (`Megtelt óra: {SessionId}, tag {MemberId}`).
- Az SQL-utasítások ne jelenjenek meg a konzolon.

**Ellenőrizd:**

Az adatbázis legyen a kezdőadatok állapotában.

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A 6.7 feladat `GET`-sorai | ugyanazok a válaszok |
| `POST /api/sessions/3/members/1` | `409`, „Az óra megtelt.”; a konzolon `warn:` és `Megtelt óra: 3, tag 1` |
| `POST /api/sessions/1/members/1` | `409`, „A tag már jelentkezett erre az órára.” |
| `POST /api/sessions/1/members/2` | `409`, „Egy napra legfeljebb 2 órára lehet jelentkezni.”: Bíró Tamás március 15-én már két órára jár |
| `POST /api/sessions/1/members/4` | `204`; a konzolon `Jelentkezés: óra 1, tag 4` |
| `POST /api/sessions/99/members/1`, illetve `/api/sessions/7/members/99` | `404`, „Nincs 99 azonosítójú óra.”, illetve „Nincs 99 azonosítójú tag.” |
| `DELETE /api/sessions/3/members/2` kétszer | `204`, majd `404`, „A tag nem jelentkezett erre az órára.” |
| `GET /api/members/99/sessions` | `404`, „Nincs 99 azonosítójú tag.” |
| `"MaxSessionsPerDay": 3`, újraindítás, friss adatbázis, `POST /api/sessions/1/members/2` | `204` |

**Továbbfejlesztési lehetőségek:**

- `ITrainerService` az edzők listájához, hogy minden controller egyformán épüljön fel.
- A beállítás ellenőrzése induláskor: ha a `MaxSessionsPerDay` nem pozitív, az API el se induljon (keresd meg a dokumentációban: `ValidateOnStart`).

---

## Mi a hiba?

Előbb gondold végig, mi történik, utána próbáld ki, és javítsd ki.

**A)** A 7.1 feladat után a fejlesztő kikommenteli a `builder.Services.AddScoped<IRoomService, RoomService>();` sort, és lekéri a `GET /api/rooms` végpontot.

**B)** A fejlesztő úgy gondolja, a termek ritkán változnak, ezért elég egy `RoomService` az egész alkalmazásnak: `builder.Services.AddSingleton<IRoomService, RoomService>();`. Elindítja az API-t.

**C)** Látogatásszámláló kell: a `GET /api/counter` minden hívása eggyel nagyobb számot adjon. A fejlesztő a 7.2 számlálóját használja, egy injektálással, és így regisztrálja: `builder.Services.AddScoped<CallCounter>();`. Mit ad a harmadik kérés?

**D)** A `Program.cs`-ben ott van az `app.UseExceptionHandler();` sor, de a fejlesztő törölte a szolgáltatások közül az `AddExceptionHandler` és az `AddProblemDetails` sort, mondván, „a hibakezelő úgyis be van kapcsolva”.

**E)** Az `AddProblemDetails` és a `UseExceptionHandler` megvan, de az `AddExceptionHandler<ApiExceptionHandler>()` sor kimaradt. `POST /api/rooms` egy már létező névvel.

**F)** A `Program.cs`-ben ez a sor áll: `builder.Configuration.GetSection("Bookings")`. Az `appsettings.json` változatlan. `POST /api/bookings` a Könyvtárba, 10:00–11:00.

## Gyakorló feladatok

1. **Terem törlése a service-ben.** `DELETE /api/rooms/{id}` (a 06. fejezet 1. gyakorló feladata): a 409-es eseteket `ConflictException` jelezze.
2. **Felszerelések.** A felszereléslista (`GET /api/equipment`) is service-ből jöjjön: `IEquipmentService`.
3. **A foglalás hossza.** A beállítások közé vedd fel a foglalás leghosszabb időtartamát (`"MaxHours": 4`). Ennél hosszabb foglalás 400 az `EndTime` kulccsal.
4. **Múltbeli foglalás.** Múltbeli napra ne lehessen foglalni (400, `Date`). A mai dátumot ne a `DateTime.Now`-ból vedd, hanem egy `TimeProvider`-ből: `builder.Services.AddSingleton(TimeProvider.System);`, a service-ben `timeProvider.GetLocalNow()`. Így a 09. fejezet tesztjei egy rögzített időpontot adhatnak be helyette (9. fejezet, 5. gyakorló feladat; azt is oldd meg, mert a 09. fejezet tesztjei 2027 tavaszára foglalnak, és utána elbuknának).
5. **Több napló.** `LogInformation` minden új teremnél, `LogWarning`, ha valaki nem létező terem foglalását kéri. Ellenőrizd a konzolon.
6. **Saját vizsgaremek.** Bontsd rétegekre a saját API-dat: service-ek interfésszel, kivételek és kivételkezelő, napló a fontos eseményeknél, a beállítható értékek az `appsettings.json`-ben.

> **Vizsgaszemmel.** A vizsgaremek pontozásában a kód minősége külön 3 pontot ér (KKK 8.4.5). Vékony controllerek, service-ek interfésszel, egységes hibaválaszok: ezt a kódot a csapattársad is könnyen megérti, és a bemutatón is jól lehet róla beszélni. Készülj a kérdésre: miért `Scoped` a `DbContext`, és mi lenne, ha singleton volna? A helyszíni vizsgarész backend-feladatában viszont kevés az idő, és ott a feladatleírás szerinti végpontok a lényegesek: ott maradhat minden a controllerben, úgy, ahogy a 03–05. fejezetben csináltad.

---

# 08 – A kliens oldaláról nézve

| | |
|---|---|
| **Témakör** | a böngésző és az API: az eredet (origin) és a CORS (`AddCors`, házirend, `UseCors`, az előzetes `OPTIONS` kérés); webes kliens az API `wwwroot` mappájából (`UseDefaultFiles`, `UseStaticFiles`); a kliens kezeli a ProblemDetails-hibákat; mobil kliens: milyen címen éri el az API-t; API-leírás OpenAPI-val (`AddOpenApi`, `MapOpenApi`, XML-kommentek, `ProducesResponseType`) |
| **Előfeltétel** | 07. fejezet; HTML, CSS és JavaScript: űrlap, DOM, `fetch`, `async`/`await`, JSON |
| **Emlékeztető** | MDN: [Using the Fetch API](https://developer.mozilla.org/docs/Web/API/Fetch_API/Using_Fetch), [FormData](https://developer.mozilla.org/docs/Web/API/FormData), [insertRow](https://developer.mozilla.org/docs/Web/API/HTMLTableElement/insertRow); Bootstrap: [Grid](https://getbootstrap.com/docs/5.3/layout/grid/), [Tables](https://getbootstrap.com/docs/5.3/content/tables/), [Form controls](https://getbootstrap.com/docs/5.3/forms/form-control/), [Validation](https://getbootstrap.com/docs/5.3/forms/validation/), [Alerts](https://getbootstrap.com/docs/5.3/components/alerts/) |
| **Becsült idő** | 1,5 hét (kb. 6 óra) |
| **Mintakód** | [`samples/CH08`](samples/CH08): a `RoomBookingApi` a fejezet végén; a kiinduló állapota: [`samples/CH07`](samples/CH07) |

Eddig az API-t a `.http` fájlból hívtad. Az API-t azonban kliensek használják: egy weboldal, egy asztali vagy egy mobilalkalmazás. Ebben a fejezetben átülsz a kliens oldalára: a teremfoglalóhoz kész webes felület tartozik, és kiderül, mi kell ahhoz, hogy a böngésző egyáltalán szóba álljon az API-val. A fejezet végén az API leírást is kap, amelyből a kliens fejlesztője megtudja, milyen végpontok vannak, és mit várnak.

A kliens kódját nem neked kell megírnod: a jegyzet [`data/ROOM-BOOKING-CLIENT`](data/ROOM-BOOKING-CLIENT) mappájában van ([`index.html`](data/ROOM-BOOKING-CLIENT/index.html) és [`app.js`](data/ROOM-BOOKING-CLIENT/app.js)). A HTML-t, a CSS-t és a JavaScriptet a webprogramozás órákról ismered; a fejléc linkjei segítenek, ha valamit elfelejtettél. A záró feladatban már te írsz klienst.

**Olvasnivaló a fejezethez:** [Cross-Origin Resource Sharing (CORS)](https://developer.mozilla.org/docs/Web/HTTP/Guides/CORS) (MDN), [Enable Cross-Origin Requests (CORS) in ASP.NET Core](https://learn.microsoft.com/aspnet/core/security/cors?view=aspnetcore-10.0), [Static files in ASP.NET Core](https://learn.microsoft.com/aspnet/core/fundamentals/static-files?view=aspnetcore-10.0) és [OpenAPI support in ASP.NET Core API apps](https://learn.microsoft.com/aspnet/core/fundamentals/openapi/overview?view=aspnetcore-10.0) (Microsoft Learn, angolul).

---

## 8.1 Kliens egy másik címről: CORS

**Cél:** a kész webes kliens a VS Code *Live Server* bővítményével fut (`http://127.0.0.1:5500`), az API a saját címén (`http://localhost:5194`). Először nem működik együtt a kettő; a végére igen.

A kliens egy oldal: balra a kiválasztott nap foglalásai, jobbra egy űrlap az új foglaláshoz. Az `app.js` elején egy állandó mondja meg, hol az API:

```js
// A teremfoglaló API címe. Ha az oldal az API wwwroot mappájából jön,
// legyen üres szöveg: "".
const API_BASE = "http://localhost:5194";
```

Az új foglalás a 07. fejezet egységes hibaválaszaira épít: siker esetén frissíti a táblázatot, 400-nál a mezők alá írja az `errors` üzeneteit, minden más hibánál a `detail`-t mutatja egy figyelmeztető sávban.

```js
const response = await fetch(`${API_BASE}/api/bookings`, {
  method: "POST",
  headers: { "Content-Type": "application/json" },
  body: JSON.stringify(booking)
});
if (response.ok) {
  form.reset();
  showMessage("A foglalás elkészült.", "success");
  await loadBookings();
  return;
}
const problem = await response.json();
if (problem.errors) {
  showErrors(problem.errors);
} else {
  showMessage(problem.detail ?? problem.title, "danger");
}
```

Az űrlap nem ellenőriz semmit (`novalidate`): minden hibaüzenet az API-tól jön, így látszik, hogy a szerveroldali ellenőrzés a kliensig ér. A `showErrors` az API PascalCase kulcsaiból (`EndTime`) camelCase mezőnevet (`endTime`) készít, és a mezőt a Bootstrap `is-invalid` osztályával pirosra színezi. A táblázat sorai `insertRow`-val és `textContent`-tel készülnek, nem HTML-szövegből: így ha valaki egy foglalás címébe HTML-t ír, az szövegként jelenik meg, nem fut le.

> **Új elem: azonos eredet és CORS**
>
> Egy weboldal **eredete** (origin) a címének eleje: séma, gép és port. A `http://127.0.0.1:5500` és a `http://localhost:5194` két különböző eredet (a gép neve és a port is eltér). A böngésző alapszabálya, hogy egy oldal JavaScriptje csak a saját eredetéről olvashat választ (*same-origin policy*). Más eredetről csak akkor, ha a szerver a válaszában kifejezetten megengedi: ez a **CORS** (Cross-Origin Resource Sharing).
>
> A tiltás a böngészőben van, nem a szerveren: a kérés eljut az API-hoz, az válaszol is, a böngésző viszont nem adja oda a választ a JavaScriptnek, és ezt írja a konzolba (F12, *Console*):
>
> ```text
> Access to fetch at 'http://localhost:5194/api/rooms' from origin
> 'http://127.0.0.1:5500' has been blocked by CORS policy: No
> 'Access-Control-Allow-Origin' header is present on the requested resource.
> ```
>
> Az engedélyt az API adja egy **házirenddel** (policy), amely felsorolja, honnan jöhet kérés:
>
> ```csharp
> builder.Services.AddCors(options =>
>     options.AddPolicy("Frontend", policy =>
>         policy.WithOrigins("http://127.0.0.1:5500", "http://localhost:5500")
>             .AllowAnyHeader()
>             .AllowAnyMethod()));
> …
> app.UseCors("Frontend");
> ```
>
> Az `app.UseCors` az `app.UseAuthorization` elé kerüljön. Ettől kezdve a válaszban ott a fejléc: `Access-Control-Allow-Origin: http://127.0.0.1:5500`.
>
> Az egyszerű `GET` kérést a böngésző azonnal elküldi. A `POST` JSON-törzzsel és a `DELETE` viszont nem egyszerű kérés: ezek előtt a böngésző egy **előzetes kérést** (preflight) küld `OPTIONS` metódussal, és megkérdezi, szabad-e. Az `AllowAnyHeader` és az `AllowAnyMethod` erre felel igennel. A böngésző *Network* lapján az előzetes kérés külön sorként látszik.

Az előzetes kérést a `.http` fájlból is elküldheted, ugyanúgy, ahogy a böngésző teszi:

**Kérés:**

```http
OPTIONS {{RoomBookingApi_HostAddress}}/api/bookings
Origin: http://127.0.0.1:5500
Access-Control-Request-Method: POST
Access-Control-Request-Headers: content-type
```

**Válasz:**

```text
HTTP/1.1 204 No Content
Access-Control-Allow-Headers: content-type
Access-Control-Allow-Methods: POST
Access-Control-Allow-Origin: http://127.0.0.1:5500
Vary: Origin
```

**Működés:**

1. Hozz létre egy új projekt-mappát a kliensnek (például `RoomBookingClient`), másold bele a jegyzet [`data/ROOM-BOOKING-CLIENT`](data/ROOM-BOOKING-CLIENT) mappájának két fájlját, és nyisd meg a mappát VS Code-ban.
2. Indítsd el az API-t (a `http` profillal), majd a VS Code-ban a kliens `index.html`-jét a *Go Live* gombbal. Nyisd meg a böngésző konzolját (F12): a táblázat üres, a konzolban a CORS-hiba.
3. Nézd meg az API konzolablakát is: a `Lekérdezés: dátum 2027-03-15, terem (null)` Debug-bejegyzés ott van (7.5), vagyis a kérés eljutott az API-hoz.
4. Vedd fel a házirendet és a `UseCors` sort, indítsd újra az API-t, és frissítsd az oldalt.
5. Próbáld ki az űrlapot az Ellenőrizd táblázat szerint.

**Képernyőkép:** a kliens a CORS-házirenddel, *Foglalás* üres űrlappal.

<p class="figure"><img class="shot" src="img/shot_web_client.png" alt="A teremfoglaló kliens: balra a nap három foglalása, jobbra az űrlap piros hibaüzenetekkel" width="640"></p>

① a nap foglalásai az API-ból\
② az API `400`-as válaszának üzenetei, mezőnként

**Ellenőrizd:**

Az adatbázis legyen a kezdőadatok állapotában.

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az oldal a CORS-házirend nélkül | üres táblázat, üres teremlista; a konzolban a fenti hiba a `/api/rooms` és a `/api/bookings?date=2027-03-15` kérésre |
| Az oldal a házirenddel | 3 foglalás: 08:00–09:30 Díszterem, 10:00–11:30 Informatika 1, 14:00–16:00 Könyvtár; a teremlistában 10 terem |
| *Foglalás* üres űrlappal | mind az öt mező piros, alattuk az API üzenetei („A terem azonosítójának megadása kötelező.” … „A foglaló nevének megadása kötelező.”) |
| Díszterem, 09:00–10:00, *Fotózás*, *Bakos Irén* | piros sáv: „A terem ebben az időszakban már foglalt.” |
| ugyanez 09:30–10:30-ra | zöld sáv: „A foglalás elkészült.”; a táblázatban 4 sor, a második a Fotózás |
| *Törlés* a Fotózás sorában | „A foglalás törölve.”, újra 3 sor |
| A nap átállítása 2027-03-20-ra | „Erre a napra nincs foglalás.” |
| Az előzetes kérés a `.http` fájlból | a fenti `204`-es válasz |

A konzolban a `favicon.ico` 404-es hibája ártalmatlan: az oldalnak nincs ikonja. A 400-as és 409-es válaszokat a böngésző szintén pirossal jelzi a konzolban (`Failed to load resource`): ez nem hiba a kódban, a kliens kezeli őket.

---

## 8.2 A kliens az API-ból: `wwwroot`

**Cél:** a kliens az API-val együtt, ugyanarról a címről fut. Így nincs szükség CORS-ra, és telepítéskor egyetlen alkalmazást kell elindítani.

> **Új elem: statikus fájlok**
>
> Az ASP.NET Core a projekt `wwwroot` mappájából fájlokat is ki tud szolgálni, változtatás nélkül (ezek a **statikus fájlok**: HTML, CSS, JavaScript, képek). Két sor kell hozzá a `Program.cs`-ben, a `UseHttpsRedirection` után:
>
> ```csharp
> app.UseDefaultFiles();
> app.UseStaticFiles();
> ```
>
> A `UseStaticFiles` a `/app.js` kérésre a `wwwroot/app.js` fájlt adja vissza. A `UseDefaultFiles` gondoskodik róla, hogy a puszta `/` címre az `index.html` jöjjön; ezért kell a `UseStaticFiles` elé kerülnie.
>
> Ha az oldal és az API ugyanarról az eredetről jön, a `fetch`-nek elég a relatív cím: `fetch("/api/rooms")`. Ezért kell az `API_BASE` üres szöveg legyen.

**Működés:**

1. Hozd létre a `wwwroot` mappát az API projektjében (Visual Studióban: jobb kattintás a projekten, *Add → New Folder*), és másold bele a kliens két fájlját.
2. A `wwwroot/app.js`-ben: `const API_BASE = "";`.
3. A `Program.cs`-be a két sor a doboz szerint.
4. Indítsd el az API-t, és nyisd meg a böngészőben a `http://localhost:5194/` címet.
5. A CORS-házirend maradhat: ha a klienst Live Serverrel fejleszted tovább, arra továbbra is szükség van.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `http://localhost:5194/` | a kliens, a 3 foglalással; a konzolban nincs CORS-hiba |
| A 8.1 Ellenőrizd táblázatának űrlapsorai | ugyanazok az eredmények |
| A böngésző *Network* lapja | a kérések a `localhost:5194`-re mennek, előzetes `OPTIONS` kérés nincs |
| `http://localhost:5194/index.html` | ugyanaz az oldal |

---

## 8.3 Mobil kliens

**Cél:** tudod, milyen címen éri el az API-t egy mobil kliens, és mire kell figyelni az API oldalán.

A KKK szerint a vizsgaremek kliense asztali és mobil eszközön is használható legyen: ez lehet natív mobilalkalmazás, vagy azzal hasonló élményt adó webes kliens. A teremfoglaló kliense Bootstrap-rácson épül (`col-lg-7`, `col-lg-5`): keskeny képernyőn a két oszlop egymás alá kerül, a táblázat pedig egy `table-responsive` dobozban vízszintesen görgethető, így telefonon is használható. A natív Android-klienst a .NET MAUI jegyzet 7.5 feladata mutatja be; az ott használt minta-API ugyanilyen végpontokat ad, mint a te API-d.

Hogy a kliens milyen címen éri el a gépeden futó API-t, az attól függ, hol fut:

| Honnan? | A cím | Megjegyzés |
|---|---|---|
| a böngésződ ugyanazon a gépen | `http://localhost:5194` | |
| az Android-emulátor | `http://10.0.2.2:5194` | az emulátorban a `localhost` maga az emulált telefon; a `10.0.2.2` a gépedre mutat |
| egy valódi telefon ugyanazon a Wi-Fi-hálózaton | `http://<a gép IP-címe>:5194` | az API-nak minden hálózati címen figyelnie kell (`"applicationUrl": "http://0.0.0.0:5194"`), és a Windows tűzfalának át kell engednie a portot |

Az API oldalán három dolog fontos:

- **A `http` profil.** Az emulátor a fejlesztői tanúsítványt nem fogadja el, ezért a mobil kliens `http`-n hívja az API-t (a MAUI-jegyzet leírja, hogyan kell ezt az Androidon engedélyezni).
- **CORS nem kell.** A CORS a böngésző szabálya; egy natív alkalmazás bármelyik címről olvashat választ. (A telefon böngészőjében futó webes kliensre viszont ugyanúgy érvényes, mint a gépen.)
- **Egyforma válaszok.** A mobil kliens ugyanazt a JSON-t kapja: camelCase nevek, a dátum `"2027-03-15"`, az idő `"09:30:00"` formájú szöveg, a hiba ProblemDetails. Ha az API következetes, minden kliens ugyanazzal a kóddal dolgozhatja fel.

**Képernyőkép:** a kliens telefonnézetben (Pixel 7): felül a foglalások, alattuk az űrlap.

<p class="figure"><img class="shot" src="img/shot_web_client_phone.png" alt="A teremfoglaló kliens keskeny képernyőn: a táblázat felül, az űrlap alatta" width="230"></p>

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A böngésző fejlesztői eszközeiben telefonnézet (F12, *Toggle device toolbar*, például Pixel 7) | a foglalások táblázata felül, az űrlap alatta; az oldal nem lóg ki oldalra |
| Az Android-emulátor Chrome böngészőjében: `http://10.0.2.2:5194/` | a kliens a 3 foglalással (a 8.2 után) |
| Ugyanott: `http://localhost:5194/` | nem töltődik be: az emulátor saját magát kérdezi |

---

## 8.4 API-leírás: OpenAPI

**Cél:** az API gépileg olvasható leírást kap, amelyből a kliens fejlesztője (vagy a csapattársad) megtudja, milyen végpontok vannak, mit várnak és mit adnak vissza.

> **Új elem: OpenAPI-dokumentum**
>
> Az **OpenAPI** szabványos JSON-formátum egy REST API leírására: végpontok, paraméterek, a kérés és a válasz szerkezete, a lehetséges státuszkódok. Az 1.1 feladatban a projektsablonból kikapcsoltuk, mert addig a `.http` fájl elég volt. Visszakapcsolva az ASP.NET Core a controllerekből magától elkészíti a leírást. NuGet-csomag kell hozzá: `Microsoft.AspNetCore.OpenApi` (10.0.x, ugyanaz a verzió, mint az EF Core-é).
>
> ```csharp
> builder.Services.AddOpenApi();
> …
> var app = builder.Build();
>
> app.UseExceptionHandler();
>
> if (app.Environment.IsDevelopment())
> {
>     app.MapOpenApi();
> }
> ```
>
> A leírás a `/openapi/v1.json` címen olvasható, de csak fejlesztés közben (7.5: környezetek): az éles API-ról nem kell mindenkinek tudnia, milyen végpontjai vannak.
>
> A leírás pontosabb lesz, ha a controllerben megadod, milyen válaszok lehetnek. Az XML-kommentek (`///`) szövegét is beleteszi: ehhez a projektfájlba (`.csproj`, dupla kattintás a projekt nevén) a `PropertyGroup`-ba két sor kell. A második kikapcsolja a figyelmeztetést azokra az osztályokra, amelyeknek nincs XML-kommentje.
>
> ```xml
> <GenerateDocumentationFile>true</GenerateDocumentationFile>
> <NoWarn>$(NoWarn);1591</NoWarn>
> ```
>
> ```csharp
> [Route("api/[controller]")]
> [ApiController]
> [Produces("application/json")]
> public class BookingsController(IBookingService bookingService)
>     : ControllerBase
> {
>     …
>     /// <summary>Új foglalás.</summary>
>     /// <remarks>Ütköző foglalásnál 409, nyitvatartáson kívül 400.</remarks>
>     [HttpPost]
>     [ProducesResponseType(StatusCodes.Status201Created)]
>     [ProducesResponseType(StatusCodes.Status400BadRequest)]
>     [ProducesResponseType(StatusCodes.Status409Conflict)]
>     public async Task<ActionResult<BookingDto>> CreateBooking(
>         BookingInputDto input)
> ```
>
> A `[Produces("application/json")]` megmondja, hogy a controller JSON-t ad vissza. A `ProducesResponseType` felsorolja a lehetséges státuszkódokat; ha egyet is megadsz, a sikereset is meg kell adnod (`Status200OK`), mert az attribútumok nélkül kikövetkeztetett 200 ilyenkor kimarad. A hibakódokhoz a leírás magától a `ProblemDetails` szerkezetet rendeli.

A leírás egy részlete, a `GET /api/bookings/{id}` végpont (a böngészőben vagy a `.http` fájlból kérd le a `/openapi/v1.json` címet):

```json
"/api/bookings/{id}": {
  "get": {
    "tags": [ "Bookings" ],
    "summary": "Egy foglalás.",
    "parameters": [ { "name": "id", "in": "path", "required": true, … } ],
    "responses": {
      "200": {
        "description": "OK",
        "content": { "application/json": {
          "schema": { "$ref": "#/components/schemas/BookingDto" } } }
      },
      "404": {
        "description": "Not Found",
        "content": { "application/json": {
          "schema": { "$ref": "#/components/schemas/ProblemDetails" } } }
      }
    }
  }
}
```

A `components/schemas` részben a DTO-k szerkezete van, az ellenőrző attribútumokkal együtt: a `BookingInputDto`-nál a kötelező mezők listája (`required`) és a `title` legnagyobb hossza (`maxLength: 100`).

A leírás JSON-ja olvasható, de nem kényelmes. Kényelmes, kipróbálható weboldalt készít belőle például a *Swagger UI* vagy a *Scalar*; ezek külön NuGet-csomagok, a jegyzet nem használja őket. A `.http` fájl is leírás: ha minden végpontra van benne egy-egy jól elnevezett kérés, a csapattársad abból is megtanulja az API-t, és rögtön ki is próbálhatja.

**Működés:**

1. Telepítsd a `Microsoft.AspNetCore.OpenApi` csomagot (10.0.x).
2. `AddOpenApi` és `MapOpenApi` a doboz szerint.
3. A projektfájlba a két sor, a `BookingsController` minden végpontjára `/// <summary>`, a listára a két paraméter leírása is (`/// <param name="date">Csak ennek a napnak a foglalásai.</param>`).
4. `[Produces("application/json")]` a controllerre, és `ProducesResponseType` a végpontokra: `GET /{id}` 200 és 404, `POST` 201, 400 és 409, `DELETE` 204 és 404.
5. Kérd le a leírást, és keresd meg benne a foglalás végpontjait.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `GET /openapi/v1.json` | `200`, `"openapi": "3.1.1"`, `"title": "RoomBookingApi \| v1"` |
| a `POST /api/bookings` leírása | `"summary": "Új foglalás."`, válaszok: `201` (`BookingDto`), `400` és `409` (`ProblemDetails`) |
| a `GET /api/bookings` paraméterei | `date` és `roomId`, a `<param>` szövegével |
| a `ProducesResponseType` nélküli `GET /api/rooms/{id}` | csak `200` szerepel benne |
| `GET /openapi/v1.json` a `production` profillal | `404` |

---

## 8.5 Az edzőterem a böngészőben

**Cél:** webes klienst írsz a 7.6 feladat `GymApi`-jához, és felkészíted rá az API-t. A fejezet záró feladata: új elem nincs benne, egyedül oldd meg.

**Az API-ban:**

- Új végpont: `GET /api/members`, a tagok név szerint (`MemberDto`: `id`, `name`), egy új `IMemberService`-ből.
- CORS-házirend a Live Server címeire, a kliens a `wwwroot`-ból is elérhető.
- OpenAPI-leírás: minden végpontnak `summary`, a jelentkezésnek a lehetséges válaszai (204, 404, 409).

**A kliens** (`index.html` és `app.js`, Bootstrappel):

- Felül egy dátummező (alapértéke 2027-03-15) és egy lenyíló lista a tagokkal.
- Alatta táblázat a nap óráiról: kezdés (`07:00`), az óra címe, az edző, a foglaltság (`3/10`), és soronként egy *Jelentkezés* gomb.
- A gomb a kiválasztott tagot jelentkezteti az órára. Siker esetén zöld sáv („Sikeres jelentkezés.”), hiba esetén piros sáv az API `detail` üzenetével; utána a táblázat frissül.

**Ellenőrizd:**

Az adatbázis legyen a kezdőadatok állapotában.

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az oldal betöltése | 3 óra: 07:00 Reggeli jóga, Fekete Anna, 3/10; 17:00 Funkcionális edzés, Lengyel Bence, 3/8; 18:30 Spinning, Sipos Dóra, 2/2; a listában 6 tag, Antal Rékától Fazekas Gergőig |
| Antal Réka, Spinning | „Az óra megtelt.” |
| Deák Márk, Reggeli jóga | „Sikeres jelentkezés.”, a foglaltság 4/10 |
| ugyanez még egyszer | „A tag már jelentkezett erre az órára.” |
| Bíró Tamás, Reggeli jóga | „Egy napra legfeljebb 2 órára lehet jelentkezni.” |
| Az oldal Live Serverről (`API_BASE` a teljes címmel) | ugyanígy működik |
| `/openapi/v1.json` | a jelentkezés leírásában `204`, `404` és `409` |

**Továbbfejlesztési lehetőségek:**

- A kiválasztott tag órái egy második táblázatban (`GET /api/members/{id}/sessions`), soronként *Lejelentkezés* gombbal.
- A teli órák gombja legyen letiltva (`disabled`), a sor halványabb.

---

## Mi a hiba?

Előbb gondold végig, mi történik, utána próbáld ki, és javítsd ki.

**A)** A házirend: `policy.WithOrigins("http://127.0.0.1:5500/")` (a cím végén perjel van). A kliens Live Serverről fut.

**B)** A házirend csak ennyi: `policy.WithOrigins("http://127.0.0.1:5500", "http://localhost:5500")`. A foglalások listája megjelenik. Mi történik, ha a felhasználó foglalni próbál?

**C)** A házirend `policy.WithOrigins("http://localhost:5500")` és a két `Allow…` hívás. A Live Server a szokásos címén, `http://127.0.0.1:5500`-on nyitja meg az oldalt.

**D)** A kliens a `wwwroot`-ban van, a `Program.cs`-ben csak az `app.UseStaticFiles();` sor szerepel. A felhasználó a `http://localhost:5194/` címet írja be.

**E)** A kliens egy fejlesztője a táblázat terem-oszlopát így tölti ki: `row.insertCell().textContent = booking.RoomName;`. A konzolban nincs hiba. Mit lát a felhasználó?

**F)** A mobil kliens az Android-emulátorban fut, és az API címeként a `http://localhost:5194`-et kapta.

## Gyakorló feladatok

1. **Felszerelés szerinti szűrés.** A teremfoglaló kliensébe egy lenyíló lista a felszerelésekkel (`GET /api/equipment`); a teremlista csak az ilyen felszereléssel rendelkező termeket mutassa (`GET /api/rooms?equipment=…`).
2. **Megerősítés.** A *Törlés* előtt a kliens kérdezzen rá (`confirm`), és a törlés gombja a művelet idejére legyen letiltva.
3. **Kliensoldali ellenőrzés.** Az űrlap ellenőrizze a kötelező mezőket és az időpontok sorrendjét a küldés előtt is (`required`, a Bootstrap *Validation* mintája szerint). Miért kell a szerveroldali ellenőrzés ennek ellenére is?
4. **A könyvtár kliense.** Készíts klienst az 5. fejezet könyvtári API-jához: könyvlista lapozással (4.3). Figyelem: a `X-Total-Count` fejlécet a böngésző csak akkor adja oda a JavaScriptnek, ha a házirend megengedi (`.WithExposedHeaders("X-Total-Count")`). Próbáld ki nélküle is.
5. **API-leírás.** Lásd el a `RoomsController`-t és az `EquipmentController`-t is `summary`-vel és `ProducesResponseType`-pal, és nézd meg a leírásban.
6. **Saját vizsgaremek.** Állítsd be a CORS-t a saját webes kliensed címére, és készítsd el az API OpenAPI-leírását; a vizsgaremek dokumentációjában hivatkozz rá.

> **Vizsgaszemmel.** A helyszíni vizsgarészben a frontend programozás (HTML, CSS, JavaScript, REST API kliens) 15 pontot ér (KKK 8.4.5): ez a fejezet kliense pontosan ilyen feladat. Ha a kliens a konzolban CORS-hibát ír, ne a JavaScriptben keresd a hibát, hanem az API házirendjében. A vizsgaremeknél a KKK azt kéri, hogy a kliens asztali és mobil eszközön is használható legyen, a dokumentáció pedig tartalmazza a komponensek technikai leírását: az OpenAPI-leírás és a `.http` fájl ennek jó alapja.

---

# 09 – Integrációs tesztek xUnit-tal

| | |
|---|---|
| **Témakör** | integrációs teszt: az API a memóriában fut, a teszt valódi HTTP-kéréseket küld neki; xUnit (`[Fact]`, `[Theory]`, `[InlineData]`, `Assert`); `WebApplicationFactory<Program>`, `IClassFixture`; a válasz tartalma (`GetFromJsonAsync`, `ReadFromJsonAsync`); saját tesztadatbázis (`UseSetting`, `CreateHost`); írás tesztelése (`PostAsJsonAsync`, `Location`, ProblemDetails); hamis service (`ConfigureTestServices`); a teszteredmények dokumentálása |
| **Előfeltétel** | 07. fejezet (a service-ek interfésszel), 08. fejezet |
| **Emlékeztető** | [Unit testing C# code in .NET using dotnet test and xUnit](https://learn.microsoft.com/dotnet/core/testing/unit-testing-csharp-with-xunit) (Microsoft Learn) |
| **Becsült idő** | 1,5 hét (kb. 6 óra) |
| **Mintakód** | [`samples/CH09`](samples/CH09): a `RoomBookingApi` és a tesztjei; a kiinduló állapota: [`samples/CH08`](samples/CH08) |

Eddig minden végpontot kézzel próbáltál ki: elküldted a `.http` fájl kérését, és összevetetted a választ az Ellenőrizd táblázattal. Ez lassú, és egy módosítás után senki sem ismétli meg az összeset. Egy **automatikus teszt** ugyanezt csinálja, programból: elküldi a kérést, és ellenőrzi a választ. Egy gombnyomásra mind lefut, néhány másodperc alatt.

Ebben a fejezetben **integrációs teszteket** írunk: a teszt az egész API-t elindítja (controller, service, `DbContext`, adatbázis), és a kéréseit ugyanazon az úton küldi, mint egy kliens, csak hálózat nélkül, a memóriában. Az egységteszt (unit test) ezzel szemben egyetlen osztályt vagy metódust vizsgál, a többitől elszigetelve; erről a szoftvertesztelés tantárgyban lesz szó. Egy API-nál az integrációs teszt adja a legtöbbet: azt ellenőrzi, amit a kliens is lát.

A fejezet a 08. fejezet végén kész `RoomBookingApi`-t teszteli. A záró feladatban a `GymApi` tesztjeit írod meg.

**Olvasnivaló a fejezethez:** [Integration tests in ASP.NET Core](https://learn.microsoft.com/aspnet/core/test/integration-tests?view=aspnetcore-10.0) és [Choosing a testing strategy](https://learn.microsoft.com/ef/core/testing/choosing-a-testing-strategy) (Microsoft Learn, angolul).

---

## 9.1 Az első integrációs teszt

**Cél:** új tesztprojekt a megoldásban, és egy teszt, amely ellenőrzi, hogy a `GET /api/rooms` 200-as választ ad.

> **Új elem: xUnit-teszt**
>
> A teszt egy `public` metódus a `[Fact]` attribútummal. Három részből áll, üres sorral elválasztva (*Arrange–Act–Assert*): előkészítés, a vizsgált művelet, ellenőrzés. Az ellenőrzést az `Assert` osztály metódusai végzik; ha egy nem teljesül, a teszt elbukik, és a hibaüzenet megmondja, mit várt és mit kapott.
>
> ```csharp
> [Fact]
> public async Task GetRooms_ReturnsOk()
> {
>     HttpResponseMessage response = await client.GetAsync("/api/rooms");
>
>     Assert.Equal(HttpStatusCode.OK, response.StatusCode);
> }
> ```
>
> A teszt neve három részből áll: *Metódus_Helyzet_ElvártEredmény* (a helyzet elmaradhat, ha nincs különösebb helyzet). Így a tesztlistából első ránézésre kiderül, mi romlott el. Az `Assert.Equal` első paramétere az **elvárt**, a második a **kapott** érték.

> **Új elem: `WebApplicationFactory` és `IClassFixture`**
>
> A `WebApplicationFactory<Program>` (a `Microsoft.AspNetCore.Mvc.Testing` csomagból) elindítja az API-t a memóriában, ugyanazzal a `Program.cs`-sel, mint egyébként. A `CreateClient()` egy `HttpClient`-et ad, amely ennek az API-nak küldi a kéréseket, hálózat nélkül.
>
> ```csharp
> public class RoomsTests(WebApplicationFactory<Program> factory)
>     : IClassFixture<WebApplicationFactory<Program>>
> {
>     private readonly HttpClient client = factory.CreateClient();
>     …
> }
> ```
>
> Az `IClassFixture` miatt az xUnit egyetlen gyárat (factory) készít az osztály összes tesztjéhez, és mindegyik tesztnek ugyanazt adja a konstruktorban: így az API osztályonként csak egyszer indul el. A `Program` a `Program.cs` legfelső szintű utasításaiból készülő osztály; a .NET 10-ben publikus, ezért a tesztprojekt is látja.

**Működés:**

1. A *Solution Explorer*ben jobb kattintás a megoldáson (*Solution*), *Add → New Project*, sablon: **xUnit Test Project**, név: `RoomBookingApi.Tests`, keretrendszer: .NET 10.0. A *Location* mező azt a mappát mutassa, amelyikben a `RoomBookingApi` mappa van: a tesztprojekt az API mappája **mellé** kerüljön, ne bele, különben az API nem fordul le (kiegészítők, A.7). A sablon `UnitTest1.cs` fájlját töröld.
2. A tesztprojektnek látnia kell az API-t: jobb kattintás a tesztprojekt *Dependencies* elemén, *Add Project Reference*, pipáld be a `RoomBookingApi`-t.
3. NuGet a tesztprojektbe: `Microsoft.AspNetCore.Mvc.Testing`, a **10.0.x** verzió (ugyanaz, mint az EF Core-é; a legújabb 11.x a .NET 10-zel nem működik).
4. Új osztály: `RoomsTests.cs`, a dobozok szerint (`using System.Net;` és `using Microsoft.AspNetCore.Mvc.Testing;` kell hozzá).
5. *Test → Test Explorer*, majd *Run All Tests*. A teszt az API fejlesztői adatbázisát olvassa: legyen meg a 06. fejezet `RoomBooking` adatbázisa.
6. Írd át az elvárt státuszkódot `HttpStatusCode.NotFound`-ra, futtasd újra, és olvasd el a hibaüzenetet. Utána írd vissza.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| *Run All Tests* | 1 teszt, zöld |
| Elvárt érték: `NotFound` | piros; a *Test Detail Summary*-ben: `Expected: NotFound`, `Actual: OK` |
| `dotnet test` a megoldás mappájában (*View → Terminal*) | `Passed!  - Failed:     0, Passed:     1` |

---

## 9.2 A válasz tartalma

**Cél:** a tesztek a válasz törzsét is ellenőrzik: hány terem jött, milyen sorrendben, és a szűrés jó termeket ad-e vissza.

> **Új elem: JSON-válasz olvasása és paraméteres teszt**
>
> A `GetFromJsonAsync<T>` elküldi a `GET` kérést, és a JSON-választ rögtön `T` típusú objektummá alakítja. A típus az API saját DTO-ja lehet, hiszen a tesztprojekt hivatkozik az API-ra.
>
> ```csharp
> List<RoomDto>? rooms =
>     await client.GetFromJsonAsync<List<RoomDto>>("/api/rooms");
>
> Assert.NotNull(rooms);
> Assert.Equal(10, rooms.Count);
> Assert.Equal("101", rooms[0].Name);
> Assert.Equal("Tornaterem", rooms[^1].Name);
> ```
>
> Az `Assert.NotNull` után a fordító már tudja, hogy a `rooms` nem `null`, ezért nem kell `!`. A `rooms[^1]` a lista utolsó eleme.
>
> Ha ugyanazt a tesztet több adattal is le akarod futtatni, `[Fact]` helyett `[Theory]` kell, és minden adatsorhoz egy `[InlineData]`. Az adatok sorban a metódus paramétereibe kerülnek; a *Test Explorer* minden sort külön tesztként mutat.
>
> ```csharp
> [Theory]
> [InlineData(1, "Díszterem")]
> [InlineData(6, "Nyelvi labor")]
> [InlineData(7, "101")]
> public async Task GetRoom_ExistingId_ReturnsRoom(int id, string name)
> {
>     RoomDto? room =
>         await client.GetFromJsonAsync<RoomDto>($"/api/rooms/{id}");
>
>     Assert.NotNull(room);
>     Assert.Equal(id, room.Id);
>     Assert.Equal(name, room.Name);
> }
> ```

További hasznos ellenőrzések: `Assert.True(feltétel)`, `Assert.Contains(elem, lista)`, `Assert.Single(lista)` (pontosan egy elem van benne, és visszaadja), `Assert.All(lista, elem => …)` (minden elemre lefut az ellenőrzés).

**Működés:**

1. A `RoomsTests` osztályba a 10 termes teszt (`GetRooms_ReturnsTenRoomsOrderedByName`) és a paraméteres `GetRoom_ExistingId_ReturnsRoom` a doboz szerint (`using System.Net.Http.Json;` és `using RoomBookingApi.Dtos;`).
2. `GetRoom_UnknownId_ReturnsNotFound`: a `/api/rooms/99` státuszkódja `NotFound`. Ehhez a `GetAsync` kell, nem a `GetFromJsonAsync` (a „Mi a hiba?” C része).
3. `GetRooms_ByEquipment_ReturnsMatchingRooms(string equipment, int expectedCount)` három adatsorral: `projektor` 6, `zongora` 1, `lézer` 0. A darabszámon kívül ellenőrizze, hogy minden visszaadott terem felszerelései között ott van a keresett: `Assert.All(rooms, room => Assert.Contains(equipment, room.Equipment));`.
4. Futtasd a teszteket. Utána írd át a 10 termes tesztben az elvárt számot 11-re, és nézd meg a hibaüzenetet.

**Képernyőkép:** a *Test Explorer* a hibás elvárt értékkel. A képen a fejezet végi állapot látszik (17 teszt), a 9.2 után nálad 9 van.

<p class="figure"><img class="shot" src="img/shot_vs_tests_red.png" alt="Test Explorer: 16 zöld és 1 piros teszt, a piros sor mellett a hibaüzenet" width="640"></p>

① a sikertelen tesztek száma\
② a piros teszt\
③ a hibaüzenet

**Képernyőkép:** a teszt részletei: kattints a tesztre a *Test Explorer*ben.

<p class="figure"><img class="shot" src="img/shot_vs_test_detail.png" alt="Test Detail Summary: a teszt neve, a forrássor, Expected: 11, Actual: 10" width="320"></p>

① a teszt neve és a forrásfájl sora\
② az elvárt és a tényleges érték

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| *Run All Tests* | 9 teszt, mind zöld; a *Test Explorer*ben a két `[Theory]` három-három sora külön látszik |
| 10 helyett 11 terem | piros: `Assert.Equal() Failure: Values differ`, `Expected: 11`, `Actual:   10` |

---

## 9.3 Saját tesztadatbázis

**Cél:** a tesztek külön adatbázist kapnak, amely minden tesztosztály előtt a kezdőadatok állapotába áll vissza. Így a tesztek írhatnak is, és mindig ugyanabból az állapotból indulnak.

Eddig a tesztek a fejlesztői adatbázist olvasták. Ez két okból rossz: ha kézzel kipróbálsz valamit (például felveszel egy termet), a 10 termes teszt elbukik, pedig az API jó; és ha egy teszt foglalást vesz fel, az a fejlesztői adatbázisban marad (a „Mi a hiba?” B része).

> **Új elem: saját gyár a tesztekhez**
>
> A `WebApplicationFactory<Program>`-ból saját osztály származtatható, amely két ponton beavatkozik:
>
> ```csharp
> public class RoomBookingApiFactory : WebApplicationFactory<Program>
> {
>     // A tesztek saját adatbázisa: a fejlesztői adatbázishoz nem nyúlnak.
>     private const string TestConnection =
>         @"Server=(localdb)\MSSQLLocalDB;Database=RoomBookingTests;" +
>         "Trusted_Connection=True";
>
>     protected override void ConfigureWebHost(IWebHostBuilder builder)
>     {
>         builder.UseSetting("ConnectionStrings:DefaultConnection",
>             TestConnection);
>     }
>
>     protected override IHost CreateHost(IHostBuilder builder)
>     {
>         IHost host = base.CreateHost(builder);
>         // Minden tesztosztály tiszta adatbázissal indul:
>         // törlés, a migrációk és a kezdőadatok (UseSeeding).
>         using IServiceScope scope = host.Services.CreateScope();
>         ApplicationDbContext context = scope.ServiceProvider
>             .GetRequiredService<ApplicationDbContext>();
>         context.Database.EnsureDeleted();
>         context.Database.Migrate();
>         return host;
>     }
> }
> ```
>
> A `ConfigureWebHost` az API beállításait írja felül: a `UseSetting` kulcsa ugyanaz, mint az `appsettings.json`-ben (a szakasz és a kulcs kettősponttal), így a `Program.cs` a tesztadatbázis kapcsolati szövegét kapja. A `CreateHost` az API elindítása után fut le: törli a tesztadatbázist, majd a `Migrate` létrehozza a migrációk szerint, és lefuttatja a `UseSeeding`-et is. Ugyanaz történik, mint a `Drop-Database` és az `Update-Database` parancsnál, csak programból.
>
> A `using IServiceScope` sor egy „kérésnyi” hatókört nyit (a `DbContext` scoped, 7.2), és a `using` miatt a metódus végén le is zárja.

Mivel minden tesztosztály ugyanazt az adatbázist törli és hozza létre, a tesztosztályok nem futhatnak egyszerre. Az xUnit alapból párhuzamosan futtatja őket; ezt kapcsolja ki ez a sor, a gyár fájljában, a `namespace` előtt:

```csharp
// A tesztosztályok egymás után fussanak: ugyanazt az adatbázist használják.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
```

Az EF Core-nak van egy memóriában működő szolgáltatója is (*InMemory*), amelyet sok leírás ajánl tesztekhez. Az EF Core dokumentációja kifejezetten lebeszél róla: nem úgy viselkedik, mint egy valódi adatbázis (például nem ellenőrzi az idegen kulcsokat és a `CHECK` megkötést). Egy LocalDB-adatbázis elég gyors, és pontosan azt teszteled vele, ami élesben is fut.

**Működés:**

1. Új osztály a tesztprojektben: `RoomBookingApiFactory.cs`, a doboz és a fenti attribútum szerint. A `using` sorok: `Microsoft.AspNetCore.Hosting`, `Microsoft.AspNetCore.Mvc.Testing`, `Microsoft.EntityFrameworkCore`, `Microsoft.Extensions.DependencyInjection`, `Microsoft.Extensions.Hosting`, `RoomBookingApi.Data`.
2. A `RoomsTests` a saját gyárat kapja: `public class RoomsTests(RoomBookingApiFactory factory) : IClassFixture<RoomBookingApiFactory>`.
3. Futtasd a teszteket, majd nézd meg a *SQL Server Object Explorer*ben: megjelent a `RoomBookingTests` adatbázis.
4. Vegyél fel kézzel egy termet a fejlesztői adatbázisba (`.http` fájl, `POST /api/rooms`), és futtasd újra a teszteket.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| *Run All Tests* | 9 teszt, zöld |
| Az adatbázisok listája | `RoomBooking` és `RoomBookingTests` |
| Egy új terem a fejlesztői adatbázisban, utána *Run All Tests* | továbbra is zöld: a tesztek nem a fejlesztői adatbázist használják |

---

## 9.4 Írás tesztelése

**Cél:** tesztek a foglalások felvételére és törlésére, a hibás esetekkel együtt.

> **Új elem: `PostAsJsonAsync` és a hibaválasz olvasása**
>
> A `PostAsJsonAsync` JSON-ná alakítja az objektumot, és elküldi a kérés törzsében. A bemenet itt is az API saját DTO-ja:
>
> ```csharp
> BookingInputDto input = NewBooking("2027-04-01", "10:00", "11:00");
>
> HttpResponseMessage response =
>     await client.PostAsJsonAsync("/api/bookings", input);
>
> Assert.Equal(HttpStatusCode.Created, response.StatusCode);
> BookingDto? created =
>     await response.Content.ReadFromJsonAsync<BookingDto>();
> Assert.NotNull(created);
> Assert.Equal("Könyvtár", created.RoomName);
> Assert.Equal($"/api/bookings/{created.Id}",
>     response.Headers.Location?.AbsolutePath);
> ```
>
> A `Location` fejléc teljes cím (`http://localhost/api/bookings/11`); az `AbsolutePath` ennek az útvonal része. A hibaválasz is objektumba olvasható: 400-nál `ValidationProblemDetails` (az `Errors` szótárban a mezők nevei), a többinél `ProblemDetails` (a `Detail` az üzenet). Mindkettő a `Microsoft.AspNetCore.Mvc` névtérben van.
>
> ```csharp
> ValidationProblemDetails? problem = await response.Content
>     .ReadFromJsonAsync<ValidationProblemDetails>();
> Assert.NotNull(problem);
> Assert.True(problem.Errors.ContainsKey("EndTime"));
> ```

A tesztek sorrendje nem garantált, ezért egyik teszt sem építhet a másik eredményére. Ha két teszt ugyanarra a napra foglalna ugyanabba a terembe, az egyik ütközést kapna, attól függően, melyik fut előbb. Ezért mindegyik saját napot kap (április 1., 2., 3.); az ütközés tesztje a kezdőadatok egy foglalásával ütközik, amelyet egyik teszt sem módosít.

Az ismétlődő bemenetet egy segédmetódus állítja elő:

```csharp
private static BookingInputDto NewBooking(
    string date, string start, string end) => new()
{
    RoomId = 2,
    Date = DateOnly.Parse(date),
    StartTime = TimeOnly.Parse(start),
    EndTime = TimeOnly.Parse(end),
    Title = "Teszt",
    BookedBy = "Teszt Elek"
};
```

**Működés:**

1. Új tesztosztály: `BookingsTests`, a `RoomBookingApiFactory`-val, a `NewBooking` segédmetódussal.
2. `CreateBooking_ValidInput_ReturnsCreatedWithLocation`: a doboz első példája.
3. `CreateBooking_EndBeforeStart_ReturnsBadRequest`: 2027-04-02, 12:00–11:00; 400, és az `Errors`-ban ott az `EndTime` kulcs.
4. `CreateBooking_OverlapsExisting_ReturnsConflict`: a Könyvtár 2027-03-15-én 14:00–16:00-ig foglalt (kezdőadat), az új foglalás 15:00–17:00; 409, és a `Detail` „A terem ebben az időszakban már foglalt.”.
5. `DeleteBooking_Existing_ReturnsNoContentThenNotFound`: felvesz egy foglalást (2027-04-03), a `Location` címre `DeleteAsync`, majd `GetAsync`; 204, majd 404.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| *Run All Tests* | 13 teszt, zöld |
| A *Test Explorer*ben csak a `BookingsTests` futtatása, kétszer egymás után | mindkétszer zöld: a gyár minden futás elején visszaállítja az adatbázist |
| A `BookingService`-ben a 409 helyett ideiglenesen `InvalidInputException` | a `CreateBooking_OverlapsExisting_ReturnsConflict` piros: `Expected: Conflict`, `Actual: BadRequest` |

---

## 9.5 Hamis service

**Cél:** a controllert és a hibakezelést adatbázis nélkül teszteled: a `RoomService` helyére egy hamis service kerül, amely mindig ugyanazt válaszolja.

> **Új elem: függőség cseréje a tesztben**
>
> A 7.1 feladatban a controller az `IRoomService` interfészt kéri, nem a `RoomService` osztályt. Ezért a tesztben bármilyen más osztály a helyére tehető, amely megvalósítja az interfészt. Az ilyen helyettesítő a **hamis objektum** (angolul fake vagy mock), a módszer a *mockolás*.
>
> ```csharp
> // Hamis service: adatbázis nélkül, mindig ugyanazt válaszolja.
> public class FakeRoomService : IRoomService
> {
>     public Task<List<RoomDto>> GetRoomsAsync(
>         string? equipment, int? minCapacity)
>     {
>         List<RoomDto> rooms = new()
>         {
>             new() { Id = 1, Name = "Próbaterem", Floor = 0, Capacity = 10 }
>         };
>         return Task.FromResult(rooms);
>     }
>
>     public Task<RoomDto> GetRoomAsync(int id)
>     {
>         throw new NotFoundException($"Nincs {id} azonosítójú terem.");
>     }
>     …
> }
> ```
>
> A metódusok nem `async`-ok, mert nem várnak semmire: a `Task.FromResult` egy már kész eredményt csomagol `Task`-ba. A csere a gyár `WithWebHostBuilder` metódusával történik; a `ConfigureTestServices` a `Program.cs` regisztrációi után fut, és a később regisztrált megvalósítás nyer:
>
> ```csharp
> private readonly HttpClient client = factory
>     .WithWebHostBuilder(builder => builder.ConfigureTestServices(
>         services => services.AddScoped<IRoomService, FakeRoomService>()))
>     .CreateClient();
> ```
>
> Az ilyen teszt azt vizsgálja, ami a controller körül van: az útvonalat, a modellellenőrzést és azt, hogy a service kivételéből a jó válasz lesz-e. A hamis objektumokat általában egy NuGet-csomaggal készítik (például Moq vagy NSubstitute); egy kis interfésznél kézzel is gyorsan megírható.

**Működés:**

1. `FakeRoomService` a tesztprojektbe: a `GetRoomsAsync` és a `GetRoomAsync` a doboz szerint, a `CreateRoomAsync` `ConflictException`-t dob („Ilyen nevű terem már van.”), a felszerelés két metódusa `NotImplementedException`-t. Ha a 07. fejezet 1. gyakorló feladatát megoldottad, az `IRoomService`-ben törlő metódus is van: az is kell ide, különben `CS0535` hibát kapsz.
2. Új tesztosztály: `RoomsWithFakeServiceTests`, a sima `WebApplicationFactory<Program>`-ral (nem kell tesztadatbázis), a fenti `client` mezővel (`using Microsoft.AspNetCore.TestHost;` és `using Microsoft.Extensions.DependencyInjection;`).
3. Négy teszt: a terem-lista egyetlen eleme a *Próbaterem* (`Assert.Single`); `GET /api/rooms/5` 404, `Detail` „Nincs 5 azonosítójú terem.”; `POST /api/rooms` érvényes adattal 409; `POST /api/rooms` üres névvel 400.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| *Run All Tests* | 17 teszt, zöld |
| Az üres nevű `POST` tesztje | zöld, pedig a hamis `CreateRoomAsync` mindig 409-et adna: a modellellenőrzés a service hívása előtt megállítja a kérést |

---

## 9.6 A teszteredmények dokumentálása

**Cél:** a tesztek eredményéről olyan dokumentum készül, amely a vizsgaremek csomagjába tehető.

A KKK szerint a vizsgaremek megosztott anyagában ott kell lennie „a tesztekhez végzett kód, valamint a teszteredmények dokumentációja”-nak, a bemutatón pedig a szoftver tesztelésének bemutatása külön pontot ér. A tesztkód a tesztprojekt. Az eredményekről a `dotnet test` maga is készít jelentést:

```text
dotnet test --logger "html;LogFileName=test-results.html"
```

A jelentés a tesztprojekt `TestResults` mappájába kerül: egy HTML-oldal az összesítéssel (összes, sikeres, sikertelen teszt, futási idő) és tesztenként egy sorral. A `trx` formátum (`--logger "trx;LogFileName=test-results.trx"`) a Visual Studióban nyitható meg.

A dokumentációba a jelentés mellé egy rövid összefoglaló kell, amelyet egy ember is el tud olvasni:

| Teszt | Mit ellenőriz? | Eredmény |
|---|---|---|
| `GetRooms_ReturnsTenRoomsOrderedByName` | a termek listája teljes, név szerint rendezve | sikeres |
| `CreateBooking_OverlapsExisting_ReturnsConflict` | ütköző foglalásra 409 a válasz, a magyarázattal | sikeres |
| … | … | … |

Írd mellé a futtatás dátumát, a környezetet (.NET-verzió, adatbázis) és azt, hogyan lehet a teszteket újrafuttatni.

**Működés:**

1. *View → Terminal*, és a megoldás mappájában futtasd a fenti parancsot.
2. Nyisd meg a `TestResults/test-results.html` fájlt a böngészőben.
3. Készíts képernyőképet a *Test Explorer*ről is, amikor minden teszt zöld.

**Képernyőkép:** minden teszt zöld.

<p class="figure"><img class="shot" src="img/shot_vs_tests_green.png" alt="Test Explorer: 17 teszt, mind zöld" width="560"></p>

① *Run All Tests*\
② az összes, a sikeres és a sikertelen tesztek száma\
③ a tesztek osztályonként; a `[Theory]` adatsorai külön sorban

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A HTML-jelentés | `Total tests 17`, `Passed : 17`, `Pass percentage 100 %`, alatta a 17 teszt neve |

---

## 9.7 Az edzőterem tesztjei

**Cél:** integrációs tesztek a 8.5 feladat `GymApi`-jához. A fejezet záró feladata: új elem nincs benne, egyedül oldd meg.

**Követelmények:**

- Tesztprojekt: `GymApi.Tests`, saját gyár (`GymApiFactory`) a `GymTests` adatbázissal, a 9.3 mintájára.
- `SessionsTests`:
  - a 2027-03-15-i órák címe időrendben: Reggeli jóga, Funkcionális edzés, Spinning (ötlet: `Assert.Equal(["Reggeli jóga", …], sessions.Select(s => s.Title))`);
  - `available=true`: 7 óra, a 3-as nincs köztük (`Assert.DoesNotContain`);
  - egy `[Theory]` a három 409-es esetre, mindegyik a saját `Detail` üzenetével: (3, 1) „Az óra megtelt.”, (1, 1) „A tag már jelentkezett erre az órára.”, (1, 2) „Egy napra legfeljebb 2 órára lehet jelentkezni.”;
  - egy `[Theory]` a 404-re: (99, 1) és (7, 99);
  - sikeres jelentkezés a 8-as órára az 1-es taggal: 204, utána a 8-as óra `memberCount`-ja 3;
  - lejelentkezés olyan tagról, aki nem jelentkezett (4-es óra, 1-es tag): 404.
- `GymOptionsTests`, külön osztályban: ha a napi korlát 3 (`builder.UseSetting("Gym:MaxSessionsPerDay", "3")` a `WithWebHostBuilder`-ben), akkor a 2-es tag jelentkezhet az 1-es órára (204). Azért kell külön osztály, mert a `WithWebHostBuilder` új API-példányt indít, és ehhez a gyár `CreateHost` metódusa is újra lefut: a tesztadatbázis visszaáll a kezdőállapotra, a többi teszt alatt.
- A jelentkezés nem kér törzset: `client.PostAsync(url, null)`.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| *Run All Tests* | 10 teszt, zöld |
| A `GymOptions` tesztje a `UseSetting` sor nélkül | piros: `Expected: NoContent`, `Actual: Conflict` |
| A `SessionService`-ben a napi korlát ellenőrzése kikommentelve | a `(1, 2)` adatsor piros |
| A HTML-jelentés | `Total tests 10`, `Pass percentage 100 %` |

**Továbbfejlesztési lehetőségek:**

- Tesztek a `GET /api/members` és a `GET /api/members/{id}/sessions` végpontra.
- Egy teszt, amely ellenőrzi, hogy a megtelt órára jelentkezés után sem változik a `memberCount`.

---

## Mi a hiba?

Előbb gondold végig, mi történik, utána próbáld ki, és javítsd ki.

**A)** Az `[assembly: CollectionBehavior(DisableTestParallelization = true)]` sor kimaradt a tesztprojektből. A `RoomsTests` és a `BookingsTests` is a `RoomBookingApiFactory`-t használja.

**B)** A `BookingsTests` osztály a 9.1 feladat mintájára a sima `WebApplicationFactory<Program>`-ot használja. Minden teszt zöld. Mit találsz a fejlesztői adatbázis `Bookings` táblájában?

**C)** A fejlesztő a nem létező terem tesztjét így írja:

```csharp
RoomDto? room = await client.GetFromJsonAsync<RoomDto>("/api/rooms/99");
Assert.Null(room);
```

**D)** `Assert.Equal(rooms.Count, 10);` Mi a gond, ha a teszt zöld? És ha piros? (Figyeld meg a fordító figyelmeztetéseit is.)

**E)** A `Location` fejléc ellenőrzése: `Assert.Equal("/api/bookings/11", response.Headers.Location?.ToString());`.

**F)** Két teszt ugyanabban az osztályban: az egyik foglalást vesz fel a Könyvtárba 2027-04-01-én 10:00–11:00-ra, a másik ugyanide 10:30–11:30-ra, és mindkettő 201-et vár.

## Gyakorló feladatok

1. **Termek felvétele.** Tesztek a `POST /api/rooms`-ra: sikeres felvétel (201, a `Location` útvonala), foglalt név (409), túl nagy férőhely (400, `Capacity` kulcs). Külön tesztosztályba kerüljenek: egy osztály tesztjei közös adatbázist használnak, és ha az új terem előbb jön létre, a `RoomsTests` tíz termet váró tesztje elbukik.
2. **Nyitvatartás.** `[Theory]` a nyitvatartás szabályára (7.5): 06:30-kor kezdődő és 21:00-kor végződő foglalás 400, a megfelelő kulccsal.
3. **Felszerelések.** Tesztek a felszerelés hozzárendelésére és elvételére (204, 409, 404).
4. **Hamis foglalási service.** `FakeBookingService`, amely mindig `ConflictException`-t dob; teszteld vele, hogy a `POST /api/bookings` 409-et ad, adatbázis nélkül.
5. **Múltbeli foglalás.** Ha a 07. fejezet 4. gyakorló feladatát megoldottad (`TimeProvider`), a tesztben cseréld le a `TimeProvider`-t egy rögzített időt adó változatra, és teszteld a múltbeli foglalás tiltását. A leszármazottban a `GetUtcNow` metódust és a `LocalTimeZone` tulajdonságot írd felül; a `GetLocalNow` nem írható felül (`CS0506`), ebből a kettőből számol. A csere a közös `RoomBookingApiFactory`-ba kerüljön, 2027 eleji időponttal: így a többi teszt márciusi és áprilisi foglalásai sosem lesznek múltbeliek.
6. **Saját vizsgaremek.** Írj integrációs teszteket a saját API-d legfontosabb végpontjaira (siker és hibaesetek), és készítsd el a teszteredmények dokumentációját.

> **Vizsgaszemmel.** A vizsgaremek pontozásában a szoftver tesztelésének bemutatása 3 pontot ér (KKK 8.4.5), és a megosztott anyagnak tartalmaznia kell a tesztkódot és a teszteredmények dokumentációját (KKK 8.4.2). A bemutatón futtasd le élőben a teszteket, és mutass meg egyet közelebbről: mit küld, és mit ellenőriz. Jó, ha a hibaesetekre (400, 404, 409) is van teszt: ezekből látszik, hogy a szabályokat tényleg ellenőrizted, nem csak a sikeres utat.

---

# 10 – Szerveroldali renderelés: MVC és Razor

| | |
|---|---|
| **Témakör** | az MVC minta; hagyományos útvonal (`{controller}/{action}/{id?}`); Razor-nézet (`@model`, `@foreach`, `@if`, kifejezések), layout; `ViewData`, `ViewBag`, `TempData`; tag helperek (`asp-action`, `asp-route-…`, `asp-for`, `asp-items`, `asp-validation-for`); űrlap: `[HttpPost]`, `[ValidateAntiForgeryToken]`, `ModelState.IsValid`, Post/Redirect/Get; részleges nézet; közös service a nézeteknek és az API-nak; magyar dátum- és számformátum |
| **Előfeltétel** | 05. fejezet (a `SchoolLibrary` 2. változata), 07. fejezet (service, saját kivételek) |
| **Emlékeztető** | Bootstrap: [Tables](https://getbootstrap.com/docs/5.3/content/tables/), [Form controls](https://getbootstrap.com/docs/5.3/forms/form-control/), [Select](https://getbootstrap.com/docs/5.3/forms/select/), [Checks](https://getbootstrap.com/docs/5.3/forms/checks-radios/), [Alerts](https://getbootstrap.com/docs/5.3/components/alerts/), [Badges](https://getbootstrap.com/docs/5.3/components/badge/); MDN: [`<form>`](https://developer.mozilla.org/docs/Web/HTML/Reference/Elements/form), [`<dl>`](https://developer.mozilla.org/docs/Web/HTML/Reference/Elements/dl) |
| **Becsült idő** | 1,5 hét (kb. 6 óra) |
| **Mintakód** | [`samples/CH10`](samples/CH10): a `LibraryWeb` a fejezet végén |

Eddig a szerver adatot küldött (JSON), az oldalt pedig a böngészőben futó JavaScript rakta össze belőle (8. fejezet). **Szerveroldali renderelésnél** (server-side rendering) a szerver kész HTML-oldalt küld: a táblázat sorai, az űrlap mezői és a hibaüzenetek már a válaszban benne vannak, a böngészőnek csak meg kell jelenítenie. Az ASP.NET Core erre az **MVC** (Model–View–Controller) keretrendszert adja, a nézetek nyelve a **Razor**: HTML, közé írt C#-kóddal.

A fejezet új projektet készít az MVC-sablonból, az 5. fejezet `SchoolLibrary` adatbázisára: könyvlista kereséssel, adatlap, új könyv, módosítás és törlés űrlappal. A 10.6 feladatban ugyanebbe a projektbe API is kerül, és a két felület ugyanazt a service-t használja. A záró feladatban az állatorvosi rendelő kap weboldalt.

**Olvasnivaló a fejezethez:** [Overview of ASP.NET Core MVC](https://learn.microsoft.com/aspnet/core/mvc/overview?view=aspnetcore-10.0) és [Get started with ASP.NET Core MVC](https://learn.microsoft.com/aspnet/core/tutorials/first-mvc-app/start-mvc?view=aspnetcore-10.0) (Microsoft Learn, angolul; az utóbbi egy teljes, lépésenként vezetett filmes alkalmazás). Ha ennél tovább mennél, az [ASP.NET Core MVC jegyzet](https://github.com/JuhaszZoltan/AspNetCoreMvc2026) az elejétől végigvezet egy nagyobb weboldalon: bejelentkezés, képfeltöltés, tesztek, közzététel.

---

## 10.1 Az MVC-sablon

**Cél:** új projekt az MVC-sablonból; a kezdőlapon a könyvtár nyitvatartása, egy C#-listából.

**Oldalak:**

| Cím | Mit mutat? |
|---|---|
| `/` (ugyanaz, mint `/home/index`) | kezdőlap a nyitvatartással |
| `/home/privacy` | a sablon adatvédelmi oldala |

> **Új elem: az MVC minta**
>
> - **Model**: az adat, amit az oldal megjelenít (itt egy lista, később DTO-k).
> - **View** (nézet): a `.cshtml` fájl, amely a modellből HTML-t készít.
> - **Controller**: fogadja a kérést, előkészíti a modellt, és kiválasztja a nézetet.
>
> A kérés útja: a böngésző lekéri a `/home/index` címet → az útvonal alapján a `HomeController` `Index` metódusa fut → a metódus a `return View(hours);` sorral átadja a modellt a nézetnek → a `Views/Home/Index.cshtml` elkészíti a HTML-t → a böngésző megkapja és megjeleníti. A controller metódusait itt **action**nek hívjuk.

> **Új elem: hagyományos útvonal**
>
> Az API-kban minden controller fölött ott volt az útvonal (`[Route("api/[controller]")]`). Az MVC-sablon egyetlen közös mintát ad meg a `Program.cs`-ben:
>
> ```csharp
> app.MapControllerRoute(
>     name: "default",
>     pattern: "{controller=Home}/{action=Index}/{id?}")
> ```
>
> Az URL első része a controller neve (a `Controller` utótag nélkül), a második az action, a harmadik az `id` paraméter. Ami hiányzik, az az alapértelmezett: a `/` cím a `Home` controller `Index` actionje, a `/books` a `Books` controller `Index` actionje, a `/books/details/7` a `Details(7)`. A `?` miatt az `id` elhagyható. A nagy- és kisbetű nem számít.

> **Új elem: Razor**
>
> A `.cshtml` fájl HTML, amelybe `@` jellel írsz C#-ot:
>
> ```cshtml
> @model List<OpeningHours>
> @{
>     ViewData["Title"] = "Kezdőlap";
> }
>
> <h1>Iskolai könyvtár</h1>
> <table class="table table-sm w-auto">
>     <tbody>
>         @foreach (OpeningHours item in Model)
>         {
>             <tr>
>                 <th scope="row">@item.Day</th>
>                 <td>@item.Hours</td>
>             </tr>
>         }
>     </tbody>
> </table>
> <p>Hetente @(Model.Count(h => h.Hours != "zárva")) napon vagyunk nyitva.</p>
> @if (DateTime.Today.DayOfWeek == DayOfWeek.Friday)
> {
>     <p class="text-danger">Ma 13 órakor zárunk.</p>
> }
> ```
>
> - `@model` megadja a modell típusát; a nézetben a `Model` tulajdonság maga a modell (az, amit a controller a `View(…)`-nak átadott).
> - `@{ … }` C#-blokk: utasítások, kiírás nélkül.
> - `@item.Day` kiírja az értéket. Ha a kifejezésben szóköz vagy operátor van, zárójelbe kell tenni: `@(…)`.
> - `@foreach`, `@if`: a kapcsos zárójelek között újra HTML jön.
> - A kiírt szöveget a Razor **kódolja**: a `<` jelből `&lt;` lesz, így az adatbázisból jövő szöveg nem válhat HTML-kóddá (lásd a „Mi a hiba?” F részét).

> **Új elem: layout és tag helper**
>
> Az oldalak közös keretét (fejléc, menü, lábléc, a Bootstrap betöltése) a `Views/Shared/_Layout.cshtml` adja; a nézet tartalma a `@RenderBody()` helyére kerül. A `Views/_ViewStart.cshtml` mondja meg, hogy minden nézet ezt a layoutot használja. A `Views/_ViewImports.cshtml` `@using` sorai minden nézetben érvényesek, az `@addTagHelper` sor pedig bekapcsolja a **tag helpereket**: ezek a HTML-elemek `asp-` kezdetű attribútumai, amelyekből a szerver valódi HTML-t készít. Például a menü linkje
>
> ```cshtml
> <a class="nav-link text-dark" asp-controller="Home" asp-action="Privacy">
> ```
>
> a böngészőbe már így érkezik: `<a class="nav-link text-dark" href="/home/privacy">`. Ha a címek mintája egyszer megváltozik, a linkek maguktól követik. A `ViewData["Title"]` a böngészőfül címe: a nézet állítja be, a layout `<title>` eleme írja ki.

**Működés:**

1. Visual Studio 2026: *Create a new project*, a sablon az **ASP.NET Core Web App (Model-View-Controller)** (C#). A projekt neve `LibraryWeb`, a mappa a saját `aspnet` mappád `ch10` almappája, a *Place solution and project in the same directory* legyen bepipálva.
2. A következő ablakban: *Framework*: **.NET 10.0 (Long Term Support)**; *Authentication type*: *None*; a *Configure for HTTPS* maradjon bepipálva; a többi jelölőnégyzet maradjon üresen.
3. Indítsd el (*https*), és nézd meg a két oldalt (*Home*, *Privacy*). Utána a *Solution Explorer*ben: `Controllers` (egy controller), `Models` (egy osztály), `Views` (controllerenként egy mappa és a `Shared`), `wwwroot` (CSS, JavaScript; a `lib` mappában a Bootstrap és a jQuery, ezeket a sablon hozza).

**Képernyőkép:** az MVC-sablon fájljai.

<p class="figure"><img class="shot" src="img/shot_vs_mvc_solution.png" alt="Solution Explorer: wwwroot, Controllers, Models, Views mappa, _Layout, _ViewImports, _ViewStart, Program.cs" width="280"></p>

① `wwwroot\lib`: Bootstrap, jQuery, jQuery Validation\
② `Controllers`\
③ `Models`\
④ `Views\Home`: a `HomeController` nézetei, actionönként egy\
⑤ `Views\Shared\_Layout.cshtml`: a közös keret (menü, lábléc)\
⑥ `_ViewImports.cshtml`, `_ViewStart.cshtml`: minden nézetre érvényes beállítások\
⑦ `Program.cs`

4. A `_Layout.cshtml`-ben: `<html lang="hu">`; a `<title>` vége és a márkanév (`navbar-brand`) `Iskolai könyvtár` legyen, a `LibraryWeb` szöveg helyett; a *Home* menüpont felirata `Kezdőlap`, a *Privacy* menüponté és a lábléc linkjéé `Adatvédelem`.
5. Új osztály a `Models` mappában:

   ```csharp
   namespace LibraryWeb.Models;

   public class OpeningHours
   {
       public string Day { get; set; } = "";
       public string Hours { get; set; } = "";
   }
   ```

6. A `HomeController` `Index` actionje:

   ```csharp
   public IActionResult Index()
   {
       List<OpeningHours> hours =
       [
           new OpeningHours { Day = "hétfő", Hours = "7:30–16:00" },
           new OpeningHours { Day = "kedd", Hours = "7:30–16:00" },
           new OpeningHours { Day = "szerda", Hours = "7:30–14:00" },
           new OpeningHours { Day = "csütörtök", Hours = "7:30–16:00" },
           new OpeningHours { Day = "péntek", Hours = "7:30–13:00" },
           new OpeningHours { Day = "szombat–vasárnap", Hours = "zárva" }
       ];
       return View(hours);
   }
   ```

7. A `Views/Home/Index.cshtml` tartalmát cseréld le a Razor-doboz kódjára, a `<h1>` alá egy bekezdéssel: `<p>Kölcsönzés és olvasóterem a főépület első emeletén.</p>`, a táblázat elé egy alcímmel: `<h2 class="h4">Nyitvatartás</h2>`. Az `OpeningHours` típust a nézet azért látja, mert a `_ViewImports.cshtml`-ben ott a `@using LibraryWeb.Models` sor.
8. Futtasd, és nézd meg az oldal forrását (jobb kattintás, *View page source*, vagy Ctrl + U). A táblázat sorai készen érkeztek, de az ékezetes betűk helyén furcsa jelek vannak: `h&#xE9;tf&#x151;`. Ez nem hiba: a Razor alapértelmezés szerint minden nem angol betűt kódol, és a böngésző helyesen jeleníti meg. Ha olvasható forrást szeretnél, a `Program.cs`-be, az `AddControllersWithViews` sor alá:

   ```csharp
   // Az ékezetes betűk entitás helyett betűként kerülnek a HTML-be.
   builder.Services.Configure<WebEncoderOptions>(options =>
       options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));
   ```

   A fájl elejére: `using System.Text.Encodings.Web;`, `using System.Text.Unicode;`, `using Microsoft.Extensions.WebEncoders;`.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A `/` és a `/home/index` cím | ugyanaz a kezdőlap; a böngészőfülön „Kezdőlap – Iskolai könyvtár” |
| A táblázat | hat sor, az utolsó: „szombat–vasárnap”, „zárva” |
| A táblázat alatt | „Hetente 5 napon vagyunk nyitva.” |
| A `/HOME/PRIVACY` cím | az adatvédelmi oldal: a címben a kis- és nagybetű nem számít |
| A `/home/contact` cím | 404: nincs `Contact` action |
| Az oldal forrása a 8. lépés előtt, majd után | előtte `h&#xE9;tf&#x151;`, utána `hétfő` |
| A `Friday` helyére ideiglenesen a mai nap neve (például `Tuesday`) | megjelenik a piros „Ma 13 órakor zárunk.” sor |

**Továbbfejlesztési lehetőségek:**

- Írd meg magyarul az adatvédelmi oldalt (`Views/Home/Privacy.cshtml`).
- A lábléc évszáma: `@DateTime.Today.Year`.

---

## 10.2 A könyvek listája

**Cél:** a `/books` oldal táblázatban mutatja a könyveket cím szerint rendezve, a keresőmezővel cím vagy szerző szerint szűrhetsz.

**Oldalak:**

| Cím | Mit mutat? |
|---|---|
| `/books` | mind a 40 könyv, cím szerint |
| `/books?search=jókai` | azok, amelyeknek a címében vagy a szerzője nevében benne van a szöveg |

> **Új elem: controller nézettel**
>
> Az MVC-controller a `Controller` osztályból származik (az API-é a `ControllerBase`-ből; a `Controller` ennek a bővítése a nézetekkel). Az action `IActionResult`-ot ad vissza: a `View(model)` a nézetet, a `NotFound()` a 404-et, a `RedirectToAction(…)` az átirányítást.
>
> ```csharp
> public class BooksController(ApplicationDbContext context) : Controller
> {
>     // GET: /books?search=jókai
>     public async Task<IActionResult> Index(string? search)
>     {
>         IQueryable<Book> books = context.Books.Include(b => b.Author);
>         if (!string.IsNullOrWhiteSpace(search))
>         {
>             string text = search.Trim();
>             books = books.Where(b => b.Title.Contains(text)
>                                   || b.Author.Name.Contains(text));
>         }
>         List<BookDto> result = await books
>             .OrderBy(b => b.Title)
>             .Select(b => ToDto(b))
>             .ToListAsync();
>         ViewData["Search"] = search;
>         return View(result);
>     }
> }
> ```
>
> A `View(result)` hívásban nincs megadva a nézet neve, ezért a `Views/Books/Index.cshtml` nézetet keresi (a controller és az action nevéből), ha ott nincs, a `Views/Shared/Index.cshtml`-t. A `ToDto` metódus az 5. fejezet `BooksController`-éből jön, változtatás nélkül.

> **Új elem: `ViewData` és a GET-űrlap**
>
> A nézet egy modellt kap, a `@model` típusával. Ami ezen felül kell (itt: a keresőszöveg, hogy a mezőben benne maradjon), az a `ViewData` szótárba kerül: kulcs szöveg, érték bármi. A layout `ViewData["Title"]`-je is így jut el a `<title>` elemig.
>
> A keresőmező egy `method="get"` űrlap. Elküldéskor a böngésző a mezők nevét és értékét a cím után fűzi (`/books?search=jókai`), és az ASP.NET Core a név alapján adja át az action `search` paraméterének, ahogy az API-k `[FromQuery]` paramétereit.

**Működés:**

1. NuGet: `Microsoft.EntityFrameworkCore.SqlServer` és `Microsoft.EntityFrameworkCore.Tools`, a **10.0.x** verzió. Az `appsettings.json`-ba a 3.2 feladat kapcsolati szövege kerül, a `SchoolLibrary` adatbázissal (ha közben más adatbázison dolgoztál, futtasd újra a [`school-library-v2.sql`](data/school-library-v2.sql) szkriptet).
2. A *Package Manager Console*-ban a 3.2 feladat parancsa (most a `LibraryWeb` projekt az alapértelmezett):

   ```powershell
   Scaffold-DbContext "Name=ConnectionStrings:DefaultConnection"
     Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models
     -Context ApplicationDbContext -ContextDir Data -DataAnnotations
     -NoOnConfiguring
   ```

3. A `Program.cs`-ben, az `AddControllersWithViews` elé a `DbContext` regisztrálása (a 3.2 feladat sorai, a kapcsolati szöveg kiolvasásával), utána a kisbetűs címek, mint az API-kban:

   ```csharp
   builder.Services.AddRouting(options => options.LowercaseUrls = true);
   ```

4. Új mappa: `Dtos`. Másold bele az 5. fejezet `LibraryApi` projektjéből a `BookDto.cs`-t, és írd át a névteret `LibraryWeb.Dtos`-ra. A `_ViewImports.cshtml`-be új sor: `@using LibraryWeb.Dtos`.
5. Jobb kattintás a `Controllers` mappán, *Add → Controller…*, *MVC Controller - Empty*, név: `BooksController`. A tartalma a doboz kódja, a `ToDto` metódussal.
6. Jobb kattintás az `Index` action nevén, *Add View…*, *Razor View - Empty*, név: `Index.cshtml`. A Visual Studio létrehozza a `Views/Books` mappát is. A nézet:

   ```cshtml
   @model List<BookDto>
   @{
       ViewData["Title"] = "Könyvek";
   }

   <h1>Könyvek</h1>

   <form method="get" class="row g-2 mb-3">
       <div class="col-auto">
           <input name="search" value="@ViewData["Search"]"
                  class="form-control" placeholder="cím vagy szerző" />
       </div>
       <div class="col-auto">
           <button type="submit" class="btn btn-primary">Keresés</button>
       </div>
   </form>

   <p>Találatok: @Model.Count könyv</p>
   ```

7. A bekezdés alá a táblázat, `table-responsive` dobozban, hogy telefonon vízszintesen görgethető legyen:

   ```cshtml
   <div class="table-responsive">
       <table class="table table-striped table-hover">
           <thead>
               <tr>
                   <th>Cím</th>
                   <th>Szerző</th>
                   <th>Kiadás éve</th>
                   <th>Műfaj</th>
               </tr>
           </thead>
           <tbody>
               @foreach (BookDto book in Model)
               {
                   <tr>
                       <td>
                           @book.Title
                           @if (book.IsCompulsory)
                           {
                               <span class="badge text-bg-warning">kötelező</span>
                           }
                       </td>
                       <td>@book.Author</td>
                       <td>@book.PublishedYear</td>
                       <td>@book.Genre</td>
                   </tr>
               }
           </tbody>
       </table>
   </div>
   ```

8. A `_Layout.cshtml` menüjébe, a *Kezdőlap* után új menüpont: `Könyvek` (`asp-controller="Books"`, `asp-action="Index"`).

**Képernyőkép:** a könyvek listája keresés után.

<p class="figure"><img class="shot" src="img/shot_web_book_search.png" alt="Könyvek oldal: keresőmező jókai szöveggel, három találat, két könyvnél kötelező jelvény" width="560"></p>

① a keresőűrlap `GET` kérést küld: `/books?search=jókai`\
② a kötelező olvasmány jelvénye

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Menü: *Könyvek* | `/books`; „Találatok: 40 könyv”; az első sor „1984” (George Orwell), utána „A Gyűrű Szövetsége” |
| Keresés: `jókai` | a cím `/books?search=jókai`; 3 könyv, kettőnél „kötelező” jelvény; a mezőben ott maradt a `jókai` |
| Keresés: `ember` | 3 könyv: A kőszívű ember fiai, Az arany ember, Az ember tragédiája |
| Keresés üres mezővel | mind a 40 könyv |
| Az oldal forrása (Ctrl + U) | a táblázat sorai benne vannak a válaszban; az oldal nem kér le JSON-t |
| F12, telefonnézet (*Toggle device toolbar*) | a táblázat a dobozában görgethető, az oldal nem lóg ki |

**Továbbfejlesztési lehetőségek:**

- A műfaj legyen lenyíló lista a kereső mellett (`<select name="genre">`), az action kapjon `genre` paramétert is.
- Ha nincs találat, a táblázat helyett „Nincs ilyen könyv.” felirat jelenjen meg (`@if (Model.Count == 0)`).

---

## 10.3 Egy könyv adatlapja

**Cél:** a listában a cím link; a `/books/details/7` oldal egy könyv összes adatát mutatja; nem létező könyvre 404.

> **Új elem: link útvonalértékkel**
>
> A tag helper az útvonal értékeit is kitölti: `asp-route-` után a paraméter neve jön.
>
> ```cshtml
> <a asp-action="Details" asp-route-id="@book.Id">@book.Title</a>
> ```
>
> Ebből `<a href="/books/details/7">` lesz, mert az `id` a minta része. Ha a név nem szerepel a mintában, a cím végére kerül: `asp-route-page="2"` → `/books?page=2`.

**Működés:**

1. A `BooksController` új actionje:

   ```csharp
   // GET: /books/details/5
   public async Task<IActionResult> Details(int id)
   {
       Book? book = await context.Books
           .Include(b => b.Author)
           .FirstOrDefaultAsync(b => b.Id == id);
       if (book is null)
       {
           return NotFound();
       }
       return View(ToDto(book));
   }
   ```

2. A nézet (`Views/Books/Details.cshtml`) egy definíciós lista a Bootstrap rácsával (`dl class="row"`, a `dt` és a `dd` oszlopszélességgel):

   ```cshtml
   @model BookDto
   @{
       ViewData["Title"] = Model.Title;
   }

   <h1>@Model.Title</h1>

   <dl class="row">
       <dt class="col-sm-3">Szerző</dt>
       <dd class="col-sm-9">@Model.Author</dd>
       <dt class="col-sm-3">Kiadás éve</dt>
       <dd class="col-sm-9">@Model.PublishedYear</dd>
       @* … a műfaj, az oldalszám és a példányszám ugyanígy … *@
       <dt class="col-sm-3">Polcjelzet</dt>
       <dd class="col-sm-9">@(Model.ShelfCode ?? "–")</dd>
   </dl>

   <a asp-action="Index" class="btn btn-link">Vissza a listához</a>
   ```

   A `@* … *@` Razor-megjegyzés: a böngészőbe nem kerül ki.
3. A lista nézetében a cím helyére a link (a doboz kódja).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A listában: A kőszívű ember fiai | `/books/details/7`; Jókai Mór, 1869, regény, 520 oldal, 9 példány, R-007; a böngészőfülön a könyv címe |
| *Vissza a listához* | `/books` |
| A `/books/details/99` cím | 404: a böngésző saját hibaoldala, mert a válasznak nincs törzse |
| A `/books/details/abc` cím | 404: az `abc` nem alakítható számmá, a `Details` `id`-je 0 lesz |

**Továbbfejlesztési lehetőségek:**

- Az adatlapon legyen ott, hány példány van éppen kikölcsönözve (a `Loans` táblából, ahol a `ReturnDate` üres), `ViewData`-ban átadva.
- A 404 helyett barátságos oldal: `app.UseStatusCodePagesWithReExecute("/home/notfound");` és egy `NotFound` action nézettel. Nézz utána a Learn [Handle errors in ASP.NET Core](https://learn.microsoft.com/aspnet/core/fundamentals/error-handling?view=aspnetcore-10.0) oldalán.

---
## 10.4 Új könyv űrlappal

**Cél:** a `/books/create` oldalon űrlap; hibás adatnál ugyanaz az oldal jön vissza a magyar hibaüzenetekkel, helyes adatnál a könyv bekerül, és a böngésző az adatlapjára ugrik.

**Oldalak:**

| Metódus | Cím | Mit csinál? |
|---|---|---|
| `GET` | `/books/create` | üres űrlap |
| `POST` | `/books/create` | ellenőrzés és mentés; siker: átirányítás az adatlapra |

> **Új elem: az űrlap tag helperei**
>
> Az űrlap modellje egy DTO, itt a 3. fejezet `BookInputDto`-ja. Az `asp-for` egy tulajdonsághoz köti a mezőt:
>
> - `<label asp-for="Title">`: a felirat a `[Display(Name = "Cím")]` attribútumból jön;
> - `<input asp-for="Title">`: a `name`, az `id`, az érték és a típus (`string` → `text`, `int` → `number`, `bool` → `checkbox`) a tulajdonságból; a validációs attribútumokból `data-val-…` attribútumok (a 10.4 végén a böngészőbeli ellenőrzés ezeket használja) és `maxlength`;
> - `<span asp-validation-for="Title">`: ide kerül a mező hibaüzenete;
> - `<select asp-for="AuthorId" asp-items="…">`: a lehetőségek egy `SelectList`-ből.
>
> A `Title` mezőből ez lesz (a sorokat itt tördeltük):
>
> ```html
> <label class="form-label" for="Title">Cím</label>
> <input class="form-control" type="text" data-val="true"
>        data-val-length="A cím legfeljebb 100 karakter."
>        data-val-length-max="100"
>        data-val-required="A cím megadása kötelező."
>        id="Title" maxlength="100" name="Title" value="" />
> ```

> **Új elem: GET és POST action, Post/Redirect/Get**
>
> Ugyanaz a cím két actiont takar: a `GET` kiadja az üres űrlapot, a `[HttpPost]` fogadja a kitöltöttet. A paraméter (`BookInputDto input`) a beküldött mezőkből töltődik fel, név szerint, és az attribútumok ellenőrzése is lefut. Az API-ban az `[ApiController]` hibás adatnál magától 400-at adott; itt neked kell megnézned a `ModelState.IsValid`-et, és hiba esetén ugyanazt a nézetet visszaadni a beküldött adatokkal: `return View(input);`. A mezők megtartják az értéküket, a `span`-ekben ott a hibaüzenet.
>
> Sikeres mentés után **nem** nézetet adunk vissza, hanem átirányítást: `RedirectToAction(nameof(Details), new { id = book.Id })`. A válasz `302 Found` a `Location: /books/details/41` fejléccel, és a böngésző ezt a címet kéri le, `GET`-tel. Ha a felhasználó ezután frissít (F5), az adatlap töltődik újra, nem az űrlap megy el még egyszer. Ez a **Post/Redirect/Get** minta.
>
> A **`TempData`** a `ViewData` párja, amely egy átirányítást túlél: amit a `POST` beleír, azt a következő kérés nézete még olvashatja, utána törlődik. A sikerüzenet így jut el az adatlapra.

> **Új elem: antiforgery token**
>
> Egy idegen weboldalon is lehet olyan űrlap, amely a te oldaladra küld `POST`-ot, és a böngésző hozzáteszi a te sütidet (CSRF, *cross-site request forgery*). Ez ellen véd a token: a `<form asp-action="…">` tag helper minden `post` űrlapba rejtett mezőt tesz (`__RequestVerificationToken`), és mellé sütit küld. A `[ValidateAntiForgeryToken]` attribútumú action csak akkor fut le, ha a kettő összeillik; ha nem, a válasz 400. Minden `[HttpPost]` actionre tedd rá.

**Működés:**

1. Másold át az 5. fejezet `LibraryApi` projektjéből a `BookInputDto.cs`-t a `Dtos` mappába (névtér: `LibraryWeb.Dtos`). Minden tulajdonság kapjon feliratot: `[Display(Name = "Cím")]`, `"Szerző"`, `"Kiadás éve"`, `"Műfaj"`, `"Oldalszám"`, `"Példányszám"`, `"Kötelező olvasmány"`, `"Polcjelzet"`. A `Copies` legyen `int?`, mint a többi számmező, `[Required(ErrorMessage = "A példányszám megadása kötelező.")]` attribútummal: így az üres mezőre is magyar üzenet jön, nem a keretrendszer angol szövege.
2. Az új actionök és két segédmetódus a `BooksController`-be:

   ```csharp
   // GET: /books/create
   public async Task<IActionResult> Create()
   {
       await LoadAuthorsAsync();
       return View(new BookInputDto { Copies = 1 });
   }

   // POST: /books/create
   [HttpPost]
   [ValidateAntiForgeryToken]
   public async Task<IActionResult> Create(BookInputDto input)
   {
       await CheckAuthorAsync(input);
       if (!ModelState.IsValid)
       {
           await LoadAuthorsAsync();
           return View(input);
       }
       Book book = new();
       CopyInput(input, book);
       context.Books.Add(book);
       await context.SaveChangesAsync();
       TempData["Message"] = "A könyv felkerült a listára.";
       return RedirectToAction(nameof(Details), new { id = book.Id });
   }
   ```

3. A szerzők listája a lenyíló mezőhöz. A `ViewBag` ugyanaz a tároló, mint a `ViewData`, csak tulajdonságként írod: a `ViewBag.Authors` és a `ViewData["Authors"]` ugyanaz.

   ```csharp
   private async Task LoadAuthorsAsync()
   {
       List<Author> authors = await context.Authors
           .OrderBy(a => a.Name)
           .ToListAsync();
       ViewBag.Authors = new SelectList(authors, "Id", "Name");
   }
   ```

   A `SelectList` második paramétere az `option` értéke, a harmadik a felirata (`using Microsoft.AspNetCore.Mvc.Rendering;`).
4. A lenyíló lista nem enged rossz szerzőt választani, de a kérést meg lehet hamisítani, ezért a szerver is ellenőrzi, mint az 5.1 feladatban:

   ```csharp
   private async Task CheckAuthorAsync(BookInputDto input)
   {
       if (input.AuthorId is not null
           && !await context.Authors.AnyAsync(a => a.Id == input.AuthorId))
       {
           ModelState.AddModelError(nameof(input.AuthorId),
               "Nincs ilyen azonosítójú szerző.");
       }
   }
   ```

   A `CopyInput` metódus az 5. fejezet `BooksController`-éből jön; a `Copies` miatt ott is `input.Copies!.Value` kell.
5. A nézet (`Views/Books/Create.cshtml`):

   ```cshtml
   @model BookInputDto
   @{
       ViewData["Title"] = "Új könyv";
   }

   <h1>Új könyv</h1>

   <form asp-action="Create" class="col-lg-8">
       <div class="mb-3">
           <label asp-for="Title" class="form-label"></label>
           <input asp-for="Title" class="form-control" />
           <span asp-validation-for="Title" class="text-danger"></span>
       </div>
       <div class="mb-3">
           <label asp-for="AuthorId" class="form-label"></label>
           <select asp-for="AuthorId" asp-items="ViewBag.Authors"
                   class="form-select">
               <option value="">– válassz –</option>
           </select>
           <span asp-validation-for="AuthorId" class="text-danger"></span>
       </div>
       @* PublishedYear, Pages, Copies, Genre, ShelfCode: ugyanígy *@
       <div class="form-check mb-3">
           <input asp-for="IsCompulsory" class="form-check-input" />
           <label asp-for="IsCompulsory" class="form-check-label"></label>
       </div>
       <button type="submit" class="btn btn-success">Mentés</button>
       <a asp-action="Index" class="btn btn-link">Mégse</a>
   </form>
   ```

   A három számmezőt egy sorba is teheted: `<div class="row">`, benne mezőnként `<div class="col-sm-4 mb-3">`.
6. A sikerüzenet a `_Layout.cshtml`-be kerül, a `@RenderBody()` elé, hogy minden oldalon megjelenhessen:

   ```cshtml
   @if (TempData["Message"] is string message)
   {
       <div class="alert alert-success">@message</div>
   }
   ```

7. A lista nézetében a találatok száma mellé link az új könyvhöz: `<a asp-action="Create" class="btn btn-success btn-sm ms-3">Új könyv</a>`.
8. Próbáld ki az Ellenőrizd első négy sorát. Utána kapcsold be a böngészőbeli ellenőrzést: a `Create.cshtml` végére

   ```cshtml
   @section Scripts {
       <partial name="_ValidationScriptsPartial" />
   }
   ```

   A `_ValidationScriptsPartial` a sablon része: betölti a jQuery Validation könyvtárat, amely a `data-val-…` attribútumokból dolgozik. A layout a `@RenderSectionAsync("Scripts", …)` helyére teszi, a többi szkript után.

**Képernyőkép:** az új könyv űrlapja üres *Mentés* után.

<p class="figure"><img class="shot" src="img/shot_web_book_form.png" alt="Új könyv űrlap öt piros hibaüzenettel a mezők alatt" width="420"></p>

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| *Mentés* üres űrlappal | ugyanaz az oldal, öt piros üzenettel: „A cím megadása kötelező.”, „A szerző megadása kötelező.”, „A kiadás évének megadása kötelező.”, „Az oldalszám megadása kötelező.”, „A műfaj megadása kötelező.” |
| Kiadás éve: 1200, *Mentés* | „A kiadás éve 1450 és 2030 között lehet.”; a mezőben 1200 maradt |
| A *Polcjelzet* mezőbe 12 karaktert gépelsz | a mező 10 karakter után nem enged többet (`maxlength`) |
| A fekete város, Gárdonyi Géza, 1911, 496 oldal, regény, 3 példány, polcjelzet nélkül | `/books/details/41` (nálad más lehet), zöld „A könyv felkerült a listára.” sáv; Polcjelzet: – |
| F5 az adatlapon | csak az adatlap töltődik újra, a zöld sáv eltűnik; a listában egyszer szerepel a könyv |
| F12, *Elements*: egy szerző `option`-jének `value` értékét írd át 999-re, válaszd ki, *Mentés* | „Nincs ilyen azonosítójú szerző.” |
| F12, *Elements*: töröld a rejtett `__RequestVerificationToken` mezőt, *Mentés* | 400-as hibaoldal |
| A `Scripts` szakasszal: *Mentés* üres űrlappal | ugyanaz az öt üzenet, de a *Network* lapon nem jelent meg új kérés: a böngésző ellenőrzött |

A szerveroldali ellenőrzés a böngészőbeli mellett is kell: a JavaScript kikapcsolható, a kérés megkerülhető (lásd a 999-es sort).

**Továbbfejlesztési lehetőségek:**

- A műfaj legyen lenyíló lista a meglévő műfajokból (`Distinct()`).
- A kiadás évének felső határa a mostani év legyen: `[Range]` helyett saját ellenőrzés a `POST` actionben, `ModelState.AddModelError`-ral.

---

## 10.5 Módosítás és törlés

**Cél:** az adatlapról módosítani lehet (ugyanazzal az űrlappal, mint az új könyvet) és törölni (megerősítés után); kölcsönzött könyv nem törölhető.

**Oldalak:**

| Metódus | Cím | Mit csinál? |
|---|---|---|
| `GET` | `/books/edit/7` | az űrlap a könyv adataival |
| `POST` | `/books/edit/7` | ellenőrzés és mentés; siker: átirányítás az adatlapra |
| `GET` | `/books/delete/7` | megerősítő oldal |
| `POST` | `/books/delete/7` | törlés; siker: átirányítás a listára |

> **Új elem: részleges nézet**
>
> Az új könyv és a módosítás űrlapja mezőről mezőre ugyanaz. A közös rész a `Views/Books/_BookForm.cshtml` **részleges nézetbe** (partial view) kerül: ennek nincs layoutja, csak egy darab HTML. A neve megegyezés szerint aláhúzással kezdődik.
>
> ```cshtml
> <form asp-action="Edit" class="col-lg-8">
>     <partial name="_BookForm" />
>     <button type="submit" class="btn btn-primary">Mentés</button>
>     <a asp-action="Index" class="btn btn-link">Mégse</a>
> </form>
> ```
>
> A `<partial>` a saját modelljét adja tovább, itt a `BookInputDto`-t. A részleges nézetet a Razor először a controller mappájában keresi, aztán a `Views/Shared`-ben: amit több controller is használ, az a `Shared`-be való.

> **Új elem: azonos nevű actionök**
>
> A `GET` és a `POST` `Edit` paraméterei különböznek (`int id`, illetve `int id, BookInputDto input`), ez a C#-nak elég. A törlésnél mindkettőnek csak `int id` kell, két ugyanolyan fejű metódus viszont nem lehet egy osztályban. A `POST` változat ezért más nevet kap (`DeleteConfirmed`), és az `[ActionName("Delete")]` attribútum mondja meg, hogy a címben mégis `delete` néven szerepel.
>
> Miért nem töröl rögtön egy link? A link `GET` kérést küld, a `GET` pedig nem módosíthat adatot: a böngészők és a keresőrobotok előre lekérhetik a linkeket. A törlés mindig `POST` űrlap.

**Működés:**

1. Az űrlap mezőit a `Create.cshtml`-ből tedd át a `Views/Books/_BookForm.cshtml`-be, az elejére `@model BookInputDto`. A `Create.cshtml` `<form>` eleme ezután a doboz mintájára: `<partial name="_BookForm" />` és a két gomb.
2. Módosítás. A `GET` a könyvből űrlapmodellt készít (`ToInput`: a `CopyInput` fordítottja, a nyolc tulajdonság másolása `new BookInputDto { … }`-val), a `POST` a `Create`-hez hasonló:

   ```csharp
   // POST: /books/edit/5
   [HttpPost]
   [ValidateAntiForgeryToken]
   public async Task<IActionResult> Edit(int id, BookInputDto input)
   {
       Book? book = await context.Books.FindAsync(id);
       if (book is null)
       {
           return NotFound();
       }
       await CheckAuthorAsync(input);
       if (!ModelState.IsValid)
       {
           await LoadAuthorsAsync();
           return View(input);
       }
       CopyInput(input, book);
       await context.SaveChangesAsync();
       TempData["Message"] = "A módosítás elmentve.";
       return RedirectToAction(nameof(Details), new { id });
   }
   ```

   Az `Edit.cshtml` a doboz űrlapja, `<h1>Könyv módosítása</h1>` címmel. Az `asp-action="Edit"` a mostani oldal címét adja, az azonosítóval együtt (`/books/edit/7`), ezért az `id` a `POST`-ban is megvan.
3. Törlés. A `GET Delete(int id)` a `Details`-hez hasonlóan betölti a könyvet, és a megerősítő nézetet adja. A `POST`:

   ```csharp
   // POST: /books/delete/5
   [HttpPost]
   [ActionName("Delete")]
   [ValidateAntiForgeryToken]
   public async Task<IActionResult> DeleteConfirmed(int id)
   {
       Book? book = await context.Books.FindAsync(id);
       if (book is null)
       {
           return NotFound();
       }
       if (await context.Loans.AnyAsync(l => l.BookId == id))
       {
           TempData["Error"] =
               "A könyvnek vannak kölcsönzései, ezért nem törölhető.";
           return RedirectToAction(nameof(Details), new { id });
       }
       context.Books.Remove(book);
       await context.SaveChangesAsync();
       TempData["Message"] = "A könyv törölve.";
       return RedirectToAction(nameof(Index));
   }
   ```

4. A `Delete.cshtml`:

   ```cshtml
   @model BookDto
   @{
       ViewData["Title"] = "Törlés";
   }

   <h1>Biztosan törlöd?</h1>
   <p><strong>@Model.Title</strong> (@Model.Author, @Model.PublishedYear)</p>

   <form asp-action="Delete">
       <button type="submit" class="btn btn-danger">Törlés</button>
       <a asp-action="Details" asp-route-id="@Model.Id"
          class="btn btn-link">Mégse</a>
   </form>
   ```

5. A layoutba a sikerüzenet mellé a hibaüzenet: `TempData["Error"]`, `alert alert-danger` osztállyal.
6. Az adatlap aljára két gomb: *Módosítás* (`asp-action="Edit"`, `btn btn-primary`) és *Törlés* (`asp-action="Delete"`, `btn btn-outline-danger`), mindkettő `asp-route-id="@Model.Id"`-vel.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az adatlapon (7) *Módosítás* | `/books/edit/7`, az űrlapon a könyv adatai, a listában Jókai Mór kiválasztva |
| Példányszám: 10, *Mentés* | `/books/details/7`, „A módosítás elmentve.”, 10 példány |
| A cím törlése, *Mentés* | marad az űrlap, „A cím megadása kötelező.” |
| A `/books/edit/99` cím | 404 |
| Harry Potter és a bölcsek köve: *Törlés*, majd a megerősítő oldalon *Törlés* | vissza az adatlapra, piros sáv: „A könyvnek vannak kölcsönzései, ezért nem törölhető.” |
| A 10.4-ben felvett könyv: *Törlés*, *Törlés* | `/books`, „A könyv törölve.”, 40 könyv |
| A megerősítő oldalon *Mégse* | vissza az adatlapra, nem törlődött semmi |

**Továbbfejlesztési lehetőségek:**

- A megerősítő oldal írja ki, hány kölcsönzése van a könyvnek, és ilyenkor a *Törlés* gomb ne is jelenjen meg.
- Az adatlapon a *Törlés* gomb maradjon el, ha a könyvnek van kölcsönzése (`ViewData`-ban egy `bool`).

---
## 10.6 Közös logika: service a weboldal és az API alatt

**Cél:** a könyvek műveletei egy service-be kerülnek; a weboldal controllere és egy új API-controller ugyanazt a service-t használja. A szabályok (létező szerző, kölcsönzött könyv nem törölhető) egyetlen helyen vannak.

**Végpontok** (az oldalak a régiek maradnak):

| Metódus | Útvonal | Mit csinál? | Siker |
|---|---|---|---|
| `GET` | `/api/books?search=…` | könyvlista, mint a `/books` oldal | 200 |
| `GET` | `/api/books/{id}` | egy könyv | 200 |
| `POST` | `/api/books` | új könyv | 201 |
| `PUT` | `/api/books/{id}` | módosítás | 204 |
| `DELETE` | `/api/books/{id}` | törlés | 204 |

> **Új elem: kétféle controller egy projektben**
>
> Az `AddControllersWithViews` mindent regisztrál, ami az API-controllerekhez is kell, a `MapControllerRoute` pedig a saját útvonallal (`[Route]`) rendelkező controllereket is bekapcsolja. Így egy projektben megfér a nézeteket adó `BooksController : Controller` és a JSON-t adó `BooksApiController : ControllerBase`, `[ApiController]` attribútummal. Az API útvonalát itt kiírjuk (`[Route("api/books")]`): a `[controller]` a `booksapi` szót adná.
>
> A service a 7. fejezet mintáját követi: a hibát kivétellel jelzi (`InvalidInputException`, `ConflictException`), a „nincs ilyen” esetet `null`-lal vagy `false`-szal. A 7.3 hibakezelője itt nem segít, mert a weboldalon a hibának nem JSON-ként, hanem az űrlap piros szövegeként kell megjelennie. Ezért mindkét controller maga kapja el a kivételt, és a saját felületének megfelelő választ ad.

**Kérés:**

```http
POST {{LibraryWeb_HostAddress}}/api/books
Content-Type: application/json

{
  "title": "A láthatatlan ember",
  "authorId": 1,
  "publishedYear": 1902,
  "genre": "regény",
  "pages": 380,
  "copies": 2,
  "isCompulsory": false,
  "shelfCode": "R-041"
}
```

**Válasz:**

```text
HTTP/1.1 201 Created
Content-Type: application/json; charset=utf-8
Location: http://localhost:5271/api/books/41     ← nálad más port lesz

{
  "id": 41,
  "title": "A láthatatlan ember",
  "authorId": 1,
  "author": "Gárdonyi Géza",
  "publishedYear": 1902,
  "genre": "regény",
  "pages": 380,
  "copies": 2,
  "isCompulsory": false,
  "shelfCode": "R-041"
}
```

**Működés:**

1. Új mappa: `Exceptions`. Másold bele a 7. fejezet `RoomBookingApi` projektjéből az `InvalidInputException.cs`-t és a `ConflictException.cs`-t (névtér: `LibraryWeb.Exceptions`).
2. Új mappa: `Services`, benne az interfész:

   ```csharp
   public interface IBookService
   {
       Task<List<BookDto>> GetBooksAsync(string? search);

       // null, ha nincs ilyen könyv.
       Task<BookDto?> GetBookAsync(int id);

       Task<List<Author>> GetAuthorsAsync();

       // InvalidInputException, ha nincs ilyen szerző.
       Task<BookDto> CreateBookAsync(BookInputDto input);

       // false, ha nincs ilyen könyv; InvalidInputException, ha nincs
       // ilyen szerző.
       Task<bool> UpdateBookAsync(int id, BookInputDto input);

       // false, ha nincs ilyen könyv; ConflictException, ha van kölcsönzése.
       Task<bool> DeleteBookAsync(int id);
   }
   ```

3. A `BookService(ApplicationDbContext context) : IBookService` osztály metódusainak törzse a `BooksController`-ből költözik: a lekérdezések, a `ToDto` és a `CopyInput`. A szerző ellenőrzése most kivételt dob:

   ```csharp
   public async Task<BookDto> CreateBookAsync(BookInputDto input)
   {
       Author author = await FindAuthorAsync(input.AuthorId);
       Book book = new() { Author = author };
       CopyInput(input, book);
       context.Books.Add(book);
       await context.SaveChangesAsync();
       return ToDto(book);
   }

   private async Task<Author> FindAuthorAsync(int? authorId)
   {
       return await context.Authors.FindAsync(authorId)
           ?? throw new InvalidInputException(nameof(BookInputDto.AuthorId),
               "Nincs ilyen azonosítójú szerző.");
   }
   ```

   A `CopyInput`-ból az `AuthorId` sora kimarad: a szerzőt a `book.Author = …` állítja be. A `DeleteBookAsync` kölcsönzött könyvnél `ConflictException`-t dob, a 10.5 hibaüzenetével („A könyvnek vannak kölcsönzései, ezért nem törölhető.”).
4. Regisztrálás a `Program.cs`-ben: `builder.Services.AddScoped<IBookService, BookService>();`.
5. A `BooksController` ezután a service-t kapja (`BooksController(IBookService bookService) : Controller`), és a `DbContext`-et már nem használja. A `POST Create`:

   ```csharp
   if (ModelState.IsValid)
   {
       try
       {
           BookDto created = await bookService.CreateBookAsync(input);
           TempData["Message"] = "A könyv felkerült a listára.";
           return RedirectToAction(nameof(Details),
               new { id = created.Id });
       }
       catch (InvalidInputException ex)
       {
           ModelState.AddModelError(ex.Field, ex.Message);
       }
   }
   await LoadAuthorsAsync();
   return View(input);
   ```

   A `CheckAuthorAsync` metódusra nincs többé szükség. A többi action ugyanígy egyszerűsödik; a `POST Delete` a `ConflictException` üzenetét teszi a `TempData["Error"]`-ba.
6. Az API-controller (`Controllers/BooksApiController.cs`), a `POST` és a `DELETE`; a `GET`-ek és a `PUT` az 5. fejezet mintájára:

   ```csharp
   [Route("api/books")]
   [ApiController]
   public class BooksApiController(IBookService bookService) : ControllerBase
   {
       // POST: api/books
       [HttpPost]
       public async Task<ActionResult<BookDto>> CreateBook(BookInputDto input)
       {
           try
           {
               BookDto created = await bookService.CreateBookAsync(input);
               return CreatedAtAction(nameof(GetBook),
                   new { id = created.Id }, created);
           }
           catch (InvalidInputException ex)
           {
               ModelState.AddModelError(ex.Field, ex.Message);
               return ValidationProblem(ModelState);
           }
       }
   }
   ```

   Ugyanebbe az osztályba a törlés:

   ```csharp
   // DELETE: api/books/5
   [HttpDelete("{id:int}")]
   public async Task<IActionResult> DeleteBook(int id)
   {
       try
       {
           if (!await bookService.DeleteBookAsync(id))
           {
               return NotFound();
           }
           return NoContent();
       }
       catch (ConflictException ex)
       {
           return Problem(detail: ex.Message,
               statusCode: StatusCodes.Status409Conflict);
       }
   }
   ```

7. A sablon nem hozott `.http` fájlt: *Add → New Item…*, *HTTP File*, név: `LibraryWeb.http`. Az első sora a cím változója, a portot a `Properties/launchSettings.json` `http` profiljából másold: `@LibraryWeb_HostAddress = http://localhost:5271`. Az *Endpoints Explorer* ebben a projektben is listázza az API végpontjait.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A 10.2–10.5 Ellenőrizd-sorai a weboldalon | ugyanúgy működnek, mint a service előtt |
| `GET /api/books?search=jókai` | `200`, 3 könyv JSON-ban, ugyanaz a sorrend, mint a `/books?search=jókai` oldalon |
| A doboz feletti `POST` | `201`, `Location: …/api/books/41`; a weboldal listáján is megjelenik A láthatatlan ember |
| `POST`, `"authorId": 999` | `400`, az `AuthorId` kulcsnál „Nincs ilyen azonosítójú szerző.”: ugyanaz a szöveg, mint az űrlapon |
| `POST`, `"title": ""`, `"publishedYear": 1200`, a `copies` nélkül | `400`, három kulcs: `Title` („A cím megadása kötelező.”), `Copies` („A példányszám megadása kötelező.”), `PublishedYear` („A kiadás éve 1450 és 2030 között lehet.”) |
| `DELETE /api/books/25` | `409`, `"detail": "A könyvnek vannak kölcsönzései, ezért nem törölhető."` |
| `DELETE` az új könyvre, utána a weboldal listája | `204`; a könyv a listából is eltűnt |

**Továbbfejlesztési lehetőségek:**

- A 9. fejezet mintájára írj integrációs tesztet az API-ra (`WebApplicationFactory<Program>` itt is működik), és egyet a weboldalra: a `GET /books` válasza `200`, és a HTML-ben szerepel az „1984”.
- A szerzők listája is kapjon végpontot (`GET /api/authors`), és a service `GetAuthorsAsync` metódusa adjon DTO-t.

---

## 10.7 Az állatorvosi rendelő weboldala

**Cél:** az 5.6 feladat állatorvosi adatbázisához weboldal: páciensek listája faj szerinti szűréssel, adatlap a vizitekkel, új vizit felvétele űrlapon. Önálló feladat: a követelmények és az Ellenőrizd táblázat alapján dolgozz.

**Követelmények:**

- Új projekt az MVC-sablonból: `VetClinicWeb`, a `VetClinic` adatbázis ([`vet-clinic-v2.sql`](data/vet-clinic-v2.sql)) scaffoldolásával, a 10.2 lépései szerint. A kezdőlap a páciensek listája legyen: a `Program.cs` mintájában `{controller=Patients}`; a menüben egyetlen pont: *Páciensek*.
- Magyar dátum- és számformátum a gép beállításától függetlenül: a `Program.cs`-ben a `UseRouting` elé `app.UseRequestLocalization("hu-HU");`. Ettől lesz a dátum `2019. 04. 12.`, a tömeg `24,50`, az ezres tagolás `26 500`.
- `/patients`: táblázat név szerint rendezve; oszlopok: Név (link az adatlapra), Faj, Gazdi, Született, Tömeg (kg) két tizedesjeggyel (`ToString("0.00")`), jobbra igazítva. Az oltatlan páciens neve mellett piros jelvény: „nincs oltva”. A táblázat fölött a páciensek száma („10 páciens”).
- Szűrés faj szerint: `<select name="species">` GET-űrlapban, a lehetőségek az adatbázisban előforduló fajok (`Distinct()`), az első lehetőség „minden faj” üres értékkel. A szűrés után a kiválasztott faj maradjon kiválasztva: `new SelectList(allSpecies, species)` (a második paraméter a kiválasztott érték).
- `/patients/details/{id}`: a páciens adatai (`dl class="row"`), a gazdi neve és telefonszáma (ha nincs: „nincs telefonszám”). Alatta a vizitek táblázata dátum szerint csökkenő sorrendben (Dátum, Ok, Díj (Ft) ezres tagolással: `ToString("N0")`), alatta „Összesen: … Ft”. Ha még nem volt vizit: „Még nem járt nálunk.” Nem létező páciensre 404.
- Új vizit: *Új vizit* gomb az adatlapon, a cím `/visits/create?patientId=…` (egy `VisitsController`). Az oldal címe „Új vizit: «páciens neve»”; a mezők: Dátum (alapértéke a mai nap), Ok, Díj (Ft). A `VisitInputDto`: a dátum `DateOnly?`, kötelező, `[DataType(DataType.Date)]` attribútummal, hogy dátumválasztó legyen (nélküle sima szövegmező); az ok kötelező, legfeljebb 100 karakter; a díj kötelező, 0 és 500 000 között. Jövőbeli dátumra: „A vizit dátuma nem lehet a jövőben.”; ezt a `ModelState.IsValid` vizsgálata **előtt** ellenőrizd, hogy a többi hibával együtt jelenjen meg. Mentés után vissza az adatlapra, „A vizit rögzítve.” üzenettel.
- Az új vizit űrlapjának címében ott kell lennie a páciens azonosítójának: `asp-route-patientId` (miért? lásd a „Mi a hiba?” E részét).

**Képernyőkép:** a kész kezdőlap.

<p class="figure"><img class="shot" src="img/shot_web_patients.png" alt="Páciensek oldal: fajszűrő, 10 páciens táblázata, négy nincs oltva jelvény" width="560"></p>

① a faj szerinti szűrés\
② „nincs oltva” jelvény

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A kezdőlap (`/`) | „10 páciens”; az első sor Bodri: kutya, Kiss Andrea, 2019. 04. 12., 24,50; „nincs oltva” jelvény négy páciensnél: Csőrike, Füles, Pamacs, Villám |
| Faj: macska, *Szűrés* | `/?species=macska`, „3 páciens”: Cirmi, Pamacs, Tappancs; a listában a macska maradt kiválasztva |
| Bodri adatlapja | Kiss Andrea, +36 30 123 4567; 3 vizit, az első 2026. 10. 20. kontroll 5 000; „Összesen: 26 500 Ft” |
| Csőrike adatlapja | „Lakatos Éva, nincs telefonszám”; „Még nem járt nálunk.” |
| A `/patients/details/99` cím | 404 |
| Csőrike: *Új vizit* | `/visits/create?patientId=7`, „Új vizit: Csőrike”, a dátummezőben a mai nap |
| Dátum: holnap, ok: üres, díj: 600000, *Mentés* | „A vizit dátuma nem lehet a jövőben.”, „Az ok megadása kötelező.”, „A díj 0 és 500 000 Ft között lehet.” |
| Dátum: tegnap, ok: szárnyvágás, díj: 4500 | vissza Csőrike adatlapjára, „A vizit rögzítve.”, egy vizit, „Összesen: 4 500 Ft” |

---

## Mi a hiba?

Előbb gondold végig, mi történik, utána próbáld ki, és javítsd ki.

**A)** A könyvlista nézete a `Views/Book/Index.cshtml` fájlba került (a mappa neve egyes számban). A `/books` címre ez a hiba jön:

```text
InvalidOperationException: The view 'Index' was not found. The following
locations were searched:
/Views/Books/Index.cshtml
/Views/Shared/Index.cshtml
```

**B)** A lista actionje DTO helyett az entitásokat adja át: `return View(await context.Books.Include(b => b.Author).ToListAsync());`. A nézet változatlan. Mit jelent ez a hibaüzenet?

```text
InvalidOperationException: The model item passed into the
ViewDataDictionary is of type 'System.Collections.Generic.List`1[
LibraryWeb.Models.Book]', but this ViewDataDictionary instance
requires a model item of type 'System.Collections.Generic.List`1[
LibraryWeb.Dtos.BookDto]'.
```

**C)** A listában a link: `<a asp-action="Details" asp-route-bookId="@book.Id">`. Bármelyik címre kattintasz, 404 jön. Nézd meg a link címét a forrásban.

**D)** A `POST Create`-ből kimaradt a `LoadAuthorsAsync()` hívás, a hibás ágban csak `return View(input);` áll. Az üres címmel elküldött űrlap visszajön a hibaüzenettel. Mi lett a szerzők listájával?

**E)** A rendelő új vizit űrlapja `<form asp-action="Create">`. Az oldal a `/visits/create?patientId=7` címen nyílik meg rendben, de a *Mentés* után 404 jön, akármit írsz a mezőkbe. Nézd meg a forrásban a `<form>` `action` attribútumát.

**F)** Egy könyv címe az űrlapról érkezett: `<b>Teszt</b>`. Az egyik nézet `@book.Title`-lel írja ki, a másik `@Html.Raw(book.Title)`-lel. Mit látsz a két oldalon? Mi történne, ha a címben `<script>` elem állna?

## Gyakorló feladatok

1. **Lapozás.** A könyvlista oldalanként 10 könyvet mutasson (`Skip`, `Take`), alatta *Előző* és *Következő* link (`asp-route-page`, a keresőszöveg megtartásával: `asp-route-search`). Az utolsó oldalon a *Következő* ne jelenjen meg. Három dologra figyelj: a lapozás új service-metódusba kerüljön, mert a `GetBooksAsync`-et a 10.6 API-ja is használja; a „Találatok” sorba az összes találat száma kell, nem a `Model.Count`; a `?page=0` pedig ne adjon `500`-at (a `Skip` negatív számmal SQL-hiba).
2. **Rendezés.** Az oszlopfejlécekre kattintva a lista cím, szerző vagy év szerint rendeződjön (`asp-route-sort`), a 4.2 feladat `switch`-ével.
3. **Szerzők.** `/authors` oldal a szerzőkkel és a könyveik számával; a szerző adatlapján a könyvei, linkkel a könyv adatlapjára.
4. **Kölcsönzések.** A könyv adatlapján a kölcsönzései táblázatban (tag neve, kölcsönzés napja, határidő, visszahozta-e), a lejártak pirossal (`table-danger` a sorra). A dátumok magyar formában: `UseRequestLocalization("hu-HU")`.
5. **Új páciens.** A rendelőben űrlap új páciens felvételére: a gazdi lenyíló listából, a faj szövegmező, a tömeg két tizedesjeggyel. A tömeg mezője legyen `<input asp-for="WeightKg" type="number" step="0.01" />`. Enélkül a `decimal` mezőből szövegmező lesz: a magyar beállítás miatt a szerver tizedesvesszőt vár („24.5” beírására: `The value '24.5' is not valid for WeightKg.`), a böngészőbeli ellenőrzés viszont tizedespontot. A `type="number"` mellé a tag helper rejtett `__Invariant` mezőt tesz, és ettől a szerver a böngésző által küldött, mindig pontos alakot olvassa be.
6. **Saját vizsgaremek.** Ha a vizsgaremekhez belső kezelőfelület kell (például a könyvtárosnak), készítsd el MVC-vel az API-val közös service-re, a 10.6 mintájára.

> **Vizsgaszemmel.** A fejezet anyagát a PTT kéri (MVC, szerveroldali renderelés, űrlapok). A helyszíni vizsgarészben a backend feladat REST API kiszolgáló, a frontend feladat HTML/CSS/JavaScript REST-kliens (KKK 8.4.5): ott ne MVC-oldalt készíts. A vizsgaremeknek RESTful szerver- és kliensoldali komponenst kell tartalmaznia (KKK 8.4.2), ezért ott az MVC-felület legfeljebb kiegészítés, például belső adminfelület. A központi teszt backend-témakörében (KKK 8.3.2) érdemes tudni, melyik MVC-rész mit csinál, és mi a különbség a JSON-t adó API és a kész HTML-t küldő szerveroldali renderelés között.

---

# 11 – Vizsgafelkészítés: teljes feladatsorok

| | |
|---|---|
| **Témakör** | a helyszíni vizsgarész backend-feladata; a megoldás menete időtervvel; ellenőrzőlista és tíz gyakori hiba; három gyakorló feladatsor 2 pontos tételekre bontott pontozással |
| **Előfeltétel** | 01–08. fejezet |
| **Emlékeztető** | [ASP.NET Core Web API](https://learn.microsoft.com/aspnet/core/web-api/?view=aspnetcore-10.0) (Microsoft Learn) |
| **Becsült idő** | 2 hét (három próbavizsga, egyenként 60 perc, és a megbeszélésük) |
| **Mintakód** | [`samples/CH11`](samples/CH11): a három feladatsor megoldása; csak akkor nyisd meg, ha letelt a 60 perc |

Ez a fejezet nem hoz új anyagot: a vizsga helyszíni részének backend-feladatára készít fel. Megmutatja, mit kér a KKK, milyen sorrendben érdemes dolgozni, mire figyelj a végén, és ad három teljes, kitalált feladatsort, pontozótáblával. A feladatsorokat úgy oldd meg, mint a vizsgán: órával, a jegyzet és a saját korábbi projektjeid nélkül, csak a Microsoft Learn oldalaival.

A feladatsorok szövege magázó, ahogy a vizsgán is.

---

## 11.1 A vizsgarész

A szakmai vizsga projektfeladatának B része az *Asztali- és webes szoftverfejlesztés, adatbázis-kezelés vizsgarész* (KKK 8.4.2). A feladatsor részei:

- grafikus és konzolos részt is tartalmazó asztali alkalmazás (C#);
- komplex webes és adatbázis-kezelési feladat: reszponzív weboldal; **backend** („adatbázis lekérdezést is végző, néhány végpontot tartalmazó REST API kiszolgáló létrehozása”); frontend (HTML, CSS, JavaScript, REST API kliens).

| | |
|---|---|
| **Idő** | a B rész egésze 240 perc (KKK 8.4.3), az összes részfeladattal együtt |
| **Pontok** | konzolos alkalmazás 15, grafikus alkalmazás 10, reszponzív weboldal 10, **backend 15**, frontend 15 (KKK 8.4.5) |
| **Pontozás** | a javítási-értékelési útmutató a pontokat „legalább kétpontos szintig részletezve” bontja (KKK 8.4.5): egy-egy tétel 1 vagy 2 pontot ér |
| **Eredményesség** | a B részben is legalább 40% kell (KKK 8.4.5) |
| **Internet** | elérhető, de korlátozható meghatározott címekre vagy időtartamra, és csak általános keresésre használható: mással kommunikálni és a vizsgához előre elkészített anyagot letölteni nem szabad (KKK 8.9) |

A 240 percet arányosan osztva a backendre kb. 55 perc jut. A gyakorló feladatsorokat ezért **60 percre** tervezd, és ha belefértél, próbáld meg 45 perc alatt is.

A KKK nem írja le, pontosan milyen anyagot kapsz. Ebben a fejezetben a feladatsorok így épülnek fel: adatbázis-szkript (SQL Server), a végpontok leírása mintaválaszokkal, és a pontozótábla. Ha a szkript MySQL-hez készült, a B függelék mutatja, mi változik.

---

## 11.2 A megoldás menete

Minden backend-feladat ugyanazokkal a lépésekkel indul; ezeket gyakorold addig, amíg fejből mennek.

| Perc | Lépés |
|---|---|
| 0–5 | Olvasd végig a feladatot. Húzd alá a végpontokat, a mezőneveket, a rendezést és a státuszkódokat. |
| 5–10 | Futtasd a szkriptet a `(localdb)\MSSQLLocalDB` szerveren (3.1 feladat), és nézd meg a táblákat a *SQL Server Object Explorer*ben. |
| 10–20 | Projekt (**ASP.NET Core Web API**, *Use controllers*, OpenAPI nélkül), NuGet (`Microsoft.EntityFrameworkCore.SqlServer` és `.Tools`, 10.0.x), kapcsolati szöveg, `Scaffold-DbContext` (3.2 feladat), `Program.cs`. Indítsd el egyszer. |
| 20–50 | A végpontok egyenként: DTO, action, kérés a `.http` fájlba, a válasz összevetése a mintával. Előbb a `GET`-ek, utána a `POST`. |
| 50–60 | Végső ellenőrzés: minden kérés újra, a hibás kérések is; a feladat szövegét még egyszer végigolvasod. |

A `Program.cs` a vizsgán, CORS-szal együtt (a frontend-feladat böngészőből hívja az API-t; a címet a feladat adja meg, itt a VS Code Live Server címe):

```csharp
using BikeRentalApi.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

string connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Nincs DefaultConnection kapcsolati szöveg.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddControllers();
builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddCors(options =>
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins("http://127.0.0.1:5500", "http://localhost:5500")
              .AllowAnyHeader()
              .AllowAnyMethod()));

var app = builder.Build();

app.UseHttpsRedirection();
app.UseCors("Frontend");
app.UseAuthorization();
app.MapControllers();

app.Run();
```

Néhány döntés, amely időt spórol:

- **DTO mindig.** Entitást `Include`-dal visszaadni JSON-ciklust okozhat (5.2), DTO-val a válasz alakja is pontosan az lesz, amit a feladat kér. A `Select(x => new XDto { … })` egyetlen SQL-lekérdezés.
- **Egy controller egy erőforrás.** A `/api/stations/{id}/bikes` a `StationsController`-be kerül, mert az útvonal az állomással kezdődik.
- **Validáció attribútumokkal**, magyar üzenettel; ami az adatbázistól függ (létezik-e a hivatkozott sor, foglalt-e a név), az az actionben, `ModelState.AddModelError` + `ValidationProblem`, illetve `Problem(…, statusCode: 409)`.
- **`.http` fájl a végpontokkal párhuzamosan.** Minden végpont után küldd el a kérést, és vesd össze a mintával. Ha a végén nincs időd ellenőrizni, a már kipróbált végpontok legalább biztosan jók.

> **Ha a feladat más alakú hibaüzenetet kér**
>
> A jegyzet a szabványos ProblemDetails alakot használja. Ha a feladat sajátot ír elő, például `{ "error": "Nincs ilyen állomás." }`, akkor azt add vissza, pontosan a kért mezőnévvel:
>
> ```csharp
> return NotFound(new { error = "Nincs ilyen állomás." });         // 404
> return BadRequest(new { error = "A bérlés 1–24 óra lehet." });   // 400
> return Conflict(new { error = "Ez a kerékpár már foglalt." });   // 409
> ```
>
> A validáló attribútumok hibáira az `[ApiController]` ettől még ProblemDetails-t küld, mielőtt az action elindulna. Ha ott is a saját alak kell, két út van: az attribútum helyett az actionben ellenőrzöl, és `BadRequest(new { … })`-tel térsz vissza, vagy a `Program.cs`-ben (`using Microsoft.AspNetCore.Mvc;`) egyszer beállítod az automatikus választ:
>
> ```csharp
> builder.Services.AddControllers()
>     .ConfigureApiBehaviorOptions(options =>
>         options.InvalidModelStateResponseFactory = context =>
>             new BadRequestObjectResult(new
>             {
>                 error = context.ModelState.Values
>                     .SelectMany(entry => entry.Errors)
>                     .First().ErrorMessage
>             }));
> ```
>
> Ez csak az automatikus `400`-at cseréli le. Az üres `NotFound()` és az actionben hívott `ValidationProblem` továbbra is ProblemDetails-t ad.

---

## 11.3 Ellenőrzőlista és tíz gyakori hiba

**Leadás előtt:**

- [ ] Minden útvonal pontosan az, amit a feladat kér (többes szám, kisbetű, a paraméter neve).
- [ ] A JSON mezőnevei a mintaválaszéi (camelCase).
- [ ] A lista rendezése a kért szempont szerint, holtversenynél a második szempont is.
- [ ] Üres találat: `200` és `[]`, nem 404. Nem létező azonosító: `404`.
- [ ] Új elem: `201`, `Location` fejléc, a törzsben az új elem.
- [ ] Hibás adat: `400` ProblemDetails, az `errors`-ban a mező nevével; ütközés: `409`. Ha a feladat saját alakot kér, akkor az (11.2).
- [ ] A projekt hiba és figyelmeztetés nélkül fordul (*Error List*).
- [ ] A projektmappa a feladat által kért helyen és néven van.

**Tíz gyakori hiba** (mindegyiket kipróbáltuk a korábbi fejezetekben):

| Hiba | Tünet | Javítás |
|---|---|---|
| A szkript nem a kapcsolati szöveg szerverén vagy más adatbázisnévvel futott | `500`, a konzolon `Cannot open database "…" requested by the login.` | a szkript futtatása a `(localdb)\MSSQLLocalDB`-n; a `Database=` neve egyezzen |
| Az `AddDbContext` kimaradt | `500`, `Unable to resolve service for type '…ApplicationDbContext'` | a regisztráció a `Program.cs`-ben (3.2) |
| Az `Include` kimaradt | `500`, `NullReferenceException` a `ToDto`-ban | `Include`, vagy `Select`-tel DTO (5.1) |
| Entitás `Include`-dal a válaszban | `500`, `A possible object cycle was detected` | DTO (5.2) |
| Rendezés navigációs tulajdonságra: `OrderBy(b => b.Author)` | nincs hiba, de rossz a sorrend | a mezőre rendezz: `OrderBy(b => b.Author.Name)` (5.1) |
| Elírt útvonal: `/api/bike` a kért `/api/bikes` helyett | `404` minden kérésre | `[Route("api/[controller]")]`, a controller neve többes számban |
| Szülő törlése a gyerekei nélkül | `500`, `The association between entity types … has been severed` vagy `The DELETE statement conflicted with the REFERENCE constraint` | előbb a gyerekek: `Include` + `RemoveRange`, vagy `409`, ha a szabály tiltja |
| Lekérdező objektum `[FromQuery]` nélkül | `415 Unsupported Media Type` a `GET`-re | `[FromQuery] BookQuery query` (4.2) |
| CORS nélkül vagy perjellel a cím végén | a frontend konzolján CORS-hiba, a `.http`-ból minden jó | `WithOrigins("http://127.0.0.1:5500")`, perjel nélkül (8.1) |
| `Ok(…)` a `CreatedAtAction` helyett | `200`, nincs `Location` fejléc: pontot veszítesz | `CreatedAtAction(nameof(GetX), new { id = x.Id }, dto)` (2.2) |

További hibák tünet szerint csoportosítva: kiegészítők, A függelék.

---
## 11.4 „A” feladatsor: Kerékpárkölcsönző

**Időkeret:** 60 perc. **Pontszám:** 15.

Egy város közösségi kerékpárkölcsönzőjének adatai a `BikeRental` adatbázisban vannak; a szkript: [`data/exam-a-bike-rental.sql`](data/exam-a-bike-rental.sql). Készítsen ASP.NET Core Web API projektet `BikeRentalApi` néven, amely az alábbi végpontokat szolgálja ki. A válaszok mezőnevei és szerkezete egyezzen meg a mintákkal. A frontend-feladat a `http://127.0.0.1:5500` címről hívja majd az API-t (a CORS beállítását itt nem pontozzuk).

**Az adatbázis:**

| Tábla | Mezők |
|---|---|
| `Stations` (5 állomás) | `Id`, `Name` (név), `District` (városrész) |
| `Bikes` (16 kerékpár) | `Id`, `Code` (egyedi kód, például `B-001`), `BikeType` (`városi`, `trekking` vagy `elektromos`), `StationId`, `HourlyPrice` (óradíj, Ft), `IsAvailable` (szabad-e) |

**Végpontok:**

| Metódus | Útvonal | Leírás | Siker |
|---|---|---|---|
| `GET` | `/api/bikes` | a kerékpárok kód szerint növekvő sorrendben; szűrés: lásd lent | 200 |
| `GET` | `/api/bikes/{id}` | egy kerékpár; nem létező azonosítóra 404 | 200 |
| `GET` | `/api/stations/{id}/bikes` | az állomás kerékpárjai kód szerint; nem létező állomásra 404, kerékpár nélküli állomásra üres lista | 200 |
| `GET` | `/api/stations/summary` | minden állomás név szerint, a kerékpárjai számával és a szabadok számával | 200 |
| `POST` | `/api/bikes` | új kerékpár | 201 |

1. A kerékpárok mezői: `id`, `code`, `bikeType`, `station` (az állomás neve), `hourlyPrice`, `isAvailable`. A `GET /api/bikes` két elhagyható lekérdezési paramétert fogad: `type` (csak az adott típusúak) és `available` (`true`: csak a szabadok, `false`: csak a kikölcsönzöttek). A kettő együtt is használható.

   **Kérés:** `GET /api/bikes?type=elektromos&available=true`

   **Válasz:**

   ```text
   HTTP/1.1 200 OK
   Content-Type: application/json; charset=utf-8

   [
     {
       "id": 4,
       "code": "E-001",
       "bikeType": "elektromos",
       "station": "Főtér",
       "hourlyPrice": 1200,
       "isAvailable": true
     },
     …                              ← még három: E-003, E-004, E-006
   ]
   ```

2. Az összesítés mezői: `id`, `name`, `district`, `bikeCount`, `availableCount`. A kerékpár nélküli állomás is szerepeljen, 0-val.

   **Kérés:** `GET /api/stations/summary`

   **Válasz** (részlet):

   ```text
   [
     {
       "id": 3,
       "name": "Egyetem",
       "district": "Újváros",
       "bikeCount": 4,
       "availableCount": 4
     },
     {
       "id": 1,
       "name": "Főtér",
       "district": "belváros",
       "bikeCount": 4,
       "availableCount": 3
     },
     …                              ← még három állomás
   ]
   ```

3. Az új kerékpár törzse: `code`, `bikeType`, `stationId`, `hourlyPrice`. Az új kerékpár szabad (`isAvailable: true`). A válasz `201 Created`, `Location` fejléccel, a törzsben a kerékpár a `GET /api/bikes/{id}` alakjában. A szabályok és a hibaüzenetek:

   | Szabály | Válasz, ha nem teljesül |
   |---|---|
   | a kód kötelező, legfeljebb 10 karakter | `400`, `Code`: „A kód megadása kötelező.” / „A kód legfeljebb 10 karakter.” |
   | a típus kötelező: `városi`, `trekking` vagy `elektromos` | `400`, `BikeType`: „A típus városi, trekking vagy elektromos lehet.” |
   | az állomás kötelező, és léteznie kell | `400`, `StationId`: „Az állomás megadása kötelező.” / „Nincs ilyen állomás.” |
   | az óradíj kötelező, 100 és 5000 között | `400`, `HourlyPrice`: „Az óradíj 100 és 5000 Ft között lehet.” |
   | a kód nem lehet foglalt | `409`, `detail`: „Ilyen kódú kerékpár már van.” |

   **Kérés:**

   ```http
   POST {{BikeRentalApi_HostAddress}}/api/bikes
   Content-Type: application/json

   {
     "code": "E-007",
     "bikeType": "elektromos",
     "stationId": 5,
     "hourlyPrice": 1300
   }
   ```

   **Válasz:**

   ```text
   HTTP/1.1 201 Created
   Content-Type: application/json; charset=utf-8
   Location: http://localhost:5057/api/bikes/17     ← nálad más port lesz

   {
     "id": 17,
     "code": "E-007",
     "bikeType": "elektromos",
     "station": "Kórház",
     "hourlyPrice": 1300,
     "isAvailable": true
   }
   ```

**Pontozás:**

| Tétel | Pont |
|---|---|
| A projekt fut, és eléri az adatbázist (kapcsolati szöveg, generált osztályok, `AddDbContext`) | 2 |
| `GET /api/bikes`: a minta szerinti mezők, az állomás nevével, kód szerint rendezve | 2 |
| A `type` és az `available` szűrés, külön és együtt | 2 |
| `GET /api/bikes/{id}`, nem létező azonosítóra 404 | 1 |
| `GET /api/stations/{id}/bikes`: a lista, az üres lista és a 404 | 2 |
| `GET /api/stations/summary`: mind az öt állomás név szerint, helyes darabszámokkal | 2 |
| `POST /api/bikes`: 201, `Location`, a minta szerinti törzs, `isAvailable: true` | 2 |
| A `POST` validációja: kötelező mezők, típus, óradíj, nem létező állomás (400, a mezők nevével) | 1 |
| Foglalt kód: 409 | 1 |
| **Összesen** | **15** |

**Önellenőrzés** (friss adatbázison, a felsorolt sorrendben):

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `GET /api/bikes` | 16 kerékpár; az első `B-001` (Főtér), az utolsó `E-006` (Strand) |
| `?type=trekking`, majd `?available=false` | 4, illetve 5 kerékpár (B-002, B-005, B-009, E-002, E-005) |
| `?type=roller` | `200`, `[]` |
| `GET /api/bikes/99` | `404` |
| `GET /api/stations/5/bikes`, majd `/api/stations/9/bikes` | `200` és `[]`, illetve `404` |
| `GET /api/stations/summary` | Egyetem 4/4, Főtér 4/3, Kórház 0/0, Strand 4/2, Vasútállomás 4/2 |
| A minta `POST`-ja, utána `GET /api/stations/5/bikes` | `201`, `"id": 17`; a Kórház listájában az `E-007` |
| Ugyanez a `POST` még egyszer | `409` |
| `"code": ""`, `"bikeType": "roller"`, `"hourlyPrice": 50` | `400`, három kulcs: `Code`, `BikeType`, `HourlyPrice` |
| `"code": "B-011"`, `"stationId": 9` | `400`, `StationId`: „Nincs ilyen állomás.” |

**Megoldás:** [`samples/CH11/BikeRentalApi`](samples/CH11/BikeRentalApi). A 60 perc letelte után nyisd meg: a megjegyzések a pontozás tételei szerint mutatják, mi mire való.

---

## 11.5 „B” feladatsor: Pizzéria

**Időkeret:** 60 perc. **Pontszám:** 15.

Egy pizzéria rendeléseinek adatai a `Pizzeria` adatbázisban vannak; a szkript: [`data/exam-b-pizzeria.sql`](data/exam-b-pizzeria.sql). Készítsen ASP.NET Core Web API projektet `PizzeriaApi` néven, amely az alábbi végpontokat szolgálja ki. A válaszok mezőnevei és szerkezete egyezzen meg a mintákkal.

**Az adatbázis:**

| Tábla | Mezők |
|---|---|
| `Pizzas` (8 pizza) | `Id`, `Name`, `Price` (Ft), `IsVegetarian` |
| `Orders` (6 rendelés) | `Id`, `CustomerName`, `Address`, `OrderedAt` (a rendelés ideje), `IsDelivered` (kiszállították-e) |
| `OrderItems` (12 tétel) | `Id`, `OrderId`, `PizzaId`, `Quantity` (darabszám) |

**Végpontok:**

| Metódus | Útvonal | Leírás | Siker |
|---|---|---|---|
| `GET` | `/api/pizzas` | a pizzák ár szerint növekvő sorrendben, azonos árnál név szerint; elhagyható paraméter: `vegetarian` (`true` vagy `false`) | 200 |
| `GET` | `/api/pizzas/top` | a három legtöbbször rendelt pizza (a darabszámok összege szerint csökkenő sorrendben, holtversenynél név szerint): `name`, `quantity` | 200 |
| `GET` | `/api/orders/{id}` | egy rendelés a tételeivel és a végösszeggel; nem létező azonosítóra 404 | 200 |
| `POST` | `/api/orders` | új rendelés | 201 |
| `DELETE` | `/api/orders/{id}` | a rendelés lemondása; lásd lent | 204 |

1. A pizzák mezői: `id`, `name`, `price`, `isVegetarian`.
2. A rendelés mezői: `id`, `customerName`, `address`, `orderedAt`, `isDelivered`, `items`, `total`. A tétel mezői: `pizza` (a pizza neve), `quantity`, `unitPrice` (a pizza ára), `lineTotal` (darabszám × ár). A tételek a felvételük sorrendjében jönnek, a `total` a `lineTotal`-ok összege.

   **Kérés:** `GET /api/orders/1`

   **Válasz:**

   ```text
   HTTP/1.1 200 OK
   Content-Type: application/json; charset=utf-8

   {
     "id": 1,
     "customerName": "Kovács Lili",
     "address": "Petőfi utca 12.",
     "orderedAt": "2027-03-01T18:05:00",
     "isDelivered": true,
     "items": [
       {
         "pizza": "Margherita",
         "quantity": 2,
         "unitPrice": 2490,
         "lineTotal": 4980
       },
       {
         "pizza": "Sonkás",
         "quantity": 1,
         "unitPrice": 2790,
         "lineTotal": 2790
       }
     ],
     "total": 7770
   }
   ```

3. Az új rendelés törzse: `customerName`, `address` és `items`, a tételek `pizzaId`-vel és `quantity`-vel. A rendelés ideje a mentés pillanata, percre pontosan (másodperc nélkül), az `isDelivered` hamis. A válasz `201 Created`, `Location` fejléccel, a törzsben a rendelés a `GET /api/orders/{id}` alakjában. Ha bármelyik szabály sérül, semmi nem kerül az adatbázisba.

   | Szabály | Válasz, ha nem teljesül |
   |---|---|
   | a név kötelező, legfeljebb 60 karakter | `400`, `CustomerName`: „A név megadása kötelező.” |
   | a cím kötelező, legfeljebb 100 karakter | `400`, `Address`: „A cím megadása kötelező.” |
   | legalább egy tétel | `400`, `Items`: „Legalább egy pizzát rendelni kell.” |
   | a darabszám 1 és 10 között | `400`, például `Items[0].Quantity`: „A darabszám 1 és 10 között lehet.” |
   | a pizzának léteznie kell | `400`, például `Items[1].PizzaId`: „Nincs ilyen pizza.” |

   **Kérés:**

   ```http
   POST {{PizzeriaApi_HostAddress}}/api/orders
   Content-Type: application/json

   {
     "customerName": "Fehér Anna",
     "address": "Szent István tér 1.",
     "items": [
       { "pizzaId": 6, "quantity": 1 },
       { "pizzaId": 3, "quantity": 2 }
     ]
   }
   ```

   **Válasz** (részlet):

   ```text
   HTTP/1.1 201 Created
   Location: http://localhost:5247/api/orders/7     ← nálad más port lesz

   {
     "id": 7,
     "customerName": "Fehér Anna",
     "address": "Szent István tér 1.",
     "orderedAt": "2026-12-08T02:45:00",   ← nálad más lesz
     "isDelivered": false,
     "items": [ … ],                       ← Négysajtos 1 db, Szalámis 2 db
     "total": 8970
   }
   ```

4. A lemondás törli a rendelést a tételeivel együtt: `204`. Nem létező rendelésre `404`, kiszállított rendelésre `409`, `detail`: „Kiszállított rendelés nem mondható le.”

**Pontozás:**

| Tétel | Pont |
|---|---|
| A projekt fut, és eléri az adatbázist | 2 |
| `GET /api/pizzas`: a minta szerinti mezők, ár, majd név szerint rendezve | 1 |
| A `vegetarian` szűrés | 1 |
| `GET /api/pizzas/top`: a három pizza a darabszámokkal, helyes sorrendben | 2 |
| `GET /api/orders/{id}`: a rendelés adatai, a tételek a pizza nevével; nem létező azonosítóra 404 | 2 |
| A sorösszegek és a végösszeg | 1 |
| `POST /api/orders`: 201, `Location`, a válasz a `GET` alakjában, a rendelés ideje és az `isDelivered` | 2 |
| A `POST` szabályai (400 a mezők nevével; hibás tételnél semmi nem mentődik) | 2 |
| `DELETE`: 204 a tételekkel együtt, 404, 409 | 2 |
| **Összesen** | **15** |

**Önellenőrzés:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `GET /api/pizzas` | 8 pizza; az első Margherita (2490), az utolsó Csípős kolbászos (3290); a 2890-es Szalámis a Zöldséges előtt |
| `?vegetarian=true` | 4: Margherita, Gombás, Zöldséges, Négysajtos |
| `GET /api/pizzas/top` | Sonkás 5, Margherita 4, Csípős kolbászos 3 |
| `GET /api/orders/4`, majd `/api/orders/99` | `"total": 15450`, illetve `404` |
| A minta `POST`-ja | `201`, `"id": 7`, `"total": 8970` |
| `"customerName": ""`, `"items": []` | `400`, `Items` és `CustomerName` |
| Két tétel, a második `"pizzaId": 99`; utána `GET /api/orders/8` | `400`, `Items[1].PizzaId`; a `GET` `404`: nem mentődött semmi |
| `DELETE /api/orders/1` | `409` |
| `DELETE /api/orders/4` kétszer | `204`, aztán `404` |
| `GET /api/pizzas/top` a fentiek után | Margherita 4, Négysajtos 3, Sonkás 3 |

**Megoldás:** [`samples/CH11/PizzeriaApi`](samples/CH11/PizzeriaApi). A 60 perc letelte után nyisd meg: a megjegyzések a pontozás tételei szerint mutatják, mi mire való.

---
## 11.6 „C” feladatsor: Iskolai sportnap

**Időkeret:** 60 perc. **Pontszám:** 15.

Egy iskolai sportnap eredményei a `SportsDay` adatbázisban vannak; a szkript: [`data/exam-c-sports-day.sql`](data/exam-c-sports-day.sql). Készítsen ASP.NET Core Web API projektet `SportsDayApi` néven, amely az alábbi végpontokat szolgálja ki. A válaszok mezőnevei és szerkezete egyezzen meg a mintákkal.

**Az adatbázis:**

| Tábla | Mezők |
|---|---|
| `Teams` (4 osztály) | `Id`, `ClassName` (például `9.A`) |
| `Events` (5 versenyszám) | `Id`, `Name`, `Unit` (`mp` vagy `m`), `HigherIsBetter` (igaz: a nagyobb eredmény a jobb, például távolugrásban; hamis: a kisebb, például futásban) |
| `Results` (17 eredmény) | `Id`, `EventId`, `TeamId`, `StudentName`, `Score` (két tizedesjegy) |

**Végpontok:**

| Metódus | Útvonal | Leírás | Siker |
|---|---|---|---|
| `GET` | `/api/events` | a versenyszámok név szerint, az eredmények számával | 200 |
| `GET` | `/api/events/{id}/results` | a versenyszám rangsora; nem létező versenyszámra 404, eredmény nélkülire üres lista | 200 |
| `GET` | `/api/teams/{id}/results` | az osztály eredményei; nem létező osztályra 404 | 200 |
| `GET` | `/api/results/{id}` | egy eredmény; nem létező azonosítóra 404 | 200 |
| `POST` | `/api/results` | új eredmény | 201 |

1. A versenyszámok mezői: `id`, `name`, `unit`, `higherIsBetter`, `resultCount`. Az eredmény nélküli versenyszám is szerepeljen, 0-val.
2. A rangsor mezői: `place`, `studentName`, `className`, `score`. A sorrend a versenyszám `HigherIsBetter` mezőjétől függ: a jobb eredmény van elöl, azonos eredménynél a tanuló neve dönt. Azonos eredményhez azonos helyezés tartozik, és a következő helyezés kimarad (1., 2., 2., 4.).

   **Kérés:** `GET /api/events/1/results`

   **Válasz:**

   ```text
   HTTP/1.1 200 OK
   Content-Type: application/json; charset=utf-8

   [
     {
       "place": 1,
       "studentName": "Kiss Bálint",
       "className": "10.A",
       "score": 7.95
     },
     {
       "place": 2,
       "studentName": "Balogh Dávid",
       "className": "9.A",
       "score": 8.12
     },
     {
       "place": 2,
       "studentName": "Mészáros Ákos",
       "className": "10.B",
       "score": 8.12
     },
     {
       "place": 4,
       "studentName": "Lakatos Réka",
       "className": "10.B",
       "score": 8.74
     },
     …                              ← Farkas Nóra, 5. hely
   ]
   ```

3. Az osztály eredményeinek és az egy eredménynek a mezői: `id`, `event` (a versenyszám neve), `studentName`, `className`, `score`, `unit`. Az osztály eredményei versenyszám, azon belül tanuló neve szerint rendezve.
4. Az új eredmény törzse: `eventId`, `teamId`, `studentName`, `score`. A válasz `201 Created`, `Location` fejléccel, a törzsben az eredmény a `GET /api/results/{id}` alakjában.

   | Szabály | Válasz, ha nem teljesül |
   |---|---|
   | a versenyszám és az osztály kötelező, és léteznie kell | `400`, `EventId`: „Nincs ilyen versenyszám.”, `TeamId`: „Nincs ilyen osztály.” |
   | a név kötelező, legfeljebb 60 karakter | `400`, `StudentName`: „A név megadása kötelező.” |
   | az eredmény kötelező, 0,01 és 9999,99 között | `400`, `Score`: „Az eredmény 0,01 és 9999,99 között lehet.” |
   | egy tanuló egy versenyszámban csak egyszer szerepelhet | `409`, `detail`: „Ez a tanuló már szerepel ebben a versenyszámban.” |

   **Kérés:**

   ```http
   POST {{SportsDayApi_HostAddress}}/api/results
   Content-Type: application/json

   {
     "eventId": 5,
     "teamId": 3,
     "studentName": "Kiss Bálint",
     "score": 9.85
   }
   ```

   **Válasz:**

   ```text
   HTTP/1.1 201 Created
   Content-Type: application/json; charset=utf-8
   Location: http://localhost:5110/api/results/18     ← nálad más port lesz

   {
     "id": 18,
     "event": "Súlylökés",
     "studentName": "Kiss Bálint",
     "className": "10.A",
     "score": 9.85,
     "unit": "m"
   }
   ```

**Pontozás:**

| Tétel | Pont |
|---|---|
| A projekt fut, és eléri az adatbázist | 2 |
| `GET /api/events`: név szerint, `resultCount`-tal, a 0 eredményű versenyszám is | 2 |
| A rangsor iránya a `HigherIsBetter` szerint, azonos eredménynél név szerint | 2 |
| A helyezések, holtversennyel | 2 |
| A rangsor üres listája és 404-e | 1 |
| `GET /api/teams/{id}/results`: a minta szerinti mezők, rendezve; 404 | 2 |
| `POST /api/results`: 201, `Location`, a törzs; `GET /api/results/{id}` | 2 |
| A `POST` hibái: 400 a mezők nevével (a nem létező hivatkozás is), 409 | 2 |
| **Összesen** | **15** |

**Önellenőrzés:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `GET /api/events` | 60 m síkfutás (5), 800 m futás (3), Kislabdahajítás (5), Súlylökés (0), Távolugrás (4), ebben a sorrendben |
| `GET /api/events/3/results` | Simon Levente 55.10 az első, Fodor Panna 36.20 az ötödik |
| `GET /api/events/5/results`, majd `/api/events/9/results` | `[]`, illetve `404` |
| `GET /api/teams/1/results` | négy sor: 60 m síkfutás (Balogh Dávid), Kislabdahajítás (Balogh Dávid, Fodor Panna), Távolugrás (Fodor Panna) |
| `GET /api/teams/9/results` | `404` |
| A minta `POST`-ja, utána `GET /api/events/5/results` | `201`, `"id": 18`; a rangsorban Kiss Bálint az 1. helyen |
| Balogh Dávid újra a 60 m síkfutásra | `409` |
| `"eventId": 9`, `"teamId": 7` | `400`, `EventId` és `TeamId` |
| `"studentName": ""`, `"score": 0` | `400`, `StudentName` és `Score` |

**Megoldás:** [`samples/CH11/SportsDayApi`](samples/CH11/SportsDayApi). A 60 perc letelte után nyisd meg: a megjegyzések a pontozás tételei szerint mutatják, mi mire való.

---

## 11.7 További gyakorlás

1. **Újra, gyorsabban.** Oldd meg mindhárom feladatsort még egyszer, egy hét múlva, 45 percre.
2. **Bővítések.** „A”: `PUT /api/bikes/{id}/rent` (a kerékpár kikölcsönzése: 204; ha már ki van kölcsönözve, 409). „B”: `PUT /api/orders/{id}/delivered` (kiszállítva: 204). „C”: `GET /api/teams/standings` (osztályonként a pontok: versenyszámonként az 1. hely 3, a 2. hely 2, a 3. hely 1 pontot ér, holtversenyben mindkettő megkapja).
3. **Tesztek.** Írj integrációs teszteket valamelyik feladatsorhoz, a 9. fejezet mintájára: minden pontozási tételhez legalább egyet.
4. **Frontend.** Készíts webes klienst az egyik API-hoz (8. fejezet): listázás, szűrés és új elem felvétele űrlapon, a hibaüzenetek megjelenítésével.
5. **MySQL.** Írd át az egyik szkriptet MySQL-re, és oldd meg a feladatot a B függelék szerint.
6. **Korábbi vizsgák.** A tanárodtól kapott korábbi vizsgafeladatok backend-részét oldd meg ugyanígy: órával, a jegyzet nélkül.

> **Vizsgaszemmel.** A backend 15 pontja a helyszíni vizsgarész 65 pontjának közel negyede (KKK 8.4.5), és a 240 percen kell osztoznia a másik négy részfeladattal. A legtöbb pont nem a nehéz végponton múlik, hanem azon, hogy a projekt fut-e, és hogy a válaszok pontosan a leírás szerintiek-e (útvonal, mezőnevek, rendezés, státuszkódok). Ezért a recept első húsz percét gyakorold a legtöbbet, és minden végpontot azonnal próbálj ki. Ha egy végpont nem megy, lépj tovább, és a végén térj vissza rá.
