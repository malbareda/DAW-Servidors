using SuperMarianoBros;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

//1. REGISTRAMOS LO QUE ASP.NET TIENE QUE SABER CREAR
//El contexto (la configuracion esta en MarianoContext.OnConfiguring)
builder.Services.AddDbContext<MarianoContext>();
//Los services. Scoped = uno nuevo por cada peticion
//builder.Services.AddScoped<GoombaService>();
//builder.Services.AddScoped<CastilloService>();
//builder.Services.AddScoped<ReyService>();

builder.Services.AddControllers()
    .AddJsonOptions(o =>
    {
        //Castillo -> Goombas -> Castillo -> Goombas... Con IgnoreCycles, cuando vuelve
        //a un objeto que ya ha escrito pone null y no entra en bucle infinito.
        //OJO: con lazy loading, al convertir a JSON se cargan TODAS las relaciones.
        o.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        //Los enums salen como texto ("DORADO") y no como numero (1)
        o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

//CORS: el navegador NO deja que una web (React en localhost:5173) llame a una API
//que esta en otro puerto (localhost:5080)... a no ser que la API diga que le deja.
//Swagger y el .http no son un navegador, por eso alli funciona aunque no haya CORS.
builder.Services.AddCors(o => o.AddPolicy("frontend", p => p
    .WithOrigins("http://localhost:5173")   //solo esta web
    .AllowAnyHeader()                       //cualquier cabecera (Content-Type...)
    .AllowAnyMethod()));                    //GET, POST, PUT, DELETE...

//Swagger: la web para probar la API en /swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

//2. CREAMOS LA BD (con el seed) si no existe
using (var scope = app.Services.CreateScope())
{
    var ctx = scope.ServiceProvider.GetRequiredService<MarianoContext>();
    //ctx.Database.EnsureDeleted();   //descomenta para empezar de cero
    ctx.Database.EnsureCreated();
}

//3. ARRANCAMOS
app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("frontend");
app.MapControllers();
app.Run();