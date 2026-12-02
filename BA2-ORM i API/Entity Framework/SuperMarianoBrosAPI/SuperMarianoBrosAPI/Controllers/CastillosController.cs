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

    // GET api/castillos/1/resumen   -> DTO DE SALIDA
    // En vez de devolver el modelo (con media BD colgando) devolvemos solo lo que queremos.
    [HttpGet("{id}/resumen")]
    public ActionResult<CastilloResumenDTO> Resumen(int id)
    {
        Castillo? castillo = service.PorId(id);
        if (castillo == null)
            return Problem($"No existe el castillo {id}", statusCode: 404);

        //Pasamos del modelo al DTO a mano. El lazy loading carga el rey y los goombas aqui.
        return new CastilloResumenDTO(
            castillo.CastilloID,
            castillo.Nombre,
            castillo.Rey.Nombre,
            castillo.Goombas.Count,
            //Average peta si la lista esta vacia: si no hay goombas, 0
            castillo.Goombas.Count == 0 ? 0 : castillo.Goombas.Average(g => g.Altura));
    }

    // GET api/castillos/1/goombas   -> relacion 1-N
    [HttpGet("{id}/goombas")]
    public ActionResult<List<Goomba>> Goombas(int id)
    {
        List<Goomba>? goombas = service.Goombas(id);
        if (goombas == null)
            return Problem($"No existe el castillo {id}", statusCode: 404);

        return goombas;
    }

    // GET api/castillos/1/rey   -> relacion 1-1
    [HttpGet("{id}/rey")]
    public ActionResult<Rey> Rey(int id)
    {
        Rey? rey = service.Rey(id);
        if (rey == null)
            return Problem($"No existe el castillo {id}", statusCode: 404);

        return rey;
    }
}
