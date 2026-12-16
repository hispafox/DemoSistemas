using Agentes.Servidor.Datos;
using Agentes.Servidor.Servicios;
using Microsoft.EntityFrameworkCore;

namespace Agentes.Servidor.Tests;

public class DocumentosTests : IDisposable
{
    private const string Carcasa = "carcasa-refrigeracion";
    private readonly Servidor _servidor = new();
    public void Dispose() => _servidor.Dispose();

    private Task<T> Documentos<T>(Func<ServicioDocumentos, Task<T>> accion) => _servidor.Con(accion);
    private Task<ErrorDeNegocio> Falla(Func<ServicioDocumentos, Task<VersionDocumento>> accion) => Assert.ThrowsAsync<ErrorDeNegocio>(() => Documentos(accion));
    private Task<VersionDocumento> Version(string tipo, int numero) =>
        _servidor.Con<BaseDatos, VersionDocumento>(db => db.Versiones.Include(v => v.Conformes).SingleAsync(v => v.Tipo == tipo && v.Producto == "s200" && v.Numero == numero));
    private Task<List<Encargo>> Encargos(string para) => _servidor.Con<ServicioEncargos, List<Encargo>>(e => e.Listar(Servidor.Persona(para), recibidos: true, incluirCerrados: false));

    [Fact]
    public async Task Sin_numero_se_lee_la_liberada()
    {
        var version = await Documentos(d => d.Leer(Servidor.Persona("produccion"), Carcasa, "S200"));
        Assert.Equal((1, EstadoVersion.Liberada), (version.Numero, version.Estado));
    }

    [Theory]
    [InlineData("produccion", true)]
    [InlineData("calidad", true)]
    [InlineData("software", false)]
    public async Task Una_version_en_revision_solo_la_ven_quienes_la_revisan(string departamento, bool laVe)
    {
        var versiones = await Documentos(d => d.Buscar(Servidor.Persona(departamento), "s200", Carcasa));
        Assert.Equal(laVe, versiones.Any(v => v.Estado == EstadoVersion.EnRevision));
    }

    [Fact]
    public async Task Un_borrador_solo_lo_ve_su_dueno()
    {
        await Documentos(d => d.GuardarBorrador(Servidor.Persona("electronica"), "placa-conectores", "s200", "# Placa"));
        foreach (var departamento in new[] { "mecanica", "software", "calidad", "produccion" })
            Assert.DoesNotContain(await Documentos(d => d.Buscar(Servidor.Persona(departamento))), v => v.Estado == EstadoVersion.Borrador);
        Assert.Contains(await Documentos(d => d.Buscar(Servidor.Persona("electronica"))), v => v.Estado == EstadoVersion.Borrador);
    }

    [Fact]
    public async Task El_borrador_toma_el_numero_siguiente_y_el_servidor_pone_version_y_estado()
    {
        var texto = "# Placa\n\n| | |\n|---|---|\n| Versión | 99 |\n| Estado | Liberada |\n";
        var primera = await Documentos(d => d.GuardarBorrador(Servidor.Persona("electronica"), "placa-conectores", "s200", texto));
        var segunda = await Documentos(d => d.GuardarBorrador(Servidor.Persona("electronica"), "placa-conectores", "s200", texto + "Más"));
        Assert.Equal((4, 4), (primera.Numero, segunda.Numero));
        Assert.Contains("| Versión | 4 |\n| Estado | Borrador |", segunda.Contenido);
    }

    [Fact]
    public async Task Enviar_a_revision_crea_un_encargo_para_cada_revisor()
    {
        await Documentos(d => d.GuardarBorrador(Servidor.Persona("electronica"), "placa-conectores", "s200", "# Placa"));
        await Documentos(d => d.EnviarARevision(Servidor.Persona("electronica"), "placa-conectores", "s200"));
        foreach (var departamento in new[] { "mecanica", "software", "produccion", "calidad" })
            Assert.Contains(await Encargos(departamento), e => e.EsRevision && e.VersionDocumento!.Tipo == "placa-conectores");
        Assert.DoesNotContain(await Encargos("electronica"), e => e.VersionDocumento?.Tipo == "placa-conectores");
    }

    [Fact]
    public async Task No_se_libera_si_falta_un_conforme()
    {
        var id = (await Version(Carcasa, 2)).Id;
        await Documentos(d => d.DarConforme(Servidor.Persona("electronica"), id));
        Assert.Contains("Faltan conformes: Producción", (await Falla(d => d.Liberar(Servidor.Persona("calidad"), id))).Message);
    }

    [Fact]
    public async Task Solo_libera_calidad()
    {
        var id = (await Version(Carcasa, 2)).Id;
        Assert.Contains("Solo una persona de calidad", (await Falla(d => d.Liberar(Servidor.Persona("mecanica"), id))).Message);
    }

    [Fact]
    public async Task Con_todos_los_conformes_se_libera_y_la_anterior_queda_obsoleta()
    {
        var id = (await Version(Carcasa, 2)).Id;
        await Documentos(d => d.DarConforme(Servidor.Persona("electronica"), id));
        await Documentos(d => d.DarConforme(Servidor.Persona("produccion"), id));
        await Documentos(d => d.Liberar(Servidor.Persona("calidad"), id));

        var (anterior, nueva) = (await Version(Carcasa, 1), await Version(Carcasa, 2));
        Assert.Equal((EstadoVersion.Obsoleta, EstadoVersion.Liberada), (anterior.Estado, nueva.Estado));
        Assert.Contains("| Estado | Liberada |", nueva.Contenido);
        Assert.Equal("Persona de calidad", nueva.LiberadaPor);
        Assert.Contains(await Encargos("produccion"), e => e.Asunto.StartsWith("Liberada:"));
        Assert.DoesNotContain(await Encargos("calidad"), e => e.EsRevision);
    }

    [Fact]
    public async Task Pedir_cambios_devuelve_a_borrador_anula_conformes_y_avisa_al_dueno()
    {
        var id = (await Version(Carcasa, 2)).Id;
        await Documentos(d => d.DarConforme(Servidor.Persona("electronica"), id));
        await Documentos(d => d.PedirCambios(Servidor.Persona("produccion"), id, "El par no llega con nuestro útil"));

        var version = await Version(Carcasa, 2);
        Assert.Equal(EstadoVersion.Borrador, version.Estado);
        Assert.Empty(version.Conformes);
        Assert.Contains(await Encargos("mecanica"), e => e.Asunto.StartsWith("Cambios en") && e.Mensajes.Any(m => m.Texto.Contains("nuestro útil")));
        Assert.DoesNotContain(await Encargos("calidad"), e => e.EsRevision);
    }

    [Fact]
    public async Task Cambiar_una_version_en_revision_anula_sus_conformes()
    {
        var id = (await Version(Carcasa, 2)).Id;
        await Documentos(d => d.DarConforme(Servidor.Persona("electronica"), id));
        await Documentos(d => d.GuardarBorrador(Servidor.Persona("mecanica"), Carcasa, "s200", "# Otra cosa"));
        var version = await Version(Carcasa, 2);
        Assert.Equal((EstadoVersion.Borrador, 0), (version.Estado, version.Conformes.Count));
    }

    [Theory]
    [InlineData("software", "no existe o no puedes leerla")]
    [InlineData("calidad", "no necesita el conforme")]
    public async Task Solo_da_su_conforme_quien_depende_del_documento(string departamento, string mensaje)
    {
        var id = (await Version(Carcasa, 2)).Id;
        Assert.Contains(mensaje, (await Falla(d => d.DarConforme(Servidor.Persona(departamento), id))).Message);
    }
}
