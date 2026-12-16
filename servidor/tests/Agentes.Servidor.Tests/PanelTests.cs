using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;

namespace Agentes.Servidor.Tests;

public class PanelTests : IDisposable
{
    private readonly Servidor _servidor = new();
    public void Dispose() => _servidor.Dispose();

    private static async Task<JsonElement> Json(HttpClient http, string ruta) => await http.GetFromJsonAsync<JsonElement>(ruta);

    private static async Task<JsonElement> Carcasa2(HttpClient http) =>
        (await Json(http, "/api/versiones")).EnumerateArray().Single(v => v.GetProperty("tipo").GetString() == "carcasa-refrigeracion" && v.GetProperty("numero").GetInt32() == 2);

    [Fact]
    public async Task Conformes_y_liberacion_desde_el_panel()
    {
        using var electronica = _servidor.Panel("electronica");
        using var produccion = _servidor.Panel("produccion");
        using var calidad = _servidor.Panel("calidad");

        var id = (await Carcasa2(calidad)).GetProperty("id").GetInt32();
        Assert.False((await Carcasa2(calidad)).GetProperty("puedeLiberar").GetBoolean());

        var antes = await calidad.PostAsync($"/api/versiones/{id}/liberar", null);
        Assert.Equal(HttpStatusCode.BadRequest, antes.StatusCode);
        Assert.Contains("Faltan conformes", (await antes.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("detail").GetString());

        (await electronica.PostAsync($"/api/versiones/{id}/conforme", null)).EnsureSuccessStatusCode();
        (await produccion.PostAsync($"/api/versiones/{id}/conforme", null)).EnsureSuccessStatusCode();
        Assert.True((await Carcasa2(calidad)).GetProperty("puedeLiberar").GetBoolean());
        (await calidad.PostAsync($"/api/versiones/{id}/liberar", null)).EnsureSuccessStatusCode();
        Assert.Equal("Liberada", (await Carcasa2(calidad)).GetProperty("estado").GetString());

        var acciones = (await Json(calidad, "/api/registro")).EnumerateArray().Select(r => $"{r.GetProperty("accion").GetString()} {r.GetProperty("correcta").GetBoolean()}");
        Assert.Equal(["liberar_version True", "dar_conforme True", "dar_conforme True", "liberar_version False"], acciones);
    }

    [Fact]
    public async Task Se_sube_un_documento_y_se_envia_a_revision()
    {
        using var electronica = _servidor.Panel("electronica");
        var subida = await electronica.PostAsJsonAsync("/api/versiones", new { tipo = "placa-conectores", producto = "S300", contenido = "# Placa S300" });
        var id = (await subida.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetInt32();

        var ficha = (await Json(electronica, $"/api/versiones/{id}")).GetProperty("ficha");
        Assert.Equal(("s300", 1, true), (ficha.GetProperty("producto").GetString(), ficha.GetProperty("numero").GetInt32(), ficha.GetProperty("puedeEnviar").GetBoolean()));
        Assert.EndsWith("Z", ficha.GetProperty("modificada").GetString());

        (await electronica.PostAsync($"/api/versiones/{id}/revision", null)).EnsureSuccessStatusCode();
        using var mecanica = _servidor.Panel("mecanica");
        Assert.True((await Json(mecanica, $"/api/versiones/{id}")).GetProperty("ficha").GetProperty("puedeDarConforme").GetBoolean());
    }

    [Fact]
    public async Task No_se_sube_un_documento_de_otro_departamento()
    {
        using var mecanica = _servidor.Panel("mecanica");
        var respuesta = await mecanica.PostAsJsonAsync("/api/versiones", new { tipo = "placa-conectores", producto = "s200", contenido = "# Placa" });
        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }

    [Fact]
    public async Task Una_herramienta_desactivada_desaparece_para_los_agentes()
    {
        using var calidad = _servidor.Panel("calidad");
        (await calidad.PutAsJsonAsync("/api/herramientas/crear_encargo", new { activa = false })).EnsureSuccessStatusCode();
        await using (var cliente = await _servidor.Mcp("encargos", "mecanica"))
            Assert.DoesNotContain(await cliente.ListToolsAsync(), t => t.Name == "crear_encargo");

        (await calidad.PutAsJsonAsync("/api/herramientas/crear_encargo", new { activa = true })).EnsureSuccessStatusCode();
        await using (var cliente = await _servidor.Mcp("encargos", "mecanica"))
            Assert.Contains(await cliente.ListToolsAsync(), t => t.Name == "crear_encargo");
    }

    [Fact]
    public async Task Solo_un_administrador_desactiva_herramientas()
    {
        using var mecanica = _servidor.Panel("mecanica");
        Assert.Equal(HttpStatusCode.BadRequest, (await mecanica.PutAsJsonAsync("/api/herramientas/crear_encargo", new { activa = false })).StatusCode);
    }

    [Fact]
    public async Task El_registro_recoge_lo_que_hace_un_agente_y_sus_fallos()
    {
        await using (var cliente = await _servidor.Mcp("documentacion", "mecanica"))
        {
            await cliente.Llamar("leer_version", new { tipo = "senales-protocolos", producto = "s200" });
            await cliente.Llamar("enviar_a_revision", new { tipo = "placa-conectores", producto = "s200" });
        }
        using var calidad = _servidor.Panel("calidad");
        var registro = (await Json(calidad, "/api/registro")).EnumerateArray().ToList();
        Assert.Contains(registro, r => r.GetProperty("accion").GetString() == "leer_version" && r.GetProperty("persona").GetString() == "Irene Vidal" && r.GetProperty("correcta").GetBoolean());
        Assert.Contains(registro, r => r.GetProperty("accion").GetString() == "enviar_a_revision" && !r.GetProperty("correcta").GetBoolean());

        var servidores = await Json(calidad, "/api/servidores");
        var leer = servidores.EnumerateArray().SelectMany(s => s.GetProperty("herramientas").EnumerateArray()).Single(h => h.GetProperty("nombre").GetString() == "leer_version");
        Assert.Equal(1, leer.GetProperty("usos").GetInt32());
    }

    /// <summary>Lo que cuenta docs/administracion.md: crear un departamento es solo configuración.</summary>
    [Fact]
    public async Task Un_departamento_nuevo_solo_necesita_configuracion()
    {
        using var servidor = _servidor.WithWebHostBuilder(b => b
            .UseSetting("Sistema:Departamentos:5:Id", "compras").UseSetting("Sistema:Departamentos:5:Nombre", "Compras")
            .UseSetting("Sistema:Documentos:1:Dependen:2", "compras")
            .UseSetting("Sistema:Personas:5:Nombre", "Lucía Ferrer").UseSetting("Sistema:Personas:5:Departamento", "compras")
            .UseSetting("Sistema:Personas:5:ClaveAgente", "demo-agente-compras").UseSetting("Sistema:Personas:5:ClavePanel", "demo-panel-compras"));
        using var compras = servidor.CreateClient();
        compras.DefaultRequestHeaders.Authorization = new("Bearer", "demo-panel-compras");

        Assert.True((await Carcasa2(compras)).GetProperty("puedeDarConforme").GetBoolean());
        Assert.Contains((await Json(compras, "/api/encargos?recibidos=true")).EnumerateArray(), e => e.GetProperty("esRevision").GetBoolean());
    }

    [Fact]
    public async Task Los_mcp_json_de_cada_departamento_usan_una_clave_que_existe()
    {
        var raiz = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../.."));
        foreach (var departamento in new[] { "mecanica", "electronica", "software", "calidad", "produccion" })
        {
            var servidores = JsonDocument.Parse(await File.ReadAllTextAsync(Path.Combine(raiz, departamento, ".mcp.json"))).RootElement.GetProperty("mcpServers");
            foreach (var servidor in servidores.EnumerateObject())
            {
                Assert.Equal($"http://localhost:5000/{servidor.Name}", servidor.Value.GetProperty("url").GetString());
                var clave = servidor.Value.GetProperty("headers").GetProperty("Authorization").GetString()!["Bearer ".Length..];
                Assert.Equal($"demo-agente-{departamento}", clave);
            }
            await using var cliente = await _servidor.Mcp("documentacion", departamento);
            Assert.NotEmpty(await cliente.ListToolsAsync());
        }
    }
}
