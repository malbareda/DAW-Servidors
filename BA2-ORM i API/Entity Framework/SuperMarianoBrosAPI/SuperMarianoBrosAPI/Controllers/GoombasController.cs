using Microsoft.AspNetCore.Mvc;

namespace SuperMarianoBros.Controllers;

//La ruta sera "api/goombas": [controller] es el nombre de la clase sin "Controller"
[Route("api/[controller]")]
[ApiController]
public class GoombasController(GoombaService service) : ControllerBase
{
    //El controller NO toca el contexto: solo llama al service y devuelve la respuesta.

    // GET api/goombas
    [HttpGet]
    public ActionResult<List<Goomba>> Todos()
    {
        return service.Todos();          //200 con la lista en JSON
    }

    // GET api/goombas/2
    [HttpGet("{id}")]
    public ActionResult<Goomba> PorId(int id)
    {
        Goomba? goomba = service.PorId(id);
        if (goomba == null) return NotFound();     //404
        return goomba;                             //200
    }

    // GET api/goombas/buscar?nombre=Paco&alturaMinima=0.5
    // Los dos parametros son opcionales (por eso llevan ?)
    [HttpGet("buscar")]
    public ActionResult<List<Goomba>> Buscar(string? nombre, double? alturaMinima)
    {
        return service.Buscar(nombre, alturaMinima);
    }

    // POST api/goombas   (el body es un GoombaDTO en JSON)
    [HttpPost]
    public ActionResult<Goomba> Crear(GoombaDTO dto)
    {
        //Si el DTO no cumple las anotaciones ([Required], [Range]...), ASP.NET ya ha devuelto un 400
        Goomba? nuevo = service.Crear(dto);
        if (nuevo == null) return BadRequest("No existe el castillo " + dto.CastilloID);

        //201 Created, con la URL del nuevo goomba (api/goombas/5) y el goomba en el body
        return CreatedAtAction(nameof(PorId), new { id = nuevo.GoombaID }, nuevo);
    }

    // PUT api/goombas/2   (cambia todos los datos del goomba)
    [HttpPut("{id}")]
    public IActionResult Actualizar(int id, GoombaDTO dto)
    {
        if (!service.Actualizar(id, dto)) return NotFound();
        return NoContent();              //204: ha ido bien y no devuelvo nada
    }

    // DELETE api/goombas/2
    [HttpDelete("{id}")]
    public IActionResult Borrar(int id)
    {
        if (!service.Borrar(id)) return NotFound();
        return NoContent();
    }
}
