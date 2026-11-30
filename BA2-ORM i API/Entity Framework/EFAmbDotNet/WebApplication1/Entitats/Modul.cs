using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace WebApplication1;

// Aquesta classe representa un mòdul formatiu
[Table("Modul")]
public class Modul
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]  // Sense autonumèric: el codi el posem nosaltres
    public int Codi { get; set; }

    [Required]
    public string nom { get; set; } = null!;

    [Column("hores_setmana")]
    public int horesSetmana { get; set; }

    public DateTime dataInici { get; set; }

    // Relació 1-N amb Curs, per INFERÈNCIA.
    // EF reconeix la clau forana perquè es diu igual que la clau primària de Curs (CursID).
    // Si li diguéssim IdCurs, EF no la reconeixeria i crearia una columna oculta.
    public int CursID { get; set; }

    [JsonIgnore]
    public virtual Curs Curs { get; set; } = null!;

    // Relació N-N amb Professor
    [JsonIgnore]
    public virtual ICollection<Professor> Professors { get; set; } = new HashSet<Professor>();

    // ============================================================
    // RELACIÓ N-N RECURSIVA: Modul ←→ Modul (Prerequisits)
    // ============================================================

    // PREREQUISITS: mòduls que cal haver aprovat abans d'aquest.
    // M6.Prerequisits → [M3, M2]  (M6 necessita M3 i M2)
    //
    // ⚠️ VIRTUAL és CRÍTIC per al Lazy Loading:
    //    var m6 = ctx.Modul.Find(6); m6.Prerequisits.ToList();  ✓ fa la consulta tot sol
    //
    // AQUESTA NAVEGACIÓ NO PORTA [JsonIgnore]: la volem al JSON.
    // En serialitzar un mòdul, el serialitzador llegeix Prerequisits, el lazy loading
    // els carrega, i com que cada prerequisit també té Prerequisits, surt L'ARBRE SENCER.
    // No hi ha cicle perquè un mòdul mai és prerequisit d'ell mateix.
    public virtual ICollection<Modul> Prerequisits { get; set; } = new HashSet<Modul>();

    // ES PREREQUISIT DE: la part inversa.
    // M3.EsPrerequisitDe → [M6, M7]  (M3 és prerequisit de M6 i M7)
    // Si M6.Prerequisits conté M3, EF fa que M3.EsPrerequisitDe contingui M6.
    //
    // AQUESTA SÍ porta [JsonIgnore]: si es serialitzessin totes dues direccions,
    // M6 → M3 → M6 → M3... cicle infinit.
    [JsonIgnore]
    public virtual ICollection<Modul> EsPrerequisitDe { get; set; } = new HashSet<Modul>();

    // ============================================================
    // TAULA INTERMÈDIA: ModulPrerrequisits (la crea EF, vegeu ProvaContext)
    // ============================================================
    // | ModulID | PrerequisitID |  Significat
    // |---------|---------------|------------------------------------------
    // |    6    |      3        |  M6 (Accés a dades) necessita M3 (Programació)
    // |    6    |      2        |  M6 (Accés a dades) necessita M2 (Bases de dades)
    // |    7    |      3        |  M7 (Interfícies) necessita M3 (Programació)
}
