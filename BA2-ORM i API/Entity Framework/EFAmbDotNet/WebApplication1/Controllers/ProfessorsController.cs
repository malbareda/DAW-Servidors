using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProfessorsController(ProfessorService professors) : ControllerBase
{
    // GET: api/professors
    // ENTITATS en una llista: el JSON són les columnes de la taula (les navegacions porten [JsonIgnore])
    [HttpGet]
    public ActionResult<List<Professor>> Llistat()
    {
        return professors.Llistat();
    }
}
