import { cleanup, render, screen, waitFor, within } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { afterEach, beforeEach, expect, test, vi } from 'vitest'
import { App } from './App.tsx'
import type { Encargo, Version } from './tipos.ts'

const personas = [
  { nombre: 'Nerea Solís', departamento: 'calidad', nombreDepartamento: 'Calidad', admin: true, clave: 'panel-calidad' },
  { nombre: 'Marta Ruiz', departamento: 'electronica', nombreDepartamento: 'Electrónica', admin: false, clave: 'panel-electronica' },
]
const version: Version = {
  id: 7, tipo: 'carcasa-refrigeracion', nombre: 'Carcasa y refrigeración', dueno: 'mecanica', producto: 's200', numero: 2, estado: 'EnRevision',
  autor: 'Irene Vidal', modificada: '2026-12-11T10:00:00Z', liberadaPor: null, liberadaEl: null, conformes: [], faltan: ['electronica', 'produccion'],
  puedeEnviar: false, puedeDarConforme: false, puedePedirCambios: true, puedeLiberar: false,
}
const encargo: Encargo = {
  id: 3, de: 'mecanica', para: 'calidad', creador: 'Irene Vidal', producto: 's200', asunto: 'Revisar la junta', estado: 'Pendiente', creado: '2026-12-11T10:00:00Z',
  esRevision: false, documento: null, mensajes: [{ departamento: 'mecanica', persona: 'Irene Vidal', fecha: '2026-12-11T10:00:00Z', texto: '¿Vale el EPDM?' }],
}

let respuestas: Record<string, unknown>
let envios: { ruta: string; metodo: string; clave: string; cuerpo: unknown }[]

beforeEach(() => {
  localStorage.clear()
  envios = []
  respuestas = {
    '/api/personas': personas,
    '/api/configuracion': { departamentos: [{ id: 'mecanica', nombre: 'Mecánica' }, { id: 'electronica', nombre: 'Electrónica' }, { id: 'produccion', nombre: 'Producción' }], documentos: [{ tipo: 'placa-conectores', nombre: 'Placa y conectores', dueno: 'electronica', dependen: ['mecanica'] }] },
    '/api/versiones': [version],
    '/api/versiones/7': { ficha: version, contenido: '# Carcasa\n\n| Junta |\n|---|\n| EPDM de 2 mm |' },
    '/api/encargos?recibidos=true': [encargo],
    '/api/servidores': [{ nombre: 'encargos', ruta: '/encargos', instrucciones: 'Peticiones.', herramientas: [{ nombre: 'crear_encargo', descripcion: 'Pide algo.', soloLectura: false, activa: true, usos: 4, fallos: 1, ultima: null }] }],
  }
  vi.stubGlobal('fetch', async (ruta: string, opciones: RequestInit) => {
    if (opciones.method !== 'GET') {
      envios.push({ ruta, metodo: opciones.method!, clave: (opciones.headers as Record<string, string>).Authorization, cuerpo: opciones.body ? JSON.parse(opciones.body as string) : undefined })
      const error = respuestas[`${opciones.method} ${ruta}`]
      return error ? new Response(JSON.stringify({ detail: error }), { status: 400 }) : new Response(ruta === '/api/versiones' ? '{"id":7}' : '')
    }
    return new Response(JSON.stringify(respuestas[ruta]))
  })
})
afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
})

async function entrar(nombre: string) {
  render(<App />)
  await userEvent.click(await screen.findByRole('button', { name: new RegExp(nombre) }))
}
const ponerVersion = (cambios: Partial<Version>) => {
  const nueva = { ...version, ...cambios }
  respuestas['/api/versiones'] = [nueva]
  respuestas['/api/versiones/7'] = { ficha: nueva, contenido: '# Carcasa' }
}

test('enseña el documento y los conformes que faltan', async () => {
  await entrar('Nerea')
  expect(await screen.findByRole('cell', { name: 'EPDM de 2 mm' })).toBeTruthy()
  expect(within(screen.getByRole('list', { name: 'Conformes' })).getByText('Producción: falta')).toBeTruthy()
  expect(screen.queryByRole('button', { name: /Liberar/ })).toBeNull()
})

test('da el conforme con la clave de la persona elegida', async () => {
  ponerVersion({ puedeDarConforme: true })
  await entrar('Marta')
  await userEvent.click(await screen.findByRole('button', { name: 'Dar conforme' }))
  expect(envios).toEqual([{ ruta: '/api/versiones/7/conforme', metodo: 'POST', clave: 'Bearer panel-electronica', cuerpo: undefined }])
})

