# ASP.NET Core Web API amb Entity Framework

Aquesta guia explica com publicar una **API REST** amb ASP.NET Core a sobre d'un model d'Entity Framework.

Tot el codi és del projecte d'exemple **[EFAmbDotNet](../EFAmbDotNet/WebApplication1)** (Professor, Curs, Mòdul), el mateix model que la resta de la teoria. Obre'l mentre llegeixes: cada apartat diu a quin fitxer mirar.

## Índex

1. [Què és una API REST](#1-què-és-una-api-rest)
2. [Crear el projecte](#2-crear-el-projecte)
3. [Estructura del projecte](#3-estructura-del-projecte)
4. [Program.cs: serveis i pipeline](#4-programcs-serveis-i-pipeline)
5. [El DbContext a l'API](#5-el-dbcontext-a-lapi)
6. [La capa de serveis](#6-la-capa-de-serveis)
7. [Controladors i rutes](#7-controladors-i-rutes)
8. [Què retorna un endpoint: codis HTTP](#8-què-retorna-un-endpoint-codis-http)
9. [Entitat o DTO?](#9-entitat-o-dto)
10. [Lazy loading i JSON](#10-lazy-loading-i-json)
11. [Validació](#11-validació)
12. [Errors: excepcions i ProblemDetails](#12-errors-excepcions-i-problemdetails)
13. [Qui fa la petició: capçalera pròpia](#13-qui-fa-la-petició-capçalera-pròpia)
14. [CORS](#14-cors)
15. [Provar l'API: Swagger i fitxers .http](#15-provar-lapi-swagger-i-fitxers-http)
16. [I async/await?](#16-i-asyncawait)
17. [Problemes freqüents](#17-problemes-freqüents)

---

## 1. Què és una API REST

Una **API** és un programa que no té pantalles: rep peticions HTTP i respon amb dades (JSON). Qui la fa servir és un altre programa, normalment un frontend (React) que pinta les dades.

**REST** és una manera d'organitzar-la. Les idees bàsiques:

**Recursos.** Cada cosa que es pot consultar té una URL, amb el nom en **plural**:

| URL | Què és |
|---|---|
| `/api/cursos` | Tots els cursos |
| `/api/cursos/3` | El curs 3 |
| `/api/cursos/3/moduls` | Els mòduls del curs 3 |

**Verbs.** L'acció la diu el mètode HTTP, no la URL. No es fa `/api/esborrarCurs/3`, es fa `DELETE /api/cursos/3`.

| Verb | Què fa | Exemple | Idempotent |
|---|---|---|---|
| `GET` | Consulta. Mai canvia res | `GET /api/cursos/3` | Sí |
| `POST` | Crea un recurs nou | `POST /api/cursos` | **No** |
| `PUT` | Substitueix un recurs sencer | `PUT /api/cursos/3` | Sí |
| `PATCH` | Canvia una part d'un recurs | `PATCH /api/cursos/3/toggle-actiu` | Depèn |
| `DELETE` | Esborra | `DELETE /api/cursos/3` | Sí |

**Idempotent** vol dir que fer la mateixa petició dues vegades deixa les dades igual que fer-la una. Dos `PUT` iguals deixen el curs igual; dos `POST` iguals creen dos cursos.

**Paràmetres.** Hi ha tres llocs on el client pot posar dades:

| On | Per a què | Exemple |
|---|---|---|
| Ruta | Identificar el recurs | `/api/cursos/`**`3`** |
| Query (`?`) | Filtres, ordre, paginació (opcionals) | `/api/cursos`**`?cicle=DAM&pagina=2`** |
| Body (JSON) | Les dades d'un recurs nou o modificat | `{ "any": 2026, "cicle": "DAM" }` |
| Capçalera | Informació sobre la petició (qui la fa...) | **`X-Professor-Id: 1`** |

**Codis de resposta.** El número diu com ha anat; el body porta les dades o l'explicació de l'error.

| Codi | Nom | Quan |
|---|---|---|
| 200 | OK | Consulta o canvi correcte, amb dades |
| 201 | Created | S'ha creat un recurs (POST). Porta la capçalera `Location` amb la seva URL |
| 204 | No Content | Ha anat bé i no hi ha res a retornar (PUT, DELETE) |
| 400 | Bad Request | Les dades enviades no són vàlides |
| 401 | Unauthorized | No sabem qui ets (falta la identificació) |
| 403 | Forbidden | Sabem qui ets, però no tens permís |
| 404 | Not Found | El recurs no existeix |
| 409 | Conflict | L'estat actual ho impedeix (duplicat, té dependències...) |
| 500 | Internal Server Error | Error del servidor (un bug) |

> Els 4xx són culpa del client; els 5xx, del servidor. Una API ben feta **mai** retorna un 500 per unes dades incorrectes.

---

## 2. Crear el projecte

### 2.1 Des de la terminal (funciona igual a tot arreu)

```bash
dotnet new webapi -n EscolaApi --use-controllers
cd EscolaApi
dotnet remove package Microsoft.AspNetCore.OpenApi
dotnet add package Swashbuckle.AspNetCore
dotnet add package Microsoft.EntityFrameworkCore --version 10.0.15
dotnet add package Microsoft.EntityFrameworkCore.Sqlite --version 10.0.15
dotnet add package Microsoft.EntityFrameworkCore.Proxies --version 10.0.15
```

- `--use-controllers`: sense aquesta opció la plantilla fa servir *minimal APIs* (endpoints dins del `Program.cs`). Nosaltres fem servir controladors.
- **`dotnet remove package Microsoft.AspNetCore.OpenApi`**: la plantilla de .NET 10 porta aquest paquet, que **no és compatible** amb Swashbuckle (la restauració falla amb un conflicte de `Microsoft.OpenApi`). Esborra també les línies `AddOpenApi()` i `MapOpenApi()` del `Program.cs`.
- Esborra `WeatherForecast.cs` i `Controllers/WeatherForecastController.cs`: són l'exemple de la plantilla.
- Tots els paquets d'EF Core, **amb la mateixa versió**.

> **Visual Studio 2022** no crea projectes .NET 10 (vegeu la [guia de Visual Studio](../EFCore-VisualStudio/README.md)). Tria la plantilla **ASP.NET Core Web API**, .NET 8, marca *Use controllers* i fes servir els paquets d'EF a la versió **8.0.22**. A .NET 8 la plantilla ja porta Swashbuckle i no cal treure res.

### 2.2 El port

El port es fixa a `Properties/launchSettings.json`, al perfil `http`:

```json
"http": {
  "commandName": "Project",
  "launchBrowser": true,
  "launchUrl": "swagger",
  "applicationUrl": "http://localhost:5080",
  "environmentVariables": { "ASPNETCORE_ENVIRONMENT": "Development" }
}
```

Si no el fixes, cada projecte nou en tria un a l'atzar i el frontend no sap on trobar l'API. Treballem amb **HTTP**, sense certificat: per això el `Program.cs` no té `UseHttpsRedirection()`.

### 2.3 Nullable

L'exemple té `<Nullable>enable</Nullable>` al `.csproj`. Amb nullable activat:

- `string nom` → columna `NOT NULL` a la BD, i ASP.NET considera el camp **obligatori** en un DTO d'entrada.
- `string? comentari` → columna que admet `NULL`, camp opcional.
- Per evitar l'avís de «propietat no inicialitzada» a les entitats: `public string nom { get; set; } = null!;`

Les guies d'EF ([Visual Studio](../EFCore-VisualStudio/README.md), [Rider](../EFCore-Rider/README.md)) el desactiven perquè el model de la teoria es comporti com diu el README. Les dues opcions funcionen; el que no pots fer és escriure `string?` amb nullable desactivat i esperar que canviï res (només dona un avís).

---

## 3. Estructura del projecte

```
WebApplication1/
├── Entitats/         Curs, Modul, Professor          ← el model d'EF
├── Excepcions/       NoTrobatException, ...          ← errors del domini
├── Serveis/          CursService, ModulService, ...  ← tota la lògica
├── Dtos/             Dtos.cs, Mapejador.cs           ← el que entra i surt per l'API
├── Controllers/      CursosController, ...           ← reben la petició i responen
├── ProvaContext.cs                                   ← DbContext + seed
<<<<<<< HEAD
├── GestorExcepcions.cs                               ← excepció → codi HTTP
=======
>>>>>>> 58e8ca70207ad3f111b4f2824fb20becc6ab5986
├── Program.cs                                        ← configuració
└── WebApplication1.http                              ← proves
```

Cada petició travessa les capes en aquest ordre:

```
Client ──HTTP──▶ Controlador ──▶ Servei ──▶ DbContext ──▶ BD
  ▲                  │              │
  │                  │              └── si alguna cosa va malament, llança una excepció
  │                  │                   (el controlador la captura)
  └── JSON (model, DTO o ProblemDetails) ◀──┘
```

| Capa | Sap d'HTTP? | Sap d'EF? | Fa |
|---|---|---|---|
| Controlador | Sí | **No** | Llegeix la petició, crida el servei, tria el codi de resposta |
| Servei | **No** | Sí | Les regles de negoci i les consultes |
| Entitats | No | Sí | El model |

En un projecte més gran, entitats, context i serveis van en un projecte (biblioteca de classes) a part i l'API el referencia (`dotnet add reference`). Així un programa de consola pot fer servir els mateixos serveis.

---

## 4. Program.cs: serveis i pipeline

Obre [Program.cs](../EFAmbDotNet/WebApplication1/Program.cs). Té tres parts.

### 4.1 Serveis: la injecció de dependències

```csharp
builder.Services.AddDbContext<ProvaContext>();
builder.Services.AddScoped<CursService>();
builder.Services.AddScoped<ModulService>();
builder.Services.AddScoped<ProfessorService>();
```

Aquí li diem a ASP.NET quines classes sap crear. Quan arriba una petició a `CursosController`, ASP.NET mira el seu constructor:

```csharp
public class CursosController(CursService cursos, ProfessorService professors)
```

…veu que necessita un `CursService`, mira el constructor de `CursService`, veu que necessita un `ProvaContext`, el crea, crea el servei i crea el controlador. Això és la **injecció de dependències**: ningú fa `new`, cada classe demana el que necessita al constructor.

**Quant dura cada objecte:**

| Mètode | Es crea... | Per a |
|---|---|---|
| `AddScoped` | Un per **petició** | DbContext i serveis que el fan servir |
| `AddTransient` | Cada vegada que algú el demana | Classes sense estat |
| `AddSingleton` | Un per a **tota** l'aplicació | Configuració, memòria cau |

`AddDbContext` ja el registra com a *scoped*: totes les classes d'una mateixa petició comparteixen el mateix context (i el mateix `SaveChanges`). Un servei que rep el context ha de ser *scoped* també.

> ❌ Mai `AddSingleton` per a un servei que rep el DbContext: tots els usuaris compartirien el mateix context i el seu tracking.

### 4.2 Controladors i JSON

```csharp
builder.Services.AddControllers(o =>
        o.ModelMetadataDetailsProviders.Add(new SystemTextJsonValidationMetadataProvider()))
    .AddJsonOptions(o =>
<<<<<<< HEAD
    {
        o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        o.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });
=======
        o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
>>>>>>> 58e8ca70207ad3f111b4f2824fb20becc6ab5986
```

- Les propietats surten en **camelCase** per defecte (`CursID` → `cursID`, `NumModuls` → `numModuls`). No canviïs `PropertyNamingPolicy`.
- `JsonStringEnumConverter`: els enums surten com a text (`"DAM"`) i s'accepten com a text. Sense ell, surt `0`.
- `SystemTextJsonValidationMetadataProvider`: els errors de validació diuen `"any"` en lloc d'`"Any"` (apartat 11).
<<<<<<< HEAD
- `ReferenceHandler.IgnoreCycles`: talla els cicles del lazy loading (Curs → Professor → Curs...) en lloc de fallar. Té un preu: vegeu l'apartat 10.
=======
>>>>>>> 58e8ca70207ad3f111b4f2824fb20becc6ab5986

### 4.3 La base de dades

```csharp
using (var scope = app.Services.CreateScope())
{
    var ctx = scope.ServiceProvider.GetRequiredService<ProvaContext>();
    // ctx.Database.EnsureDeleted();
    ctx.Database.EnsureCreated();
}
```

En arrencar, es crea la BD amb les taules i el seed (`HasData`) si encara no existeix. El context és *scoped* i aquí encara no hi ha cap petició: per això cal crear un *scope* a mà.

> ⚠️ `EnsureCreated()` **no actualitza** una BD que ja existeix. Si canvies el model (un camp nou, una taula nova, el seed), descomenta `EnsureDeleted()`, executa una vegada i torna-la a comentar. Si no, l'API treballarà amb les taules antigues i fallarà amb errors com *«no such column»*.

### 4.4 El pipeline

```csharp
app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("frontend");
app.MapControllers();
app.Run();
```

Cada `Use...` és una peça per on passa la petició, **en ordre**. `UseCors` ha d'anar abans de `MapControllers`.

---

## 5. El DbContext a l'API

Obre [ProvaContext.cs](../EFAmbDotNet/WebApplication1/ProvaContext.cs). Respecte a la teoria d'EF hi ha dues diferències.

**Dos constructors:**

```csharp
public ProvaContext() { }                                                       // new ProvaContext()
public ProvaContext(DbContextOptions<ProvaContext> options) : base(options) { } // ASP.NET
```

ASP.NET crea el context amb el segon. El primer el fa servir un programa de consola que comparteixi el model.

**`OnConfiguring` amb `IsConfigured`:**

```csharp
protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
{
    if (optionsBuilder.IsConfigured) return;

    optionsBuilder
        .UseSqlite($"Data Source={RutaSqlite}")
        .UseLazyLoadingProxies();
}
```

Com que el `Program.cs` fa `AddDbContext<ProvaContext>()` sense opcions, la configuració sempre surt d'aquí: l'API, la consola i qualsevol eina fan servir la mateixa BD.

**La ruta de SQLite:** amb `Data Source=escola.db`, el fitxer es crea al directori des d'on s'executa (`bin/Debug/...` des de l'IDE, la carpeta del projecte des del terminal) i pots acabar amb dues BD diferents. Per això l'exemple fa servir una ruta absoluta a la carpeta d'usuari:

```csharp
public static string RutaSqlite => Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
    "escola-api.db");
```

---

## 6. La capa de serveis

Obre [CursService.cs](../EFAmbDotNet/WebApplication1/Serveis/CursService.cs).

A la teoria d'EF ([README, apartat 13](../EFCore/README.md#13-capes-de-servei)) el servei fa `new ProvaContext()`. A l'API, el context **arriba pel constructor**:

```csharp
public class CursService(ProvaContext ctx)
{
    public Curs Detall(int idCurs) =>
        ctx.Curs.Find(idCurs)
        ?? throw new NoTrobatException($"No existeix el curs {idCurs}");
}
```

Normes dels serveis:

1. **Treballen amb entitats**, mai amb DTOs. No saben que hi ha una API.
2. **No saben res d'HTTP**: no retornen `NotFound()` ni codis. Si alguna cosa va malament, **llancen una excepció pròpia** i el controlador decideix quin codi HTTP li toca.
3. **Mai retornen `null` per amagar un error**. `Detall(999)` no retorna `null`: llança `NoTrobatException`.
4. **Els filtres i la paginació es fan a la BD**: `IQueryable` + `Where` + `Skip`/`Take` abans del `ToList()`.

### 6.1 Excepcions pròpies

[Excepcions.cs](../EFAmbDotNet/WebApplication1/Excepcions/Excepcions.cs):

```csharp
public abstract class EscolaException(string missatge) : Exception(missatge);

public class NoTrobatException(string missatge) : EscolaException(missatge);   // → 404
public class ConflicteException(string missatge) : EscolaException(missatge);  // → 409
```

Si en necessites més, en crees una per a cada situació: `ProhibitException` (403), `DadesInvalidesException` (400)...

El missatge és el que veurà l'usuari final: escriu-lo per a ell (*«No es pot esborrar el curs 1: té 7 mòduls»*), no per al programador.

### 6.2 Paginació

```csharp
public (List<Curs> Elements, int Total, int Pagina, int Mida) Llistat(
    CicleFormatiu? cicle, bool? actiu, int? any, int pagina, int mida)
{
    if (pagina < 1) pagina = 1;
    if (mida < 1) mida = 20;
    if (mida > 50) mida = 50;          // ningú pot demanar un milió de files

    var query = ctx.Curs.AsQueryable();
    if (cicle.HasValue) query = query.Where(c => c.Cicle == cicle.Value);
    if (actiu.HasValue) query = query.Where(c => c.Actiu == actiu.Value);

    int total = query.Count();                    // el total, abans de paginar
    var elements = query
        .OrderBy(c => c.CursID)                    // sense ordre, les pàgines no són estables
        .Skip((pagina - 1) * mida)
        .Take(mida)
        .ToList();

    return (elements, total, pagina, mida);
}
```

El frontend necessita el **total** per saber quantes pàgines hi ha.

---

## 7. Controladors i rutes

Obre [CursosController.cs](../EFAmbDotNet/WebApplication1/Controllers/CursosController.cs).

```csharp
[Route("api/[controller]")]
[ApiController]
public class CursosController(CursService cursos, ProfessorService professors) : ControllerBase
{
    [HttpGet("{id}")]
    public ActionResult<CursDetallDTO> Detall(int id)
    {
        try
        {
            return Mapejador.ADetall(cursos.Detall(id));
        }
        catch (NoTrobatException e) { return Problem(e.Message, statusCode: 404); }
    }
}
```

- **`[ApiController]`**: activa la validació automàtica (400) i que els paràmetres complexos es llegeixin del body.
- **`ControllerBase`**: la classe base dels controladors d'API (`Controller`, sense *Base*, és per a webs amb vistes).
- **`[Route("api/[controller]")]`**: `[controller]` és el nom de la classe sense `Controller`. `CursosController` → `/api/cursos`. Per això les classes es diuen en plural.
- **`[HttpGet("{id}")]`**: el verb i la part de la ruta que s'afegeix. `{id}` es passa al paràmetre que es diu igual.

> El controlador **no toca el context**. Rep, crida el servei, converteix a DTO si cal i retorna. Si un mètode del controlador té un `Where`, és que la lògica és al lloc equivocat.

### 7.1 D'on surt cada paràmetre

ASP.NET ho decideix sol, però es pot dir explícitament:

```csharp
[HttpGet]
public ActionResult<Pagina<Curs>> Llistat(
    [FromQuery] CicleFormatiu? cicle,   // ?cicle=DAM
    [FromQuery] bool? actiu,            // ?actiu=true
    [FromQuery] int pagina = 1,         // si no s'envia, 1
    [FromQuery] int mida = 20)
```

| Atribut | Llegeix de | Per defecte per a |
|---|---|---|
| `[FromRoute]` | La ruta (`{id}`) | Paràmetres que surten a la ruta |
| `[FromQuery]` | `?nom=valor` | Tipus simples que no són a la ruta |
| `[FromBody]` | El JSON del body | Classes (DTOs) |
| `[FromHeader(Name = "X-Professor-Id")]` | Una capçalera | — (cal posar-lo sempre) |

**Paràmetres opcionals:** tipus *nullable* (`bool?`, `int?`, `CicleFormatiu?`) → si no s'envien, `null`. Amb valor per defecte (`int pagina = 1`) → si no s'envia, aquest valor.

**Enums a la query:** `?cicle=DAM` es converteix sol a `CicleFormatiu.DAM`. Si el valor no existeix (`?cicle=SMX`), ASP.NET respon un **400** abans d'executar el mètode. No cal `Enum.Parse` ni comprovar-ho a mà.

### 7.2 Rutes niades i accions

```csharp
[HttpGet("{id}/moduls")]          // GET    /api/cursos/1/moduls
[HttpPatch("{id}/toggle-actiu")]  // PATCH  /api/cursos/1/toggle-actiu
[HttpDelete("{id}")]              // DELETE /api/cursos/1
```

> ❌ No facis un endpoint per a cada combinació de filtres (`/cursos/search`, `/cursos/filter`, `/cursos/paginated`). Un sol `GET /cursos` amb tots els filtres opcionals a la query.

---

## 8. Què retorna un endpoint: codis HTTP

```csharp
public ActionResult<CursDetallDTO> Detall(int id)
```

**`ActionResult<T>`** vol dir «retorno un `T` (200) o qualsevol altra resposta». Per què no retornar `CursDetallDTO` directament? Perquè llavors només pots retornar un 200. Amb `ActionResult<T>` pots retornar el `T` o `Problem()`, `CreatedAtAction()`... i Swagger sap quin tipus documentar.

| Retornes | Codi | Quan |
|---|---|---|
| `return objecte;` | 200 | Consulta o canvi amb resultat |
| `return CreatedAtAction(nameof(Detall), new { id = ... }, objecte);` | 201 | Has creat un recurs |
| `return NoContent();` | 204 | PUT o DELETE correcte |
| `return Problem("missatge", statusCode: 404);` | 4xx | Error (apartat 12) |

Els mètodes que no retornen dades fan servir **`IActionResult`** (sense `<T>`):

```csharp
[HttpDelete("{id}")]
public IActionResult Esborrar(int id, [FromHeader(Name = "X-Professor-Id")] int? idProfessor)
{
    if (!Identificat(idProfessor))
        return Problem("Cal la capçalera X-Professor-Id amb un professor existent", statusCode: 401);
    try
    {
        cursos.Esborrar(id);
        return NoContent();
    }
    catch (NoTrobatException e) { return Problem(e.Message, statusCode: 404); }
    catch (ConflicteException e) { return Problem(e.Message, statusCode: 409); }
}
```

### 8.1 El 201 i la capçalera Location

```csharp
[HttpPost]
public ActionResult<CursDetallDTO> Crear(CursCreateDTO dto, [FromHeader(Name = "X-Professor-Id")] int? idProfessor)
{
    // ... comprovació de la capçalera i try/catch com a dalt
    var nou = cursos.Crear(Mapejador.ACurs(dto));
    return CreatedAtAction(nameof(Detall), new { id = nou.CursID }, Mapejador.ADetall(nou));
}
```

`CreatedAtAction` construeix la resposta:

```
HTTP/1.1 201 Created
Location: http://localhost:5080/api/cursos/4

{"cursID":4,"any":2026,"cicle":"ASIX","actiu":true,"professor":{"professorID":3,"nomComplet":"Laia Soler"},...}
```

- `nameof(Detall)`: l'acció que respon a la URL del recurs nou (el `GET /api/cursos/{id}`).
- `new { id = ... }`: els valors de la ruta.
- L'últim paràmetre: el body. És un DTO perquè és **un sol objecte** (apartat 10).

---

## 9. Entitat o DTO?

Un **DTO** (*Data Transfer Object*) és una classe que només serveix per viatjar per l'API: no és una taula, no té navegacions, només té els camps que el client ha de veure o enviar.

**No cal fer un DTO per a tot.** La regla:

> Retorna l'**entitat** quan el JSON que vols són exactament les columnes de la taula **i l'endpoint retorna una llista**. En la resta de casos, un **DTO**.

Per què «només en llistes» ho explica l'apartat 10. Els motius per fer un DTO:

| Motiu | A l'exemple |
|---|---|
| 1. **Entrada**: el client no ha d'enviar l'id ni les navegacions | `CursCreateDTO` |
| 2. Cal **combinar** dades de diverses taules | `CursDetallDTO` porta el nom del professor |
| 3. Hi ha camps **calculats** | `CursDetallDTO.NumModuls`, `TotalHores` |
| 4. L'entitat donaria **massa** o **massa poc** | `ModulResumDTO`: el mòdul sense l'arbre de prerequisits |
| 5. Hi ha camps que **no poden sortir** | Un email, una contrasenya |
| 6. Es retorna **un sol** objecte | `CursDetallDTO`, `ModulArbreDTO` |
| 7. Un **embolcall** | `Pagina<T>` |

Els endpoints de l'exemple:

| Endpoint | Retorna | Per què |
|---|---|---|
| `GET /api/professors` | `List<Professor>` | Llista amb les columnes de la taula |
| `GET /api/cursos` | `Pagina<Curs>` | Llista d'entitats dins d'un embolcall |
| `GET /api/cursos/{id}/moduls` | `List<Modul>` | Llista d'entitats (cada una amb el seu arbre de prerequisits) |
| `GET /api/cursos/{id}` | `CursDetallDTO` | Un sol objecte; combina professor i mòduls i calcula totals |
| `POST /api/cursos` | rep `CursCreateDTO`, retorna `CursDetallDTO` | Entrada amb DTO; sortida: un sol objecte |
| `PATCH /api/cursos/{id}/toggle-actiu` | `CursDetallDTO` | Un sol objecte |
| `GET /api/moduls/{codi}` | `ModulArbreDTO` | Un sol objecte: DTO recursiu amb l'arbre de prerequisits |
| `GET /api/moduls/{codi}/prerequisits` | `List<ModulResumDTO>` | Llista plana: l'entitat portaria l'arbre de cada element |

### 9.1 Entitats que surten per l'API: `[JsonIgnore]`

Si retornes una entitat, el serialitzador llegeix **totes** les seves propietats públiques, també les navegacions. Amb lazy loading, cada navegació que llegeix fa una consulta: el curs carrega el professor, el professor torna a apuntar al curs... cicle infinit.

Per això, a les entitats que surten per l'API, **cada navegació porta `[JsonIgnore]`** tret que la vulguis al JSON:

```csharp
public class Curs
{
    public int CursID { get; set; }
    public bool Actiu { get; set; }
    public int Any { get; set; }
    public CicleFormatiu Cicle { get; set; }
    public int? ProfessorID { get; set; }

    [JsonIgnore] public virtual Professor? Professor { get; set; }
    [JsonIgnore] public virtual ICollection<Modul> Moduls { get; set; } = new HashSet<Modul>();
}
```

Un cas on **sí** volem la navegació, a [Modul.cs](../EFAmbDotNet/WebApplication1/Entitats/Modul.cs):

```csharp
public virtual ICollection<Modul> Prerequisits { get; set; }        // surt al JSON: l'arbre

[JsonIgnore]
public virtual ICollection<Modul> EsPrerequisitDe { get; set; }     // la inversa, no
```

Així surt el mòdul 9 dins de la llista de `GET /api/cursos/1/moduls` (resumit):

```json
{
  "codi": 9, "nom": "Programació de serveis i processos", "horesSetmana": 4, "cursID": 1,
  "prerequisits": [
    { "codi": 6, "nom": "Accés a dades", "horesSetmana": 6, "cursID": 1,
      "prerequisits": [
        { "codi": 2, "nom": "Bases de dades", "horesSetmana": 6, "cursID": 1, "prerequisits": [] },
        { "codi": 3, "nom": "Programació", "horesSetmana": 8, "cursID": 1, "prerequisits": [] }
      ] }
  ]
}
```

Una relació recursiva només es pot serialitzar **en una direcció**. Si les dues direccions sortissin al JSON: 9 → 6 → 9 → 6... I amb [JsonIgnore] fix a l'entitat, el JSON és el mateix a tots els endpoints que la retornen: si un endpoint necessita una altra forma, això és un motiu per fer un DTO.

**Canviar el nom d'un camp al JSON.** Si el contracte de l'API diu que la clau s'ha de dir `id` però a l'entitat es diu `IdZona`, no cal fer un DTO: n'hi ha prou amb un atribut.

```csharp
public class Zona
{
    [Key]
    [JsonPropertyName("id")]          // al JSON surt "id", no "idZona"
    public int IdZona { get; set; }
    // ...
}
```

<<<<<<< HEAD
> ⚠️ `ReferenceHandler.IgnoreCycles` (apartat 4.2) talla els cicles, però no t'estalvia pensar en què surt al JSON: el lazy loading continua carregant les navegacions que no porten `[JsonIgnore]` i, quan l'API retorna una sola entitat, en surt tot el graf (apartat 10). Per això posem `[JsonIgnore]` a les navegacions i, si cal una altra forma, fem un DTO.
=======
> **I `ReferenceHandler.IgnoreCycles`?** També evita el bucle infinit, i és el que fa servir l'exemple senzill [SuperMarianoBrosAPI](../SuperMarianoBrosAPI): no cal cap `[JsonIgnore]`. El preu és que cada entitat surt amb tota la base de dades penjant (el lazy loading ho carrega tot) i amb `null` allà on el JSON tornaria enrere. Serveix per aprendre; quan el JSON ha de complir un contracte amb el frontend, `[JsonIgnore]` i DTOs.
>>>>>>> 58e8ca70207ad3f111b4f2824fb20becc6ab5986

### 9.2 Els DTOs

[Dtos.cs](../EFAmbDotNet/WebApplication1/Dtos/Dtos.cs):

```csharp
// Sortida: record. Curt i no es modifica.
public record CursDetallDTO(
    int CursID, int Any, CicleFormatiu Cicle, bool Actiu,
    ProfessorResumDTO? Professor, int NumModuls, int TotalHores,
    List<ModulResumDTO> Moduls);

public record ModulResumDTO(int Codi, string Nom, int HoresSetmana);

// Entrada: classe amb propietats (vegeu l'apartat 11)
public class CursCreateDTO
{
    [Range(2020, 2030)] public int Any { get; set; }
    [Required] public CicleFormatiu? Cicle { get; set; }
    public bool Actiu { get; set; } = true;
    public int? ProfessorID { get; set; }
}
```

**L'embolcall de paginació:**

```csharp
public record Pagina<T>(
    [property: JsonPropertyName("pagina")] int NumPagina,
    int Mida, int Total, List<T> Elements);
```

```json
{ "pagina": 1, "mida": 20, "total": 3, "elements": [ ... ] }
```

Una propietat no es pot dir igual que el seu tipus (`Pagina` dins de `Pagina<T>` dona l'error CS0542): li posem un altre nom i amb `JsonPropertyName` diem com ha de sortir al JSON.

**Camps que només surten de vegades:**

```csharp
public record LlocDTO(int Id, string Nom,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    double? DistanciaMetres = null);   // si és null, no surt al JSON
```

### 9.3 El mapatge

El pas d'entitat a DTO es fa a mà en un sol lloc, [Mapejador.cs](../EFAmbDotNet/WebApplication1/Dtos/Mapejador.cs):

```csharp
public static class Mapejador
{
    public static CursDetallDTO ADetall(Curs curs) => new(
        curs.CursID, curs.Any, curs.Cicle, curs.Actiu,
        curs.Professor is null ? null : AResum(curs.Professor),   // lazy loading
        curs.Moduls.Count,                                        // lazy loading
        curs.Moduls.Sum(m => m.horesSetmana),
        curs.Moduls.OrderBy(m => m.Codi).Select(AResum).ToList());

    // RECURSIU: per a cada prerequisit es crida a si mateix
    public static ModulArbreDTO AArbre(Modul m) =>
        new(m.Codi, m.nom, m.horesSetmana, m.Prerequisits.Select(AArbre).ToList());

    public static Curs ACurs(CursCreateDTO dto) => new()
    {
        Any = dto.Any, Cicle = dto.Cicle!.Value, Actiu = dto.Actiu, ProfessorID = dto.ProfessorID
    };
}
```

Gràcies al lazy loading, el mapejador pot llegir `curs.Professor` i `curs.Moduls` sense cap `Include`: cada navegació es carrega quan s'hi accedeix. Funciona perquè el context encara és viu (és *scoped*: dura tota la petició).

`AArbre` és el mapatge d'un arbre: com que `ModulArbreDTO` conté una llista de `ModulArbreDTO`, la funció es crida a si mateixa per a cada prerequisit, i el lazy loading els va carregant nivell a nivell.

---

## 10. Lazy loading i JSON

Amb `UseLazyLoadingProxies()`, quan llegeixes un curs de la BD EF no et dona un `Curs`: et dona un **`CursProxy`**, una subclasse que crea ell mateix i que sobreescriu les propietats `virtual` per fer la consulta quan s'hi accedeix. Per això les navegacions **han de ser `virtual`**.

Això té una conseqüència quan l'API retorna **una sola entitat** (`ActionResult<Curs>`). El serialitzador mira el tipus real de l'objecte, que és `CursProxy`, i:

- **no veu els `[JsonIgnore]`**, perquè el proxy sobreescriu les propietats sense ells → surten totes les navegacions, i el lazy loading les carrega (el professor, els mòduls, els seus prerequisits...);
- hi afegeix una propietat `"lazyLoader": {}`, que és interna d'EF.

```json
{"professor":{...},"moduls":[{...},{...}],"lazyLoader":{},"cursID":1,"actiu":true, ...}   ⚠️
```

<<<<<<< HEAD
Amb les llistes (`List<Curs>`) no passa, perquè el serialitzador fa servir el tipus declarat i sí que respecta els `[JsonIgnore]`.

El que evita que això peti és `ReferenceHandler.IgnoreCycles` (apartat 4.2): quan el serialitzador troba un objecte que ja ha començat a serialitzar (Curs → Professor → Curs), omet la referència en lloc de llançar *«A possible object cycle was detected»*.

**Limitacions d'`IgnoreCycles`:**

- No evita que una entitat sola surti amb **més dades de les que vols** (navegacions i `"lazyLoader": {}`).
- Fa lazy loading de tot el graf per serialitzar-lo: moltes consultes SQL.
- Si necessites controlar exactament què surt, retorna un **DTO** (apartat 9).
=======
Amb les **llistes** (`List<Curs>`, `Pagina<Curs>`) no passa: el serialitzador fa servir el tipus declarat dels elements (`Curs`) i sí que respecta els `[JsonIgnore]`. D'aquí surt la regla de l'apartat 9:

> **Entitats, només en llistes. Un sol objecte → DTO.**

Per això `GET /api/cursos/{id}`, el `POST`, el `PATCH` i `GET /api/moduls/{codi}` retornen DTOs.
>>>>>>> 58e8ca70207ad3f111b4f2824fb20becc6ab5986

### 10.1 Entitats noves i lazy loading

Una entitat creada amb `new Curs { ... }` **no és un proxy**: les seves navegacions no es carreguen soles, ni després del `SaveChanges`. Si després de crear-la n'has de llegir les navegacions (per exemple, per passar-la a un DTO que porta el nom del professor), crea-la amb el context. És el que fa `CursService.Crear`:

```csharp
var nou = ctx.Curs.CreateProxy();   // en lloc de new Curs()
nou.Any = dades.Any;
// ...
ctx.Curs.Add(nou);
ctx.SaveChanges();
return nou;                         // nou.Professor es carregarà quan s'hi accedeixi
```

`CreateProxy()` necessita `using Microsoft.EntityFrameworkCore;`.

### 10.2 El preu del lazy loading

Cada navegació que es llegeix és una consulta. A `GET /api/cursos/1/moduls`, per cada mòdul es fa una consulta per als seus prerequisits, i per cada prerequisit una altra... És el problema **N+1** (vegeu la [guia de càrrega](../EFCore/efcore_loading_guide.md)). Amb les dades d'una pràctica no es nota. Activa el log per veure-ho:

```csharp
optionsBuilder.UseSqlite(...).UseLazyLoadingProxies().LogTo(Console.WriteLine, LogLevel.Information);
```

> El que **sí** s'ha de fer a la BD són els **filtres**, els **comptatges** i la **paginació** (`Where`, `Count`, `Skip`, `Take` sobre l'`IQueryable`). Portar tota una taula a memòria i filtrar-la amb LINQ després del `ToList()` és un error, amb lazy loading o sense.

---

## 11. Validació

Les Data Annotations no són només per a EF: als DTOs d'entrada, ASP.NET les comprova **abans** d'executar el mètode del controlador.

```csharp
public class CursCreateDTO
{
    [Range(2020, 2030, ErrorMessage = "L'any ha d'estar entre 2020 i 2030")]
    public int Any { get; set; }

    [Required(ErrorMessage = "El cicle és obligatori")]
    public CicleFormatiu? Cicle { get; set; }
}
```

Si alguna falla, gràcies a `[ApiController]`, el mètode **ni s'executa** i el client rep un 400 amb el camp `errors`:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "any": ["L'any ha d'estar entre 2020 i 2030"],
    "cicle": ["El cicle és obligatori"]
  }
}
```

Coses a saber:

- **`[Required]` en un tipus valor** (`int`, `bool`, un enum) no serveix de res: si el client no l'envia, val `0` i ja té valor. Fes-lo nullable (`CicleFormatiu?`) perquè `[Required]` detecti que falta.
- **Els noms dels errors en camelCase** (`"any"`, no `"Any"`) necessiten **dues coses**: `SystemTextJsonValidationMetadataProvider` al `Program.cs` i que el DTO d'entrada sigui una **classe amb propietats**. Amb un `record` posicional (`record CursCreateDTO(int Any, ...)`) els atributs van al paràmetre del constructor i l'error surt com a `"Any"`.
- Les anotacions més habituals: `[Required]`, `[Range(min, max)]`, `[MaxLength(n)]`, `[StringLength(max, MinimumLength = min)]`, `[EmailAddress]`.

### 11.1 Validacions entre camps

Quan una regla depèn de dos camps («si no és gratuït, el preu és obligatori»), el DTO implementa `IValidatableObject`:

```csharp
public class LlocCreateDTO : IValidatableObject
{
    public bool EsGratuit { get; set; } = true;
    [Range(0, 99.99)] public decimal? Preu { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (!EsGratuit && Preu is null)
            yield return new ValidationResult(
                "El preu és obligatori si no és gratuït", [nameof(Preu)]);
    }
}
```

Surt al mateix camp `errors` que la resta.

### 11.2 I al servei?

Les validacions del DTO comproven el **format** (rangs, longituds, obligatoris). Les regles que necessiten la BD (el professor existeix, ja té un curs, el curs té mòduls) van al **servei**, amb excepcions. El servei no pot confiar que el DTO s'ha validat: un programa de consola el pot cridar directament.

---

## 12. Errors: excepcions i ProblemDetails

**ProblemDetails** és el format estàndard dels errors d'una API (`application/problem+json`):

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
  "title": "Not Found",
  "status": 404,
  "detail": "No existeix el curs 999"
}
```

El frontend sempre sap on trobar el missatge per a l'usuari: `detail`.

### 12.1 Cada funció gestiona els seus errors

Els controladors hereten de `ControllerBase` el mètode **`Problem()`**, que escriu la resposta en aquest format:

```csharp
return Problem("No existeix el curs 999", statusCode: 404);
```

Els serveis llancen excepcions pròpies (apartat 6.1). Cada funció del controlador les captura i tria el codi HTTP:

```csharp
[HttpPut("{id}")]
public IActionResult Actualitzar(int id, CursCreateDTO dto,
    [FromHeader(Name = "X-Professor-Id")] int? idProfessor)
{
    if (!Identificat(idProfessor))
        return Problem("Cal la capçalera X-Professor-Id amb un professor existent", statusCode: 401);

    try
    {
        cursos.Actualitzar(id, Mapejador.ACurs(dto));
        return NoContent();
    }
    catch (NoTrobatException e) { return Problem(e.Message, statusCode: 404); }
    catch (ConflicteException e) { return Problem(e.Message, statusCode: 409); }
}
```

- Cada `catch` diu **quina excepció** és **quin codi**. Llegint la funció, saps tots els errors que pot donar.
- Només es capturen les excepcions pròpies. Si salta qualsevol altra cosa (un bug), ASP.NET respon un **500**.
- Els errors de validació del DTO (apartat 11) ja surten en format ProblemDetails, amb el camp `errors`, sense escriure res.

> **Alternativa:** en una API gran, repetir els mateixos `catch` a cada funció cansa. Es pot fer un sol `IExceptionHandler` que tradueixi totes les excepcions a codis HTTP i treure tots els `try/catch`. Aquí ho fem funció per funció perquè és més fàcil de seguir.

---

## 13. Qui fa la petició: capçalera pròpia

Sense login, el client diu qui és amb una capçalera inventada. A l'exemple, **`X-Professor-Id`**:

- Peticions que **escriuen** (POST, PUT, PATCH, DELETE): obligatòria. Si falta o el professor no existeix → **401**.
- **Consultes** (GET): no cal.

La capçalera es llegeix com un paràmetre més, amb `[FromHeader]`. És `int?` perquè pot no venir:

```csharp
[HttpDelete("{id}")]
public IActionResult Esborrar(int id,
    [FromHeader(Name = "X-Professor-Id")] int? idProfessor)
{
    if (!Identificat(idProfessor))
        return Problem("Cal la capçalera X-Professor-Id amb un professor existent", statusCode: 401);
    // ...
}

// Al mateix controlador: la capçalera és vàlida si hi és i el professor existeix
private bool Identificat(int? idProfessor) =>
    idProfessor != null && professors.Existeix(idProfessor.Value);
```

A una consulta que canvia una mica segons qui pregunta (per exemple, marcar «el meu vot»), es llegeix igual però **mai** dona error: si és `null` o no existeix, simplement no es marca res.

> Això **no és seguretat**: qualsevol pot enviar la capçalera amb l'id que vulgui. Serveix per treballar sense login. La seguretat de veritat (contrasenya, token JWT) substitueix aquesta comprovació.

---

## 14. CORS

El frontend (Vite) s'executa a `http://localhost:5173` i l'API a `http://localhost:5080`. Com que el port és diferent, per al navegador són **orígens diferents**, i per seguretat **bloqueja** les respostes d'un altre origen tret que el servidor digui que les permet. Això és **CORS** (*Cross-Origin Resource Sharing*).

```csharp
builder.Services.AddCors(o => o.AddPolicy("frontend", p => p
    .WithOrigins("http://localhost:5173")
    .AllowAnyHeader()
    .AllowAnyMethod()));
// ...
app.UseCors("frontend");
```

- **`WithOrigins`**: només aquest origen. Evita `AllowAnyOrigin()`: qualsevol web podria cridar l'API des del navegador de qui la visiti.
- **`AllowAnyHeader`**: necessari per a les capçaleres pròpies (`X-Professor-Id`) i per a `Content-Type: application/json`.
- **Petició prèvia (preflight)**: abans d'un POST amb JSON o de qualsevol petició amb una capçalera pròpia, el navegador envia un `OPTIONS` per preguntar si pot. `UseCors` hi respon.

> CORS només el fa complir **el navegador**. Swagger, Postman, el fitxer `.http` o `curl` no en fan cas: si des de Swagger funciona i des de React no, és CORS. L'error surt a la consola del navegador (F12).

---

## 15. Provar l'API: Swagger i fitxers .http

### 15.1 Swagger

```csharp
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// ...
app.UseSwagger();
app.UseSwaggerUI();
```

A `http://localhost:5080/swagger` hi ha tots els endpoints, amb els seus paràmetres i els DTOs. Cada un té el botó **Try it out** per provar-lo des del navegador. Swagger llegeix el codi: si un endpoint no hi surt o hi surt malament, és que el controlador no està ben definit.

### 15.2 Fitxers .http

Visual Studio, Rider i VS Code executen directament els fitxers `.http`: és una llista de peticions que es pot guardar al repositori. [WebApplication1.http](../EFAmbDotNet/WebApplication1/WebApplication1.http):

```http
@api = http://localhost:5080/api

### Detall d'un curs
GET {{api}}/cursos/1

### Crear un curs → 201
POST {{api}}/cursos
Content-Type: application/json
X-Professor-Id: 1

{ "any": 2026, "cicle": "ASIX", "actiu": true, "professorID": 3 }

### 401: sense capçalera
DELETE {{api}}/cursos/2
```

- `###` separa les peticions (i el text que hi ha darrere és el títol).
- Les capçaleres van just a sota de la línia de la petició; després, **una línia en blanc** i el body.
- Sense `Content-Type: application/json`, l'API respon **415 Unsupported Media Type**.

Una bona col·lecció de proves té una petició per a cada endpoint i una per a **cada codi d'error** que pot donar.

---

## 16. I async/await?

L'exemple és **síncron**: `ToList()`, `Find()`, `SaveChanges()`. També es pot fer asíncron:

```csharp
// Servei
public async Task<Curs> DetallAsync(int idCurs) =>
    await ctx.Curs.FindAsync(idCurs)
    ?? throw new NoTrobatException($"No existeix el curs {idCurs}");

// Controlador
[HttpGet("{id}")]
public async Task<ActionResult<CursDetallDTO>> Detall(int id)
{
    return Mapejador.ADetall(await cursos.DetallAsync(id));
}
```

Per què serveix? Mentre la BD respon, el fil del servidor queda lliure per atendre una altra petició:

```
SÍNCRON (100 peticions que esperen la BD 2 s):
Fil 1: [====BD====] bloquejat esperant
Fil 2: [====BD====] bloquejat esperant
...calen 100 fils

ASÍNCRON:
Fil 1: [BD] → alliberat → [BD] → alliberat
Fil 2: [BD] → alliberat → [BD] → alliberat
...n'hi ha prou amb 5-10 fils
```

En una API amb molts usuaris és el que es fa. Però:

- **El lazy loading sempre és síncron.** Llegir `curs.Moduls` fa una consulta que bloqueja, encara que el mètode sigui `async`.
- Si fas servir async, ha de ser **de dalt a baix**: `ToListAsync`, `FindAsync`, `SaveChangesAsync`, `Task<...>` al servei i al controlador. Barrejar-ho (`.Result`, `.Wait()`) pot bloquejar el servidor.

En una pràctica amb un sol usuari no hi ha diferència. Tria una manera i fes-la servir a tot arreu.

---

## 17. Problemes freqüents

| Problema | Causa i solució |
|---|---|
| La restauració falla amb un conflicte de `Microsoft.OpenApi` | La plantilla de .NET 10 porta `Microsoft.AspNetCore.OpenApi`. `dotnet remove package Microsoft.AspNetCore.OpenApi` i esborra `AddOpenApi()` i `MapOpenApi()` |
<<<<<<< HEAD
| *«A possible object cycle was detected»* | Falta `ReferenceHandler.IgnoreCycles` al `Program.cs` (apartat 4.2), o una entitat té una navegació que torna enrere sense `[JsonIgnore]` |
| Una entitat sola surt amb `"lazyLoader": {}` i navegacions que tenen `[JsonIgnore]` | És el comportament dels proxies de lazy loading (apartat 10). Retorna un DTO si no ho vols |
=======
| *«A possible object cycle was detected»* | Una entitat que surt per l'API té una navegació sense `[JsonIgnore]` que torna enrere (Curs → Professor → Curs) |
| Surt `"lazyLoader": {}` o navegacions que tenen `[JsonIgnore]` | Estàs retornant **una sola** entitat. Retorna un DTO (apartat 10) |
>>>>>>> 58e8ca70207ad3f111b4f2824fb20becc6ab5986
| Els enums surten com a número | Falta `JsonStringEnumConverter` a `AddJsonOptions` |
| Les propietats surten en PascalCase | Algú ha posat `PropertyNamingPolicy = null`. Treu-ho |
| Els errors de validació diuen `"Any"` en lloc d'`"any"` | Falta `SystemTextJsonValidationMetadataProvider`, o el DTO d'entrada és un `record` posicional |
| `[Required]` no salta en un `int` o un enum | Els tipus valor sempre tenen valor. Fes-lo nullable (`int?`) |
| **415 Unsupported Media Type** | La petició no porta `Content-Type: application/json` |
| **405 Method Not Allowed** | La ruta existeix però no amb aquest verb (`POST` en lloc de `PUT`...) |
| **404** en una ruta que hauria d'existir | Mira el nom del controlador (`CursosController` → `/api/cursos`) i el `[Http...("...")]` |
| *«The request matched multiple endpoints»* | Dues accions amb la mateixa ruta i verb (`{id}` i `{codi}` al mateix controlador) |
| *«Unable to resolve service for type 'CursService'»* | Falta `builder.Services.AddScoped<CursService>()` |
| *«no such column»* / *«Invalid column name»* | Has canviat el model i la BD és l'antiga. `EnsureDeleted()` una vegada (apartat 4.3) |
| *«Failed to bind to address ... address already in use»* | Ja tens l'API engegada (o una altra al mateix port). Atura-la |
| Des de Swagger funciona i des de React no | CORS: revisa `WithOrigins` i que hi ha `app.UseCors(...)` |
| `NullReferenceException` en llegir una navegació | Falta `UseLazyLoadingProxies()`, la propietat no és `virtual`, o l'entitat s'ha creat amb `new` (apartat 10.1) |
