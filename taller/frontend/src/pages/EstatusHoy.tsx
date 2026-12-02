import { useEffect, useState } from 'react';
import { api } from '../api';
import type { Cliente, Empleado, Estatus, ServicioHoy } from '../types';

const toNum = (v: string) => (v ? Number(v) : undefined);

export default function EstatusHoy() {
  const [clientes, setClientes] = useState<Cliente[]>([]);
  const [empleados, setEmpleados] = useState<Empleado[]>([]);
  const [estatus, setEstatus] = useState<Estatus[]>([]);
  const [idCliente, setIdCliente] = useState('');
  const [idEmpleado, setIdEmpleado] = useState('');
  const [idEstatus, setIdEstatus] = useState('');
  const [rows, setRows] = useState<ServicioHoy[]>([]);
  const [error, setError] = useState('');

  useEffect(() => {
    Promise.all([api.clientes(), api.empleados(), api.estatus()])
      .then(([c, e, s]) => { setClientes(c); setEmpleados(e); setEstatus(s); })
      .catch(e => setError(e.message));
  }, []);

  useEffect(() => {
    api.serviciosHoy({ idCliente: toNum(idCliente), idEmpleado: toNum(idEmpleado), idEstatus: toNum(idEstatus) })
      .then(setRows).catch(e => setError(e.message));
  }, [idCliente, idEmpleado, idEstatus]);

  return (
    <section>
      <h2>Estatus de autos de hoy</h2>
      <div className="filters">
        <select value={idCliente} onChange={e => setIdCliente(e.target.value)}>
          <option value="">Todos los clientes</option>
          {clientes.map(c => <option key={c.id} value={c.id}>{c.id} - {c.nombre} {c.apellido}</option>)}
        </select>
        <select value={idEmpleado} onChange={e => setIdEmpleado(e.target.value)}>
          <option value="">Todos los empleados</option>
          {empleados.map(x => <option key={x.id} value={x.id}>{x.id} - {x.nombre}</option>)}
        </select>
        <select value={idEstatus} onChange={e => setIdEstatus(e.target.value)}>
          <option value="">Todos los estatus</option>
          {estatus.map(s => <option key={s.id} value={s.id}>{s.nombre}</option>)}
        </select>
      </div>
      {error && <p className="error">{error}</p>}
      <table>
        <thead><tr><th>Estatus</th><th>Cliente</th><th>Celular</th><th>Marca</th><th>Placa</th></tr></thead>
        <tbody>
          {rows.map(r => (
            <tr key={r.id}>
              <td><span className={`badge s-${r.estatus.replace(/\s/g, '')}`}>{r.estatus}</span></td>
              <td>{r.cliente}</td><td>{r.celularCliente}</td><td>{r.autoMarca}</td><td>{r.autoPlaca}</td>
            </tr>
          ))}
          {rows.length === 0 && <tr><td colSpan={5}>Sin resultados para hoy.</td></tr>}
        </tbody>
      </table>
    </section>
  );
}
