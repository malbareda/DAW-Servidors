namespace SuperMarianoBros;

//Relaciones 1-N y 1-1: gracias al LAZY LOADING no hace falta ningun Include.
//Lees castillo.Goombas y EF hace la consulta en ese momento.
public class CastilloService(MarianoContext ctx)
{
    public List<Castillo> Todos()
    {
        return ctx.Castillos.ToList();
    }

    public Castillo? PorId(int id)
    {
        return ctx.Castillos.Find(id);
    }

    //1-N: los goombas de un castillo. null si el castillo no existe
    public List<Goomba>? Goombas(int idCastillo)
    {
        Castillo? castillo = ctx.Castillos.Find(idCastillo);
        return castillo?.Goombas.ToList();
    }

    //1-1: el rey de un castillo
    public Rey? Rey(int idCastillo)
    {
        Castillo? castillo = ctx.Castillos.Find(idCastillo);
        return castillo?.Rey;
    }
}
