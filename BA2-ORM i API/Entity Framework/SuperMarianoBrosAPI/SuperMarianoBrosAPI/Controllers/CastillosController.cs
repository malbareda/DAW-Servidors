using Microsoft.AspNetCore.Mvc;

namespace SuperMarianoBros.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CastillosController(CastilloService service) : ControllerBase
{
    // GET api/castillos
    // Ojo: con lazy loading cada castillo sale con su rey y sus goombas (y lo que cuelgue de ellos)
    [HttpGet]
    public ActionResult<List<Castillo>> Todos()
    {
        return service.Todos();
    }

    // GET api/castillos/1/goombas   -> relacion 1-N
    [HttpGet("{id}/goombas")]
    public ActionResult<List<Goomba>> Goombas(int id)
    {
        List<Goomba>? goombas = service.Goombas(id);
        if (goombas == null) return NotFound();
        return goombas;
    }

    // GET api/castillos/1/rey   -> relacion 1-1
    [HttpGet("{id}/rey")]
    public ActionResult<Rey> Rey(int id)
    {
        Rey? rey = service.Rey(id);
        if (rey == null) return NotFound();
        return rey;
    }
}
