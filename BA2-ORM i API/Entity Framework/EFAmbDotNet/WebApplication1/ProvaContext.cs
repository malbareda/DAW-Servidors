using Microsoft.EntityFrameworkCore;

namespace WebApplication1;

public class ProvaContext : DbContext
{
    // Constructor sense paràmetres: el fa servir un programa de consola (new ProvaContext())
    public ProvaContext() { }

    // Constructor amb opcions: el fa servir ASP.NET quan injecta el context
    // (AddDbContext<ProvaContext>() al Program.cs)
    public ProvaContext(DbContextOptions<ProvaContext> options) : base(options) { }

    public DbSet<Professor> Professor { get; set; }
    public DbSet<Modul> Modul { get; set; }
    public DbSet<Curs> Curs { get; set; }

    // Sempre el mateix fitxer, l'executis des d'on l'executis (Visual Studio, Rider, terminal)
    public static string RutaSqlite => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        "escola-api.db");

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured) return;

        optionsBuilder
            // SQLite: funciona a Windows, Mac i Linux sense instal·lar res
            .UseSqlite($"Data Source={RutaSqlite}")
            // SQL Server LocalDB (només Windows): canvia la línia de dalt per aquesta
            // .UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=EscolaApi;Trusted_Connection=True;")
            .UseLazyLoadingProxies();  // ACTIVA EL LAZY LOADING (paquet Microsoft.EntityFrameworkCore.Proxies)
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Relació 1-1 entre Professor i Curs.
        // LES 1-1 HAN D'ANAR PER FLUENT API: EF no pot endevinar quin és el costat que porta la FK.
        modelBuilder.Entity<Professor>()
            .HasOne(p => p.Curs)
            .WithOne(c => c.Professor)
            .HasForeignKey<Curs>(c => c.ProfessorID)
            .OnDelete(DeleteBehavior.NoAction); // si s'esborra el professor, el curs no s'esborra

        // Relació 1-N entre Curs i Modul: NO cal configurar-la, s'infereix (Modul.CursID)

        // Enum guardat com a text ("DAM") en lloc de número (0)
        modelBuilder.Entity<Curs>()
            .Property(c => c.Cicle)
            .HasConversion<string>();

        // ============================================================
        // RELACIÓ N-N RECURSIVA (obligatori amb Fluent API)
        // ============================================================
        modelBuilder.Entity<Modul>()
            .HasMany(m => m.Prerequisits)
            .WithMany(m => m.EsPrerequisitDe)
            .UsingEntity<Dictionary<string, object>>(
                "ModulPrerrequisits",                    // nom de la taula intermèdia
                r => r.HasOne<Modul>().WithMany()        // PrerequisitID: el mòdul que és prerequisit
                      .HasForeignKey("PrerequisitID")
                      .OnDelete(DeleteBehavior.NoAction),
                l => l.HasOne<Modul>().WithMany()        // ModulID: el mòdul que necessita el prerequisit
                      .HasForeignKey("ModulID")
                      .OnDelete(DeleteBehavior.NoAction),
                j => j.HasData(                          // seed de la taula intermèdia
                    new { ModulID = 6, PrerequisitID = 3 },   // Accés a dades ← Programació
                    new { ModulID = 6, PrerequisitID = 2 },   // Accés a dades ← Bases de dades
                    new { ModulID = 7, PrerequisitID = 3 },   // Interfícies ← Programació
                    new { ModulID = 9, PrerequisitID = 6 }    // Serveis i processos ← Accés a dades
                ));

        // Relació N-N entre Professor i Modul. No caldria configurar-la (EF crea la taula
        // intermèdia tot sol), però li posem nom per poder-hi fer el seed.
        modelBuilder.Entity<Professor>()
            .HasMany(p => p.Moduls)
            .WithMany(m => m.Professors)
            .UsingEntity<Dictionary<string, object>>(
                "ProfessorModul",
                r => r.HasOne<Modul>().WithMany().HasForeignKey("Codi"),
                l => l.HasOne<Professor>().WithMany().HasForeignKey("ProfessorID"),
                j => j.HasData(
                    new { ProfessorID = 1, Codi = 3 },
                    new { ProfessorID = 1, Codi = 6 },
                    new { ProfessorID = 2, Codi = 2 },
                    new { ProfessorID = 2, Codi = 10 },
                    new { ProfessorID = 3, Codi = 7 }
                ));

        Seed(modelBuilder);
    }

    // ============================================================
    // SEED: dades inicials. EnsureCreated() les insereix en crear la BD.
    // ============================================================
    // - Les claus primàries i foranes s'escriuen a mà.
    // - No s'hi poden posar navegacions (Curs = dam), només ids (CursID = 1).
    // - Dates fixes, mai DateTime.Now.
    private static void Seed(ModelBuilder mb)
    {
        mb.Entity<Professor>().HasData(
            new Professor { ProfessorID = 1, nom = "Anna", cognom = "Puig", horesAssignades = 18 },
            new Professor { ProfessorID = 2, nom = "Jordi", cognom = "Vila", horesAssignades = 15 },
            new Professor { ProfessorID = 3, nom = "Laia", cognom = "Soler", horesAssignades = 12 });

        mb.Entity<Curs>().HasData(
            new Curs { CursID = 1, Cicle = CicleFormatiu.DAM, Any = 2025, Actiu = true, ProfessorID = 1 },
            new Curs { CursID = 2, Cicle = CicleFormatiu.ASIX, Any = 2025, Actiu = true, ProfessorID = 2 },
            new Curs { CursID = 3, Cicle = CicleFormatiu.DAMVI, Any = 2024, Actiu = false });

        var setembre = new DateTime(2025, 9, 15);
        mb.Entity<Modul>().HasData(
            new Modul { Codi = 1, nom = "Sistemes informàtics", horesSetmana = 5, dataInici = setembre, CursID = 1 },
            new Modul { Codi = 2, nom = "Bases de dades", horesSetmana = 6, dataInici = setembre, CursID = 1 },
            new Modul { Codi = 3, nom = "Programació", horesSetmana = 8, dataInici = setembre, CursID = 1 },
            new Modul { Codi = 4, nom = "Llenguatges de marques", horesSetmana = 4, dataInici = setembre, CursID = 1 },
            new Modul { Codi = 6, nom = "Accés a dades", horesSetmana = 6, dataInici = setembre, CursID = 1 },
            new Modul { Codi = 7, nom = "Desenvolupament d'interfícies", horesSetmana = 6, dataInici = setembre, CursID = 1 },
            new Modul { Codi = 9, nom = "Programació de serveis i processos", horesSetmana = 4, dataInici = setembre, CursID = 1 },
            new Modul { Codi = 10, nom = "Implantació de sistemes operatius", horesSetmana = 7, dataInici = setembre, CursID = 2 },
            new Modul { Codi = 11, nom = "Planificació i administració de xarxes", horesSetmana = 6, dataInici = setembre, CursID = 2 });
    }
}
