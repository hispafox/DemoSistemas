using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace Agentes.Servidor.Seguridad;

/// <summary>Quién hace la petición y por dónde entra.</summary>
public record Sesion(string Nombre, string Departamento, string Origen, bool Admin)
{
    public const string Agente = "agente";
    public const string Panel = "panel";

    public static Sesion De(ClaimsPrincipal usuario) => new(
        usuario.FindFirstValue(ClaimTypes.Name)!,
        usuario.FindFirstValue("departamento")!,
        usuario.FindFirstValue("origen")!,
        usuario.HasClaim("admin", "true"));
}

/// <summary>
/// Identidad por clave, solo para la demostración. En un entorno real se cambia por Entra ID
/// (AddMicrosoftIdentityWebApi) sin tocar el resto: los servicios solo conocen <see cref="Sesion"/>.
/// </summary>
public class AutenticacionPorClave(
    IOptionsMonitor<AuthenticationSchemeOptions> opciones, ILoggerFactory registro, UrlEncoder codificador, Configuracion configuracion)
    : AuthenticationHandler<AuthenticationSchemeOptions>(opciones, registro, codificador)
{
    public const string Esquema = "Clave";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var cabecera = Request.Headers.Authorization.ToString();
        if (!cabecera.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)) return Task.FromResult(AuthenticateResult.NoResult());

        var clave = cabecera["Bearer ".Length..].Trim();
        var persona = clave.Length == 0 ? null : configuracion.Personas.FirstOrDefault(p => p.ClaveAgente == clave || p.ClavePanel == clave);
        if (persona is null) return Task.FromResult(AuthenticateResult.Fail("Clave desconocida"));

        var identidad = new ClaimsIdentity(
        [
            new(ClaimTypes.Name, persona.Nombre),
            new("departamento", persona.Departamento),
            new("origen", persona.ClaveAgente == clave ? Sesion.Agente : Sesion.Panel),
            new("admin", persona.Admin ? "true" : "false")
        ], Esquema);
        return Task.FromResult(AuthenticateResult.Success(new(new(identidad), Esquema)));
    }
}
