using Agentes.Servidor.Datos;
using Agentes.Servidor.Seguridad;
using Microsoft.EntityFrameworkCore;

namespace Agentes.Servidor.Servicios;

/// <summary>Documentos de interfaz: quién puede leer, redactar, dar su conforme y liberar.</summary>
public class ServicioDocumentos(BaseDatos db, Configuracion configuracion, ServicioEncargos encargos, TimeProvider reloj)
{
    public bool PuedeLeer(string departamento, VersionDocumento version)
    {
        var documento = configuracion.Documento(version.Tipo);
        if (departamento == documento.Dueno || version.Estado == EstadoVersion.Liberada) return true;
        return version.Estado switch
        {
            EstadoVersion.EnRevision => configuracion.Revisores(documento).Contains(departamento),
            EstadoVersion.Obsoleta => departamento == Configuracion.Calidad,
            _ => false
        };
    }

    public async Task<List<VersionDocumento>> Buscar(Sesion sesion, string? producto = null, string? tipo = null)
    {
        if (tipo is not null) configuracion.Documento(tipo);
        producto = Normalizar(producto);
        var versiones = await db.Versiones.Include(v => v.Conformes)
            .Where(v => (producto == null || v.Producto == producto) && (tipo == null || v.Tipo == tipo))
            .OrderBy(v => v.Producto).ThenBy(v => v.Tipo).ThenByDescending(v => v.Numero).ToListAsync();
        return versiones.Where(v => PuedeLeer(sesion.Departamento, v)).ToList();
    }

    /// <summary>Sin número, devuelve la liberada, que es con la que se trabaja.</summary>
    public async Task<VersionDocumento> Leer(Sesion sesion, string tipo, string producto, int? numero = null)
    {
        var visibles = await Buscar(sesion, producto, tipo);
        var version = numero is null ? visibles.FirstOrDefault(v => v.Estado == EstadoVersion.Liberada) : visibles.FirstOrDefault(v => v.Numero == numero);
        if (version is not null) return version;

        var otras = visibles.Count == 0 ? "No hay ninguna versión que puedas leer." : $"Puedes leer: {string.Join(", ", visibles.Select(v => $"{v.Numero} ({Cabecera.Texto(v.Estado)})"))}.";
        throw new ErrorDeNegocio(numero is null
            ? $"'{tipo}' de {producto} no tiene ninguna versión liberada. {otras}"
            : $"No puedes leer la versión {numero} de '{tipo}' de {producto}, o no existe. {otras}");
    }

    public async Task<VersionDocumento> Leer(Sesion sesion, int id)
    {
        var version = await db.Versiones.Include(v => v.Conformes).FirstOrDefaultAsync(v => v.Id == id);
        return version is not null && PuedeLeer(sesion.Departamento, version) ? version : throw new ErrorDeNegocio("Esa versión no existe o no puedes leerla.");
    }

    /// <summary>Crea la versión siguiente o actualiza el borrador abierto.</summary>
    public async Task<VersionDocumento> GuardarBorrador(Sesion sesion, string tipo, string producto, string contenido)
    {
        ExigirDueno(sesion, tipo);
        producto = Normalizar(producto) ?? throw new ErrorDeNegocio("Falta el producto.");
        if (string.IsNullOrWhiteSpace(contenido)) throw new ErrorDeNegocio("El documento está vacío.");

        var ultima = await Ultima(tipo, producto);
        if (ultima?.Estado == EstadoVersion.EnRevision)
            await DevolverABorrador(ultima, sesion, "Su dueño la ha retirado para cambiarla.");
        if (ultima is null || ultima.Estado != EstadoVersion.Borrador)
        {
            ultima = new() { Tipo = tipo, Producto = producto, Numero = (ultima?.Numero ?? 0) + 1, Contenido = "", Autor = sesion.Nombre };
            db.Versiones.Add(ultima);
        }

        ultima.Contenido = Cabecera.Poner(contenido, ultima.Numero, ultima.Estado);
        ultima.Autor = sesion.Nombre;
        ultima.Modificada = Ahora;
        await db.SaveChangesAsync();
        return ultima;
    }

    /// <summary>Pide el conforme a cada departamento que depende del documento, y la revisión a calidad.</summary>
    public async Task<VersionDocumento> EnviarARevision(Sesion sesion, string tipo, string producto)
    {
        var documento = ExigirDueno(sesion, tipo);
        var version = await Ultima(tipo, Normalizar(producto)!);
        if (version?.Estado != EstadoVersion.Borrador) throw new ErrorDeNegocio($"No hay ningún borrador de '{tipo}' de {producto}. Guárdalo antes.");

        CambiarEstado(version, EstadoVersion.EnRevision);
        PedirRevision(version, documento, sesion.Nombre);
        await db.SaveChangesAsync();
        return version;
    }

    internal void PedirRevision(VersionDocumento version, TipoDocumento documento, string creador)
    {
        foreach (var revisor in configuracion.Revisores(documento))
        {
            var daConforme = documento.Dependen.Contains(revisor);
            encargos.Nuevo(documento.Dueno, creador, revisor, version.Producto,
                $"{(daConforme ? "Dar conforme a" : "Revisar para liberar")} {documento.Nombre}, versión {version.Numero}",
                daConforme ? "Revisad si el cambio os afecta. El conforme lo da una persona en el panel." : "Comprobad la versión. La libera una persona de calidad en el panel cuando estén todos los conformes.",
                version.Id, esRevision: true);
        }
    }

