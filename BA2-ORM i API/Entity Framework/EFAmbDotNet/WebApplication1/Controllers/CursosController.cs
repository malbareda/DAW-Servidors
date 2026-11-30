using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers;

// LA RUTA GENERAL SERÀ "api/cursos": [controller] és el nom de la classe sense "Controller".
// Per això la classe es diu CursosController (en plural, com les rutes d'una API REST).
[Route("api/[controller]")]
public class CursosController(CursService cursos, ProfessorService professors)
    : EscolaController(professors)
{
    // El controlador NO toca el context: només rep la petició, crida el servei i
    // decideix què es retorna. Tota la lògica és a CursService.
    //
    // Tampoc hi ha cap try/catch: si el servei llança NoTrobatException,
    // el GestorExcepcions la converteix en un 404.

    // GET: api/cursos?cicle=DAM&actiu=true&pagina=1&mida=10
    // Un sol endpoint amb tots els filtres opcionals i la paginació.
    [HttpGet]
    // Per què ActionResult<Pagina<Curs>> en comptes de Pagina<Curs>?
    // Pots retornar l'objecte directament (200) però també Ok(), NotFound(), CreatedAtAction()...
    // i Swagger sap quin tipus de resposta documentar.
    public ActionResult<Pagina<Curs>> Llistat(
        [FromQuery] CicleFormatiu? cicle,   // ?cicle=DAM  (si el valor no és vàlid → 400 automàtic)
        [FromQuery] bool? actiu,            // ?actiu=true (opcional: si no hi és, null)
        [FromQuery] int? any,               // ?any=2025
        [FromQuery] int pagina = 1,         // valor per defecte si no s'envia
        [FromQuery] int mida = 20)
    {
        var resultat = cursos.Llistat(cicle, actiu, any, pagina, mida);

        // ENTITATS dins d'un embolcall: el JSON de cada curs són les seves columnes
        return new Pagina<Curs>(resultat.Pagina, resultat.Mida, resultat.Total, resultat.Elements);
    }

    // GET: api/cursos/5
    // DTO: combina el curs, el nom del professor i els mòduls, i calcula el total d'hores.
    [HttpGet("{id}")]
    public ActionResult<CursDetallDTO> Detall(int id)
    {
        return Mapejador.ADetall(cursos.Detall(id));   // si no existeix → 404 (GestorExcepcions)
    }

    // GET: api/cursos/5/moduls
    // ENTITATS: cada mòdul surt amb el seu arbre de prerequisits (lazy loading en serialitzar)
    [HttpGet("{id}/moduls")]
    public ActionResult<List<Modul>> Moduls(int id)
    {
        return cursos.Moduls(id);
    }

    // POST: api/cursos   (capçalera X-Professor-Id obligatòria)
    [HttpPost]
    public ActionResult<Curs> Crear(CursCreateDTO dto)
    {
        // Si el DTO no és vàlid ([Range], [Required]...), aquest codi NI S'EXECUTA:
        // [ApiController] respon un 400 amb el camp "errors" automàticament.
        ProfessorObligatori();

        var nou = cursos.Crear(Mapejador.ACurs(dto));

        // Torna un 201 (Created) amb:
        // - la capçalera Location amb la URL del nou curs (api/cursos/7)
        // - el curs creat al body (l'entitat: són les seves columnes)
        return CreatedAtAction(nameof(Detall), new { id = nou.CursID }, nou);
    }

    // PUT: api/cursos/5   (substitueix totes les dades del curs)
    [HttpPut("{id}")]
    public IActionResult Actualitzar(int id, CursCreateDTO dto)
    {
        ProfessorObligatori();
        cursos.Actualitzar(id, Mapejador.ACurs(dto));
        return NoContent();   // 204: ha anat bé i no cal retornar res
    }

    // PATCH: api/cursos/5/toggle-actiu   (canvia una part del recurs)
    [HttpPatch("{id}/toggle-actiu")]
    public ActionResult<Curs> CanviarActiu(int id)
    {
        ProfessorObligatori();
        return cursos.CanviarActiu(id);
    }

    // DELETE: api/cursos/5
    [HttpDelete("{id}")]
    public IActionResult Esborrar(int id)
    {
        ProfessorObligatori();
        cursos.Esborrar(id);   // si té mòduls → ConflicteException → 409
        return NoContent();
    }
}
