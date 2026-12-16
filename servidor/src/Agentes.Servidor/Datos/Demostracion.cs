using System.Text.Json;
using System.Text.RegularExpressions;
using Agentes.Servidor.Seguridad;
using Agentes.Servidor.Servicios;
using Microsoft.EntityFrameworkCore;

namespace Agentes.Servidor.Datos;

/// <summary>Carga los documentos y encargos de la carpeta de demostración si la base de datos está vacía.</summary>
public static partial class Demostracion
{
    private record EncargoDemo(string De, string Para, string Producto, string Asunto, string Detalle, string? Tipo, int? Version);

    public static async Task Cargar(IServiceProvider servicios, string carpeta)
    {
        var db = servicios.GetRequiredService<BaseDatos>();
        if (await db.Versiones.AnyAsync()) return;

        var configuracion = servicios.GetRequiredService<Configuracion>();
        var documentos = servicios.GetRequiredService<ServicioDocumentos>();
        var encargos = servicios.GetRequiredService<ServicioEncargos>();
        var calidad = configuracion.Personas.First(p => p.Departamento == Configuracion.Calidad).Nombre;

        foreach (var archivo in Directory.GetFiles(Path.Combine(carpeta, "documentos"), "*.md").Order())
        {
            var nombre = NombreArchivo().Match(Path.GetFileNameWithoutExtension(archivo));
            var documento = configuracion.Documento(nombre.Groups["tipo"].Value);
            var contenido = await File.ReadAllTextAsync(archivo);
            var autor = configuracion.Personas.First(p => p.Departamento == documento.Dueno).Nombre;
            var fecha = DateTime.SpecifyKind(DateTime.Parse(Fecha().Match(contenido).Groups[1].Value), DateTimeKind.Utc);
            var version = new VersionDocumento
            {
                Tipo = documento.Tipo, Producto = nombre.Groups["producto"].Value, Numero = int.Parse(nombre.Groups["numero"].Value),
                Estado = Cabecera.LeerEstado(contenido), Contenido = contenido, Autor = autor, Modificada = fecha
            };
            if (version.Estado is EstadoVersion.Liberada or EstadoVersion.Obsoleta) (version.LiberadaPor, version.LiberadaEl) = (calidad, fecha);
            db.Versiones.Add(version);
            await db.SaveChangesAsync();
            if (version.Estado == EstadoVersion.EnRevision) documentos.PedirRevision(version, documento, autor);
        }

        foreach (var e in JsonSerializer.Deserialize<EncargoDemo[]>(await File.ReadAllTextAsync(Path.Combine(carpeta, "encargos.json")), JsonSerializerOptions.Web)!)
        {
            var persona = configuracion.Personas.First(p => p.Departamento == e.De);
            var sesion = new Sesion(persona.Nombre, persona.Departamento, Sesion.Agente, false);
            var enlazada = e.Tipo is null ? null : await documentos.Leer(sesion, e.Tipo, e.Producto, e.Version);
            await encargos.Crear(sesion, e.Para, e.Producto, e.Asunto, e.Detalle, enlazada?.Id);
        }
        await db.SaveChangesAsync();
    }

    [GeneratedRegex(@"^(?<tipo>.+)-(?<producto>[^-]+)-v(?<numero>\d+)$")]
    private static partial Regex NombreArchivo();

    [GeneratedRegex(@"^\| Fecha \| (\S+) \|", RegexOptions.Multiline)]
    private static partial Regex Fecha();
}
