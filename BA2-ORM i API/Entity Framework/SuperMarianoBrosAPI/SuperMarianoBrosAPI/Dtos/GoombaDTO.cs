using System.ComponentModel.DataAnnotations;

namespace SuperMarianoBros;

//DTO = lo que nos envia el cliente (el JSON del POST y del PUT).
//Por que no recibimos un Goomba directamente?
//  - El cliente no tiene que inventarse el GoombaID (lo pone la BD).
//  - El castillo lo indica con un numero (CastilloID), no con un objeto Castillo entero.
//Las anotaciones las comprueba ASP.NET solo: si fallan, devuelve un 400 sin llegar al controlador.
public class GoombaDTO
{
    [Required]
    [StringLength(30, MinimumLength = 2)]
    public string Nombre { get; set; }

    [Range(0.1, 10)]
    public double Altura { get; set; }

    public ColorGoomba Color { get; set; }

    public int CastilloID { get; set; } //al DTO le podemos pasar su llave foranea... o no, realmente no es necesario
}
