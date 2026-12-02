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

    //PAGINACION: Skip se salta los de las paginas anteriores, Take coge los de esta pagina.
    //Todo se hace en la BD (no traemos todos los goombas para quedarnos con 2).
    public Pagina<Goomba> Paginados(int pagina, int mida)
    {
        int total = ctx.Goombas.Count();
        List<Goomba> elementos = ctx.Goombas
            .OrderBy(g => g.GoombaID)              //sin orden, las paginas pueden salir distintas cada vez
            .Skip((pagina - 1) * mida)
            .Take(mida)
            .ToList();

        return new Pagina<Goomba>(pagina, mida, total, elementos);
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

    //Funciones pequeñas para que el controller pueda comprobar los errores
    public bool ExisteNombre(string nombre)
    {
        return ctx.Goombas.Any(g => g.Nombre == nombre);
    }

    public bool ExisteCastillo(int idCastillo)
    {
        return ctx.Castillos.Any(c => c.CastilloID == idCastillo);
    }

    //CREAR: el controller ya ha comprobado que el castillo existe
    public Goomba Crear(GoombaDTO dto)
    {
        //como el DTO solo trae la llave foranea (CastilloID), buscamos su castillo
        Castillo castillo = ctx.Castillos.Find(dto.CastilloID)!;

        Goomba nuevo = new Goomba
        {
            Nombre = dto.Nombre,
            Altura = dto.Altura,
            Color = dto.Color,
            Castillo = castillo,
            Rey = castillo.Rey      //el goomba sirve al rey de su castillo (lazy loading). Adrian de hecho lo habia pensado
        };

        ctx.Goombas.Add(nuevo);
        ctx.SaveChanges();
        return nuevo;
    }

    //ACTUALIZAR: el controller ya ha comprobado que el goomba y el castillo existen
    public void Actualizar(int id, GoombaDTO dto)
    {
        Goomba goomba = ctx.Goombas.Find(id)!;
        Castillo castillo = ctx.Castillos.Find(dto.CastilloID)!;

        goomba.Nombre = dto.Nombre;
        goomba.Altura = dto.Altura;
        goomba.Color = dto.Color;
        goomba.Castillo = castillo;
        goomba.Rey = castillo.Rey;

        ctx.SaveChanges();     //EF sabe que lo has cambiado y hace el UPDATE
    }

    public void Borrar(int id)
    {
        Goomba goomba = ctx.Goombas.Find(id)!;
        ctx.Goombas.Remove(goomba);
        ctx.SaveChanges();
    }
}
