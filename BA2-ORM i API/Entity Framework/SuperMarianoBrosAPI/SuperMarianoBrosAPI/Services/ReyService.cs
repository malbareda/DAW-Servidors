namespace SuperMarianoBros;

//Relaciones N-N (con la tabla intermedia que crea EF) y N-N recursiva (Rey <-> Rey)
public class ReyService(MarianoContext ctx)
{
    public List<Rey> Todos()
    {
        return ctx.Reyes.ToList();
    }

    public Rey? PorId(int id)
    {
        return ctx.Reyes.Find(id);
    }

    //N-N: los crimenes de un rey. null si el rey no existe
    public List<CrimenesDeGuerra>? Crimenes(int idRey)
    {
        Rey? rey = ctx.Reyes.Find(idRey);
        return rey?.CrimenesDeGuerras.ToList();
    }

    //N-N al reves: que reyes han cometido un crimen que contiene un texto
    //(la consulta del "puñal" del Program.cs de consola)
    public List<Rey> CulpablesDe(string texto)
    {
        CrimenesDeGuerra? crimen = ctx.CrimenesDeGuerras.FirstOrDefault(c => c.descripcion.Contains(texto));
        if (crimen == null) return new List<Rey>();
        return crimen.Reyes.ToList();
    }
}
