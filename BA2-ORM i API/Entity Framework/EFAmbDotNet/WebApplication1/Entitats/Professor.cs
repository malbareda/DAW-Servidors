using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace WebApplication1;

[Table("Professor")]
public class Professor
{
    public int ProfessorID { get; set; }

    [Required]
    public string nom { get; set; } = null!;

    [Required]
    public string cognom { get; set; } = null!;

    [Column("hores_assignades")]
    public int horesAssignades { get; set; }

    // 'virtual' per al lazy loading; [JsonIgnore] perquè surt per l'API (GET /api/professors)
    [JsonIgnore]
    public virtual ICollection<Modul> Moduls { get; set; } = new HashSet<Modul>();

    [JsonIgnore]
    public virtual Curs? Curs { get; set; }
}
