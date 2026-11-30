using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers;

// Només té consultes: no necessita saber qui fa la petició,
// així que hereta directament de ControllerBase (no d'EscolaController).
[ApiController]
[Route("api/[controller]")]
public class ProfessorsController(ProfessorService professors) : ControllerBase
{
    // GET: api/professors
    // ENTITATS: el JSON són les columnes de la taula (les navegacions porten [JsonIgnore])
    [HttpGet]
    public ActionResult<List<Professor>> Llistat()
    {
        return professors.Llistat();
    }
}