    public async Task<VersionDocumento> DarConforme(Sesion sesion, int id)
    {
        var (version, documento) = await EnRevision(sesion, id);
        if (!documento.Dependen.Contains(sesion.Departamento)) throw new ErrorDeNegocio($"{documento.Nombre} no necesita el conforme de {configuracion.NombreDepartamento(sesion.Departamento)}.");
        if (version.Conformes.Any(c => c.Departamento == sesion.Departamento)) throw new ErrorDeNegocio("Tu departamento ya ha dado su conforme a esta versión.");

        version.Conformes.Add(new() { Departamento = sesion.Departamento, Persona = sesion.Nombre, Fecha = Ahora });
        if (sesion.Departamento != Configuracion.Calidad)
            await encargos.CerrarRevisiones(id, sesion, EstadoEncargo.Terminado, "Conforme.", sesion.Departamento);
        await db.SaveChangesAsync();
        return version;
    }

    public async Task<VersionDocumento> PedirCambios(Sesion sesion, int id, string motivo)
    {
        var (version, documento) = await EnRevision(sesion, id);
        if (!configuracion.Revisores(documento).Contains(sesion.Departamento)) throw new ErrorDeNegocio("Solo pueden pedir cambios los departamentos que revisan la versión.");
        if (string.IsNullOrWhiteSpace(motivo)) throw new ErrorDeNegocio("Explica qué hay que cambiar.");

        await DevolverABorrador(version, sesion, $"Se han pedido cambios: {motivo}");
        encargos.Nuevo(sesion.Departamento, sesion.Nombre, documento.Dueno, version.Producto, $"Cambios en {documento.Nombre}, versión {version.Numero}", motivo, version.Id, esRevision: false);
        await db.SaveChangesAsync();
        return version;
    }

    /// <summary>La liberada anterior queda obsoleta y se avisa a los departamentos que dependen del documento.</summary>
    public async Task<VersionDocumento> Liberar(Sesion sesion, int id)
    {
        if (sesion.Departamento != Configuracion.Calidad) throw new ErrorDeNegocio("Solo una persona de calidad puede liberar una versión.");
        var (version, documento) = await EnRevision(sesion, id);
        var faltan = Faltan(version);
        if (faltan.Count > 0) throw new ErrorDeNegocio($"Faltan conformes: {string.Join(", ", faltan.Select(configuracion.NombreDepartamento))}.");

        foreach (var anterior in await db.Versiones.Where(v => v.Tipo == version.Tipo && v.Producto == version.Producto && v.Estado == EstadoVersion.Liberada).ToListAsync())
            CambiarEstado(anterior, EstadoVersion.Obsoleta);

        CambiarEstado(version, EstadoVersion.Liberada);
        version.LiberadaPor = sesion.Nombre;
        version.LiberadaEl = Ahora;
        await encargos.CerrarRevisiones(id, sesion, EstadoEncargo.Terminado, "Versión liberada.");
        foreach (var departamento in documento.Dependen.Where(d => d != Configuracion.Calidad))
            encargos.Nuevo(Configuracion.Calidad, sesion.Nombre, departamento, version.Producto, $"Liberada: {documento.Nombre}, versión {version.Numero}",
                "Sustituye a la anterior. Mirad en su tabla de cambios qué os afecta.", version.Id, esRevision: false);
        await db.SaveChangesAsync();
        return version;
    }

    public List<string> Faltan(VersionDocumento version) =>
        configuracion.Documento(version.Tipo).Dependen.Except(version.Conformes.Select(c => c.Departamento)).ToList();

    private async Task DevolverABorrador(VersionDocumento version, Sesion sesion, string motivo)
    {
        CambiarEstado(version, EstadoVersion.Borrador);
        version.Conformes.Clear();
        await encargos.CerrarRevisiones(version.Id, sesion, EstadoEncargo.Rechazado, motivo);
    }

    private async Task<(VersionDocumento, TipoDocumento)> EnRevision(Sesion sesion, int id)
    {
        var version = await Leer(sesion, id);
        return version.Estado == EstadoVersion.EnRevision
            ? (version, configuracion.Documento(version.Tipo))
            : throw new ErrorDeNegocio($"La versión {version.Numero} no está en revisión: su estado es {Cabecera.Texto(version.Estado)}.");
    }

    private TipoDocumento ExigirDueno(Sesion sesion, string tipo)
    {
        var documento = configuracion.Documento(tipo);
        return documento.Dueno == sesion.Departamento
            ? documento
            : throw new ErrorDeNegocio($"{documento.Nombre} es de {configuracion.NombreDepartamento(documento.Dueno)}. Créale un encargo para pedir el cambio.");
    }

    private Task<VersionDocumento?> Ultima(string tipo, string producto) =>
        db.Versiones.Include(v => v.Conformes).Where(v => v.Tipo == tipo && v.Producto == producto).OrderByDescending(v => v.Numero).FirstOrDefaultAsync();

    private void CambiarEstado(VersionDocumento version, EstadoVersion estado)
    {
        version.Estado = estado;
        version.Contenido = Cabecera.Poner(version.Contenido, version.Numero, estado);
        version.Modificada = Ahora;
    }

    private DateTime Ahora => reloj.GetUtcNow().UtcDateTime;

    private static string? Normalizar(string? producto) => string.IsNullOrWhiteSpace(producto) ? null : producto.Trim().ToLowerInvariant();
}
