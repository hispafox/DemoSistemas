using Agentes.Servidor.Datos;
using Agentes.Servidor.Servicios;

namespace Agentes.Servidor.Tests;

public class EncargosTests : IDisposable
{
    private readonly Servidor _servidor = new();
    public void Dispose() => _servidor.Dispose();

    private Task<T> Encargos<T>(Func<ServicioEncargos, Task<T>> accion) => _servidor.Con(accion);
    private Task<Encargo> Nuevo() => Encargos(e => e.Crear(Servidor.Persona("mecanica"), "software", "s200", "Asunto", "Detalle", null));

    [Fact]
    public async Task Si_falta_informacion_la_respuesta_del_remitente_lo_reabre()
    {
        var id = (await Nuevo()).Id;
        await Encargos(e => e.Responder(Servidor.Persona("software"), id, "¿De qué versión?", EstadoEncargo.FaltaInformacion));
        var encargo = await Encargos(e => e.Responder(Servidor.Persona("mecanica"), id, "De la 2.4.0", null));
        Assert.Equal((EstadoEncargo.Pendiente, 3), (encargo.Estado, encargo.Mensajes.Count));
    }

    [Fact]
    public async Task El_remitente_no_cambia_el_estado()
    {
        var id = (await Nuevo()).Id;
        await Assert.ThrowsAsync<ErrorDeNegocio>(() => Encargos(e => e.Responder(Servidor.Persona("mecanica"), id, "Cerrado", EstadoEncargo.Terminado)));
    }

    [Fact]
    public async Task Un_encargo_cerrado_no_admite_respuestas()
    {
        var id = (await Nuevo()).Id;
        await Encargos(e => e.Responder(Servidor.Persona("software"), id, "Hecho", EstadoEncargo.Terminado));
        await Assert.ThrowsAsync<ErrorDeNegocio>(() => Encargos(e => e.Responder(Servidor.Persona("software"), id, "Otra cosa", null)));
    }

    [Fact]
    public async Task Un_agente_no_puede_cerrar_una_revision()
    {
        var revision = (await Encargos(e => e.Listar(Servidor.Persona("electronica"), true, false))).First(e => e.EsRevision);
        var error = await Assert.ThrowsAsync<ErrorDeNegocio>(() => Encargos(e => e.Responder(Servidor.Persona("electronica"), revision.Id, "Conforme", EstadoEncargo.Terminado)));
        Assert.Contains("en el panel", error.Message);
    }

    [Theory]
    [InlineData("mecanica")]
    [InlineData("marketing")]
    public async Task El_destinatario_tiene_que_ser_otro_departamento(string para) =>
        await Assert.ThrowsAsync<ErrorDeNegocio>(() => Encargos(e => e.Crear(Servidor.Persona("mecanica"), para, "s200", "Asunto", "Detalle", null)));
}
