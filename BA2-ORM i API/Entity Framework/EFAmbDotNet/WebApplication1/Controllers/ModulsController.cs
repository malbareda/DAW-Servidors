using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers;

[Route("api/[controller]")]
public class ModulsController(ModulService moduls, ProfessorService professors)
    : EscolaController(professors)
{
    // GET: api/moduls/9
    // ENTITAT: surt el mòdul amb l'ARBRE de prerequisits niat.
    // El serialitzador llegeix Prerequisits → el lazy loading els carrega → cada un té
    // els seus Prerequisits → ... fins que no n'hi ha més.
    [HttpGet("{codi}")]
    public ActionResult<Modul> Detall(int codi)
    {
        return moduls.Detall(codi);
    }

    // GET: api/moduls/9/prerequisits
    // DTO: una llista PLANA amb tots els prerequisits (funció recursiva al servei).
    // Si retornéssim les entitats, cada element portaria el seu arbre i
    // els mòduls sortirien repetits.
    [HttpGet("{codi}/prerequisits")]
    public ActionResult<List<ModulResumDTO>> Prerequisits(int codi)
    {
        return moduls.TotsElsPrerequisits(codi).Select(Mapejador.AResum).ToList();
    }
}
