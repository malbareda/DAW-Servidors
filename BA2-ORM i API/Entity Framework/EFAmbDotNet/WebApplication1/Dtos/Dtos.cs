using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace WebApplication1;

// ============================================================
// QUAN FEM UN DTO I QUAN RETORNEM L'ENTITAT?
// ============================================================
// Retornem L'ENTITAT quan el JSON que volem són les columnes de la taula
// I l'endpoint retorna una LLISTA (professors, cursos, mòduls d'un curs).
//
// Fem un DTO quan:
//   1. ENTRADA: el client no ha d'enviar tots els camps (ni l'id, ni les navegacions).
//   2. Cal COMBINAR dades de diverses taules (el curs amb el nom del professor).
//   3. Hi ha camps CALCULATS (numModuls, totalHores).
//   4. L'entitat donaria MASSA o MASSA POC (un mòdul porta tot l'arbre de prerequisits).
//   5. Hi ha camps que NO poden sortir (una contrasenya, un email...).
//   6. Es retorna UN SOL objecte: amb lazy loading és un proxy d'EF, que no respecta
//      els [JsonIgnore] i afegeix un camp "lazyLoader". Amb una llista no passa.
//   7. Un embolcall (Pagina<T>) al voltant d'entitats o DTOs.

// ---------- Entrada ----------

// Els DTOs d'entrada, com a CLASSE amb propietats (no record posicional):
// així els errors de validació surten amb el nom en camelCase ("any", no "Any").
public class CursCreateDTO
{
    [Range(2020, 2030, ErrorMessage = "L'any ha d'estar entre 2020 i 2030")]
    public int Any { get; set; }

    // Nullable + [Required]: si el client no l'envia, error 400.
    // Si fos CicleFormatiu (no nullable), sense enviar-lo valdria DAM (el 0) sense avisar.
    [Required(ErrorMessage = "El cicle és obligatori")]
    public CicleFormatiu? Cicle { get; set; }

    public bool Actiu { get; set; } = true;

    public int? ProfessorID { get; set; }
}

// ---------- Sortida ----------

// Combina el curs, el professor i els mòduls, i calcula numModuls i totalHores
public record CursDetallDTO(
    int CursID,
    int Any,
    CicleFormatiu Cicle,
    bool Actiu,
    ProfessorResumDTO? Professor,
    int NumModuls,
    int TotalHores,
    List<ModulResumDTO> Moduls);

public record ProfessorResumDTO(int ProfessorID, string NomComplet);

// Un mòdul SENSE l'arbre de prerequisits (l'entitat Modul el portaria sencer)
public record ModulResumDTO(int Codi, string Nom, int HoresSetmana);

// Un mòdul AMB l'arbre de prerequisits. És recursiu: cada prerequisit és un altre ModulArbreDTO.
public record ModulArbreDTO(int Codi, string Nom, int HoresSetmana, List<ModulArbreDTO> Prerequisits);

// Embolcall per a les llistes paginades. Serveix per a entitats (Pagina<Curs>) o DTOs.
// Una propietat no es pot dir com el tipus (Pagina): li posem un altre nom
// i li diem com s'ha de dir al JSON.
public record Pagina<T>(
    [property: JsonPropertyName("pagina")] int NumPagina,
    int Mida,
    int Total,
    List<T> Elements);
