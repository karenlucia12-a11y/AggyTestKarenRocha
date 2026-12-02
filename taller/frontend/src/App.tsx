import { useState } from 'react';
import EstatusHoy from './pages/EstatusHoy';
import Historial from './pages/Historial';
import IngresoServicio from './pages/IngresoServicio';
import './App.css';

const MENU = [
  { key: 'hoy', label: 'Estatus de hoy', view: <EstatusHoy /> },
  { key: 'historial', label: 'Historial', view: <Historial /> },
  { key: 'ingreso', label: 'Ingreso de auto', view: <IngresoServicio /> },
  // Opciones 4 y 5 pendientes de definir
];

export default function App() {
  const [active, setActive] = useState(MENU[0].key);
  return (
    <div className="layout">
      <nav>
        <h1>Taller</h1>
        {MENU.map(m => (
          <button key={m.key} className={m.key === active ? 'active' : ''} onClick={() => setActive(m.key)}>
            {m.label}
          </button>
        ))}
      </nav>
      <main>{MENU.find(m => m.key === active)?.view}</main>
    </div>
  );
}
