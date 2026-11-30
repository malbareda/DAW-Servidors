using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1;

// ============================================================
// UN SOL LLOC PER TRADUIR EXCEPCIONS A CODIS HTTP
// ============================================================
// Quan un servei llança una excepció i ningú la captura, ASP.NET crida aquest gestor
// (registrat amb AddExceptionHandler + UseExceptionHandler al Program.cs).
// La resposta surt en format ProblemDetails (application/problem+json):
// { "type": "...", "title": "No trobat", "status": 404, "detail": "No existeix el curs 99" }
public class GestorExcepcions(IProblemDetailsService problemes) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext http, Exception ex, CancellationToken ct)
    {
        var (status, titol) = ex switch
        {
            DadesInvalidesException => (400, "Dades invàlides"),
            NoIdentificatException => (401, "No identificat"),
            NoTrobatException => (404, "No trobat"),
            ConflicteException => (409, "Conflicte"),
            _ => (500, "Error intern")
        };

        http.Response.StatusCode = status;
        return await problemes.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = http,
            Exception = ex,
            ProblemDetails = new ProblemDetails
            {
                Status = status,
                Title = titol,
                Type = $"https://httpstatuses.io/{status}",
                // Un error 500 no explica res de dins (podria revelar detalls interns)
                Detail = status == 500 ? null : ex.Message
            }
        });
    }
}
