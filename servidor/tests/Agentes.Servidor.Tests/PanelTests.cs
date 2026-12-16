using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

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
