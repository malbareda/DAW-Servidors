using Microsoft.AspNetCore.Mvc;

namespace SuperMarianoBros.Controllers;

//La ruta sera "api/goombas": [controller] es el nombre de la clase sin "Controller"
[Route("api/[controller]")]
[ApiController]
public class GGoombasController(GoombaService service) : ControllerBase
{
    //El controller NO toca el contexto: solo llama al service y devuelve la respuesta.
    //
    //GESTION DE ERRORES: cada funcion comprueba sus errores y devuelve el codigo que toca con
    //    return Problem("mensaje para el usuario", statusCode: 404);
    //Problem() devuelve el error en formato ProblemDetails, el estandar de las APIs:
    //    { "title": "Not Found", "status": 404, "detail": "No existe el goomba 9" }
    //El frontend siempre sabe donde esta el mensaje: en "detail".

    // GET api/goombas
    [HttpGet]
    public ActionResult<List<Goomba>> Todos()
    {
        return service.Todos();          //200 con la lista en JSON
    }

    // GET api/goombas/paginados?pagina=1&mida=2
    [HttpGet("paginados")]
    public ActionResult<Pagina<Goomba>> Paginados(int pagina = 1, int mida = 10)
    {
        if (pagina < 1)
            return Problem("La pagina tiene que ser 1 o mas", statusCode: 400);
        if (mida < 1 || mida > 50)
            return Problem("La mida tiene que estar entre 1 y 50", statusCode: 400);

        return service.Paginados(pagina, mida);
    }

    // GET api/goombas/2
    [HttpGet("{id}")]
    public ActionResult<Goomba> PorId(int id)
    {
        Goomba? goomba = service.PorId(id);
        if (goomba == null)
            return Problem($"No existe el goomba {id}", statusCode: 404);

        return goomba;                   //200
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
    public ActionResult<Goomba> Crear(GoombaDTO dto) //Recibimos un DTO y no un Goomba
    {
        //Si el DTO no cumple las anotaciones ([Required], [Range]...), ASP.NET ya ha devuelto un 400.
        //Aqui comprobamos lo que necesita mirar la BD:
        if (!service.ExisteCastillo(dto.CastilloID))
            return Problem($"No existe el castillo {dto.CastilloID}", statusCode: 404);
        if (service.ExisteNombre(dto.Nombre))
            return Problem($"Ya existe un goomba llamado {dto.Nombre}", statusCode: 409);   //409 Conflict

        Goomba nuevo = service.Crear(dto);

        //201 Created, con la URL del nuevo goomba (api/goombas/5) y el goomba en el body
        //(si solo hicieramos "return nuevo;" devolveria un 200 OK; el 201 hay que crearlo nosotros)
        return CreatedAtAction(nameof(PorId), new { id = nuevo.GoombaID }, nuevo);
    }

    // PUT api/goombas/2   (cambia todos los datos del goomba)
    [HttpPut("{id}")]
    public IActionResult Actualizar(int id, GoombaDTO dto) //como el service es un void devuelve un IActionResult (no un ActionResult<T>)
    {
        if (service.PorId(id) == null)
            return Problem($"No existe el goomba {id}", statusCode: 404);
        if (!service.ExisteCastillo(dto.CastilloID))
            return Problem($"No existe el castillo {dto.CastilloID}", statusCode: 404);

        service.Actualizar(id, dto);
        return NoContent();              //204: ha ido bien y no devuelvo nada
        //como es un void no hay nada que devolver, pero una API siempre tiene que contestar algo: por eso NoContent
    }

    // DELETE api/goombas/2
    [HttpDelete("{id}")]
    public IActionResult Borrar(int id)
    //aqui va la comprobacion del 404: si no existe, no hay nada que borrar
    {
        if (service.PorId(id) == null)
            return Problem($"No existe el goomba {id}", statusCode: 404);

        service.Borrar(id);
        return NoContent();
    }
}
