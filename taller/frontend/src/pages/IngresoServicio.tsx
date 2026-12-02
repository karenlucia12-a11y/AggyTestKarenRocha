import { useEffect, useState, type FormEvent } from 'react';
import { api } from '../api';
import type { Auto, Cliente, Empleado } from '../types';

const hoy = () => new Date().toISOString().slice(0, 10);

export default function IngresoServicio() {
  const [autos, setAutos] = useState<Auto[]>([]);
  const [clientes, setClientes] = useState<Cliente[]>([]);
  const [empleados, setEmpleados] = useState<Empleado[]>([]);
  const [idAuto, setIdAuto] = useState('');
  const [idCliente, setIdCliente] = useState('');
  const [idEmpleado, setIdEmpleado] = useState('');
  const [detalle, setDetalle] = useState('');
  const [kilometraje, setKilometraje] = useState('');
  const [fechaIngreso, setFechaIngreso] = useState(hoy());
  const [msg, setMsg] = useState<{ ok: boolean; text: string } | null>(null);

  useEffect(() => {
    Promise.all([api.autos(), api.clientes(), api.empleados()])
      .then(([a, c, e]) => { setAutos(a); setClientes(c); setEmpleados(e); })
      .catch(e => setMsg({ ok: false, text: e.message }));
  }, []);

  async function onSubmit(ev: FormEvent) {
    ev.preventDefault();
    try {
      await api.ingreso({
        idAuto: Number(idAuto), idCliente: Number(idCliente), idEmpleado: Number(idEmpleado),
        detalle, kilometraje: Number(kilometraje), fechaIngreso,
      });
      setMsg({ ok: true, text: 'Servicio registrado con estatus "Ingreso".' });
      setIdAuto(''); setIdCliente(''); setIdEmpleado(''); setDetalle(''); setKilometraje(''); setFechaIngreso(hoy());
    } catch (e) {
      setMsg({ ok: false, text: (e as Error).message });
    }
  }

  return (
    <section>
      <h2>Ingreso de auto al taller</h2>
      <form onSubmit={onSubmit} className="form">
        <label>Auto
          <select required value={idAuto} onChange={e => setIdAuto(e.target.value)}>
            <option value="">Seleccione…</option>
            {autos.map(a => <option key={a.id} value={a.id}>{a.id} - {a.marca} ({a.placa})</option>)}
          </select>
        </label>
        <label>Cliente
          <select required value={idCliente} onChange={e => setIdCliente(e.target.value)}>
            <option value="">Seleccione…</option>
            {clientes.map(c => <option key={c.id} value={c.id}>{c.id} - {c.nombre} {c.apellido}</option>)}
          </select>
        </label>
        <label>Empleado asignado
          <select required value={idEmpleado} onChange={e => setIdEmpleado(e.target.value)}>
            <option value="">Seleccione…</option>
            {empleados.map(x => <option key={x.id} value={x.id}>{x.id} - {x.nombre}</option>)}
          </select>
        </label>
        <label>Detalle
          <textarea required maxLength={500} value={detalle} onChange={e => setDetalle(e.target.value)} />
        </label>
        <label>Kilometraje
          <input required type="number" min={0} value={kilometraje} onChange={e => setKilometraje(e.target.value)} />
        </label>
        <label>Fecha de ingreso
          <input required type="date" value={fechaIngreso} onChange={e => setFechaIngreso(e.target.value)} />
        </label>
        <button type="submit">Registrar ingreso</button>
        {msg && <p className={msg.ok ? 'ok' : 'error'}>{msg.text}</p>}
      </form>
    </section>
  );
}