test('liberar pide confirmación', async () => {
  ponerVersion({ faltan: [], puedeLiberar: true })
  await entrar('Nerea')
  await userEvent.click(await screen.findByRole('button', { name: 'Liberar versión 2' }))
  expect(envios).toHaveLength(0)
  await userEvent.click(screen.getByRole('button', { name: 'Sí, liberar' }))
  expect(envios[0].ruta).toBe('/api/versiones/7/liberar')
})

test('pedir cambios envía el motivo y enseña el error del servidor', async () => {
  respuestas['POST /api/versiones/7/cambios'] = 'La versión 2 no está en revisión.'
  await entrar('Nerea')
  await userEvent.click(await screen.findByRole('button', { name: 'Pedir cambios' }))
  await userEvent.type(screen.getByLabelText('Qué hay que cambiar'), 'El par')
  await userEvent.click(screen.getByRole('button', { name: 'Devolver a Mecánica' }))
  expect(envios[0].cuerpo).toEqual({ texto: 'El par' })
  expect((await screen.findByRole('alert')).textContent).toBe('La versión 2 no está en revisión.')
})

test('sube un documento desde un archivo y lo envía a revisión', async () => {
  await entrar('Marta')
  await userEvent.click(await screen.findByRole('button', { name: 'Subir documento' }))
  await userEvent.type(screen.getByLabelText('Producto'), 's300')
  await userEvent.upload(screen.getByLabelText('Archivo Markdown'), new File(['# Placa S300'], 'placa.md', { type: 'text/markdown' }))
  await waitFor(() => expect(screen.getByLabelText<HTMLTextAreaElement>('Contenido').value).toBe('# Placa S300'))
  ponerVersion({ estado: 'Borrador', puedeEnviar: true, puedePedirCambios: false })
  await userEvent.click(screen.getByRole('button', { name: 'Guardar borrador' }))
  expect(envios[0]).toMatchObject({ ruta: '/api/versiones', metodo: 'POST', cuerpo: { tipo: 'placa-conectores', producto: 's300', contenido: '# Placa S300' } })

  await userEvent.click(await screen.findByRole('button', { name: 'Enviar a revisión' }))
  expect(envios[1].ruta).toBe('/api/versiones/7/revision')
})

test('quien no es dueño de ningún documento no ve el botón de subir', async () => {
  await entrar('Nerea')
  await screen.findByRole('cell', { name: 'EPDM de 2 mm' })
  expect(screen.queryByRole('button', { name: 'Subir documento' })).toBeNull()
})

test('responde a un encargo y cambia su estado', async () => {
  await entrar('Nerea')
  await userEvent.click(screen.getByRole('button', { name: 'Encargos' }))
  await userEvent.type(await screen.findByLabelText('Respuesta'), 'Sí')
  await userEvent.selectOptions(screen.getByLabelText('Estado'), 'Terminado')
  await userEvent.click(screen.getByRole('button', { name: 'Responder' }))
  expect(envios[0]).toMatchObject({ ruta: '/api/encargos/3/respuesta', cuerpo: { texto: 'Sí', estado: 'Terminado' } })
})

test('una revisión no deja elegir estado', async () => {
  respuestas['/api/encargos?recibidos=true'] = [{ ...encargo, esRevision: true }]
  await entrar('Nerea')
  await userEvent.click(screen.getByRole('button', { name: 'Encargos' }))
  await screen.findByLabelText('Respuesta')
  expect(screen.queryByLabelText('Estado')).toBeNull()
})

test('solo un administrador puede desactivar herramientas', async () => {
  await entrar('Marta')
  await userEvent.click(screen.getByRole('button', { name: 'Servidores MCP' }))
  expect((await screen.findByRole<HTMLInputElement>('switch')).disabled).toBe(true)

  await userEvent.selectOptions(screen.getByLabelText('Entras como'), 'panel-calidad')
  await waitFor(() => expect(screen.getByRole<HTMLInputElement>('switch').disabled).toBe(false))
  await userEvent.click(screen.getByRole('switch'))
  expect(envios[0]).toMatchObject({ ruta: '/api/herramientas/crear_encargo', metodo: 'PUT', cuerpo: { activa: false } })
})

test('si el servidor está parado, dice cómo lanzarlo', async () => {
  vi.stubGlobal('fetch', async () => new Response('', { status: 500 }))
  render(<App />)
  expect((await screen.findByRole('alert')).textContent).toContain('iniciar-servidor.ps1')
})
