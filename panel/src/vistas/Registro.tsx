import { useState } from 'react'
import { useDatos } from '../api.ts'
import { fecha, type Anotacion } from '../tipos.ts'

export function Registro({ nombre }: { nombre: (id: string) => string }) {
  const { datos, error } = useDatos<Anotacion[]>('/registro')
  const [soloFallos, setSoloFallos] = useState(false)
  const filas = datos?.filter((a) => !soloFallos || !a.correcta) ?? []

  return (
    <>
      {error && <p className="error" role="alert">{error}</p>}
      <label className="filtro"><input type="checkbox" checked={soloFallos} onChange={(e) => setSoloFallos(e.target.checked)} /> Solo lo que el servidor ha rechazado</label>
      {datos && filas.length === 0 && <p>Todavía no hay nada que mostrar. Aquí aparece cada acción de los agentes y de las personas.</p>}
      {filas.length > 0 && (
        <div className="ancho">
          <table>
            <thead><tr><th>Cuándo</th><th>Quién</th><th>Desde</th><th>Acción</th><th>Detalle</th></tr></thead>
            <tbody>
              {filas.map((a) => (
                <tr key={a.id} className={a.correcta ? undefined : 'rechazada'}>
                  <td>{fecha(a.fecha)}</td>
                  <td>{a.persona}, {nombre(a.departamento)}</td>
                  <td>{a.origen === 'agente' ? 'Su agente' : 'Panel'}</td>
                  <td><code>{a.accion}</code> {!a.correcta && <span className="estado Rechazado">Rechazada</span>}</td>
                  <td className="detalle">{a.detalle}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </>
  )
}
