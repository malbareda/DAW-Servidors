namespace SuperMarianoBros;

//Un SERVICE es una clase con las funciones que antes teniamos en el Program.cs.
//El contexto NO lo creamos nosotros (nada de "new MarianoContext()"):
//nos lo pasa ASP.NET por el constructor. Esto es la INYECCION DE DEPENDENCIAS.
public class GoombaService(MarianoContext ctx)
{
    public List<Goomba> Todos()
    {
        return ctx.Goombas.ToList();
    }

    //FIND va por ID. Si no existe devuelve null
    public Goomba? PorId(int id)
    {
        return ctx.Goombas.Find(id);
    }

    //BUSQUEDA con filtros opcionales (las consultas 2 y 3 del Program.cs de consola, juntas).
    //Si un filtro es null, no se aplica.
    public List<Goomba> Buscar(string? nombre, double? alturaMinima)
    {
        //IQueryable: todavia no se ha hecho la consulta, solo la vamos montando
        var consulta = ctx.Goombas.AsQueryable();

        if (nombre != null)
            consulta = consulta.Where(g => g.Nombre.Contains(nombre));
        if (alturaMinima != null)
            consulta = consulta.Where(g => g.Altura > alturaMinima);

        //El ToList es lo que ejecuta la consulta en la BD
        return consulta.OrderByDescending(g => g.Altura).ToList();
    }

    //CREAR: devuelve el goomba creado, o null si el castillo no existe
    public Goomba? Crear(GoombaDTO dto)
    {
        Castillo? castillo = ctx.Castillos.Find(dto.CastilloID);
        if (castillo == null) return null;

        Goomba nuevo = new Goomba
        {
            Nombre = dto.Nombre,
            Altura = dto.Altura,
            Color = dto.Color,
            Castillo = castillo,
            Rey = castillo.Rey      //el goomba sirve al rey de su castillo (lazy loading)
        };

        ctx.Goombas.Add(nuevo);
        ctx.SaveChanges();
        return nuevo;
    }

    //ACTUALIZAR: devuelve false si el goomba o el castillo no existen
    public bool Actualizar(int id, GoombaDTO dto)
    {
        Goomba? goomba = ctx.Goombas.Find(id);
        Castillo? castillo = ctx.Castillos.Find(dto.CastilloID);
        if (goomba == null || castillo == null) return false;

        goomba.Nombre = dto.Nombre;
        goomba.Altura = dto.Altura;
        goomba.Color = dto.Color;
        goomba.Castillo = castillo;
        goomba.Rey = castillo.Rey;

        ctx.SaveChanges();     //EF sabe que lo has cambiado y hace el UPDATE
        return true;
    }

    public bool Borrar(int id)
    {
        Goomba? goomba = ctx.Goombas.Find(id);
        if (goomba == null) return false;

        ctx.Goombas.Remove(goomba);
        ctx.SaveChanges();
        return true;
    }
}
