import { useState } from 'react'
import { useAccion } from '../api.ts'
import type { Configuracion } from '../tipos.ts'

/** Sube un documento del departamento como borrador: versión nueva, o cambio del borrador que ya hubiera. */
export function Subir({ propios, alGuardar, cancelar }: { propios: Configuracion['documentos']; alGuardar: (id: number) => Promise<void>; cancelar: () => void }) {
  const [tipo, setTipo] = useState(propios[0].tipo)
  const [producto, setProducto] = useState('')
  const [contenido, setContenido] = useState('')
  const accion = useAccion<{ id: number }>(({ id }) => alGuardar(id))

  return (
    <form className="ficha acciones" aria-label="Subir documento" onSubmit={(e) => { e.preventDefault(); void accion.hacer('/versiones', 'POST', { tipo, producto, contenido }) }}>
      <label>Documento
        <select value={tipo} onChange={(e) => setTipo(e.target.value)}>
          {propios.map((d) => <option key={d.tipo} value={d.tipo}>{d.nombre}</option>)}
        </select>
      </label>
      <label>Producto<input required placeholder="s200" value={producto} onChange={(e) => setProducto(e.target.value)} /></label>
      <label>Archivo Markdown<input type="file" accept=".md,.txt,text/markdown,text/plain" onChange={async (e) => { const archivo = e.target.files?.[0]; if (archivo) setContenido(await archivo.text()) }} /></label>
      <label>Contenido<textarea required rows={10} placeholder="Elige un archivo o pega aquí el texto" value={contenido} onChange={(e) => setContenido(e.target.value)} /></label>
      <p className="nota">Se guarda como borrador, y solo lo ve tu departamento hasta que lo envíes a revisión. El servidor pone el número de versión y el estado. Si ya había una versión en revisión, se retira y sus conformes se anulan.</p>
      <button className="principal" disabled={accion.ocupado}>Guardar borrador</button>
      <button type="button" onClick={cancelar}>Cancelar</button>
      {accion.error && <p className="error" role="alert">{accion.error}</p>}
    </form>
  )
}
