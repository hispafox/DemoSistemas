using System.Text.RegularExpressions;
using Agentes.Servidor.Datos;

namespace Agentes.Servidor.Servicios;

/// <summary>
/// Los documentos llevan su versión y su estado en una tabla al principio. Quien manda es el servidor,
/// así que esas dos filas se reescriben cada vez que cambian.
/// </summary>
public static partial class Cabecera
{
    public static string Poner(string contenido, int numero, EstadoVersion estado) =>
        FilaEstado().Replace(FilaVersion().Replace(contenido, $"| Versión | {numero} |", 1), $"| Estado | {Texto(estado)} |", 1);

    public static EstadoVersion LeerEstado(string contenido) =>
        Enum.GetValues<EstadoVersion>().FirstOrDefault(e => FilaEstado().Match(contenido).Value.Contains($"| {Texto(e)} |"));

    public static string Texto(EstadoVersion estado) => estado == EstadoVersion.EnRevision ? "En revisión" : estado.ToString();

    [GeneratedRegex(@"^\| Versión \|[^\r\n]*\|", RegexOptions.Multiline)]
    private static partial Regex FilaVersion();

    [GeneratedRegex(@"^\| Estado \|[^\r\n]*\|", RegexOptions.Multiline)]
    private static partial Regex FilaEstado();
}
