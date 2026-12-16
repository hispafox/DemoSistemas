using Agentes.Servidor.Datos;
using Agentes.Servidor.Seguridad;
using Microsoft.EntityFrameworkCore;

namespace Agentes.Servidor.Servicios;

/// <summary>Bandeja de encargos entre departamentos.</summary>
public class ServicioEncargos(BaseDatos db, Configuracion configuracion, TimeProvider reloj)
{
    private static readonly EstadoEncargo[] Abiertos = [EstadoEncargo.Pendiente, EstadoEncargo.EnCurso, EstadoEncargo.FaltaInformacion];

    public Task<List<Encargo>> Listar(Sesion sesion, bool recibidos, bool incluirCerrados) =>
        db.Encargos.Include(e => e.VersionDocumento).Include(e => e.Mensajes)
            .Where(e => recibidos ? e.Para == sesion.Departamento : e.De == sesion.Departamento)
            .Where(e => incluirCerrados || Abiertos.Contains(e.Estado))
            .OrderBy(e => e.Id).ToListAsync();

    public async Task<Encargo> Leer(Sesion sesion, int id)
    {
        var encargo = await db.Encargos.Include(e => e.VersionDocumento).Include(e => e.Mensajes).FirstOrDefaultAsync(e => e.Id == id);
        return encargo is not null && (encargo.De == sesion.Departamento || encargo.Para == sesion.Departamento)
            ? encargo
            : throw new ErrorDeNegocio($"No hay ningún encargo enc-{id} en la bandeja de {configuracion.NombreDepartamento(sesion.Departamento)}.");
    }

    public async Task<Encargo> Crear(Sesion sesion, string para, string producto, string asunto, string detalle, int? versionId)
    {
        configuracion.NombreDepartamento(para);
        if (para == sesion.Departamento) throw new ErrorDeNegocio("Un encargo es para otro departamento.");
        if (string.IsNullOrWhiteSpace(asunto) || string.IsNullOrWhiteSpace(detalle)) throw new ErrorDeNegocio("El encargo necesita asunto y detalle.");

        var encargo = Nuevo(sesion.Departamento, sesion.Nombre, para, producto, asunto, detalle, versionId, esRevision: false);
        await db.SaveChangesAsync();
        return encargo;
    }

    public async Task<Encargo> Responder(Sesion sesion, int id, string texto, EstadoEncargo? estado)
    {
        var encargo = await Leer(sesion, id);
        if (string.IsNullOrWhiteSpace(texto)) throw new ErrorDeNegocio("La respuesta no puede estar vacía.");
        if (!Abiertos.Contains(encargo.Estado)) throw new ErrorDeNegocio($"enc-{id} ya está cerrado. Crea un encargo nuevo si hace falta.");

        if (encargo.Para == sesion.Departamento)
        {
            if (encargo.EsRevision && estado is (EstadoEncargo.Terminado or EstadoEncargo.Rechazado))
                throw new ErrorDeNegocio($"enc-{id} pide la revisión de un documento: se cierra solo cuando una persona da su conforme, pide cambios o libera la versión en el panel.");
            encargo.Estado = estado ?? encargo.Estado;
        }
        else if (estado is not null)
            throw new ErrorDeNegocio("El estado lo cambia el departamento que recibe el encargo. Responde sin estado.");
        else if (encargo.Estado == EstadoEncargo.FaltaInformacion)
            encargo.Estado = EstadoEncargo.Pendiente;

        encargo.Mensajes.Add(Texto(sesion.Departamento, sesion.Nombre, texto));
        await db.SaveChangesAsync();
        return encargo;
    }

    internal Encargo Nuevo(string de, string creador, string para, string producto, string asunto, string detalle, int? versionId, bool esRevision)
    {
        var encargo = new Encargo
        {
            De = de, Para = para, Creador = creador, Producto = producto.Trim().ToLowerInvariant(), Asunto = asunto, Creado = Ahora,
            VersionDocumentoId = versionId, EsRevision = esRevision, Mensajes = [Texto(de, creador, detalle)]
        };
        db.Encargos.Add(encargo);
        return encargo;
    }

    /// <summary>Cierra las revisiones abiertas de una versión: todas, o solo la de un departamento.</summary>
    internal async Task CerrarRevisiones(int versionId, Sesion sesion, EstadoEncargo estado, string texto, string? soloDe = null)
    {
        foreach (var encargo in await db.Encargos.Where(e => e.VersionDocumentoId == versionId && e.EsRevision && Abiertos.Contains(e.Estado)
                                                             && (soloDe == null || e.Para == soloDe)).ToListAsync())
        {
            encargo.Estado = estado;
            encargo.Mensajes.Add(Texto(sesion.Departamento, sesion.Nombre, texto));
        }
    }

    private DateTime Ahora => reloj.GetUtcNow().UtcDateTime;

    private Mensaje Texto(string departamento, string persona, string texto) =>
        new() { Departamento = departamento, Persona = persona, Texto = texto, Fecha = Ahora };
}
