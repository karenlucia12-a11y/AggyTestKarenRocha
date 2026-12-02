export interface Estatus { id: number; nombre: string }
export interface Cliente { id: number; nombre: string; apellido: string; celular: string }
export interface Auto { id: number; marca: string; placa: string }
export interface Empleado { id: number; nombre: string; tipoEmpleado: number; celular: string }

export interface ServicioHoy {
  id: number; estatus: string; cliente: string; celularCliente: string;
  autoMarca: string; autoPlaca: string;
}
export interface ServicioHistorial {
  id: number; cliente: string; celularCliente: string; autoMarca: string; autoPlaca: string;
  empleado: string; detalle: string; kilometraje: number; fechaIngreso: string; fechaSalida: string | null;
}
export interface IngresoServicio {
  idAuto: number; idCliente: number; idEmpleado: number;
  detalle: string; kilometraje: number; fechaIngreso: string;
}
