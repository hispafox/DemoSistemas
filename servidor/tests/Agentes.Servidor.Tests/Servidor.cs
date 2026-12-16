using System.Net.Http.Headers;
using System.Text.Json;
using Agentes.Servidor.Datos;
using Agentes.Servidor.Seguridad;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

namespace Agentes.Servidor.Tests;

/// <summary>La aplicación real en memoria, con los datos de demostración y una base de datos propia para cada test.</summary>
public class Servidor : WebApplicationFactory<Program>
{
    private readonly string _carpeta = Directory.CreateTempSubdirectory("agentes-").FullName;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("Sistema:BaseDatos", Path.Combine(_carpeta, "pruebas.db"));
    }

    public HttpClient Cliente(string clave)
    {
        var http = CreateClient();
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", clave);
        return http;
    }

    public HttpClient Panel(string departamento) => Cliente($"demo-panel-{departamento}");

    public Task<McpClient> Mcp(string servidor, string departamento, string? protocolo = null) => McpClient.CreateAsync(new HttpClientTransport(
        new() { Endpoint = new Uri($"http://localhost/{servidor}"), TransportMode = HttpTransportMode.StreamableHttp },
        Cliente($"demo-agente-{departamento}"), null, ownsHttpClient: true), new() { ProtocolVersion = protocolo });

    public async Task<T> Con<TServicio, T>(Func<TServicio, Task<T>> accion) where TServicio : notnull
    {
        await using var ambito = Services.CreateAsyncScope();
        return await accion(ambito.ServiceProvider.GetRequiredService<TServicio>());
    }

    public static Sesion Persona(string departamento) => new($"Persona de {departamento}", departamento, Sesion.Panel, false);

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
        if (disposing && Directory.Exists(_carpeta)) Directory.Delete(_carpeta, recursive: true);
    }
}

public static class Llamadas
{
    public static async Task<(bool Error, string Texto)> Llamar(this McpClient cliente, string herramienta, object? argumentos = null)
    {
        var json = JsonSerializer.SerializeToElement(argumentos ?? new { });
        var resultado = await cliente.CallToolAsync(herramienta, json.EnumerateObject().ToDictionary(p => p.Name, p => (object?)p.Value));
        return (resultado.IsError == true, string.Concat(resultado.Content.OfType<TextContentBlock>().Select(b => b.Text)));
    }
}
