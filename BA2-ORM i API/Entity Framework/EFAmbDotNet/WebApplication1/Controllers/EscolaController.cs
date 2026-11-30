using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers;

// ============================================================
// CLASSE BASE DELS CONTROLADORS: QUI FA LA PETICIÓ?
// ============================================================
// No hi ha login: el client diu qui és amb una capçalera pròpia, X-Professor-Id.
// - Peticions que ESCRIUEN (POST, PUT, PATCH, DELETE): obligatòria → 401 si falta.
// - Consultes (GET): no cal.
// Ho posem en una classe base perquè tots els controladors ho facin igual.
[ApiController]
public abstract class EscolaController(ProfessorService professors) : ControllerBase
{
    protected int ProfessorObligatori() =>
        ProfessorOpcional()
        ?? throw new NoIdentificatException(
            "Cal la capçalera X-Professor-Id amb un professor existent");

    // Mai dona error: si la capçalera falta, no és un número o el professor no existeix → null
    protected int? ProfessorOpcional() =>
        int.TryParse(Request.Headers["X-Professor-Id"], out int id) && professors.Existeix(id)
            ? id
            : null;
}
