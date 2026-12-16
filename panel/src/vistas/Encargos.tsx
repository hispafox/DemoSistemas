import { useState } from 'react'
import { useAccion, useDatos } from '../api.ts'
import { fecha, textoEstado, type Encargo, type EstadoEncargo } from '../tipos.ts'

const cerrado = (e: Encargo) => e.estado === 'Terminado' || e.estado === 'Rechazado'

export function Encargos({ nombre, departamento }: { nombre: (id: string) => string; departamento: string }) {
  const [recibidos, setRecibidos] = useState(true)
  return (
    <>
      <div className="pestanas" role="group" aria-label="Bandeja">
        <button aria-pressed={recibidos} onClick={() => setRecibidos(true)}>Recibidos</button>
        <button aria-pressed={!recibidos} onClick={() => setRecibidos(false)}>Enviados</button>
      </div>
      <Bandeja key={String(recibidos)} recibidos={recibidos} nombre={nombre} departamento={departamento} />
    </>
  )
}

function Bandeja({ recibidos, nombre, departamento }: { recibidos: boolean; nombre: (id: string) => string; departamento: string }) {
  const { datos, error, recargar } = useDatos<Encargo[]>(`/encargos?recibidos=${recibidos}`)
  const [elegido, setElegido] = useState<number>()

  const abiertos = datos?.filter((e) => !cerrado(e)) ?? []
  const cerrados = datos?.filter(cerrado) ?? []
  const actual = datos?.find((e) => e.id === elegido) ?? abiertos[0] ?? cerrados[0]

  const lista = (titulo: string, grupo: Encargo[]) => grupo.length > 0 && (
    <section>
      <h2>{titulo}</h2>
      <ul className="lista">
        {grupo.map((e) => (
          <li key={e.id}>
            <button aria-pressed={e.id === actual?.id} onClick={() => setElegido(e.id)}>
              <strong>{e.asunto}</strong>
              <span>enc-{e.id}, {recibidos ? `de ${nombre(e.de)}` : `para ${nombre(e.para)}`}</span>
              <span className={`estado ${e.estado}`}>{textoEstado[e.estado]}</span>
            </button>
          </li>
        ))}
      </ul>
    </section>
  )

  return (
    <>
      {error && <p className="error" role="alert">{error}</p>}
      {datos?.length === 0 && <p>No hay encargos {recibidos ? 'recibidos' : 'enviados'}.</p>}
      <div className="dos">
        <div>{lista('Abiertos', abiertos)}{lista('Cerrados', cerrados)}</div>
        {actual && <Hilo key={actual.id} encargo={actual} nombre={nombre} recibido={actual.para === departamento} recargar={recargar} />}
      </div>
    </>
  )
}

function Hilo({ encargo: e, nombre, recibido, recargar }: { encargo: Encargo; nombre: (id: string) => string; recibido: boolean; recargar: () => Promise<void> }) {
  const accion = useAccion(recargar)
  const [texto, setTexto] = useState('')
  const [estado, setEstado] = useState<EstadoEncargo | ''>('')

  const enviar = async () => {
    if (await accion.hacer(`/encargos/${e.id}/respuesta`, 'POST', { texto, estado: estado || null })) setTexto('')
  }

  return (
    <article>
      <header className="ficha">
        <h2>{e.asunto}</h2>
        <p>
          <span className={`estado ${e.estado}`}>{textoEstado[e.estado]}</span> De {nombre(e.de)} para {nombre(e.para)}, {e.producto.toUpperCase()}.
          {e.documento && ` Enlaza ${e.documento.tipo}, versión ${e.documento.numero}.`}
        </p>
      </header>
      <ol className="hilo">
        {e.mensajes.map((m, i) => (
          <li key={i}>
            <p className="firma"><strong>{m.persona}</strong> {nombre(m.departamento)}, {fecha(m.fecha)}</p>
            <p>{m.texto}</p>
          </li>
        ))}
      </ol>
      {!cerrado(e) && (
        <form className="acciones" onSubmit={(ev) => { ev.preventDefault(); void enviar() }}>
          <label>Respuesta<textarea required rows={3} value={texto} onChange={(ev) => setTexto(ev.target.value)} /></label>
          {recibido && !e.esRevision && (
            <label>Estado
              <select value={estado} onChange={(ev) => setEstado(ev.target.value as EstadoEncargo | '')}>
                <option value="">Sin cambios</option>
                {(['EnCurso', 'FaltaInformacion', 'Terminado', 'Rechazado'] as const).map((x) => <option key={x} value={x}>{textoEstado[x]}</option>)}
              </select>
            </label>
          )}
          <button className="principal" disabled={accion.ocupado}>Responder</button>
          {e.esRevision && <p className="nota">Esta revisión se cierra sola al dar el conforme, pedir cambios o liberar la versión en Documentos.</p>}
          {accion.error && <p className="error" role="alert">{accion.error}</p>}
        </form>
      )}
    </article>
  )
}
