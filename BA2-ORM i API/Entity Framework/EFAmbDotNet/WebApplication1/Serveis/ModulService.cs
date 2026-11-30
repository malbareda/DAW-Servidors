namespace WebApplication1;

public class ModulService(ProvaContext ctx)
{
    public Modul Detall(int codi) =>
        ctx.Modul.Find(codi)
        ?? throw new NoTrobatException($"No existeix el mòdul {codi}");

    // ============================================================
    // FUNCIÓ RECURSIVA: tots els prerequisits, a qualsevol profunditat
    // ============================================================
    // Serveis i processos (9) → Accés a dades (6) → Programació (3), Bases de dades (2)
    // TotsElsPrerequisits(9) = [6, 3, 2]
    //
    // Amb lazy loading, cada m.Prerequisits fa una consulta quan s'hi accedeix.
    // No cal saber quants nivells hi ha: la recursivitat baixa fins on calgui.
    // (Fer Include(...).ThenInclude(...) només arribaria als nivells que escrius.)
    public List<Modul> TotsElsPrerequisits(int codi)
    {
        var resultat = new List<Modul>();
        Afegir(Detall(codi), resultat);
        return resultat;
    }

    private static void Afegir(Modul modul, List<Modul> resultat)
    {
        foreach (var prerequisit in modul.Prerequisits)
        {
            if (resultat.Contains(prerequisit)) continue;  // dos camins cap al mateix mòdul
            resultat.Add(prerequisit);
            Afegir(prerequisit, resultat);                 // crida recursiva
        }
    }
}
