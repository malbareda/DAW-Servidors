using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using WebApplication1;

var builder = WebApplication.CreateBuilder(args);

// ============================================================
// 1. SERVEIS (injecció de dependències)
// ============================================================

// DbContext: un per petició. Sense opcions: la configuració és a ProvaContext.OnConfiguring
builder.Services.AddDbContext<ProvaContext>();

// Els nostres serveis. AddScoped = un per petició, igual que el context que reben.
builder.Services.AddScoped<CursService>();
builder.Services.AddScoped<ModulService>();
builder.Services.AddScoped<ProfessorService>();

builder.Services.AddControllers(o =>
        // Errors de validació amb el nom del camp JSON ("any", no "Any")
        o.ModelMetadataDetailsProviders.Add(new SystemTextJsonValidationMetadataProvider()))
    .AddJsonOptions(o =>
    {
        // Enums com a text ("DAM") en lloc de número (0). Les propietats ja surten en camelCase.
        o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());

        // Lazy loading: que els proxies d'EF respectin els [JsonIgnore] (vegeu JsonProxies.cs)
        o.JsonSerializerOptions.TypeInfoResolver = new DefaultJsonTypeInfoResolver
        {
            Modifiers = { JsonProxies.Arreglar }
        };
    });

// URLs en minúscules (la capçalera Location surt com a /api/cursos/4, no /api/Cursos/4)
builder.Services.AddRouting(o => o.LowercaseUrls = true);

// CORS: el navegador només deixa que el frontend (Vite, port 5173) cridi l'API si ho permetem
builder.Services.AddCors(o => o.AddPolicy("frontend", p => p
    .WithOrigins("http://localhost:5173")
    .AllowAnyHeader()      // inclou la capçalera pròpia X-Professor-Id
    .AllowAnyMethod()));

// Errors en format ProblemDetails, traduïts en un sol lloc
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GestorExcepcions>();

// Swagger: documentació i proves a http://localhost:5080/swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ============================================================
// 2. BASE DE DADES
// ============================================================
// EnsureCreated crea la BD (taules + seed) si no existeix.
// ⚠️ Si la BD ja existeix NO la toca: si canvies el model, l'has d'esborrar.
//    Descomenta EnsureDeleted, executa una vegada i torna-la a comentar.
using (var scope = app.Services.CreateScope())
{
    var ctx = scope.ServiceProvider.GetRequiredService<ProvaContext>();
    // ctx.Database.EnsureDeleted();
    ctx.Database.EnsureCreated();
}

// ============================================================
// 3. PIPELINE: per on passa cada petició (l'ordre importa)
// ============================================================
app.UseExceptionHandler();   // captura les excepcions i crida el GestorExcepcions
app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("frontend");
app.MapControllers();

app.Run();
