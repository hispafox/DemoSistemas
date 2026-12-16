using Agentes.Servidor;
using Agentes.Servidor.Datos;
using Agentes.Servidor.Mcp;
using Agentes.Servidor.Panel;
using Agentes.Servidor.Seguridad;
using Agentes.Servidor.Servicios;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var configuracion = builder.Configuration.GetSection("Sistema").Get<Configuracion>()!;
var raiz = builder.Environment.ContentRootPath;
var archivoBd = Path.GetFullPath(configuracion.BaseDatos, raiz);
Directory.CreateDirectory(Path.GetDirectoryName(archivoBd)!);

builder.Services.AddSingleton(configuracion);
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<Registro>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddDbContext<BaseDatos>(opciones => opciones.UseSqlite($"Data Source={archivoBd}"));
builder.Services.AddScoped<ServicioEncargos>();
builder.Services.AddScoped<ServicioDocumentos>();
builder.Services.AddServidoresMcp();
builder.Services.AddProblemDetails();

builder.Services.AddAuthentication(AutenticacionPorClave.Esquema)
    .AddScheme<AuthenticationSchemeOptions, AutenticacionPorClave>(AutenticacionPorClave.Esquema, null);
builder.Services.AddAuthorizationBuilder()
    .AddPolicy(Sesion.Agente, p => p.RequireClaim("origen", Sesion.Agente))
    .AddPolicy(Sesion.Panel, p => p.RequireClaim("origen", Sesion.Panel));

var app = builder.Build();

await using (var ambito = app.Services.CreateAsyncScope())
{
    await ambito.ServiceProvider.GetRequiredService<BaseDatos>().Database.EnsureCreatedAsync();
    if (!string.IsNullOrEmpty(configuracion.CarpetaDemo))
        await Demostracion.Cargar(ambito.ServiceProvider, Path.GetFullPath(configuracion.CarpetaDemo, raiz));
}

// Sin redirección de HTTP a HTTPS: en una redirección el cliente pierde la cabecera Authorization.
app.UseAuthentication();
app.UseAuthorization();

foreach (var servidor in ServidorMcp.Todos) app.MapMcp(servidor.Ruta).RequireAuthorization(Sesion.Agente);
app.MapPanel();
app.MapGet("/salud", () => "ok");

app.Run();

public partial class Program;
