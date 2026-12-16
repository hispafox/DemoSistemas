using Agentes.Servidor.Datos;
using Agentes.Servidor.Mcp;
using Agentes.Servidor.Seguridad;
using Agentes.Servidor.Servicios;
using Microsoft.EntityFrameworkCore;
using ModelContextProtocol.Server;

namespace Agentes.Servidor.Panel;

public record DocumentoSubido(string Tipo, string Producto, string Contenido);
public record Motivo(string Texto);
public record RespuestaEncargo(string Texto, EstadoEncargo? Estado);
public record EstadoHerramienta(bool Activa);

/// <summary>API del panel. Aquí están las decisiones de las personas, que los agentes no tienen como herramienta.</summary>
public static class RutasPanel
{
    public static void MapPanel(this WebApplication app)
    {
        // Solo para la demostración: permite elegir persona en el panel sin escribir su clave.
        if (app.Environment.IsDevelopment())
            app.MapGet("/api/personas", (Configuracion c) => c.Personas.Select(p => new { p.Nombre, p.Departamento, NombreDepartamento = c.NombreDepartamento(p.Departamento), p.Admin, Clave = p.ClavePanel }));

        var api = app.MapGroup("/api").RequireAuthorization(Sesion.Panel).AddEndpointFilter(ErroresYRegistro);

        api.MapGet("/configuracion", (Configuracion c) => new { c.Departamentos, c.Documentos });

        api.MapGet("/versiones", async (HttpContext http, ServicioDocumentos documentos) =>
        {
            var sesion = Sesion.De(http.User);
            return (await documentos.Buscar(sesion)).Select(v => Ficha(v, sesion, documentos, http.RequestServices.GetRequiredService<Configuracion>()));
        });
        api.MapGet("/versiones/{id:int}", async (int id, HttpContext http, ServicioDocumentos documentos, Configuracion configuracion) =>
        {
            var sesion = Sesion.De(http.User);
            var version = await documentos.Leer(sesion, id);
            return new { Ficha = Ficha(version, sesion, documentos, configuracion), version.Contenido };
        });
        api.MapPost("/versiones", async (DocumentoSubido subido, HttpContext http, ServicioDocumentos d) =>
            new { (await d.GuardarBorrador(Sesion.De(http.User), subido.Tipo, subido.Producto, subido.Contenido)).Id }).WithName("subir_documento");
        api.MapPost("/versiones/{id:int}/revision", async (int id, HttpContext http, ServicioDocumentos d) =>
        {
            var sesion = Sesion.De(http.User);
            var version = await d.Leer(sesion, id);
            await d.EnviarARevision(sesion, version.Tipo, version.Producto);
        }).WithName("enviar_a_revision");
        api.MapPost("/versiones/{id:int}/conforme", async (int id, HttpContext http, ServicioDocumentos d) => { await d.DarConforme(Sesion.De(http.User), id); }).WithName("dar_conforme");
        api.MapPost("/versiones/{id:int}/cambios", async (int id, Motivo motivo, HttpContext http, ServicioDocumentos d) => { await d.PedirCambios(Sesion.De(http.User), id, motivo.Texto); }).WithName("pedir_cambios");
        api.MapPost("/versiones/{id:int}/liberar", async (int id, HttpContext http, ServicioDocumentos d) => { await d.Liberar(Sesion.De(http.User), id); }).WithName("liberar_version");

        api.MapGet("/encargos", async (bool recibidos, HttpContext http, ServicioEncargos encargos) =>
            (await encargos.Listar(Sesion.De(http.User), recibidos, incluirCerrados: true)).Select(e => new
            {
                e.Id, e.De, e.Para, e.Creador, e.Producto, e.Asunto, e.Estado, e.Creado, e.EsRevision,
                Documento = e.VersionDocumento is null ? null : new { e.VersionDocumento.Id, e.VersionDocumento.Tipo, e.VersionDocumento.Numero, e.VersionDocumento.Estado },
                Mensajes = e.Mensajes.OrderBy(m => m.Id).Select(m => new { m.Departamento, m.Persona, m.Fecha, m.Texto })
            }));
        api.MapPost("/encargos/{id:int}/respuesta", async (int id, RespuestaEncargo r, HttpContext http, ServicioEncargos e) => { await e.Responder(Sesion.De(http.User), id, r.Texto, r.Estado); }).WithName("responder_encargo");

        api.MapGet("/registro", (BaseDatos db) => db.Registro.OrderByDescending(r => r.Id).Take(200).ToListAsync());

        api.MapGet("/servidores", async (BaseDatos db, IEnumerable<McpServerTool> herramientas, Configuracion c) =>
        {
            var usos = await db.Registro.Where(r => r.Origen == Sesion.Agente).GroupBy(r => r.Accion)
                .Select(g => new { Accion = g.Key, Total = g.Count(), Fallos = g.Count(r => !r.Correcta), Ultima = g.Max(r => r.Fecha) }).ToDictionaryAsync(u => u.Accion);
            var apagadas = await db.HerramientasApagadas.Select(h => h.Nombre).ToListAsync();
            return ServidorMcp.Todos.Select(s => new
            {
                s.Nombre, s.Ruta, s.Instrucciones,
                Herramientas = s.Filtrar(herramientas).Select(h => h.ProtocolTool).OrderBy(h => h.Name).Select(h => new
                {
                    Nombre = h.Name, Descripcion = h.Description, SoloLectura = h.Annotations?.ReadOnlyHint == true, Activa = !apagadas.Contains(h.Name),
                    Usos = usos.GetValueOrDefault(h.Name)?.Total ?? 0, Fallos = usos.GetValueOrDefault(h.Name)?.Fallos ?? 0, Ultima = usos.GetValueOrDefault(h.Name)?.Ultima
                })
            });
        });
        api.MapPut("/herramientas/{nombre}", async (string nombre, EstadoHerramienta estado, HttpContext http, BaseDatos db, IEnumerable<McpServerTool> herramientas) =>
        {
            if (!Sesion.De(http.User).Admin) throw new ErrorDeNegocio("Solo un administrador puede activar o desactivar herramientas.");
            if (!herramientas.Any(h => h.ProtocolTool.Name == nombre)) throw new ErrorDeNegocio($"No existe la herramienta '{nombre}'.");
            var apagada = await db.HerramientasApagadas.FindAsync(nombre);
            if (estado.Activa && apagada is not null) db.Remove(apagada);
            if (!estado.Activa && apagada is null) db.Add(new HerramientaApagada { Nombre = nombre });
            await db.SaveChangesAsync();
        }).WithName("cambiar_herramienta");
    }

