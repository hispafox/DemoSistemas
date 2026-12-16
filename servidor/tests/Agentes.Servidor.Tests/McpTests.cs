using System.Net;
using System.Text;

namespace Agentes.Servidor.Tests;

public class McpTests : IDisposable
{
    private readonly Servidor _servidor = new();
    public void Dispose() => _servidor.Dispose();

    [Theory]
    [InlineData("documentacion", "buscar_documentos,enviar_a_revision,guardar_borrador,leer_version")]
    [InlineData("encargos", "crear_encargo,leer_encargo,listar_encargos,responder_encargo")]
    public async Task Cada_servidor_ensena_solo_sus_herramientas(string servidor, string esperadas)
    {
        await using var cliente = await _servidor.Mcp(servidor, "mecanica");
        Assert.Equal(esperadas, string.Join(",", (await cliente.ListToolsAsync()).Select(t => t.Name).Order()));
    }

    [Theory]
    [InlineData("")]
    [InlineData("clave-inventada")]
    [InlineData("demo-panel-mecanica")]
    public async Task Sin_clave_de_agente_no_se_entra(string clave)
    {
        using var http = _servidor.CreateClient();
        if (clave != "") http.DefaultRequestHeaders.Authorization = new("Bearer", clave);
        var respuesta = await http.PostAsync("/documentacion", new StringContent("{}", Encoding.UTF8, "application/json"));
        Assert.True(respuesta.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task La_clave_de_un_agente_no_sirve_en_el_panel()
    {
        using var http = _servidor.Cliente("demo-agente-calidad");
        Assert.Equal(HttpStatusCode.Forbidden, (await http.GetAsync("/api/versiones")).StatusCode);
    }

    /// <summary>No todos los clientes hablan ya la última revisión de MCP.</summary>
    [Theory]
    [InlineData("2025-06-18")]
    [InlineData("2025-11-25")]
    [InlineData("2026-07-28")]
    public async Task Funciona_con_clientes_de_distintas_versiones_del_protocolo(string protocolo)
    {
        await using var cliente = await _servidor.Mcp("documentacion", "mecanica", protocolo);
        Assert.Equal(protocolo, cliente.NegotiatedProtocolVersion);
        var (error, texto) = await cliente.Llamar("leer_version", new { tipo = "senales-protocolos", producto = "s200" });
        Assert.False(error, texto);
        Assert.Contains("Señales y protocolos", texto);
    }

    /// <summary>La demo: mecánica consulta un dato de software y, como no está todo, se lo pregunta.</summary>
    [Fact]
    public async Task Mecanica_consulta_a_software_de_principio_a_fin()
    {
        await using var documentos = await _servidor.Mcp("documentacion", "mecanica");
        var leido = await documentos.Llamar("leer_version", new { tipo = "senales-protocolos", producto = "S200" });
        Assert.False(leido.Error, leido.Texto);
        Assert.Contains("Calentamiento del sensor", leido.Texto);

        await using var mecanica = await _servidor.Mcp("encargos", "mecanica");
        var creado = await mecanica.Llamar("crear_encargo", new { para = "software", producto = "s200", asunto = "Limitar el consumo por temperatura", detalle = "¿Puede bajar el consumo si la carcasa pasa de 60 °C?", tipoDocumento = "senales-protocolos" });
        Assert.False(creado.Error, creado.Texto);
        Assert.Contains("senales-protocolos", creado.Texto);
        var id = System.Text.RegularExpressions.Regex.Match(creado.Texto, @"enc-\d+").Value;

        await using var software = await _servidor.Mcp("encargos", "software");
        Assert.Contains(id, (await software.Llamar("listar_encargos")).Texto);
        var respuesta = await software.Llamar("responder_encargo", new { id, texto = "Sí, en la versión 2.5.", estado = "Terminado" });
        Assert.False(respuesta.Error, respuesta.Texto);

        var final = await mecanica.Llamar("leer_encargo", new { id });
        Assert.Contains("Terminado", final.Texto);
        Assert.Contains("en la versión 2.5", final.Texto);
    }

    [Fact]
    public async Task Un_error_de_negocio_llega_al_agente_con_su_explicacion()
    {
        await using var cliente = await _servidor.Mcp("documentacion", "mecanica");
        var (error, texto) = await cliente.Llamar("guardar_borrador", new { tipo = "placa-conectores", producto = "s200", contenido = "# Placa" });
        Assert.True(error);
        Assert.Contains("es de Electrónica", texto);
    }

    [Fact]
    public async Task Un_departamento_no_ve_los_encargos_de_otros()
    {
        await using var cliente = await _servidor.Mcp("encargos", "electronica");
        var (error, texto) = await cliente.Llamar("leer_encargo", new { id = await EncargoDe("calidad", "software") });
        Assert.True(error);
        Assert.Contains("No hay ningún encargo", texto);
    }

    private Task<string> EncargoDe(string de, string para) => _servidor.Con<Datos.BaseDatos, string>(db =>
        Task.FromResult($"enc-{db.Encargos.First(e => e.De == de && e.Para == para && !e.EsRevision).Id}"));
}
