using Microsoft.AspNetCore.Mvc;

namespace SuperMarianoBros.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ReyesController(ReyService service) : ControllerBase
{
    // GET api/reyes
    [HttpGet]
    public ActionResult<List<Rey>> Todos()
    {
        return service.Todos();
    }

    // GET api/reyes/6   -> sale con sus shipeos (N-N recursiva) gracias al lazy loading
    [HttpGet("{id}")]
    public ActionResult<Rey> PorId(int id)
    {
        Rey? rey = service.PorId(id);
        if (rey == null)
            return Problem($"No existe el rey {id}", statusCode: 404);

        return rey;
    }

    // GET api/reyes/2/crimenes   -> relacion N-N
    [HttpGet("{id}/crimenes")]
    public ActionResult<List<CrimenesDeGuerra>> Crimenes(int id)
    {
        List<CrimenesDeGuerra>? crimenes = service.Crimenes(id);
        if (crimenes == null)
            return Problem($"No existe el rey {id}", statusCode: 404);

        return crimenes;
    }

    // GET api/reyes/culpables?crimen=puñal   -> la N-N al reves
    [HttpGet("culpables")]
    public ActionResult<List<Rey>> Culpables(string crimen)
    {
        return service.CulpablesDe(crimen);
    }
}
