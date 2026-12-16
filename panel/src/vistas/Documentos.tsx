import { useState } from 'react'
import Markdown from 'react-markdown'
import remarkGfm from 'remark-gfm'
import { useAccion, useDatos } from '../api.ts'
import { fecha, textoEstado, type Configuracion, type Version } from '../tipos.ts'
import { Subir } from './Subir.tsx'

type Nombre = (id: string) => string

export function Documentos({ nombre, propios }: { nombre: Nombre; propios: Configuracion['documentos'] }) {
  const { datos: versiones, error, recargar } = useDatos<Version[]>('/versiones')
  const [elegida, setElegida] = useState<number>()
  const [subiendo, setSubiendo] = useState(false)

  if (!versiones) return error ? <p className="error" role="alert">{error}</p> : <p>Cargando…</p>

  const meToca = versiones.filter((v) => v.puedeDarConforme || v.puedeLiberar || v.puedeEnviar)
  const resto = versiones.filter((v) => !meToca.includes(v))
  const abierta = elegida ?? meToca[0]?.id ?? versiones[0]?.id

  const lista = (titulo: string, grupo: Version[]) => grupo.length > 0 && (
    <section>
      <h2>{titulo}</h2>
      <ul className="lista">
        {grupo.map((v) => (
          <li key={v.id}>
            <button aria-pressed={!subiendo && v.id === abierta} onClick={() => { setSubiendo(false); setElegida(v.id) }}>
              <strong>{v.nombre}</strong>
              <span>{v.producto.toUpperCase()}, versión {v.numero}</span>
              <span className={`estado ${v.estado}`}>{textoEstado[v.estado]}</span>
            </button>
          </li>
        ))}
      </ul>
    </section>
  )

  return (
    <div className="dos">
      <div>
        {error && <p className="error" role="alert">{error}</p>}
        {propios.length > 0 && <button className="subir" onClick={() => setSubiendo(true)}>Subir documento</button>}
        {lista('Te toca decidir', meToca)}
        {lista('Documentos', resto)}
      </div>
      {subiendo
        ? <Subir propios={propios} cancelar={() => setSubiendo(false)} alGuardar={async (id) => { await recargar(); setElegida(id); setSubiendo(false) }} />
        : abierta !== undefined && <Detalle key={abierta} id={abierta} nombre={nombre} recargarLista={recargar} />}
    </div>
  )
}

function Detalle({ id, nombre, recargarLista }: { id: number; nombre: Nombre; recargarLista: () => Promise<void> }) {
  const { datos, error, recargar } = useDatos<{ ficha: Version; contenido: string }>(`/versiones/${id}`)
  const [paso, setPaso] = useState<'nada' | 'cambios' | 'liberar'>('nada')
  const [motivo, setMotivo] = useState('')
  const accion = useAccion(async () => {
    setPaso('nada')
    await Promise.all([recargar(), recargarLista()])
  })

  if (error) return <p className="error" role="alert">{error}</p>
  if (!datos) return <p>Cargando…</p>
  const { ficha: v, contenido } = datos

  return (
    <article>
      <header className="ficha">
        <p>
          <span className={`estado ${v.estado}`}>{textoEstado[v.estado]}</span> De {nombre(v.dueno)}. {v.autor}, {fecha(v.modificada)}.
          {v.liberadaPor && ` Liberada por ${v.liberadaPor}.`}
        </p>
        {v.estado === 'EnRevision' && (
          <ul className="conformes" aria-label="Conformes">
            {v.conformes.map((c) => <li key={c.departamento} className="dado">{nombre(c.departamento)}: {c.persona}</li>)}
            {v.faltan.map((d) => <li key={d}>{nombre(d)}: falta</li>)}
          </ul>
        )}

        {paso === 'nada' && (v.puedeEnviar || v.puedeDarConforme || v.puedeLiberar || v.puedePedirCambios) && (
          <div className="acciones">
            {v.puedeEnviar && <button className="principal" disabled={accion.ocupado} onClick={() => void accion.hacer(`/versiones/${id}/revision`, 'POST')}>Enviar a revisión</button>}
            {v.puedeDarConforme && <button className="principal" disabled={accion.ocupado} onClick={() => void accion.hacer(`/versiones/${id}/conforme`, 'POST')}>Dar conforme</button>}
            {v.puedeLiberar && <button className="principal" onClick={() => setPaso('liberar')}>Liberar versión {v.numero}</button>}
            {v.puedePedirCambios && <button onClick={() => setPaso('cambios')}>Pedir cambios</button>}
          </div>
        )}
        {paso === 'liberar' && (
          <div className="acciones" role="group" aria-label="Confirmar liberación">
            <p>Producción empezará a trabajar con esta versión y la anterior quedará obsoleta.</p>
            <button className="principal" disabled={accion.ocupado} onClick={() => void accion.hacer(`/versiones/${id}/liberar`, 'POST')}>Sí, liberar</button>
            <button onClick={() => setPaso('nada')}>Cancelar</button>
          </div>
        )}
        {paso === 'cambios' && (
          <form className="acciones" onSubmit={(e) => { e.preventDefault(); void accion.hacer(`/versiones/${id}/cambios`, 'POST', { texto: motivo }) }}>
            <label>Qué hay que cambiar<textarea required rows={3} value={motivo} onChange={(e) => setMotivo(e.target.value)} /></label>
            <button className="principal" disabled={accion.ocupado}>Devolver a {nombre(v.dueno)}</button>
            <button type="button" onClick={() => setPaso('nada')}>Cancelar</button>
          </form>
        )}
        {accion.error && <p className="error" role="alert">{accion.error}</p>}
      </header>
      <div className="documento">
        <Markdown remarkPlugins={[remarkGfm]} components={{ table: ({ children }) => <div className="ancho"><table>{children}</table></div> }}>{contenido}</Markdown>
      </div>
    </article>
  )
}
