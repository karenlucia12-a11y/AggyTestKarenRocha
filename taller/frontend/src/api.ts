import type { Auto, Cliente, Empleado, Estatus, IngresoServicio, ServicioHistorial, ServicioHoy } from './types';

const BASE = import.meta.env.VITE_API_URL as string;

async function request<T>(path: string, init?: RequestInit): Promise<T> {
  const res = await fetch(`${BASE}${path}`, { headers: { 'Content-Type': 'application/json' }, ...init });
  if (!res.ok) throw new Error((await res.text()) || `Error ${res.status}`);
  return res.status === 204 ? (undefined as T) : res.json();
}

const qs = (params: Record<string, string | number | undefined>) => {
  const p = new URLSearchParams();
  Object.entries(params).forEach(([k, v]) => v !== undefined && v !== '' && p.append(k, String(v)));
  const s = p.toString();
  return s ? `?${s}` : '';
};

export const api = {
  estatus: () => request<Estatus[]>('/estatus'),
  clientes: () => request<Cliente[]>('/cliente'),
  autos: () => request<Auto[]>('/auto'),
  empleados: () => request<Empleado[]>('/empleado'),
  serviciosHoy: (f: { idCliente?: number; idEmpleado?: number; idEstatus?: number }) =>
    request<ServicioHoy[]>(`/servicio/hoy${qs(f)}`),
  historial: (f: { idCliente?: number; idEmpleado?: number; fechaInicio?: string; fechaFin?: string }) =>
    request<ServicioHistorial[]>(`/servicio/historial${qs(f)}`),
  ingreso: (dto: IngresoServicio) =>
    request('/servicio/ingreso', { method: 'POST', body: JSON.stringify(dto) }),
};
