import { useAccion, useDatos } from '../api.ts'
import { fecha, type ServidorMcp } from '../tipos.ts'

export function Servidores({ admin }: { admin: boolean }) {
  const { datos, error, recargar } = useDatos<ServidorMcp[]>('/servidores')
  const accion = useAccion(recargar)

  return (
    <>
      {(error || accion.error) && <p className="error" role="alert">{error || accion.error}</p>}
      {!admin && <p className="nota">Solo un administrador puede activar o desactivar herramientas.</p>}
      {datos?.map((s) => (
        <section key={s.nombre} className="servidor">
          <h2>{s.nombre === 'documentacion' ? 'Documentación' : 'Encargos'}</h2>
          <p><code>http://localhost:5000{s.ruta}</code></p>
          <p>{s.instrucciones}</p>
          <div className="ancho">
            <table>
              <thead><tr><th>Herramienta</th><th>Qué hace</th><th>Usos</th><th>Fallos</th><th>Último uso</th><th>Activa</th></tr></thead>
              <tbody>
                {s.herramientas.map((h) => (
                  <tr key={h.nombre} className={h.activa ? undefined : 'apagada'}>
                    <td><code>{h.nombre}</code></td>
                    <td>{h.descripcion}</td>
                    <td>{h.usos}</td>
                    <td>{h.fallos}</td>
                    <td>{h.ultima ? fecha(h.ultima) : 'Nunca'}</td>
                    <td><input type="checkbox" role="switch" aria-label={`${h.nombre} activa`} checked={h.activa} disabled={!admin || accion.ocupado} onChange={() => void accion.hacer(`/herramientas/${h.nombre}`, 'PUT', { activa: !h.activa })} /></td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </section>
      ))}
    </>
  )
}
