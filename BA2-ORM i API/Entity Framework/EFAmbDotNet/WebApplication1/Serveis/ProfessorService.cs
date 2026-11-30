namespace WebApplication1;

// El context arriba pel constructor: ASP.NET el crea i l'injecta (injecció de dependències).
// Abans fèiem "new ProvaContext()" dins del servei; ara no, perquè així tots els serveis
// d'una mateixa petició comparteixen el mateix context.
public class ProfessorService(ProvaContext ctx)
{
    public List<Professor> Llistat() =>
        ctx.Professor.OrderBy(p => p.cognom).ToList();

    public bool Existeix(int idProfessor) =>
        ctx.Professor.Any(p => p.ProfessorID == idProfessor);
}
