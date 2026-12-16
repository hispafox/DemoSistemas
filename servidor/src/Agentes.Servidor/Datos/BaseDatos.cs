using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Agentes.Servidor.Datos;

[JsonConverter(typeof(JsonStringEnumConverter<EstadoVersion>))]
public enum EstadoVersion { Borrador, EnRevision, Liberada, Obsoleta }

[JsonConverter(typeof(JsonStringEnumConverter<EstadoEncargo>))]
public enum EstadoEncargo { Pendiente, EnCurso, FaltaInformacion, Terminado, Rechazado }

public class VersionDocumento
{
    public int Id { get; set; }
    public required string Tipo { get; set; }
    public required string Producto { get; set; }
    public int Numero { get; set; }
    public EstadoVersion Estado { get; set; }
    public required string Contenido { get; set; }
    public required string Autor { get; set; }
    public DateTime Modificada { get; set; }
    public string? LiberadaPor { get; set; }
    public DateTime? LiberadaEl { get; set; }
    public List<Conforme> Conformes { get; set; } = [];
}

public class Conforme
{
    public int Id { get; set; }
    public int VersionDocumentoId { get; set; }
    public required string Departamento { get; set; }
    public required string Persona { get; set; }
    public DateTime Fecha { get; set; }
}

public class Encargo
{
    public int Id { get; set; }
    public required string De { get; set; }
    public required string Para { get; set; }
    public required string Creador { get; set; }
    public required string Producto { get; set; }
    public required string Asunto { get; set; }
    public EstadoEncargo Estado { get; set; }
    public DateTime Creado { get; set; }

    /// <summary>Documento enlazado. Se guarda el enlace, nunca una copia.</summary>
    public int? VersionDocumentoId { get; set; }
    public VersionDocumento? VersionDocumento { get; set; }

    /// <summary>Lo creó el servidor para pedir la revisión de una versión, y lo cierra él.</summary>
    public bool EsRevision { get; set; }

    public List<Mensaje> Mensajes { get; set; } = [];
}

public class Mensaje
{
    public int Id { get; set; }
    public int EncargoId { get; set; }
    public required string Departamento { get; set; }
    public required string Persona { get; set; }
    public required string Texto { get; set; }
    public DateTime Fecha { get; set; }
}

/// <summary>Cada acción sobre el sistema, venga de un agente o del panel.</summary>
public class Anotacion
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
    public required string Persona { get; set; }
    public required string Departamento { get; set; }
    public required string Origen { get; set; }
    public required string Accion { get; set; }
    public required string Detalle { get; set; }
    public bool Correcta { get; set; }
}

public class HerramientaApagada
{
    public required string Nombre { get; set; }
}

/// <summary>SQLite no guarda la zona horaria. Todas las fechas son UTC y así tienen que salir.</summary>
public class FechaUtc() : ValueConverter<DateTime, DateTime>(f => f, f => DateTime.SpecifyKind(f, DateTimeKind.Utc));

public class BaseDatos(DbContextOptions<BaseDatos> opciones) : DbContext(opciones)
{
    public DbSet<VersionDocumento> Versiones => Set<VersionDocumento>();
    public DbSet<Encargo> Encargos => Set<Encargo>();
    public DbSet<Anotacion> Registro => Set<Anotacion>();
    public DbSet<HerramientaApagada> HerramientasApagadas => Set<HerramientaApagada>();

    protected override void ConfigureConventions(ModelConfigurationBuilder convenciones)
    {
        convenciones.Properties<DateTime>().HaveConversion<FechaUtc>();
        convenciones.Properties<EstadoVersion>().HaveConversion<string>();
        convenciones.Properties<EstadoEncargo>().HaveConversion<string>();
    }

    protected override void OnModelCreating(ModelBuilder modelo)
    {
        modelo.Entity<VersionDocumento>().HasIndex(v => new { v.Tipo, v.Producto, v.Numero }).IsUnique();
        modelo.Entity<Conforme>().HasIndex(c => new { c.VersionDocumentoId, c.Departamento }).IsUnique();
        modelo.Entity<HerramientaApagada>().HasKey(h => h.Nombre);
    }
}
