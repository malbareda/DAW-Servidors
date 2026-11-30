using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace WebApplication1;

public class Curs
{
    // Infereix automàticament que és la clau primària i autonumèric
    public int CursID { get; set; }

    public bool Actiu { get; set; }

    [Required]
    public int Any { get; set; }

    public CicleFormatiu Cicle { get; set; }

    // Clau forana de la relació 1-1 amb Professor (configurada amb Fluent API)
    public int? ProfessorID { get; set; }

    // ============================================================
    // [JsonIgnore] A LES NAVEGACIONS
    // ============================================================
    // Aquesta entitat es retorna directament per l'API (GET /api/cursos).
    // Sense [JsonIgnore], en serialitzar-la a JSON el lazy loading carregaria
    // el professor, els mòduls, els prerequisits dels mòduls... i el Professor
    // tornaria a apuntar al Curs: un cicle infinit.
    // Regla: a les entitats que surten per l'API, cada navegació porta
    // [JsonIgnore] tret que la vulguis veure al JSON.
    [JsonIgnore]
    public virtual Professor? Professor { get; set; }

    [JsonIgnore]
    public virtual ICollection<Modul> Moduls { get; set; } = new HashSet<Modul>();
}

public enum CicleFormatiu
{
    DAM,
    ASIX,
    DAMVI
}
