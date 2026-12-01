using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ModulsController(ModulService moduls) : ControllerBase
{
    // GET: api/moduls/9
    // UN SOL objecte → DTO. ModulArbreDTO és recursiu: el mapatge es crida a si mateix
    // per a cada prerequisit i el lazy loading els va carregant.
    [HttpGet("{codi}")]
    public ActionResult<ModulArbreDTO> Detall(int codi)
    {
        try
        {
            return Mapejador.AArbre(moduls.Detall(codi));
        }
        catch (NoTrobatException e) { return Problem(e.Message, statusCode: 404); }
    }

    // GET: api/moduls/9/prerequisits
    // DTO: una llista PLANA amb tots els prerequisits (funció recursiva al servei).
    // Si retornéssim les entitats, cada element portaria el seu arbre i
    // els mòduls sortirien repetits.
    [HttpGet("{codi}/prerequisits")]
    public ActionResult<List<ModulResumDTO>> Prerequisits(int codi)
    {
        try
        {
            return moduls.TotsElsPrerequisits(codi).Select(Mapejador.AResum).ToList();
        }
        catch (NoTrobatException e) { return Problem(e.Message, statusCode: 404); }
    }
}
