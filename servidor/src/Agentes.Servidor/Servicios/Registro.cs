using Agentes.Servidor.Datos;
using Agentes.Servidor.Seguridad;

namespace Agentes.Servidor.Servicios;

/// <summary>Anota cada acción, salga bien o mal. Usa su propia conexión para que un error no arrastre la anotación.</summary>
public class Registro(IServiceScopeFactory ambitos, TimeProvider reloj)
{
    public async Task Anotar(Sesion sesion, string accion, string detalle, bool correcta)
    {
        await using var ambito = ambitos.CreateAsyncScope();
        var db = ambito.ServiceProvider.GetRequiredService<BaseDatos>();
        db.Registro.Add(new()
        {
            Fecha = reloj.GetUtcNow().UtcDateTime, Persona = sesion.Nombre, Departamento = sesion.Departamento, Origen = sesion.Origen,
            Accion = accion, Detalle = detalle.Length > 500 ? detalle[..500] + "…" : detalle, Correcta = correcta
        });
        await db.SaveChangesAsync();
    }
}
