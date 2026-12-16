export type EstadoVersion = 'Borrador' | 'EnRevision' | 'Liberada' | 'Obsoleta'
export type EstadoEncargo = 'Pendiente' | 'EnCurso' | 'FaltaInformacion' | 'Terminado' | 'Rechazado'

export interface Persona {
  nombre: string
  departamento: string
  nombreDepartamento: string
  admin: boolean
  clave: string
}

export interface Configuracion {
  departamentos: { id: string; nombre: string }[]
  documentos: { tipo: string; nombre: string; dueno: string; dependen: string[] }[]
}

export interface Version {
  id: number
  tipo: string
  nombre: string
  dueno: string
  producto: string
  numero: number
  estado: EstadoVersion
  autor: string
  modificada: string
  liberadaPor: string | null
  liberadaEl: string | null
  conformes: { departamento: string; persona: string; fecha: string }[]
  faltan: string[]
  puedeEnviar: boolean
  puedeDarConforme: boolean
  puedePedirCambios: boolean
  puedeLiberar: boolean
}

export interface Encargo {
  id: number
  de: string
  para: string
  creador: string
  producto: string
  asunto: string
  estado: EstadoEncargo
  creado: string
  esRevision: boolean
  documento: { id: number; tipo: string; numero: number; estado: EstadoVersion } | null
  mensajes: { departamento: string; persona: string; fecha: string; texto: string }[]
}

export interface Herramienta {
  nombre: string
  descripcion: string
  soloLectura: boolean
  activa: boolean
  usos: number
  fallos: number
  ultima: string | null
}

export interface ServidorMcp {
  nombre: string
  ruta: string
  instrucciones: string
  herramientas: Herramienta[]
}

export interface Anotacion {
  id: number
  fecha: string
  persona: string
  departamento: string
  origen: 'agente' | 'panel'
  accion: string
  detalle: string
  correcta: boolean
}

export const textoEstado: Record<EstadoVersion | EstadoEncargo, string> = {
  Borrador: 'Borrador',
  EnRevision: 'En revisión',
  Liberada: 'Liberada',
  Obsoleta: 'Obsoleta',
  Pendiente: 'Pendiente',
  EnCurso: 'En curso',
  FaltaInformacion: 'Falta información',
  Terminado: 'Terminado',
  Rechazado: 'Rechazado',
}

const formato = new Intl.DateTimeFormat('es-ES', { day: 'numeric', month: 'short', hour: '2-digit', minute: '2-digit' })
export const fecha = (iso: string) => formato.format(new Date(iso))
