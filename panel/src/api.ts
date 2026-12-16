import { createContext, useCallback, useContext, useEffect, useState } from 'react'

const PARADO = 'El servidor no responde. Lánzalo con scripts/iniciar-servidor.ps1.'

/** Pide algo a la API con la clave de la persona. Si falla, lanza el mensaje que da el servidor. */
export async function pedir<T>(clave: string, ruta: string, metodo = 'GET', cuerpo?: unknown): Promise<T> {
  let respuesta: Response
  try {
    respuesta = await fetch(`/api${ruta}`, {
      method: metodo,
      headers: { Authorization: `Bearer ${clave}`, 'Content-Type': 'application/json' },
      body: cuerpo === undefined ? undefined : JSON.stringify(cuerpo),
    })
  } catch {
    throw new Error(PARADO)
  }
  const texto = await respuesta.text()
  if (respuesta.ok) return (texto ? JSON.parse(texto) : undefined) as T

  let detalle: string | undefined
  try {
    detalle = JSON.parse(texto).detail
  } catch {
    // El proxy de Vite contesta con un error sin JSON cuando el servidor está parado.
  }
  throw new Error(detalle ?? PARADO)
}

export const Clave = createContext('')

/** Lee una ruta y la refresca cada pocos segundos, para ver en directo lo que hacen los agentes. */
export function useDatos<T>(ruta: string) {
  const clave = useContext(Clave)
  const [datos, setDatos] = useState<T>()
  const [error, setError] = useState('')

  const recargar = useCallback(async () => {
    try {
      setDatos(await pedir<T>(clave, ruta))
      setError('')
    } catch (e) {
      setError((e as Error).message)
    }
  }, [clave, ruta])

  useEffect(() => {
    void recargar()
    const reloj = setInterval(() => void recargar(), 4000)
    return () => clearInterval(reloj)
  }, [recargar])

  return { datos, error, recargar }
}

/** Ejecuta una acción de la persona, refresca los datos y guarda el error si lo hay. */
export function useAccion<T = void>(despues: (resultado: T) => Promise<void>) {
  const clave = useContext(Clave)
  const [error, setError] = useState('')
  const [ocupado, setOcupado] = useState(false)

  const hacer = async (ruta: string, metodo: string, cuerpo?: unknown) => {
    setOcupado(true)
    try {
      const resultado = await pedir<T>(clave, ruta, metodo, cuerpo)
      setError('')
      await despues(resultado)
      return true
    } catch (e) {
      setError((e as Error).message)
      return false
    } finally {
      setOcupado(false)
    }
  }
  return { hacer, error, ocupado }
}
