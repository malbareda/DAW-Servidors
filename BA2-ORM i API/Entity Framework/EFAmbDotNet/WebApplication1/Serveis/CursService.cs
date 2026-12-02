using Microsoft.EntityFrameworkCore;

namespace WebApplication1;

// Tota la lògica dels cursos. Treballa amb ENTITATS, no amb DTOs:
// els DTOs són cosa de l'API, el servei no en sap res.
public class CursService(ProvaContext ctx)
{
    // Llistat amb filtres opcionals i paginació.
    // Retorna els elements de la pàgina, el total (abans de paginar)
    // i la pàgina i la mida que s'han fet servir de veritat.
    public (List<Curs> Elements, int Total, int Pagina, int Mida) Llistat(
        CicleFormatiu? cicle, bool? actiu, int? any, int pagina, int mida)
    {
        // Valors fora de rang: no donem error, els corregim
        if (pagina < 1) pagina = 1;
        if (mida < 1) mida = 20;
        if (mida > 50) mida = 50;

        // IQueryable: encara no s'ha fet cap consulta. Cada Where afegeix una condició al SQL.
        var query = ctx.Curs.AsQueryable();
        if (cicle.HasValue) query = query.Where(c => c.Cicle == cicle.Value);
        if (actiu.HasValue) query = query.Where(c => c.Actiu == actiu.Value);
        if (any.HasValue) query = query.Where(c => c.Any == any.Value);

        int total = query.Count();               // SELECT COUNT(*) ... WHERE ...
        var elements = query
            .OrderBy(c => c.CursID)
            .Skip((pagina - 1) * mida)           // la paginació també es fa a SQL
            .Take(mida)
            .ToList();

        return (elements, total, pagina, mida);
    }

    // Mai retornem null per amagar un error: si no existeix, excepció.
    public Curs Detall(int idCurs) =>
        ctx.Curs.Find(idCurs)
        ?? throw new NoTrobatException($"No existeix el curs {idCurs}");

    // Els mòduls d'un curs. LAZY LOADING: curs.Moduls fa la consulta quan s'hi accedeix.
    public List<Modul> Moduls(int idCurs) =>
        Detall(idCurs).Moduls.OrderBy(m => m.Codi).ToList();

    public Curs Crear(Curs dades)
    {
        ValidarProfessor(dades.ProfessorID, idCursActual: null);

        // Un Curs creat amb "new" NO és un proxy: les seves navegacions no es carregarien
        // soles. CreateProxy() en crea un que sí que fa lazy loading (el mapatge a
        // CursDetallDTO podrà llegir el professor i els mòduls).
        var nou = ctx.Curs.CreateProxy();
        nou.Any = dades.Any;
        nou.Cicle = dades.Cicle;
        nou.Actiu = dades.Actiu;
        nou.ProfessorID = dades.ProfessorID;

        ctx.Curs.Add(nou);
        ctx.SaveChanges();
        return nou;
    }

    public void Actualitzar(int idCurs, Curs dades)
    {
        var curs = Detall(idCurs);
        ValidarProfessor(dades.ProfessorID, idCursActual: idCurs);

        curs.Any = dades.Any;
        curs.Cicle = dades.Cicle;
        curs.Actiu = dades.Actiu;
        curs.ProfessorID = dades.ProfessorID;
        ctx.SaveChanges();
    }

    public Curs CanviarActiu(int idCurs)
    {
        var curs = Detall(idCurs);
        curs.Actiu = !curs.Actiu;
        ctx.SaveChanges();
        return curs;
    }

    public void Esborrar(int idCurs)
    {
        var curs = Detall(idCurs);

        // Lazy loading: curs.Moduls es carrega aquí
        if (curs.Moduls.Any())
            throw new ConflicteException(
                $"No es pot esborrar el curs {idCurs}: té {curs.Moduls.Count} mòduls");

        ctx.Curs.Remove(curs);
        ctx.SaveChanges();
    }

    // Regles del professor d'un curs: ha d'existir i no pot tenir ja un altre curs (relació 1-1)
    private void ValidarProfessor(int? idProfessor, int? idCursActual)
    {
        if (idProfessor is null) return;

        var professor = ctx.Professor.Find(idProfessor)
            ?? throw new NoTrobatException($"No existeix el professor {idProfessor}");

        // Lazy loading: professor.Curs
        if (professor.Curs is not null && professor.Curs.CursID != idCursActual)
            throw new ConflicteException(
                $"El professor {idProfessor} ja és tutor del curs {professor.Curs.CursID}");
    }
}
