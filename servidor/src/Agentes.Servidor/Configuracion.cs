namespace Agentes.Servidor;

/// <summary>Un documento de interfaz: quién lo redacta y qué departamentos tienen que dar su conforme.</summary>
public record TipoDocumento(string Tipo, string Nombre, string Dueno, string[] Dependen);

public record Departamento(string Id, string Nombre);

/// <summary>
/// Cada persona tiene dos claves: una para su agente (servidores MCP) y otra para ella (panel).
/// Así el agente no puede dar conformes ni liberar versiones en su nombre.
/// </summary>
public record Persona(string Nombre, string Departamento, string ClaveAgente, string ClavePanel, bool Admin = false);

public class Configuracion
{
    /// <summary>Departamento que revisa y libera las versiones.</summary>
    public const string Calidad = "calidad";

    public string BaseDatos { get; set; } = "agentes.db";

    /// <summary>Carpeta con los datos de demostración. Vacía, no se carga ninguno.</summary>
    public string? CarpetaDemo { get; set; }

    public List<Departamento> Departamentos { get; set; } = [];
    public List<TipoDocumento> Documentos { get; set; } = [];
    public List<Persona> Personas { get; set; } = [];

    public TipoDocumento Documento(string tipo) =>
        Documentos.FirstOrDefault(d => d.Tipo == tipo)
        ?? throw new ErrorDeNegocio($"No existe el tipo de documento '{tipo}'. Tipos válidos: {string.Join(", ", Documentos.Select(d => d.Tipo))}.");

    public string NombreDepartamento(string id) =>
        Departamentos.FirstOrDefault(d => d.Id == id)?.Nombre
        ?? throw new ErrorDeNegocio($"No existe el departamento '{id}'. Departamentos válidos: {string.Join(", ", Departamentos.Select(d => d.Id))}.");

    /// <summary>Departamentos que reciben la petición de revisión: los que dependen del documento y calidad.</summary>
    public IEnumerable<string> Revisores(TipoDocumento documento) => documento.Dependen.Append(Calidad).Distinct().Where(d => d != documento.Dueno);
}

/// <summary>Una regla del sistema impide la operación. El mensaje llega tal cual al agente o al panel.</summary>
public class ErrorDeNegocio(string mensaje) : Exception(mensaje);
