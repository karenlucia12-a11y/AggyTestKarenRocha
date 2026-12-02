import { useEffect, useState } from 'react';
import { api } from '../api';
import type { Cliente, Empleado, ServicioHistorial } from '../types';

const toNum = (v: string) => (v ? Number(v) : undefined);

export default function Historial() {
  const [clientes, setClientes] = useState<Cliente[]>([]);
  const [empleados, setEmpleados] = useState<Empleado[]>([]);
  const [idCliente, setIdCliente] = useState('');
  const [idEmpleado, setIdEmpleado] = useState('');
  const [fechaInicio, setFechaInicio] = useState('');
  const [fechaFin, setFechaFin] = useState('');
  const [rows, setRows] = useState<ServicioHistorial[]>([]);
  const [error, setError] = useState('');

  useEffect(() => {
    Promise.all([api.clientes(), api.empleados()])
      .then(([c, e]) => { setClientes(c); setEmpleados(e); })
      .catch(e => setError(e.message));
  }, []);

  useEffect(() => {
    setError('');
    api.historial({ idCliente: toNum(idCliente), idEmpleado: toNum(idEmpleado), fechaInicio, fechaFin })
      .then(setRows).catch(e => setError(e.message));
  }, [idCliente, idEmpleado, fechaInicio, fechaFin]);

  return (
    <section>
      <h2>Historial de autos arreglados</h2>
      <div className="filters">
        <select value={idCliente} onChange={e => setIdCliente(e.target.value)}>
          <option value="">Todos los clientes</option>
          {clientes.map(c => <option key={c.id} value={c.id}>{c.id} - {c.nombre} {c.apellido}</option>)}
        </select>
        <select value={idEmpleado} onChange={e => setIdEmpleado(e.target.value)}>
          <option value="">Todos los empleados</option>
          {empleados.map(x => <option key={x.id} value={x.id}>{x.id} - {x.nombre}</option>)}
        </select>
        <label>Salida desde <input type="date" value={fechaInicio} onChange={e => setFechaInicio(e.target.value)} /></label>
        <label>hasta <input type="date" value={fechaFin} onChange={e => setFechaFin(e.target.value)} /></label>
      </div>
      {error && <p className="error">{error}</p>}
      <table>
        <thead>
          <tr><th>Cliente</th><th>Celular</th><th>Auto</th><th>Placa</th><th>Empleado</th>
              <th>Detalle</th><th>Km</th><th>Ingreso</th><th>Salida</th></tr>
        </thead>
        <tbody>
          {rows.map(r => (
            <tr key={r.id}>
              <td>{r.cliente}</td><td>{r.celularCliente}</td><td>{r.autoMarca}</td><td>{r.autoPlaca}</td>
              <td>{r.empleado}</td><td>{r.detalle}</td><td>{r.kilometraje.toLocaleString()}</td>
              <td>{r.fechaIngreso}</td><td>{r.fechaSalida}</td>
            </tr>
          ))}
          {rows.length === 0 && <tr><td colSpan={9}>Sin resultados.</td></tr>}
        </tbody>
      </table>
    </section>
  );
}
