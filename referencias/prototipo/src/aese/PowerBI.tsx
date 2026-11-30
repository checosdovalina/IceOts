import React, { useMemo, useState } from "react";
import {
  Activity, ArrowDownRight, ArrowUpRight, BarChart3, CalendarDays,
  CheckCircle2, ChevronDown, Clock3, Download, FileBarChart2, Filter,
  GraduationCap, RefreshCw, ShieldAlert, Users,
} from "lucide-react";
import "./powerbi.css";

const programs = ["Todos los programas", "Operación de transmisión", "Generación", "Factores humanos"];
const trend = [34, 42, 39, 55, 49, 64, 58, 72, 67, 83, 77, 91];

export function PowerBI() {
  const [program, setProgram] = useState(programs[0]);
  const [period, setPeriod] = useState("Últimos 6 meses");
  const [view, setView] = useState("Resumen ejecutivo");
  const [toast, setToast] = useState("");
  const [refresh, setRefresh] = useState("Hoy, 08:15");
  const [selectedBar, setSelectedBar] = useState(2);
  const visibleRows = useMemo(() => [
    { name: "Maniobras de transmisión", people: 42, progress: 86, gap: 7, score: "3.6 / 4" },
    { name: "Estabilidad de frecuencia", people: 38, progress: 72, gap: 11, score: "3.4 / 4" },
    { name: "Comunicación operativa", people: 51, progress: 91, gap: 4, score: "3.8 / 4" },
    { name: "Gestión de contingencias", people: 29, progress: 64, gap: 13, score: "3.2 / 4" },
  ].filter((row) => program === programs[0] || program === programs[3] ? true : row.name.toLowerCase().includes("transmisión") || program === programs[2]), [program]);
  const notify = (text: string) => {
    setToast(text);
    window.setTimeout(() => setToast(""), 2400);
  };
  const refreshData = () => {
    setRefresh("Ahora · vista demostrativa");
    notify("Vista de ejemplo actualizada; no consulta un tenant de Power BI.");
  };

  return (
    <main className="pbi-shell">
      <aside className="pbi-rail">
        <div className="pbi-brand"><span className="pbi-brand-mark"><Activity size={17} /></span><div><b>AESE</b><small>OPERACIÓN SE</small></div></div>
        <div className="pbi-rail-label">ANÁLISIS</div>
        {[
          ["Resumen ejecutivo", BarChart3], ["Competencias", GraduationCap],
          ["Formación", Users], ["Evaluaciones OTS", FileBarChart2],
        ].map(([label, Icon]: any) => (
          <button key={label} className={`pbi-nav ${view === label ? "active" : ""}`} onClick={() => setView(label)}>
            <Icon size={15} />{label}
          </button>
        ))}
        <div className="pbi-rail-bottom"><span className="pbi-dot" /> DEMOSTRACIÓN<br /><small>Datos sintéticos · v0.8</small></div>
      </aside>
      <section className="pbi-main">
        <header className="pbi-topbar">
          <div className="pbi-crumb">AESE <span>/</span> Reportes <span>/</span> <b>{view}</b></div>
          <div className="pbi-top-actions"><span className="pbi-demo-pill">MODELO DE REFERENCIA</span><button className="pbi-export" onClick={() => notify("Exportación ilustrativa: se habilitaría con permisos y conexión institucional.")}><Download size={14} /> Exportar</button><div className="pbi-avatar">DP</div></div>
        </header>
        <div className="pbi-content">
          <div className="pbi-heading-row">
            <div><div className="pbi-eyebrow">INTELIGENCIA DE ENTRENAMIENTO</div><h1>{view}</h1><p>Competencias, avance formativo y resultados OTS en una sola lectura.</p></div>
            <button className="pbi-refresh" onClick={refreshData}><RefreshCw size={14} /> Actualizar vista</button>
          </div>
          <div className="pbi-filters">
            <label><span>Programa</span><select value={program} onChange={(e) => setProgram(e.target.value)}>{programs.map((item) => <option key={item}>{item}</option>)}</select><ChevronDown size={13} /></label>
            <label><span>Periodo</span><select value={period} onChange={(e) => setPeriod(e.target.value)}><option>Últimos 6 meses</option><option>Últimos 90 días</option><option>Año actual</option></select><ChevronDown size={13} /></label>
            <div className="pbi-filter-note"><CalendarDays size={13} /> 01 ene — 30 jun 2025</div>
            <div className="pbi-updated"><span className="pbi-green-dot" /> Modelo actualizado · {refresh}</div>
          </div>
          <div className="pbi-kpis">
            <Kpi label="Personas en seguimiento" value="128" note="6 más que el periodo anterior" trend="+4.9%" icon={Users} />
            <Kpi label="Competencias conformes" value="82.4%" note="meta institucional de referencia: 85%" trend="+3.2 pts" icon={CheckCircle2} />
            <Kpi label="Horas de formación" value="438 h" note="de 610 h planificadas" trend="71.8%" icon={Clock3} />
            <Kpi label="Brechas prioritarias" value="23" note="8 requieren revisión de instructor" trend="−5" icon={ShieldAlert} />
          </div>
          <div className="pbi-chart-grid">
            <section className="pbi-panel pbi-trend-panel">
              <PanelHead title="Evolución de competencia" sub="Promedio de criterios observables · escala 1–4" action="Ver detalle" onClick={() => setView("Competencias")} />
              <div className="pbi-chart-legend"><span><i className="legend-teal" /> Nivel demostrado</span><span><i className="legend-line" /> Nivel requerido 3.0</span><b>3.42 <small>/ 4</small></b></div>
              <div className="pbi-line-chart">
                <div className="pbi-ylabels"><span>4.0</span><span>3.0</span><span>2.0</span><span>1.0</span></div>
                <svg viewBox="0 0 700 196" preserveAspectRatio="none" role="img" aria-label="Tendencia demostrativa de competencia">
                  <defs><linearGradient id="pbiFill" x1="0" x2="0" y1="0" y2="1"><stop offset="0%" stopColor="#42998b" stopOpacity=".22" /><stop offset="100%" stopColor="#42998b" stopOpacity="0" /></linearGradient></defs>
                  {[18, 70, 122, 174].map(y => <line key={y} x1="0" x2="700" y1={y} y2={y} stroke="#e6ece8" strokeDasharray={y === 70 ? "5 5" : "0"} />)}
                  <path d="M0 145 C40 135 45 124 64 130 S105 120 127 126 S160 95 191 107 S226 88 254 104 S288 77 318 91 S353 68 382 82 S420 62 446 70 S485 47 509 60 S553 38 573 49 S615 30 636 42 S676 22 700 31 V196 H0Z" fill="url(#pbiFill)" />
                  <path d="M0 145 C40 135 45 124 64 130 S105 120 127 126 S160 95 191 107 S226 88 254 104 S288 77 318 91 S353 68 382 82 S420 62 446 70 S485 47 509 60 S553 38 573 49 S615 30 636 42 S676 22 700 31" fill="none" stroke="#247d73" strokeWidth="3" vectorEffect="non-scaling-stroke" />
                  {trend.map((n, i) => <circle key={i} cx={i * 63.6} cy={166 - n * 1.48} r="3.2" fill="#f9fcfa" stroke="#247d73" strokeWidth="2" vectorEffect="non-scaling-stroke" />)}
                  <line x1="0" x2="700" y1="70" y2="70" stroke="#cf9952" strokeDasharray="6 5" vectorEffect="non-scaling-stroke" />
                </svg>
              </div>
              <div className="pbi-months"><span>ENE</span><span>FEB</span><span>MAR</span><span>ABR</span><span>MAY</span><span>JUN</span><span>JUL</span><span>AGO</span><span>SEP</span><span>OCT</span><span>NOV</span><span>DIC</span></div>
              <div className="pbi-chart-foot">La línea discontinua representa el nivel 3 requerido en el ejemplo, sujeto a validación por DOCSE.</div>
            </section>
            <section className="pbi-panel">
              <PanelHead title="Estado del plan formativo" sub="Personas por estado de avance" action="Abrir formación" onClick={() => setView("Formación")} />
              <div className="pbi-donut-area">
                <div className="pbi-donut"><div><b>128</b><small>personas</small></div></div>
                <div className="pbi-donut-legend"><Legend color="#247d73" label="Completado" value="46 · 35.9%" /><Legend color="#75afa0" label="En curso" value="58 · 45.3%" /><Legend color="#e4b56f" label="Pendiente" value="18 · 14.1%" /><Legend color="#b8c6be" label="Vencido" value="6 · 4.7%" /></div>
              </div>
              <div className="pbi-insight"><span><Activity size={14} /></span><p><b>Lectura del periodo</b><br />La mayor brecha está en gestión de contingencias. Priorizar práctica OTS antes de la próxima recertificación.</p></div>
            </section>
          </div>
          <section className="pbi-panel pbi-table-panel">
            <PanelHead title="Competencias y programas" sub="Seguimiento comparativo · seleccionar fila para explorar" action="Filtros avanzados" onClick={() => notify("Los filtros avanzados se definirían con los propietarios del modelo de datos.")} />
            <div className="pbi-table-scroll"><table className="pbi-table"><thead><tr><th>Competencia / programa</th><th>Personas</th><th>Plan completado</th><th>Brechas abiertas</th><th>Promedio OTS</th><th>Lectura</th></tr></thead><tbody>
              {visibleRows.map((row, index) => <tr key={row.name} className={selectedBar === index ? "selected" : ""} onClick={() => { setSelectedBar(index); notify(`Detalle ilustrativo: ${row.name}`); }}>
                <td><b>{row.name}</b><small>Operación · criterio observable</small></td><td>{row.people}</td><td><div className="pbi-progress"><span style={{ width: `${row.progress}%` }} /></div><small className="pbi-progress-label">{row.progress}%</small></td><td><span className={row.gap > 10 ? "pbi-gap-high" : "pbi-gap"}>{row.gap}</span></td><td>{row.score}</td><td><span className={`pbi-status ${row.gap > 10 ? "attention" : ""}`}>{row.gap > 10 ? "Atención" : "En seguimiento"}</span></td>
              </tr>)}
            </tbody></table></div>
            <div className="pbi-table-bottom"><span>Fuente conceptual: expedientes, asignaciones y evaluaciones AESE.</span><button onClick={() => notify("La conexión requiere workspace, licencia, dataset y permisos de ICE.")}><Filter size={12} /> Configurar filtros</button></div>
          </section>
          <footer className="pbi-footer"><span><ShieldAlert size={13} /> Prototipo visual: no está conectado a Power BI ni a datos ICE.</span><span>Diseño de referencia · filtros, métricas y criterios sujetos a aprobación</span></footer>
        </div>
        {toast && <div className="pbi-toast">{toast}</div>}
      </section>
    </main>
  );
}

function Kpi({ label, value, note, trend, icon: Icon }: { label: string; value: string; note: string; trend: string; icon: React.ElementType }) {
  return <article className="pbi-kpi"><div className="pbi-kpi-top"><span>{label}</span><i><Icon size={15} /></i></div><strong>{value}</strong><div className="pbi-kpi-note"><span className="pbi-trend"><ArrowUpRight size={12} />{trend}</span>{note}</div></article>;
}
function PanelHead({ title, sub, action, onClick }: { title: string; sub: string; action: string; onClick: () => void }) {
  return <div className="pbi-panel-head"><div><h2>{title}</h2><p>{sub}</p></div><button onClick={onClick}>{action} <ArrowDownRight size={12} /></button></div>;
}
function Legend({ color, label, value }: { color: string; label: string; value: string }) {
  return <div className="pbi-legend-row"><span><i style={{ background: color }} />{label}</span><b>{value}</b></div>;
}
