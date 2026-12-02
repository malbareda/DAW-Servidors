using Microsoft.AspNetCore.Mvc;

namespace SuperMarianoBros.Controllers;

//Cuando creas un controller:
//1. Ruta
//2. Especificar que es un controller ([ApiController])
[Route("api/[controller]")]
[ApiController]
public class ReyesController(ReyService service) : ControllerBase //: es el "extends" de C#
{
    // GET api/reyes
    [HttpGet]
    public ActionResult<List<Rey>> Todos() //por que devuelve ActionResult en vez de directamente List?
    //ActionResult te permite poner codigos 200, 404, 503...
    {
        return service.Todos();
    }

    // GET api/reyes/6   -> sale con sus shipeos (N-N recursiva) gracias al lazy loading
    [HttpGet("{id}")]
    public ActionResult<Rey> PorId(int id) //le pasamos una id por la ruta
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
