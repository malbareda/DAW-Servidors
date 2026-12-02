using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers;

// LA RUTA GENERAL SERÀ "api/cursos": [controller] és el nom de la classe sense "Controller".
// Per això la classe es diu CursosController (en plural, com les rutes d'una API REST).
[Route("api/[controller]")]
[ApiController]
public class CursosController(CursService cursos, ProfessorService professors) : ControllerBase
{
    // El controlador NO toca el context: rep la petició, crida el servei i decideix què es retorna.
    //
    // GESTIÓ D'ERRORS: cada funció s'encarrega dels seus.
    //   - Els serveis llancen excepcions pròpies (NoTrobatException, ConflicteException).
    //   - El controlador les captura i respon amb Problem(missatge, statusCode: codi).
    // Problem() escriu l'error en format ProblemDetails:
    //   { "title": "Not Found", "status": 404, "detail": "No existeix el curs 99" }

    // GET: api/cursos?cicle=DAM&actiu=true&pagina=1&mida=10
    // Un sol endpoint amb tots els filtres opcionals i la paginació.
    [HttpGet]
    // Per què ActionResult<Pagina<Curs>> en comptes de Pagina<Curs>?
    // Pots retornar l'objecte directament (200) però també Problem(), CreatedAtAction()...
    // i Swagger sap quin tipus de resposta documentar.
    public ActionResult<Pagina<Curs>> Llistat(
        [FromQuery] CicleFormatiu? cicle,   // ?cicle=DAM  (si el valor no és vàlid → 400 automàtic)
        [FromQuery] bool? actiu,            // ?actiu=true (opcional: si no hi és, null)
        [FromQuery] int? any,               // ?any=2025
        [FromQuery] int pagina = 1,         // valor per defecte si no s'envia
        [FromQuery] int mida = 20)
    {
        var resultat = cursos.Llistat(cicle, actiu, any, pagina, mida);

        // ENTITATS dins d'una llista: el JSON de cada curs són les seves columnes
        return new Pagina<Curs>(resultat.Pagina, resultat.Mida, resultat.Total, resultat.Elements);
    }

    // GET: api/cursos/5
    // DTO: combina el curs, el nom del professor i els mòduls, i calcula el total d'hores.
    [HttpGet("{id}")]
    public ActionResult<CursDetallDTO> Detall(int id)
    {
        try
        {
            return Mapejador.ADetall(cursos.Detall(id));
        }
        catch (NoTrobatException e) { return Problem(e.Message, statusCode: 404); }
    }

    // GET: api/cursos/5/moduls
    // ENTITATS en una llista: cada mòdul surt amb el seu arbre de prerequisits
    [HttpGet("{id}/moduls")]
    public ActionResult<List<Modul>> Moduls(int id)
    {
        try
        {
            return cursos.Moduls(id);
        }
        catch (NoTrobatException e) { return Problem(e.Message, statusCode: 404); }
    }

    // POST: api/cursos   (capçalera X-Professor-Id obligatòria)
    [HttpPost]
    public ActionResult<CursDetallDTO> Crear(
        CursCreateDTO dto,
        [FromHeader(Name = "X-Professor-Id")] int? idProfessor)
    {
        // Si el DTO no és vàlid ([Range], [Required]...), aquest codi NI S'EXECUTA:
        // [ApiController] respon un 400 amb el camp "errors" automàticament.
        if (!Identificat(idProfessor))
            return Problem("Cal la capçalera X-Professor-Id amb un professor existent", statusCode: 401);

        try
        {
            var nou = cursos.Crear(Mapejador.ACurs(dto));

            // Torna un 201 (Created) amb:
            // - la capçalera Location amb la URL del nou curs (api/cursos/7)
            // - el detall del curs al body
            return CreatedAtAction(nameof(Detall), new { id = nou.CursID }, Mapejador.ADetall(nou));
        }
        catch (NoTrobatException e) { return Problem(e.Message, statusCode: 404); }
        catch (ConflicteException e) { return Problem(e.Message, statusCode: 409); }
    }

    // PUT: api/cursos/5   (substitueix totes les dades del curs)
    [HttpPut("{id}")]
    public IActionResult Actualitzar(
        int id, CursCreateDTO dto,
        [FromHeader(Name = "X-Professor-Id")] int? idProfessor)
    {
        if (!Identificat(idProfessor))
            return Problem("Cal la capçalera X-Professor-Id amb un professor existent", statusCode: 401);

        try
        {
            cursos.Actualitzar(id, Mapejador.ACurs(dto));
            return NoContent();   // 204: ha anat bé i no cal retornar res
        }
        catch (NoTrobatException e) { return Problem(e.Message, statusCode: 404); }
        catch (ConflicteException e) { return Problem(e.Message, statusCode: 409); }
    }

    // PATCH: api/cursos/5/toggle-actiu   (canvia una part del recurs)
    [HttpPatch("{id}/toggle-actiu")]
    public ActionResult<CursDetallDTO> CanviarActiu(
        int id,
        [FromHeader(Name = "X-Professor-Id")] int? idProfessor)
    {
        if (!Identificat(idProfessor))
            return Problem("Cal la capçalera X-Professor-Id amb un professor existent", statusCode: 401);

        try
        {
            // UN SOL objecte → DTO (vegeu Dtos.cs)
            return Mapejador.ADetall(cursos.CanviarActiu(id));
        }
        catch (NoTrobatException e) { return Problem(e.Message, statusCode: 404); }
    }

    // DELETE: api/cursos/5
    [HttpDelete("{id}")]
    public IActionResult Esborrar(
        int id,
        [FromHeader(Name = "X-Professor-Id")] int? idProfessor)
    {
        if (!Identificat(idProfessor))
            return Problem("Cal la capçalera X-Professor-Id amb un professor existent", statusCode: 401);

        try
        {
            cursos.Esborrar(id);
            return NoContent();
        }
        catch (NoTrobatException e) { return Problem(e.Message, statusCode: 404); }
        catch (ConflicteException e) { return Problem(e.Message, statusCode: 409); }   // té mòduls
    }

    // La capçalera X-Professor-Id diu qui fa la petició (no hi ha login).
    // És vàlida si hi és i el professor existeix.
    private bool Identificat(int? idProfessor) =>
        idProfessor != null && professors.Existeix(idProfessor.Value);
}
