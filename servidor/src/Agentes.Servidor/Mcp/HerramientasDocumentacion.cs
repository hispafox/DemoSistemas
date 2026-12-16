using System.ComponentModel;
using Agentes.Servidor.Datos;
using Agentes.Servidor.Seguridad;
using Agentes.Servidor.Servicios;
using ModelContextProtocol.Server;

namespace Agentes.Servidor.Mcp;

public record FichaVersion(string Tipo, string Producto, int Version, string Estado, string Autor, DateTime Modificada, IEnumerable<string> Conformes, IEnumerable<string> FaltanConformes, string? LiberadaPor);

public record VersionCompleta(FichaVersion Ficha, string Contenido);

[McpServerToolType]
public class HerramientasDocumentacion(ServicioDocumentos documentos, IHttpContextAccessor contexto)
{
    private Sesion Sesion => Sesion.De(contexto.HttpContext!.User);

    [McpServerTool(Name = "buscar_documentos", ReadOnly = true), Description("Lista las versiones de los documentos de interfaz que tu departamento puede leer, con su estado y sus conformes. Sin filtros, devuelve todas.")]
    public async Task<IEnumerable<FichaVersion>> Buscar(
        [Description("Producto, por ejemplo s200")] string? producto = null,
        [Description("Tipo: placa-conectores, carcasa-refrigeracion, senales-protocolos, plan-pruebas, versiones-compatibles o montaje-firmware")] string? tipo = null) =>
        (await documentos.Buscar(Sesion, producto, tipo)).Select(Ficha);

    [McpServerTool(Name = "leer_version", ReadOnly = true), Description("Devuelve un documento completo en Markdown. Sin número de versión, devuelve la liberada, que es la válida para trabajar.")]
    public async Task<VersionCompleta> LeerVersion(
        [Description("Tipo de documento")] string tipo,
        [Description("Producto, por ejemplo s200")] string producto,
        [Description("Número de versión. Omítelo para leer la liberada")] int? version = null)
    {
        var encontrada = await documentos.Leer(Sesion, tipo, producto, version);
        return new(Ficha(encontrada), encontrada.Contenido);
    }

    [McpServerTool(Name = "guardar_borrador", Destructive = false), Description("Guarda un documento de tu departamento como borrador. Crea la versión siguiente, o actualiza el borrador si ya hay uno. El servidor pone el número de versión y el estado. Si la versión estaba en revisión, la retira y anula sus conformes.")]
    public async Task<FichaVersion> GuardarBorrador(
        [Description("Tipo de documento")] string tipo,
        [Description("Producto, por ejemplo s200")] string producto,
        [Description("Documento completo en Markdown")] string contenido) =>
        Ficha(await documentos.GuardarBorrador(Sesion, tipo, producto, contenido));

    [McpServerTool(Name = "enviar_a_revision", Destructive = false), Description("Pasa a revisión el borrador de un documento de tu departamento. Crea un encargo para cada departamento que tiene que dar su conforme y otro para calidad. Hazlo solo cuando una persona de tu departamento lo haya pedido.")]
    public async Task<FichaVersion> EnviarARevision(
        [Description("Tipo de documento")] string tipo,
        [Description("Producto, por ejemplo s200")] string producto) =>
        Ficha(await documentos.EnviarARevision(Sesion, tipo, producto));

    private FichaVersion Ficha(VersionDocumento v) => new(v.Tipo, v.Producto, v.Numero, Cabecera.Texto(v.Estado), v.Autor, v.Modificada,
        v.Conformes.Select(c => $"{c.Departamento}: {c.Persona}, {c.Fecha:yyyy-MM-dd}"),
        v.Estado == EstadoVersion.EnRevision ? documentos.Faltan(v) : [], v.LiberadaPor);
}
