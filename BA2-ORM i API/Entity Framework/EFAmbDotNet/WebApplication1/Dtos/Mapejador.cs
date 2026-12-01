namespace WebApplication1;

// Pas d'entitat a DTO (i al revés), escrit a mà en un sol lloc.
// Gràcies al lazy loading, curs.Professor i curs.Moduls es carreguen quan s'hi accedeix.
public static class Mapejador
{
    public static CursDetallDTO ADetall(Curs curs) => new(
        curs.CursID,
        curs.Any,
        curs.Cicle,
        curs.Actiu,
        curs.Professor is null ? null : AResum(curs.Professor),
        curs.Moduls.Count,
        curs.Moduls.Sum(m => m.horesSetmana),
        curs.Moduls.OrderBy(m => m.Codi).Select(AResum).ToList());

    public static ProfessorResumDTO AResum(Professor p) =>
        new(p.ProfessorID, $"{p.nom} {p.cognom}");

    public static ModulResumDTO AResum(Modul m) =>
        new(m.Codi, m.nom, m.horesSetmana);

    // MAPATGE RECURSIU: per a cada prerequisit es crida a si mateix.
    // El lazy loading carrega els prerequisits a mesura que els llegim.
    public static ModulArbreDTO AArbre(Modul m) =>
        new(m.Codi, m.nom, m.horesSetmana, m.Prerequisits.Select(AArbre).ToList());

    // DTO d'entrada → entitat (el servei treballa amb entitats)
    public static Curs ACurs(CursCreateDTO dto) => new()
    {
        Any = dto.Any,
        Cicle = dto.Cicle!.Value,   // [Required] ja garanteix que hi és
        Actiu = dto.Actiu,
        ProfessorID = dto.ProfessorID
    };
}
