import { useEffect, useState } from 'react'
import { Clave, pedir, useDatos } from './api.ts'
import type { Configuracion, Persona } from './tipos.ts'
import { Documentos } from './vistas/Documentos.tsx'
import { Encargos } from './vistas/Encargos.tsx'
import { Registro } from './vistas/Registro.tsx'
import { Servidores } from './vistas/Servidores.tsx'

const vistas = { documentos: 'Documentos', encargos: 'Encargos', servidores: 'Servidores MCP', registro: 'Registro' }
type Vista = keyof typeof vistas

export function App() {
  const [personas, setPersonas] = useState<Persona[]>([])
  const [error, setError] = useState('')
  const [clave, setClave] = useState(() => localStorage.getItem('clave') ?? '')
  const [vista, setVista] = useState<Vista>('documentos')
  const sinPersonas = personas.length === 0

  useEffect(() => {
    if (!sinPersonas) return
    const cargar = () => pedir<Persona[]>('', '/personas').then(setPersonas, (e: Error) => setError(e.message))
    void cargar()
    const reloj = setInterval(() => void cargar(), 3000)
    return () => clearInterval(reloj)
  }, [sinPersonas])

  const persona = personas.find((p) => p.clave === clave)
  const entrar = (nueva: string) => {
    localStorage.setItem('clave', nueva)
    setClave(nueva)
  }

  if (!persona)
    return (
      <main className="entrada">
        <h1>Agentes de ingeniería</h1>
        {sinPersonas && error ? <p className="error" role="alert">{error}</p> : <p>Elige con qué persona quieres entrar. En esta demostración no hace falta contraseña.</p>}
        <div className="personas">
          {personas.map((p) => (
            <button key={p.clave} onClick={() => entrar(p.clave)}>
              <strong>{p.nombre}</strong>
              <span className="departamento">{p.nombreDepartamento}</span>
            </button>
          ))}
        </div>
      </main>
    )

  return (
    <Clave value={clave}>
      <header className="cabecera">
        <span className="marca">Agentes de ingeniería</span>
        <nav aria-label="Secciones">
          {(Object.keys(vistas) as Vista[]).map((v) => (
            <button key={v} aria-current={v === vista ? 'page' : undefined} onClick={() => setVista(v)}>{vistas[v]}</button>
          ))}
        </nav>
        <label>
          Entras como
          <select value={clave} onChange={(e) => entrar(e.target.value)}>
            {personas.map((p) => <option key={p.clave} value={p.clave}>{p.nombre}, {p.nombreDepartamento}</option>)}
          </select>
        </label>
      </header>
      <Contenido key={clave} vista={vista} persona={persona} />
    </Clave>
  )
}

function Contenido({ vista, persona }: { vista: Vista; persona: Persona }) {
  const { datos } = useDatos<Configuracion>('/configuracion')
  const nombre = (id: string) => datos?.departamentos.find((d) => d.id === id)?.nombre ?? id
  const propios = datos?.documentos.filter((d) => d.dueno === persona.departamento) ?? []
  return (
    <main>
      {vista === 'documentos' && <Documentos nombre={nombre} propios={propios} />}
      {vista === 'encargos' && <Encargos nombre={nombre} departamento={persona.departamento} />}
      {vista === 'servidores' && <Servidores admin={persona.admin} />}
      {vista === 'registro' && <Registro nombre={nombre} />}
    </main>
  )
}