    private static object Ficha(VersionDocumento v, Sesion sesion, ServicioDocumentos documentos, Configuracion configuracion)
    {
        var documento = configuracion.Documento(v.Tipo);
        var faltan = v.Estado == EstadoVersion.EnRevision ? documentos.Faltan(v) : [];
        var enRevision = v.Estado == EstadoVersion.EnRevision;
        return new
        {
            v.Id, v.Tipo, documento.Nombre, documento.Dueno, v.Producto, v.Numero, v.Estado, v.Autor, v.Modificada, v.LiberadaPor, v.LiberadaEl,
            Conformes = v.Conformes.Select(c => new { c.Departamento, c.Persona, c.Fecha }), Faltan = faltan,
            PuedeEnviar = v.Estado == EstadoVersion.Borrador && sesion.Departamento == documento.Dueno,
            PuedeDarConforme = faltan.Contains(sesion.Departamento),
            PuedePedirCambios = enRevision && configuracion.Revisores(documento).Contains(sesion.Departamento),
            PuedeLiberar = enRevision && sesion.Departamento == Configuracion.Calidad && faltan.Count == 0
        };
    }

    /// <summary>Anota todo lo que cambia algo y convierte los errores de negocio en un 400 con su mensaje.</summary>
    private static async ValueTask<object?> ErroresYRegistro(EndpointFilterInvocationContext contexto, EndpointFilterDelegate siguiente)
    {
        var http = contexto.HttpContext;
        var anotar = !HttpMethods.IsGet(http.Request.Method);
        var registro = http.RequestServices.GetRequiredService<Registro>();
        var accion = http.GetEndpoint()?.Metadata.GetMetadata<IEndpointNameMetadata>()?.EndpointName ?? http.Request.Path;
        var detalle = string.Join(" ", contexto.Arguments.Where(a => a is DocumentoSubido or Motivo or RespuestaEncargo or EstadoHerramienta).Prepend(http.Request.Path.Value));
        try
        {
            var resultado = await siguiente(contexto);
            if (anotar) await registro.Anotar(Sesion.De(http.User), accion, detalle, true);
            return resultado;
        }
        catch (ErrorDeNegocio error)
        {
            if (anotar) await registro.Anotar(Sesion.De(http.User), accion, $"{error.Message} {detalle}", false);
            return Results.Problem(error.Message, statusCode: StatusCodes.Status400BadRequest);
        }
    }
}
