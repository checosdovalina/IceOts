import React, { useMemo, useState } from "react";
import {
  Activity, AlertTriangle, ArrowRight, Award, Bell, BookOpen, CalendarDays,
  Check, ChevronDown, ChevronLeft, ChevronRight, ClipboardCheck, Clock3,
  FileText, Filter, Gauge, GraduationCap, Layers3, MessageSquare, Paperclip, Plus,
  Search, Send, Settings2, ShieldCheck, Target, UserRound, Users, X, Zap
} from "lucide-react";
import "./_group.css";
import { AnnualProgramModule, CompetenciesModule, useTrainingState } from "./_trainingModules";
import { AdminModule } from "./_adminModule";

type Page = "Inicio" | "Expedientes" | "Competencias y DNC" | "Programa anual" | "Cursos" | "Simulador" | "Evaluación OTS" | "Certificación" | "Reportes" | "Mensajes" | "Agenda" | "Administración";
type Operator = { initials: string; name: string; role: string; unit: string; status: string; gaps: number; progress: number };

const operators: Operator[] = [
  { initials: "MR", name: "Mariana Rojas Solís", role: "Operadora de transmisión", unit: "Centro de Control · San José", status: "En desarrollo", gaps: 2, progress: 76 },
  { initials: "JL", name: "Javier Leiva Mora", role: "Operador de generación", unit: "Centro de Control · Cachí", status: "Vigente", gaps: 1, progress: 91 },
  { initials: "AC", name: "Andrea Campos Vega", role: "Supervisora de turno", unit: "Centro de Control · San José", status: "Por recertificar", gaps: 3, progress: 68 },
  { initials: "DP", name: "Diego Porras Chacón", role: "Instructor OTS", unit: "Centro de Entrenamiento", status: "Vigente", gaps: 0, progress: 94 },
  { initials: "SL", name: "Sofía León Jiménez", role: "Operadora de transmisión", unit: "Centro de Control · San José", status: "En desarrollo", gaps: 2, progress: 72 },
];
const navItems: { label: Page; icon: React.ElementType; group: string }[] = [
  { label: "Inicio", icon: Gauge, group: "OPERACIÓN" },
  { label: "Expedientes", icon: Users, group: "OPERACIÓN" },
  { label: "Competencias y DNC", icon: Target, group: "OPERACIÓN" },
  { label: "Programa anual", icon: CalendarDays, group: "FORMACIÓN" },
  { label: "Cursos", icon: BookOpen, group: "FORMACIÓN" },
  { label: "Simulador", icon: Activity, group: "FORMACIÓN" },
  { label: "Evaluación OTS", icon: ClipboardCheck, group: "FORMACIÓN" },
  { label: "Certificación", icon: Award, group: "FORMACIÓN" },
  { label: "Reportes", icon: Activity, group: "GESTIÓN" },
  { label: "Mensajes", icon: MessageSquare, group: "GESTIÓN" },
  { label: "Agenda", icon: CalendarDays, group: "GESTIÓN" },
  { label: "Administración", icon: Settings2, group: "SISTEMA" },
];

const initialComments = [
  { initials: "DP", name: "Diego Porras · Instructor", time: "09:14:32", tag: "Conciencia situacional", text: "Identifica la variación de frecuencia en barra norte y verbaliza la tendencia antes de ejecutar la maniobra." },
  { initials: "VC", name: "Valeria Chaves · Observadora", time: "09:17:08", tag: "Comunicación", text: "Confirma la orden de apertura con el centro de generación. Comunicación cerrada y precisa." },
  { initials: "DP", name: "Diego Porras · Instructor", time: "09:23:51", tag: "Gestión del error", text: "Revisa la condición de sincronismo sin indicación del instructor. Mantiene pausa segura." },
];

function Badge({ children, tone = "neutral" }: { children: React.ReactNode; tone?: string }) {
  return <span className={`aese-badge ${tone}`}><i />{children}</span>;
}
function Button({ children, onClick, primary = false, small = false }: { children: React.ReactNode; onClick?: () => void; primary?: boolean; small?: boolean }) {
  return <button className={`aese-btn${primary ? " primary" : ""}${small ? " small" : ""}`} onClick={onClick}>{children}</button>;
}

export function AESE() {
  const [page, setPage] = useState<Page>(() => {
    const params = new URLSearchParams(window.location.search);
    return params.get("page") === "Administración" ? "Administración" : "Inicio";
  });
  const [query, setQuery] = useState("");
  const [toast, setToast] = useState("");
  const [modal, setModal] = useState("");
  const [selectedOperator, setSelectedOperator] = useState(operators[0]);
  const [selectedSession, setSelectedSession] = useState("Estabilidad de frecuencia · escenario 04");
  const [comments, setComments] = useState(initialComments);
  const [commentText, setCommentText] = useState("");
  const [commentTag, setCommentTag] = useState("Conciencia situacional");
  const [rubric, setRubric] = useState<Record<string, number>>({ "Conciencia situacional": 4, Comunicación: 4, "Toma de decisiones": 3, Liderazgo: 4, "Gestión del error": 4 });
  const [courseTab, setCourseTab] = useState("Catálogo");
  const [statusFilter, setStatusFilter] = useState("Todos los estados");
  const [inbox, setInbox] = useState(0);
  const [messageInput, setMessageInput] = useState("");
  const [messages, setMessages] = useState([
    { mine: false, text: "La guía de estabilización quedó revisada. ¿Podemos usarla en la sesión del jueves?", time: "Ayer · 15:42" },
    { mine: true, text: "Sí. Incorporé los criterios de comunicación y pausa segura al debriefing.", time: "Ayer · 16:05" },
  ]);
  const [adminToggles, setAdminToggles] = useState([true, false, true]);
  const [currentMonth, setCurrentMonth] = useState(5);
  const [selectedDay, setSelectedDay] = useState(18);
  const [assessment, setAssessment] = useState("Banco de preguntas");
  const [remindersVisible, setRemindersVisible] = useState(false);
  const [filterRole, setFilterRole] = useState("Todos los perfiles");
  const [scenario, setScenario] = useState("Estabilidad de frecuencia · escenario 04");
  const [otsStage, setOtsStage] = useState(0);
  const [otsChecklist, setOtsChecklist] = useState([true, true, false, false]);
  const [sessionMarks, setSessionMarks] = useState<string[]>([]);
  const [debrief, setDebrief] = useState({ strengths: "", improve: "", reflection: "" });
  const [debriefClosed, setDebriefClosed] = useState(false);
  const [otsFollowups, setOtsFollowups] = useState<string[]>([]);
  const [localPlans, setLocalPlans] = useState<{ competence: string; participant: string; date: string }[]>([]);
  const training = useTrainingState(operators);

  React.useEffect(() => {
    if (!toast) return;
    const timer = window.setTimeout(() => setToast(""), 2800);
    return () => window.clearTimeout(timer);
  }, [toast]);

  const filteredOperators = useMemo(() => operators.filter((person) => {
    const term = query.toLocaleLowerCase();
    const match = !term || `${person.name} ${person.role} ${person.unit}`.toLocaleLowerCase().includes(term);
    return match && (filterRole === "Todos los perfiles" || person.role.includes(filterRole));
  }), [query, filterRole]);

  const notify = (text: string) => setToast(text);
  const go = (next: Page) => { setPage(next); setQuery(""); };
  const addComment = () => {
    if (!commentText.trim()) { notify("Escriba una observación antes de guardar."); return; }
    const now = new Date();
    setComments([{ initials: "DP", name: "Diego Porras · Instructor", time: now.toLocaleTimeString("es-CR", { hour: "2-digit", minute: "2-digit", second: "2-digit", hour12: false }), tag: commentTag, text: commentText.trim() }, ...comments]);
    setCommentText("");
    notify("Observación agregada a esta sesión de demostración.");
  };
  const sendMessage = () => {
    if (!messageInput.trim()) return;
    const now = new Date();
    setMessages([...messages, { mine: true, text: messageInput.trim(), time: `Hoy · ${now.toLocaleTimeString("es-CR", { hour: "2-digit", minute: "2-digit", hour12: false })}` }]);
    setMessageInput("");
    notify("Mensaje agregado al hilo local de demostración; no se envió fuera del prototipo.");
  };

  const PageHead = ({ eyebrow, title, subtitle, action }: { eyebrow: string; title: string; subtitle: string; action?: React.ReactNode }) => (
    <div className="aese-page-head">
      <div><div className="aese-eyebrow">{eyebrow}</div><h1 className="aese-title">{title}</h1><p className="aese-subtitle">{subtitle}</p></div>
      {action && <div className="aese-actions">{action}</div>}
    </div>
  );
  const SearchBox = ({ placeholder = "Buscar por nombre, perfil o unidad" }: { placeholder?: string }) => (
    <label className="aese-inline-search"><Search size={13} /><input value={query} onChange={(e) => setQuery(e.target.value)} placeholder={placeholder} /></label>
  );

  const dashboard = () => <>
    <PageHead eyebrow="Jueves, 18 de junio · Centro de operación" title="Buen día, Diego" subtitle="Vista de entrenamiento y competencias · datos de demostración" action={<><Button onClick={() => go("Agenda")}><CalendarDays /> Ver agenda</Button><Button primary onClick={() => go("Evaluación OTS")}><Plus /> Nueva evaluación</Button></>} />
    <div className="aese-grid aese-stats">
      {[["Expedientes activos", "128", "+ 6 este mes", Users], ["Brechas por atender", "23", "8 prioritarias", Target], ["Sesiones OTS · junio", "17", "12 evaluadas", ClipboardCheck], ["Certificaciones vigentes", "94.6%", "118 de 125 personas", ShieldCheck]].map(([label, value, note, Icon]: any) =>
        <div className="aese-card aese-stat" key={label}><div className="aese-stat-top"><span>{label}</span><Icon /></div><div className="aese-stat-value">{value}</div><div className="aese-stat-note"><span className="aese-up">{note}</span></div></div>
      )}
    </div>
    <div className="aese-grid aese-dashboard-grid">
      <div>
        <section className="aese-card aese-journey">
          <div className="aese-card-head" style={{ padding: 0, border: 0 }}>
            <div><div className="aese-card-title">Ciclo de desarrollo operativo</div><div className="aese-card-caption">Trazabilidad de competencia a certificación</div></div>
            <button className="aese-text-action" onClick={() => go("Expedientes")}>Ver expedientes <ArrowRight size={12} style={{ verticalAlign: "middle" }} /></button>
          </div>
          <div className="aese-journey-flow">
            {[["Expediente", "128 perfiles", Users], ["Brechas", "23 pendientes", Target], ["Entrenamiento", "11 en curso", BookOpen], ["Evaluación OTS", "4 por revisar", ClipboardCheck], ["Certificación", "9 por vencer", Award]].map(([name, detail, Icon], i) =>
              <div className={`aese-step${i === 2 ? " current" : ""}`} key={name as string} onClick={() => go((["Expedientes", "Expedientes", "Cursos", "Evaluación OTS", "Certificación"] as Page[])[i])} style={{ cursor: "pointer" }}>
                <div className="aese-step-mark"><Icon size={14} /></div><div className="aese-step-label">{name as string}</div><div className="aese-step-detail">{detail as string}</div>
              </div>
            )}
          </div>
        </section>
        <div className="aese-grid aese-lower-grid">
          <section className="aese-card">
            <div className="aese-card-head"><div><div className="aese-card-title">Atención prioritaria</div><div className="aese-card-caption">Brechas y vencimientos próximos</div></div><button className="aese-text-action" onClick={() => go("Expedientes")}>Ver todo</button></div>
            <div className="aese-list">
              {operators.slice(0, 3).map((person, i) => <div className="aese-row" key={person.initials}>
                <div className="aese-avatar">{person.initials}</div><div className="aese-row-main"><div className="aese-row-title">{person.name}</div><div className="aese-row-sub">{i === 0 ? "Procedimientos de maniobra · nivel 2" : i === 1 ? "Coordinación de eventos · nivel 3" : "Certificación vence en 42 días"}</div></div><Badge tone={i === 2 ? "warn" : "info"}>{i === 2 ? "Vence pronto" : "Brecha"}</Badge>
              </div>)}
            </div>
          </section>
          <section className="aese-card">
            <div className="aese-card-head"><div><div className="aese-card-title">Próximas actividades</div><div className="aese-card-caption">Agenda del equipo formador</div></div><button className="aese-text-action" onClick={() => go("Agenda")}>Agenda</button></div>
            <div className="aese-activity">
              <div className="aese-activity-item"><span className="aese-time">09:00</span><div className="aese-activity-copy"><b>OTS · Estabilidad de frecuencia</b><br />Mariana Rojas · sala de simulación 2<Badge tone="ok">En curso</Badge></div></div>
              <div className="aese-activity-item"><span className="aese-time">13:30</span><div className="aese-activity-copy"><b>Debriefing y evaluación</b><br />Javier Leiva · sala de simulación 1</div></div>
              <div className="aese-activity-item"><span className="aese-time">15:00</span><div className="aese-activity-copy"><b>Revisión de criterios · DOCSE</b><br />Equipo instructor · sala 4</div></div>
            </div>
          </section>
        </div>
      </div>
      <div className="aese-grid" style={{ alignContent: "start" }}>
        <section className="aese-card">
          <div className="aese-card-head"><div><div className="aese-card-title">Pulso de formación</div><div className="aese-card-caption">Plan mensual · junio 2025</div></div><Badge tone="ok">En seguimiento</Badge></div>
          <div style={{ padding: "17px" }}>
            <div style={{ display: "flex", alignItems: "end", gap: 9 }}><strong style={{ font: "700 29px Manrope", color: "#254a4b" }}>72%</strong><span style={{ fontSize: 10, color: "#82918f", paddingBottom: 4 }}>del plan de horas ejecutado</span></div>
            <div className="aese-mini-line"><span style={{ width: "72%" }} /></div>
            <div style={{ display: "flex", justifyContent: "space-between", marginTop: 9, fontSize: 9, color: "#83918f" }}><span>438 h completadas</span><span>610 h planificadas</span></div>
          </div>
          <div className="aese-list" style={{ paddingTop: 0 }}>
            <div className="aese-row"><div className="aese-course-icon"><BookOpen /></div><div className="aese-row-main"><div className="aese-row-title">Protección y maniobras</div><div className="aese-row-sub">8 personas asignadas</div></div><span className="aese-level">68%</span></div>
            <div className="aese-row"><div className="aese-course-icon"><Zap /></div><div className="aese-row-main"><div className="aese-row-title">Operación en contingencia</div><div className="aese-row-sub">5 personas asignadas</div></div><span className="aese-level">82%</span></div>
          </div>
        </section>
        <section className="aese-card">
          <div className="aese-card-head"><div><div className="aese-card-title">Actividad reciente</div><div className="aese-card-caption">Últimos movimientos en el entorno</div></div><button className="aese-text-action" onClick={() => go("Reportes")}>Bitácora</button></div>
          <div className="aese-activity">
            <div className="aese-activity-item"><span className="aese-time">10:32</span><div className="aese-activity-copy"><b>Sesión evaluada</b><br />Javier Leiva · OTS, escenario 02</div></div>
            <div className="aese-activity-item"><span className="aese-time">09:48</span><div className="aese-activity-copy"><b>Contenido actualizado</b><br />Guía de operación · v1.4 (demostración)</div></div>
          </div>
        </section>
        <div className="aese-banner"><AlertTriangle /><span><b>Entorno de demostración.</b> No conectado a sistemas ICE. Datos, actividad y resultados son sintéticos y locales.</span></div>
      </div>
    </div>
    <section className="aese-card" style={{ marginTop: 15 }}>
      <div className="aese-card-head">
        <div>
          <div className="aese-card-title">Mapa funcional de la propuesta</div>
          <div className="aese-card-caption">Cobertura visual de E1, E2 y E3 · los módulos son demostrativos, no evidencia de construcción</div>
        </div>
        <Badge tone="warn">Prototipo de alcance</Badge>
      </div>
      <div style={{ display: "grid", gridTemplateColumns: "repeat(auto-fit,minmax(240px,1fr))", gap: 0, padding: "4px 15px 15px" }}>
        {[
          { code: "E1", title: "Modelo operativo y competencias", detail: "Perfiles, niveles requeridos, evaluación, certificación, programas de entrenamiento e indicadores.", action: "Expedientes", link: "Abrir competencias" },
          { code: "E2", title: "Aplicativo AESE", detail: "Expedientes, cursos y repositorio, SCORM conceptual, evaluaciones online, OTS, certificación, reportes y administración.", action: "Cursos", link: "Explorar aplicativo" },
          { code: "E3", title: "Capacitación de instructores", detail: "Ruta de 80 horas: aprendizaje adulto, diseño instruccional, factores humanos, evaluación y debriefing.", action: "Agenda", link: "Ver ruta formativa" },
        ].map((item, index) => (
          <div key={item.code} style={{ padding: "13px 15px", borderLeft: index ? "1px solid #e8eeea" : "0" }}>
            <div style={{ display: "flex", alignItems: "center", gap: 8, marginBottom: 8 }}>
              <span style={{ font: "600 10px 'IBM Plex Mono',monospace", color: "#276d65", background: "#e8f2ec", padding: "4px 6px", borderRadius: 4 }}>{item.code}</span>
              <b style={{ color: "#29484c", fontSize: 11 }}>{item.title}</b>
            </div>
            <p style={{ color: "#71827f", fontSize: 10, lineHeight: 1.55, minHeight: 46, margin: "0 0 9px" }}>{item.detail}</p>
            <button className="aese-text-action" onClick={() => go(item.action as Page)}>{item.link} <ArrowRight size={12} style={{ verticalAlign: "middle" }} /></button>
          </div>
        ))}
      </div>
      <div style={{ margin: "0 15px 15px", padding: "10px 12px", borderRadius: 5, background: "#f8f7f1", color: "#7e7054", fontSize: 9, lineHeight: 1.55 }}>
        <b>Alcance no conectado en esta vista:</b> simulador/telemetría, runtime SCORM, Power BI, AD/MFA, Microsoft 365, carga real de archivos y persistencia. Requieren validación técnica, accesos y construcción; esta maqueta no los simula como servicios activos.
      </div>
    </section>
  </>;

  const expedientePage = () => <>
    <PageHead eyebrow="Operación / personas" title="Expedientes del personal" subtitle="Perfiles, competencias, brechas y trayectoria de desarrollo." action={<Button primary onClick={() => setModal("Nuevo expediente") }><Plus /> Nuevo expediente</Button>} />
    <div className="aese-toolbar"><SearchBox /><select className="aese-filter" value={filterRole} onChange={(e) => setFilterRole(e.target.value)}><option>Todos los perfiles</option><option>Operador</option><option>Supervisora</option><option>Instructor</option></select><select className="aese-filter" value={statusFilter} onChange={(e) => setStatusFilter(e.target.value)}><option>Todos los estados</option><option>En desarrollo</option><option>Vigente</option><option>Por recertificar</option></select><Button onClick={() => { setFilterRole("Todos los perfiles"); setStatusFilter("Todos los estados"); setQuery(""); }}>Limpiar filtros</Button></div>
    <div className="aese-card aese-table-wrap"><table className="aese-table"><thead><tr><th>Persona / puesto</th><th>Unidad</th><th>Competencias</th><th>Brechas</th><th>Estado</th><th></th></tr></thead><tbody>
      {filteredOperators.filter(p => statusFilter === "Todos los estados" || p.status === statusFilter).map((p) => <tr key={p.initials} onClick={() => setSelectedOperator(p)} style={{ cursor: "pointer", background: selectedOperator.initials === p.initials ? "#f0f6f1" : undefined }}>
        <td><div className="aese-person"><div className="aese-avatar">{p.initials}</div><div><b>{p.name}</b><small>{p.role}</small></div></div></td><td>{p.unit}</td><td><div style={{ display: "flex", alignItems: "center", gap: 8 }}><span>{p.progress}%</span><div className="aese-progress"><span style={{ width: `${p.progress}%` }} /></div></div></td><td>{p.gaps ? <Badge tone="warn">{p.gaps} abiertas</Badge> : <Badge tone="ok">Sin brechas</Badge>}</td><td><Badge tone={p.status === "Vigente" ? "ok" : p.status === "Por recertificar" ? "warn" : "info"}>{p.status}</Badge></td><td><button className="aese-text-action" onClick={(e) => { e.stopPropagation(); setSelectedOperator(p); }}>Abrir →</button></td>
      </tr>)}
      {!filteredOperators.length && <tr><td colSpan={6}><div className="aese-empty">No hay personas que coincidan con la búsqueda.</div></td></tr>}
    </tbody></table></div>
    <div className="aese-profile-grid" style={{ marginTop: 14 }}>
      <div className="aese-card">
        <div className="aese-profile-hero"><div className="aese-profile-avatar">{selectedOperator.initials}</div><div><div className="aese-profile-name">{selectedOperator.name}</div><div className="aese-profile-meta">{selectedOperator.role} · {selectedOperator.unit}</div><div style={{ marginTop: 9 }}><Badge tone="info">{selectedOperator.status}</Badge></div></div><Button small onClick={() => setModal(`Editar expediente · ${selectedOperator.name}`)}>Editar perfil</Button></div>
        <div className="aese-facts" style={{ margin: "0 18px 17px" }}>
          <div className="aese-fact"><label>Experiencia</label><strong>8 años · transmisión</strong></div><div className="aese-fact"><label>Última evaluación</label><strong>12 jun 2025 · OTS</strong></div><div className="aese-fact"><label>Horas de simulador</label><strong>46.5 h acumuladas</strong></div>
        </div>
        <div className="aese-card-head"><div><div className="aese-card-title">Competencias del perfil</div><div className="aese-card-caption">Escala de dominio 1–4 · revisión vigente</div></div><button className="aese-text-action" onClick={() => go("Evaluación OTS")}>Ver evaluaciones</button></div>
        {[["Maniobras de transmisión", "Nivel 3 · autónomo", 76, "En desarrollo"], ["Conciencia situacional", "Nivel 2 · funcional", 58, "Brecha"], ["Comunicación operativa", "Nivel 3 · autónomo", 85, "Conforme"], ["Gestión de contingencias", "Nivel 2 · funcional", 63, "Brecha"]].map(([name, detail, progress, state]) =>
          <div className="aese-competency" key={name as string}><div className="aese-competency-name">{name as string}<small>{detail as string}</small></div><div className="aese-progress"><span style={{ width: `${progress}%` }} /></div><Badge tone={state === "Brecha" ? "warn" : state === "Conforme" ? "ok" : "info"}>{state as string}</Badge></div>
        )}
      </div>
      <div>
        <section className="aese-card">
          <div className="aese-card-head"><div><div className="aese-card-title">Brechas y plan sugerido</div><div className="aese-card-caption">Prioridad basada en nivel requerido del puesto</div></div></div>
          <div className="aese-list">
            <div className="aese-row"><div className="aese-avatar" style={{ borderRadius: "50%" }}>01</div><div className="aese-row-main"><div className="aese-row-title">Conciencia situacional</div><div className="aese-row-sub">Requerido 3 · actual 2</div></div><Badge tone="warn">Prioridad alta</Badge></div>
            <div className="aese-row"><div className="aese-avatar" style={{ borderRadius: "50%" }}>02</div><div className="aese-row-main"><div className="aese-row-title">Gestión de contingencias</div><div className="aese-row-sub">Requerido 3 · actual 2</div></div><Badge tone="info">En plan</Badge></div>
          </div>
          <div className="aese-gap-banner">Siguiente paso recomendado: práctica guiada OTS con foco en reconocimiento de tendencias y comunicación cerrada.</div>
           {localPlans.filter(plan => plan.participant === selectedOperator.name).length > 0 && <div style={{ padding: "0 15px 10px" }}><div className="aese-card-caption" style={{ marginBottom: 6 }}>Seguimientos propuestos en esta sesión local</div>{localPlans.filter(plan => plan.participant === selectedOperator.name).map((plan, i) => <div className="aese-row" key={`${plan.competence}-${i}`}><div className="aese-row-main"><div className="aese-row-title">{plan.competence}</div><div className="aese-row-sub">Plan de ejemplo · fecha sugerida {plan.date}</div></div><Badge tone="warn">Propuesto</Badge></div>)}</div>}
          <div style={{ padding: "12px 15px", display: "flex", gap: 7 }}><Button primary small onClick={() => go("Cursos")}><GraduationCap /> Asignar formación</Button><Button small onClick={() => go("Evaluación OTS")}><ClipboardCheck /> Registrar OTS</Button></div>
        </section>
        <section className="aese-card" style={{ marginTop: 14 }}>
          <div className="aese-card-head"><div><div className="aese-card-title">Trazabilidad reciente</div><div className="aese-card-caption">Competencia → entrenamiento → resultado</div></div></div>
          <div className="aese-activity"><div className="aese-activity-item"><span className="aese-time">12 JUN</span><div className="aese-activity-copy"><b>Evaluación OTS · 3.7 / 4</b><br />Escenario: estabilidad de frecuencia</div></div><div className="aese-activity-item"><span className="aese-time">03 JUN</span><div className="aese-activity-copy"><b>Curso asignado · 68% completado</b><br />Protección y maniobras de transmisión</div></div><div className="aese-activity-item"><span className="aese-time">22 MAY</span><div className="aese-activity-copy"><b>Brecha documentada</b><br />Conciencia situacional · observación OTS</div></div></div>
        </section>
      </div>
    </div>
  </>;

  const coursesPage = () => <>
    <PageHead eyebrow="Formación / contenidos" title="Cursos y repositorio" subtitle="Contenido controlado, asignaciones y progreso de aprendizaje." action={<><Button onClick={() => setModal("Nuevo curso")}><Plus /> Crear curso</Button><Button primary onClick={() => setModal("Asignar formación")}><Users /> Asignar curso</Button></>} />
    <div className="aese-tabs">{["Catálogo", "Mis asignaciones", "Repositorio", "Evaluación en línea"].map(tab => <button key={tab} onClick={() => setCourseTab(tab)} className={`aese-tab${courseTab === tab ? " active" : ""}`}>{tab}</button>)}</div>
    {courseTab === "Catálogo" && <div className="aese-course-layout">
      <div className="aese-card">
        {[["Protección y maniobras de transmisión", "Operación · 6 módulos · 4 h 30 min", "Versión 1.4 · vigente", "84%"], ["Operación en contingencia de frecuencia", "Operación · 4 módulos · 3 h", "Versión 2.1 · vigente", "72%"], ["Factores humanos en centros de control", "Factores humanos · 5 módulos · 2 h 45 min", "Versión 1.2 · vigente", "Nuevo"], ["Seguridad en subestaciones", "Seguridad · 3 módulos · 2 h", "Versión 1.0 · revisión", "61%"]].map(([title, meta, version, progress], i) => <div className="aese-course-row" key={title}><div className="aese-course-icon">{i === 0 ? <Zap /> : i === 1 ? <Activity /> : <BookOpen />}</div><div><div className="aese-course-title">{title}</div><div className="aese-course-meta">{meta} · {version}</div></div><Button small onClick={() => setModal(`Curso · ${title}`)}>{progress === "Nuevo" ? "Ver curso" : `${progress} · Abrir`}</Button></div>)}
      </div>
      <div className="aese-grid" style={{ alignContent: "start" }}>
        <section className="aese-card"><div className="aese-card-head"><div><div className="aese-card-title">Paquete SCORM ilustrativo</div><div className="aese-card-caption">Recurso de demostración · sin runtime</div></div><Badge tone="warn">No ejecutable</Badge></div><div style={{ padding: 17 }}><div style={{ display: "flex", gap: 12, alignItems: "center" }}><div className="aese-course-icon"><Layers3 /></div><div><div className="aese-course-title">Operación de interruptores · SCORM 1.2</div><div className="aese-course-meta">Paquete visual de ejemplo · v0.3</div></div></div><div className="aese-gap-banner" style={{ marginTop: 14 }}>El prototipo no carga ni valida paquetes SCORM. La tarjeta representa una ficha de contenido; no se realiza subida ni reproducción.</div><div style={{ marginTop: 12 }}><Button small onClick={() => setModal("Vista de paquete SCORM")}>Inspeccionar ficha ilustrativa</Button></div></div></section>
        <section className="aese-card"><div className="aese-card-head"><div><div className="aese-card-title">Material reciente</div><div className="aese-card-caption">Repositorio formativo</div></div></div><div className="aese-list"><div className="aese-row"><FileText size={15} color="#64857b" /><div className="aese-row-main"><div className="aese-row-title">Guía operativa · v1.4</div><div className="aese-row-sub">PDF · revisado 12 jun</div></div><button className="aese-text-action" onClick={() => setModal("Ficha de material")}>Ver</button></div><div className="aese-row"><FileText size={15} color="#64857b" /><div className="aese-row-main"><div className="aese-row-title">Lista de verificación OTS</div><div className="aese-row-sub">Documento · v2.0 vigente</div></div><button className="aese-text-action" onClick={() => setModal("Ficha de material")}>Ver</button></div></div></section>
      </div>
    </div>}
    {courseTab === "Mis asignaciones" && <div className="aese-card"><div className="aese-card-head"><div><div className="aese-card-title">Asignaciones activas</div><div className="aese-card-caption">Seguimiento por persona</div></div><SearchBox placeholder="Buscar persona o curso" /></div><div className="aese-table-wrap"><table className="aese-table"><thead><tr><th>Participante</th><th>Curso</th><th>Progreso</th><th>Fecha límite</th><th>Estado</th></tr></thead><tbody>{operators.slice(0, 4).map((p, i) => <tr key={p.initials}><td>{p.name}</td><td>{i % 2 ? "Operación en contingencia" : "Protección y maniobras"}</td><td>{[68, 91, 43, 100][i]}%</td><td>30 jun 2025</td><td><Badge tone={i === 3 ? "ok" : "info"}>{i === 3 ? "Completado" : "En curso"}</Badge></td></tr>)}</tbody></table></div></div>}
    {courseTab === "Repositorio" && <div className="aese-card"><div className="aese-card-head"><div><div className="aese-card-title">Repositorio de contenidos</div><div className="aese-card-caption">Versiones y vigencia de materiales</div></div><Button onClick={() => setModal("Agregar material") }><Plus /> Agregar material</Button></div><div className="aese-list">{["Manual de operación del sistema · capítulo 7", "Guía operativa de maniobras de transmisión", "Criterios de observación para sesión OTS", "Presentación: estabilidad y control de frecuencia"].map((x, i) => <div className="aese-row" key={x}><div className="aese-course-icon"><FileText /></div><div className="aese-row-main"><div className="aese-row-title">{x}</div><div className="aese-row-sub">v{[3, 1.4, 2, 1.1][i]} · actualizado {["02 jun", "12 jun", "28 may", "20 may"][i]} · Uso interno</div></div><Badge tone={i === 2 ? "warn" : "ok"}>{i === 2 ? "Revisión" : "Vigente"}</Badge></div>)}</div></div>}
    {courseTab === "Evaluación en línea" && <div className="aese-grid" style={{ gridTemplateColumns: "minmax(0,1fr) minmax(270px,.8fr)" }}>
      <section className="aese-card"><div className="aese-card-head"><div><div className="aese-card-title">Evaluaciones de conocimiento</div><div className="aese-card-caption">Banco de preguntas y revisión manual por rúbrica</div></div><Button small onClick={() => setModal("Nueva evaluación")}><Plus /> Crear evaluación</Button></div><div className="aese-tabs" style={{ margin: "0 15px" }}>{["Banco de preguntas", "Rúbricas de revisión"].map(tab => <button key={tab} className={`aese-tab${assessment === tab ? " active" : ""}`} onClick={() => setAssessment(tab)}>{tab}</button>)}</div>{assessment === "Banco de preguntas" ? <div className="aese-list">{[["OP-014", "Ante variación de frecuencia, ¿qué información valida antes de coordinar una maniobra?", "Selección única · Operación"], ["OP-022", "Ordene las verificaciones previas a una transferencia de carga.", "Secuencia · Maniobras"], ["FH-008", "¿Qué conducta demuestra comunicación de circuito cerrado?", "Situacional · Factores humanos"]].map(([id, q, meta]) => <div className="aese-row" key={id}><div className="aese-avatar">{id}</div><div className="aese-row-main"><div className="aese-row-title">{q}</div><div className="aese-row-sub">{meta}</div></div><button className="aese-text-action" onClick={() => setModal(`Pregunta ${id}`)}>Editar</button></div>)}</div> : <div className="aese-list">{["Razonamiento operativo", "Comunicación de circuito cerrado", "Análisis posterior al evento"].map(x => <div className="aese-row" key={x}><ClipboardCheck size={15} color="#64857b" /><div className="aese-row-main"><div className="aese-row-title">{x}</div><div className="aese-row-sub">Escala documentada · revisión humana</div></div><button className="aese-text-action" onClick={() => setModal(`Rúbrica · ${x}`)}>Ver rúbrica</button></div>)}</div>}</section>
      <div className="aese-grid" style={{ alignContent: "start" }}><div className="aese-banner"><AlertTriangle /><span>La calificación objetiva se muestra como concepto de auto-puntaje. No existe motor conectado en este prototipo; revisión de desempeño y rúbricas permanece humana.</span></div><div className="aese-banner"><ShieldCheck /><span>Sin proctoring ni análisis por IA. No se monitorea cámara, audio ni actividad de la persona.</span></div></div>
    </div>}
  </>;

  const otsPage = () => {
    const stages = ["Preparar sesión", "Ejecutar escenario", "Observar y evidenciar", "Debriefing", "Seguimiento"];
    const scoreAverage = (Object.values(rubric).reduce((a, b) => a + b, 0) / Object.values(rubric).length).toFixed(1);
    const lowestCompetency = Object.entries(rubric).sort((a, b) => a[1] - b[1])[0][0];
    const events = [
      ["08:30", "Variación de frecuencia", "Reconocer tendencia, revisar información y verbalizar hipótesis."],
      ["16:00", "Coordinación de maniobra", "Confirmar instrucciones con comunicación de circuito cerrado."],
      ["24:00", "Verificación de condición", "Pausa segura y comprobación antes de continuar."],
    ];
    const addSessionMark = (eventName: string, eventTime: string) => {
      if (sessionMarks.includes(eventName)) return;
      setSessionMarks([...sessionMarks, eventName]);
      setComments([{ initials: "DP", name: "Diego Porras · Instructor", time: eventTime, tag: commentTag, text: `Hito registrado durante el ejercicio: ${eventName}. Completar observación y evidencia en la bitácora OTS.` }, ...comments]);
      notify("Hito agregado a la bitácora local de demostración.");
    };
    return <>
      <PageHead eyebrow="Formación / evaluación del desempeño" title="Sesión OTS de principio a fin" subtitle="Preparación, observación, debriefing y seguimiento enlazados en un solo recorrido." action={<><Button onClick={() => setModal("Crear sesión OTS")}><Plus /> Nueva sesión</Button><Button primary onClick={() => setOtsStage(0)}><ClipboardCheck /> Continuar recorrido</Button></>} />
      <div className="aese-toolbar"><select className="aese-filter" value={selectedSession} onChange={(e) => setSelectedSession(e.target.value)}><option>Estabilidad de frecuencia · escenario 04</option><option>Falla de interruptor · escenario 02</option><option>Desconexión de carga · escenario 07</option></select><Badge tone={debriefClosed ? "ok" : "info"}>{debriefClosed ? "Debriefing realizado · revisión pendiente" : "Sesión de demostración"}</Badge><span style={{ fontSize: 10, color: "#82918f" }}>12 jun 2025 · 09:00–10:30</span><span style={{ marginLeft: "auto" }}><Badge tone="neutral">3 observadores · muestra</Badge></span></div>
      <section className="aese-card" style={{ marginBottom: 14, padding: "15px 17px" }}>
        <div style={{ display: "flex", justifyContent: "space-between", gap: 12, alignItems: "center", marginBottom: 13 }}>
          <div><div className="aese-card-title">Recorrido de la sesión</div><div className="aese-card-caption">Cada fase alimenta la siguiente; el resultado permanece sujeto a validación humana.</div></div>
          <span className="aese-footnote" style={{ margin: 0 }}>Fase {otsStage + 1} de 5</span>
        </div>
        <div style={{ display: "grid", gridTemplateColumns: "repeat(5,minmax(0,1fr))", gap: 7 }}>
          {stages.map((stage, index) => <button key={stage} onClick={() => setOtsStage(index)} style={{ border: index === otsStage ? "1px solid #327c70" : "1px solid #dce5df", background: index === otsStage ? "#e8f2ec" : index < otsStage ? "#f0f5f1" : "#fbfcf9", color: index === otsStage ? "#205f58" : "#6e8280", borderRadius: 6, padding: "9px 8px", textAlign: "left", minHeight: 51 }}>
            <span style={{ display: "block", font: "10px 'IBM Plex Mono',monospace", marginBottom: 4 }}>{index < otsStage ? "✓" : `0${index + 1}`}</span><span style={{ fontSize: 10, fontWeight: 700 }}>{stage}</span>
          </button>)}
        </div>
      </section>
      <div className="aese-session-band" style={{ border: "1px solid #d7e5dd", borderRadius: 7, marginBottom: 14 }}><div><div className="aese-session-title">{selectedSession}</div><div className="aese-session-meta">Participante: {selectedOperator.name} · Puesto: {selectedOperator.role} · Competencia prioritaria: {lowestCompetency}</div></div><Badge tone="info">Evaluación formativa</Badge></div>

      {otsStage === 0 && <div className="aese-grid" style={{ gridTemplateColumns: "minmax(0,1.2fr) minmax(280px,.8fr)" }}>
        <section className="aese-card"><div className="aese-card-head"><div><div className="aese-card-title">1 · Preparación y diseño</div><div className="aese-card-caption">Objetivos, condiciones iniciales, roles y criterios antes de la práctica.</div></div><Badge tone="warn">Lista de verificación</Badge></div>
          <div style={{ padding: 17 }}>
            <label style={{ display: "block", fontSize: 10, color: "#71827f", marginBottom: 6 }}>Participante</label><select className="aese-input" value={selectedOperator.initials} onChange={e => setSelectedOperator(operators.find(p => p.initials === e.target.value) || operators[0])}>{operators.map(person => <option key={person.initials} value={person.initials}>{person.name} · {person.role}</option>)}</select>
            <div className="aese-facts" style={{ margin: "13px 0" }}><div className="aese-fact"><label>Objetivo de sesión</label><strong>Reconocer tendencia y coordinar respuesta segura</strong></div><div className="aese-fact"><label>Instructor responsable</label><strong>Diego Porras Chacón</strong></div><div className="aese-fact"><label>Observación adicional</label><strong>Valeria Chaves · observadora</strong></div></div>
            <div style={{ fontSize: 10, fontWeight: 700, color: "#385256", marginBottom: 6 }}>Confirmaciones pre-sesión</div>
            {["Objetivos y competencias definidos", "Briefing, reglas y roles revisados", "Escenario y condiciones iniciales acordados", "Criterios de observación y seguridad confirmados"].map((item, i) => <label key={item} style={{ display: "flex", gap: 9, alignItems: "center", padding: "9px 0", borderBottom: "1px solid #edf0ed", fontSize: 10, color: "#506669" }}><input type="checkbox" checked={otsChecklist[i]} onChange={() => setOtsChecklist(otsChecklist.map((checked, j) => j === i ? !checked : checked))} />{item}</label>)}
            <div className="aese-footnote">Lista de ejemplo: confirma el contexto formativo, no reemplaza procedimientos aprobados ni controles de seguridad ICE.</div>
            <div style={{ display: "flex", justifyContent: "flex-end", marginTop: 12 }}><Button primary onClick={() => { if (!otsChecklist.every(Boolean)) { notify("Complete las confirmaciones de preparación en esta demostración."); return; } setOtsStage(1); }}>Preparación revisada <ArrowRight /></Button></div>
          </div>
        </section>
        <section className="aese-card"><div className="aese-card-head"><div><div className="aese-card-title">Escenario y criterios</div><div className="aese-card-caption">El diseño guía al instructor; no opera el simulador.</div></div><Button small onClick={() => go("Simulador")}>Diseño OTS</Button></div><div className="aese-list">{[["Condición inicial", "Sistema estable · briefing y límites"], ["Evento", "Variación de frecuencia · 08:30"], ["Objetivo observable", "Reconoce tendencia y explica criterio"], ["Cierre", "Debriefing, evidencias y plan de mejora"]].map(([title, copy], i) => <div className="aese-row" key={title}><div className="aese-avatar">{String(i + 1).padStart(2, "0")}</div><div className="aese-row-main"><div className="aese-row-title">{title}</div><div className="aese-row-sub">{copy}</div></div></div>)}</div><div className="aese-banner" style={{ margin: 14 }}><AlertTriangle /><span>No se inicia, pausa ni controla un simulador. La preparación es manual y conceptual.</span></div></section>
      </div>}

      {otsStage === 1 && <div className="aese-grid" style={{ gridTemplateColumns: "minmax(0,1.2fr) minmax(280px,.8fr)" }}>
        <section className="aese-card"><div className="aese-card-head"><div><div className="aese-card-title">2 · Ejecución y eventos observables</div><div className="aese-card-caption">El instructor registra manualmente hitos para guiar la bitácora.</div></div><Badge tone="warn">Registro manual</Badge></div><div className="aese-activity">{events.map(([time, name, detail]) => <div className="aese-activity-item" key={name}><span className="aese-time">{time}</span><div className="aese-activity-copy" style={{ display: "flex", justifyContent: "space-between", gap: 12, alignItems: "center" }}><span><b>{name}</b><br />{detail}</span><Button small onClick={() => addSessionMark(name, time)}>{sessionMarks.includes(name) ? "Registrado" : "Registrar hito"}</Button></div></div>)}</div><div className="aese-banner" style={{ margin: "0 17px 16px" }}><Activity /><span>Los hitos anteriores son una secuencia didáctica de ejemplo, no eventos recibidos del simulador ni telemetría real.</span></div></section>
        <section className="aese-card"><div className="aese-card-head"><div><div className="aese-card-title">Durante el ejercicio</div><div className="aese-card-caption">Registrar hechos observables, sin inferir solo el resultado.</div></div></div><div style={{ padding: 16 }}><div className="aese-fact"><label>Foco de observación</label><strong>{commentTag}</strong></div><p style={{ fontSize: 10, color: "#6f8181", lineHeight: 1.55 }}>Anote la conducta, momento y contexto relevante. El registro se incorpora como borrador de observación atribuida al instructor.</p><Button primary onClick={() => setOtsStage(2)}><ClipboardCheck /> Abrir bitácora OTS</Button><div className="aese-footnote">{sessionMarks.length} hitos de muestra agregados a la sesión.</div></div></section>
      </div>}

      {otsStage === 2 && <div className="aese-ots-layout">
        <div className="aese-card">
          <div className="aese-card-head"><div><div className="aese-card-title">3 · Bitácora de observaciones</div><div className="aese-card-caption">Cada registro conserva autor, hora y competencia asociada.</div></div><Button small onClick={() => setModal("Agregar evidencia")}><Paperclip /> Evidencia</Button></div>
          {comments.map((comment, i) => <div className="aese-comment" key={`${comment.time}-${i}`}><div className="aese-comment-avatar">{comment.initials}</div><div><div className="aese-comment-top"><b>{comment.name}</b><span className="aese-comment-time">{comment.time}</span></div><p>{comment.text}</p><div className="aese-comment-tag">↳ {comment.tag} · criterio observable</div></div></div>)}
          <div className="aese-form"><div className="aese-form-row"><select className="aese-input" value={commentTag} onChange={(e) => setCommentTag(e.target.value)}><option>Conciencia situacional</option><option>Comunicación</option><option>Liderazgo</option><option>Gestión del error</option><option>Toma de decisiones</option><option>Trabajo en equipo</option></select><Button small onClick={() => setModal("Adjuntar evidencia")}><Paperclip /> Adjuntar referencia</Button></div><textarea className="aese-textarea" placeholder="Conducta observable + contexto + resultado…" value={commentText} onChange={(e) => setCommentText(e.target.value)} /><div style={{ display: "flex", justifyContent: "space-between", alignItems: "center" }}><span style={{ fontSize: 9, color: "#82918f" }}>Hora local al guardar · autoría y evidencia ilustrativas</span><Button primary small onClick={addComment}><Plus /> Guardar observación</Button></div></div>
        </div>
        <div className="aese-grid" style={{ alignContent: "start" }}>
          <section className="aese-card"><div className="aese-card-head"><div><div className="aese-card-title">Rúbrica · factores humanos</div><div className="aese-card-caption">Escala 1 requiere apoyo — 4 consistente</div></div><Badge tone="neutral">Borrador</Badge></div><div className="aese-rubric">{Object.entries(rubric).map(([label, score]) => <div className="aese-rubric-row" key={label}><span className="aese-rubric-label">{label}</span><div className="aese-score">{[1, 2, 3, 4].map(n => <button key={n} className={score === n ? "selected" : ""} onClick={() => setRubric({ ...rubric, [label]: n })}>{n}</button>)}</div></div>)}</div><div style={{ padding: "0 17px 15px" }}><div style={{ display: "flex", justifyContent: "space-between", fontSize: 10, color: "#7b8b89" }}><span>Promedio provisional</span><b style={{ color: "#2c625c" }}>{scoreAverage} / 4.0</b></div><div className="aese-footnote">La calificación consolidada requiere deliberación y aprobación humana.</div><Button small onClick={() => setOtsStage(3)}>Pasar a debriefing <ArrowRight /></Button></div></section>
          <section className="aese-card"><div className="aese-card-head"><div><div className="aese-card-title">Equipo de sesión</div><div className="aese-card-caption">Perfiles de demostración</div></div></div><div className="aese-list">{[["MR", selectedOperator.name, "Participante"], ["DP", "Diego Porras", "Instructor · observador"], ["VC", "Valeria Chaves", "Observadora"], ["EM", "Esteban Mora", "Auditor · lectura"]].map(([initials, name, role]) => <div className="aese-row" key={initials}><div className="aese-avatar">{initials}</div><div className="aese-row-main"><div className="aese-row-title">{name}</div><div className="aese-row-sub">{role}</div></div><Badge tone={role.includes("observador") ? "ok" : "neutral"}>{role.includes("observador") ? "Activo" : "Sesión"}</Badge></div>)}</div></section>
          <div className="aese-banner"><AlertTriangle /><span>No hay simulador conectado ni carga de archivos. Las referencias de evidencia son locales.</span></div>
        </div>
      </div>}

      {otsStage === 3 && <div className="aese-grid" style={{ gridTemplateColumns: "minmax(0,1.1fr) minmax(280px,.9fr)" }}>
        <section className="aese-card"><div className="aese-card-head"><div><div className="aese-card-title">4 · Debriefing guiado</div><div className="aese-card-caption">Análisis posterior al escenario con reflexión del participante y facilitación.</div></div><Badge tone={debriefClosed ? "ok" : "warn"}>{debriefClosed ? "Realizado" : "Pendiente"}</Badge></div><div style={{ padding: 17, display: "grid", gap: 12 }}>
          {[["strengths", "¿Qué se hizo de forma consistente?", "Fortalezas observables y decisiones efectivas…"], ["improve", "¿Qué conviene practicar de nuevo?", "Oportunidad de mejora concreta, ligada a una competencia…"], ["reflection", "Voz del participante", "¿Qué aprendió y qué haría distinto en una próxima práctica?"]].map(([key, label, placeholder]) => <label key={key} style={{ display: "grid", gap: 6, fontSize: 10, color: "#53696b" }}>{label}<textarea className="aese-textarea" value={debrief[key as keyof typeof debrief]} onChange={e => setDebrief({ ...debrief, [key]: e.target.value })} placeholder={placeholder} /></label>)}
          <div style={{ display: "flex", justifyContent: "space-between", alignItems: "center", gap: 10, flexWrap: "wrap" }}><span className="aese-footnote" style={{ margin: 0 }}>El cierre no equivale a aprobar o emitir certificación.</span><Button primary onClick={() => { if (!debrief.strengths.trim() || !debrief.improve.trim() || !debrief.reflection.trim()) { notify("Complete los tres campos de reflexión antes de cerrar el debriefing."); return; } setDebriefClosed(true); setOtsStage(4); notify("Debriefing registrado en la demostración; pasa a plan de seguimiento."); }}>Cerrar debriefing <Check /></Button></div>
        </div></section>
        <div className="aese-grid" style={{ alignContent: "start" }}><section className="aese-card"><div className="aese-card-head"><div><div className="aese-card-title">Evidencia para conversar</div><div className="aese-card-caption">{comments.length} observaciones · {sessionMarks.length} hitos manuales</div></div><Badge tone="neutral">Muestra</Badge></div><div className="aese-list">{comments.slice(0, 4).map((comment, i) => <div className="aese-row" key={`${comment.time}-debrief-${i}`}><span className="aese-time">{comment.time}</span><div className="aese-row-main"><div className="aese-row-title">{comment.tag}</div><div className="aese-row-sub">{comment.text}</div></div></div>)}</div></section><section className="aese-card"><div className="aese-card-head"><div><div className="aese-card-title">Resultado provisional</div><div className="aese-card-caption">Síntesis para revisión humana</div></div></div><div style={{ padding: 17 }}><div style={{ font: "700 28px Manrope", color: "#285d56" }}>{scoreAverage}<span style={{ fontSize: 12, color: "#83918f" }}> / 4</span></div><p style={{ fontSize: 10, lineHeight: 1.5, color: "#6d8080" }}>Criterio con menor valoración: <b>{lowestCompetency}</b>. Contrastar las observaciones antes de decidir el plan.</p></div></section></div>
      </div>}

      {otsStage === 4 && <div className="aese-grid" style={{ gridTemplateColumns: "minmax(0,1.1fr) minmax(280px,.9fr)" }}>
        <section className="aese-card"><div className="aese-card-head"><div><div className="aese-card-title">5 · Actualizar brechas y plan de desarrollo</div><div className="aese-card-caption">Proponer seguimiento desde evidencia; el expediente real no se modifica.</div></div><Badge tone={debriefClosed ? "ok" : "warn"}>{debriefClosed ? "Debriefing realizado" : "Debriefing pendiente"}</Badge></div><div style={{ padding: 17 }}><div className="aese-gap-banner" style={{ margin: 0 }}>Foco sugerido para conversación: <b>{lowestCompetency}</b> · puntuación ilustrativa {rubric[lowestCompetency]}/4 · participante: {selectedOperator.name}.</div><div className="aese-facts"><div className="aese-fact"><label>Origen</label><strong>Evaluación OTS · {selectedSession}</strong></div><div className="aese-fact"><label>Acción sugerida</label><strong>Práctica guiada + reevaluación formativa</strong></div><div className="aese-fact"><label>Responsable propuesto</label><strong>Equipo instructor DOCSE</strong></div></div><div style={{ display: "flex", gap: 8, flexWrap: "wrap", marginTop: 14 }}><Button primary onClick={() => { if (!debriefClosed) { notify("Registre primero el debriefing para documentar la recomendación."); setOtsStage(3); return; } if (!otsFollowups.includes(lowestCompetency)) { setOtsFollowups([...otsFollowups, lowestCompetency]); setLocalPlans([...localPlans, { competence: lowestCompetency, participant: selectedOperator.name, date: "30 jun 2025" }]); notify("Plan de seguimiento de demostración creado y vinculado a esta sesión."); } else notify("Ya existe un plan demostrativo para este foco."); }}><Plus /> Proponer plan de entrenamiento</Button><Button onClick={() => go("Expedientes")}>Abrir expediente relacionado</Button></div><div className="aese-footnote">La decisión de competencia y certificación permanece en manos de la autoridad revisora. Este prototipo solo conserva el estado local mientras está abierto.</div></div></section>
        <section className="aese-card"><div className="aese-card-head"><div><div className="aese-card-title">Acciones de seguimiento</div><div className="aese-card-caption">Nuevas recomendaciones de esta demostración</div></div><Badge tone={otsFollowups.length ? "info" : "neutral"}>{otsFollowups.length} propuestas</Badge></div><div className="aese-list">{otsFollowups.length ? otsFollowups.map((competence, i) => <div className="aese-row" key={`${competence}-${i}`}><div className="aese-course-icon"><Target /></div><div className="aese-row-main"><div className="aese-row-title">{competence}</div><div className="aese-row-sub">Práctica guiada · responsable instructor · fecha sugerida 30 jun 2025</div></div><Badge tone="warn">Propuesta</Badge></div>) : <div className="aese-empty">Aún no hay acciones. Revise el debriefing y proponga un plan a partir de la evidencia.</div>}</div>{localPlans.length > 0 && <div style={{ padding: "0 17px 15px" }}><div className="aese-footnote">El plan aparece también como referencia al abrir expedientes en esta sesión local.</div></div>}</section>
      </div>}

      <div style={{ display: "flex", justifyContent: "space-between", marginTop: 14 }}>
        <Button onClick={() => setOtsStage(Math.max(0, otsStage - 1))}>← Fase anterior</Button>
        {otsStage < 4 ? <Button primary onClick={() => setOtsStage(Math.min(4, otsStage + 1))}>Siguiente fase <ArrowRight /></Button> : <Button onClick={() => { setOtsStage(0); notify("Recorrido disponible para revisar desde la preparación."); }}>Volver al inicio del recorrido</Button>}
      </div>
      <div className="aese-footnote">Demostración con datos sintéticos: no controla el simulador, no recibe telemetría ni archivos, no envía notificaciones y no guarda cambios en servicios institucionales.</div>
    </>;
  };

  const simulatorPage = () => <>
    <PageHead eyebrow="Formación / práctica OTS" title="Simulador y escenarios" subtitle="Preparación y seguimiento conceptual de ejercicios de operación; no existe conexión al simulador en esta maqueta." action={<><Button onClick={() => go("Evaluación OTS")}><ClipboardCheck /> Ver evaluación OTS</Button><Button primary onClick={() => setModal("Preparar sesión de simulador")}><Plus /> Preparar sesión</Button></>} />
    <div className="aese-banner" style={{ marginBottom: 14 }}><AlertTriangle /><span><b>Estado de integración: no conectado.</b> El sistema no controla simuladores ni recibe telemetría, eventos o video. Los escenarios y la actividad siguientes son datos sintéticos de demostración.</span></div>
    <div className="aese-grid aese-stats">
      {[["Escenarios de referencia", "12", "Biblioteca conceptual", Layers3], ["Sesiones registradas", "17", "Datos de muestra · junio", ClipboardCheck], ["Horas de práctica", "46.5 h", "Historial de ejemplo", Clock3], ["Conectividad", "Pendiente", "API / fabricante por definir", Activity]].map(([label, value, note, Icon]: any) =>
        <div className="aese-card aese-stat" key={label}><div className="aese-stat-top"><span>{label}</span><Icon /></div><div className="aese-stat-value" style={{ fontSize: value === "Pendiente" ? 23 : undefined }}>{value}</div><div className="aese-stat-note">{note}</div></div>
      )}
    </div>
    <div className="aese-grid" style={{ gridTemplateColumns: "minmax(0,1.25fr) minmax(280px,.75fr)", marginTop: 14 }}>
      <section className="aese-card">
        <div className="aese-card-head"><div><div className="aese-card-title">Biblioteca de ejercicios</div><div className="aese-card-caption">Secuencias, objetivos y criterios observables</div></div><Button small onClick={() => setModal("Crear escenario OTS")}><Plus /> Escenario</Button></div>
        <div className="aese-list">
          {[
            ["Estabilidad de frecuencia · escenario 04", "Variación de frecuencia · coordinación generación", "35 min · 4 objetivos · 6 criterios"],
            ["Falla de interruptor · escenario 02", "Falla de equipo · respuesta y comunicación", "25 min · 3 objetivos · 5 criterios"],
            ["Desconexión de carga · escenario 07", "Contingencia de transmisión · priorización", "40 min · 5 objetivos · 8 criterios"],
            ["Normalización de evento · escenario 03", "Restablecimiento progresivo · verificación", "30 min · 4 objetivos · 6 criterios"],
          ].map(([name, detail, meta]) => <button key={name} onClick={() => setScenario(name)} style={{ width: "100%", border: 0, textAlign: "left", background: scenario === name ? "#f0f6f1" : "transparent", cursor: "pointer", color: "inherit" }} className="aese-row">
            <div className="aese-course-icon"><Zap /></div><div className="aese-row-main"><div className="aese-row-title">{name}</div><div className="aese-row-sub">{detail}<br />{meta}</div></div><Badge tone={scenario === name ? "ok" : "neutral"}>{scenario === name ? "Seleccionado" : "Referencia"}</Badge>
          </button>)}
        </div>
      </section>
      <section className="aese-card">
        <div className="aese-card-head"><div><div className="aese-card-title">Preparación de sesión</div><div className="aese-card-caption">Configuración demostrativa, no ejecuta el simulador</div></div><Badge tone="warn">Borrador</Badge></div>
        <div style={{ padding: 16 }}>
          <div className="aese-fact"><label>Escenario seleccionado</label><strong>{scenario}</strong></div>
          <div className="aese-facts" style={{ margin: "12px 0" }}>
            <div className="aese-fact"><label>Participante</label><strong>Mariana Rojas Solís</strong></div>
            <div className="aese-fact"><label>Instructor</label><strong>Diego Porras Chacón</strong></div>
            <div className="aese-fact"><label>Sala</label><strong>Simulación 2 · referencia</strong></div>
          </div>
          <label style={{ display: "block", margin: "12px 0 6px", fontSize: 10, color: "#71827f" }}>Fecha de referencia</label>
          <input className="aese-input" type="date" defaultValue="2025-06-24" />
          <div style={{ display: "flex", gap: 7, marginTop: 14 }}><Button primary onClick={() => setModal("Preparar sesión de simulador")}><ClipboardCheck /> Revisar requisitos</Button><Button onClick={() => go("Evaluación OTS")}>Ir a observaciones</Button></div>
        </div>
      </section>
    </div>
    <div className="aese-grid aese-lower-grid" style={{ marginTop: 14 }}>
      <section className="aese-card">
        <div className="aese-card-head"><div><div className="aese-card-title">Secuencia del escenario</div><div className="aese-card-caption">{scenario} · esquema ilustrativo</div></div><Badge tone="neutral">No sincronizada</Badge></div>
        <div className="aese-activity">
          {[["00:00", "Condición inicial", "Sistema estable · participante recibe briefing"], ["08:30", "Evento inyectado", "Variación de frecuencia · instrucción preparada"], ["16:00", "Decisión operativa", "Coordinar respuesta y verbalizar criterio"], ["28:00", "Cierre y debriefing", "Revisar observaciones y evidencias humanas"]].map(([time, name, detail]) => <div className="aese-activity-item" key={time}><span className="aese-time">{time}</span><div className="aese-activity-copy"><b>{name}</b><br />{detail}</div></div>)}
        </div>
      </section>
      <section className="aese-card">
        <div className="aese-card-head"><div><div className="aese-card-title">Dependencias por resolver</div><div className="aese-card-caption">Antes de una integración real</div></div></div>
        <div className="aese-list">
          {["Fabricante, modelo y versión del simulador", "API / protocolo y disponibilidad de telemetría", "Mapeo de eventos, escenarios y marcas de tiempo", "Acceso de red, ciberseguridad y autorizaciones", "Pruebas conjuntas y procedimiento de contingencia"].map((x, i) => <div className="aese-row" key={x}><div className="aese-avatar">{String(i + 1).padStart(2, "0")}</div><div className="aese-row-main"><div className="aese-row-title">{x}</div><div className="aese-row-sub">Definición / validación requerida con ICE</div></div><Badge tone="warn">Pendiente</Badge></div>)}
        </div>
      </section>
    </div>
    <div className="aese-footnote">El cartel contempla evaluación y entrenamiento OTS con observaciones, evidencias y desempeño. Una integración automática de telemetría o control directo del simulador no queda confirmada por esta maqueta y requiere definición técnica, acceso del fabricante y aprobación institucional.</div>
  </>;

  const certificationPage = () => <>
    <PageHead eyebrow="Aseguramiento / vigencias" title="Certificación y recertificación" subtitle="Estado por persona, alcance de certificación y acciones de revisión." action={<Button primary onClick={() => setModal("Iniciar revisión de certificación")}><Plus /> Nueva revisión</Button>} />
    <div className="aese-grid aese-stats">{[["Vigentes", "118", "de 125 expedientes", ShieldCheck], ["Por vencer · 90 días", "9", "requieren plan de recertificación", Clock3], ["En revisión", "4", "resultados pendientes", ClipboardCheck], ["Suspendidas", "2", "seguimiento documentado", AlertTriangle]].map(([l,v,n,I]: any) => <div className="aese-card aese-stat" key={l}><div className="aese-stat-top"><span>{l}</span><I /></div><div className="aese-stat-value">{v}</div><div className="aese-stat-note">{n}</div></div>)}</div>
    <div className="aese-toolbar"><SearchBox placeholder="Buscar persona o alcance" /><select className="aese-filter"><option>Todos los estados</option><option>Vigente</option><option>Por recertificar</option><option>En revisión</option></select><Button onClick={() => setModal("Criterios de vigencia")}>Criterios y vigencia</Button></div>
    <div className="aese-grid" style={{ gridTemplateColumns: "repeat(2,minmax(0,1fr))" }}>
      {[["Mariana Rojas Solís", "Operadora de transmisión", "Vigente con seguimiento", "28 feb 2026", "12 jun 2025", "MR"], ["Andrea Campos Vega", "Supervisora de turno", "Recertificación próxima", "29 jul 2025", "21 mar 2025", "AC"], ["Javier Leiva Mora", "Operador de generación", "Vigente", "14 ene 2026", "02 abr 2025", "JL"], ["Sofía León Jiménez", "Operadora de transmisión", "En revisión", "02 ago 2025", "10 jun 2025", "SL"]].map(([name, role, state, until, last, initials]) => <section className="aese-card" key={name}><div className="aese-cert-card"><div className="aese-cert-icon"><Award /></div><div style={{ flex: 1 }}><div className="aese-cert-name">{name}</div><div className="aese-cert-sub">{role} · <Badge tone={state === "Vigente" ? "ok" : state.includes("próxima") ? "warn" : "info"}>{state}</Badge></div><div className="aese-cert-dates"><div><label>Vigente hasta</label><strong>{until}</strong></div><div><label>Última evaluación</label><strong>{last}</strong></div></div></div></div><div style={{ padding: "0 17px 15px", display: "flex", justifyContent: "flex-end", gap: 7 }}><Button small onClick={() => { setSelectedOperator(operators.find(p => p.initials === initials) || operators[0]); go("Expedientes"); }}>Abrir expediente</Button><Button small onClick={() => setModal(`Revisión de certificación · ${name}`)}>Revisar</Button></div></section>)}
    </div>
    <div className="aese-footnote">Las fechas, estados y criterios son sintéticos; no representan una decisión formal de certificación.</div>
  </>;

  const reportsPage = () => <>
    <PageHead eyebrow="Gestión / seguimiento" title="Reportes operativos" subtitle="Resúmenes trazables de entrenamiento, desempeño y vigencias." action={<><Button onClick={() => notify("Filtros aplicados al reporte local.")}><Settings2 /> Configurar vista</Button><Button primary onClick={() => setModal("Exportación ilustrativa") }><FileText /> Exportar resumen</Button></>} />
    <div className="aese-toolbar"><select className="aese-filter"><option>Junio 2025</option><option>Mayo 2025</option><option>Últimos 90 días</option></select><select className="aese-filter"><option>Todos los centros</option><option>Centro de Control · San José</option><option>Centro de Control · Cachí</option></select><select className="aese-filter"><option>Todos los perfiles</option><option>Operadores</option><option>Supervisores</option><option>Instructores</option></select><Button onClick={() => setRemindersVisible(!remindersVisible)}><Filter /> {remindersVisible ? "Ocultar filtros" : "Filtros avanzados"}</Button></div>
    {remindersVisible && <div className="aese-banner" style={{ marginBottom: 13 }}><AlertTriangle /><span>Vista filtrada: solo reportes formativos. La programación y envío automático de recordatorios está diferido y no se simula.</span></div>}
    <div className="aese-grid aese-stats">{[["Horas de formación", "438 h", "72% del plan mensual", Clock3], ["Sesiones OTS", "17", "12 evaluadas · 5 en curso", ClipboardCheck], ["Competencias en brecha", "23", "en 16 expedientes", Target], ["Planes completados", "31", "este periodo", Check]].map(([l,v,n,I]: any) => <div className="aese-card aese-report-kpi" key={l}><div className="aese-stat-top"><span>{l}</span><I size={15} /></div><strong>{v}</strong><span>{n}</span></div>)}</div>
    <div className="aese-grid aese-lower-grid">
      <section className="aese-card"><div className="aese-card-head"><div><div className="aese-card-title">Resumen de competencias</div><div className="aese-card-caption">Cumplimiento de nivel requerido · muestra sintética</div></div><Badge tone="neutral">Junio · 2025</Badge></div><div className="aese-list">{[["Operación segura", 89, "112 / 126 perfiles"], ["Comunicación operacional", 82, "103 / 126 perfiles"], ["Conciencia situacional", 74, "93 / 126 perfiles"], ["Gestión de contingencias", 67, "84 / 126 perfiles"]].map(([name, val, count]) => <div className="aese-row" key={name}><div className="aese-row-main"><div style={{ display: "flex", justifyContent: "space-between" }}><div className="aese-row-title">{name}</div><span className="aese-level">{val}%</span></div><div className="aese-mini-line"><span style={{ width: `${val}%` }} /></div><div className="aese-row-sub">{count} cumplen nivel requerido</div></div></div>)}</div></section>
      <section className="aese-card"><div className="aese-card-head"><div><div className="aese-card-title">Sesiones recientes</div><div className="aese-card-caption">Consolidado de evaluaciones</div></div><button className="aese-text-action" onClick={() => go("Evaluación OTS")}>Abrir OTS</button></div><div className="aese-list">{[["Mariana Rojas", "Estabilidad de frecuencia", "3.7 / 4", "Evaluada"], ["Javier Leiva", "Falla de interruptor", "3.4 / 4", "Evaluada"], ["Andrea Campos", "Desconexión de carga", "Pendiente", "En revisión"]].map(([n,s,r,st]) => <div className="aese-row" key={n}><div className="aese-row-main"><div className="aese-row-title">{n}</div><div className="aese-row-sub">{s}</div></div><span className="aese-level">{r}</span><Badge tone={st === "Evaluada" ? "ok" : "warn"}>{st}</Badge></div>)}</div></section>
    </div>
    <section className="aese-card" style={{ marginTop: 14 }}><div className="aese-card-head"><div><div className="aese-card-title">Conexión analítica</div><div className="aese-card-caption">Power BI · visual conceptual, no conectado</div></div><Badge tone="warn">Vista ilustrativa</Badge></div><div style={{ padding: 17, display: "flex", gap: 12, alignItems: "center" }}><div className="aese-course-icon"><Activity /></div><div style={{ flex: 1 }}><div className="aese-course-title">Resumen de indicadores y competencias</div><div className="aese-course-meta">Esta pantalla no consulta un workspace, dataset ni servicio Power BI.</div></div><Button small onClick={() => setModal("Conector Power BI ilustrativo")}>Detalles del concepto</Button></div></section>
  </>;

  const messagesPage = () => <>
    <PageHead eyebrow="Gestión / coordinación" title="Mensajes internos" subtitle="Hilos locales de coordinación para el equipo formador." action={<Button primary onClick={() => setModal("Nuevo mensaje")}><Plus /> Nuevo mensaje</Button>} />
    <div className="aese-card aese-message-layout">
      <div className="aese-inbox-list">{[["Equipo instructor OTS", "Ayer", "Material de la sesión del jueves"], ["Coordinación de formación", "12 jun", "Agenda actualizada para la semana"], ["Mesa DOCSE", "10 jun", "Revisión de criterios observables"]].map(([title, time, snippet], i) => <div className={`aese-inbox-item${inbox === i ? " selected" : ""}`} key={title} onClick={() => setInbox(i)}><b>{title}</b><small>{time}</small><p>{snippet}</p></div>)}</div>
      <div className="aese-chat"><div className="aese-chat-head"><div><div className="aese-row-title">{["Equipo instructor OTS", "Coordinación de formación", "Mesa DOCSE"][inbox]}</div><div className="aese-row-sub">Conversación demostrativa · participantes autorizados</div></div><Badge tone="neutral">Interno</Badge></div><div className="aese-chat-body">{messages.map((m, i) => <div className={`aese-bubble${m.mine ? " mine" : ""}`} key={i}>{m.text}<time>{m.time}</time></div>)}</div><div className="aese-chat-compose"><input className="aese-input" value={messageInput} onChange={(e) => setMessageInput(e.target.value)} onKeyDown={(e) => { if (e.key === "Enter") sendMessage(); }} placeholder="Escribir un mensaje interno…" /><Button primary onClick={sendMessage}><Send /> Enviar</Button></div></div>
    </div>
    <div className="aese-banner" style={{ marginTop: 13 }}><AlertTriangle /><span>Los mensajes solo se agregan al estado local del prototipo. No se envían por correo, Microsoft 365 ni a destinatarios reales.</span></div>
  </>;

  const agendaPage = () => {
    const days = currentMonth === 5 ? 30 : 31;
    return <>
      <PageHead eyebrow="Gestión / coordinación" title="Agenda de entrenamiento" subtitle="Fechas básicas de sesiones y actividades del equipo." action={<Button primary onClick={() => setModal("Nueva actividad")}><Plus /> Nueva actividad</Button>} />
      <div className="aese-grid" style={{ gridTemplateColumns: "minmax(0,1.3fr) minmax(260px,.7fr)" }}>
        <section className="aese-card aese-calendar"><div className="aese-calendar-head"><button className="aese-icon-btn" onClick={() => setCurrentMonth(currentMonth === 5 ? 4 : 5)}><ChevronLeft size={14} /></button><strong>{currentMonth === 5 ? "Junio 2025" : "Mayo 2025"}</strong><button className="aese-icon-btn" onClick={() => setCurrentMonth(currentMonth === 5 ? 6 : 5)}><ChevronRight size={14} /></button></div><div className="aese-calendar-grid">{["L", "M", "X", "J", "V", "S", "D"].map(x => <span key={x}>{x}</span>)}{Array.from({ length: 6 }, (_, i) => <span key={`blank${i}`} />)}{Array.from({ length: days }, (_, i) => <button key={i} className={`${selectedDay === i + 1 ? "today" : ""}${[12, 18, 24, 27].includes(i + 1) ? " has-event" : ""}`} onClick={() => setSelectedDay(i + 1)}>{i + 1}</button>)}</div><div className="aese-footnote">Puntos indican actividades de demostración. No se generan notificaciones automáticas.</div></section>
        <div className="aese-grid" style={{ alignContent: "start" }}><section className="aese-card"><div className="aese-card-head"><div><div className="aese-card-title">Jueves {selectedDay} · {currentMonth === 5 ? "junio" : "mayo"}</div><div className="aese-card-caption">Actividades programadas</div></div></div><div className="aese-activity"><div className="aese-activity-item"><span className="aese-time">09:00</span><div className="aese-activity-copy"><b>Sesión OTS</b><br />Estabilidad de frecuencia · Mariana Rojas<Badge tone="ok">Sala 2</Badge></div></div><div className="aese-activity-item"><span className="aese-time">13:30</span><div className="aese-activity-copy"><b>Revisión de debriefing</b><br />Equipo instructor · Javier Leiva</div></div></div></section><div className="aese-banner"><Clock3 /><span>Recordatorios automáticos diferidos. La agenda es informativa y no sincroniza con calendarios institucionales.</span></div></div>
      </div>
    </>;
  };

  const adminPage = () => <AdminModule
    onToast={notify}
    initialTab={new URLSearchParams(window.location.search).get("adminTab") ?? undefined}
    legacy={<div className="aese-grid" style={{ gridTemplateColumns: "minmax(0,1fr) minmax(270px,.8fr)" }}>
      <div className="aese-grid" style={{ alignContent: "start" }}>
        <section className="aese-card"><div className="aese-card-head"><div><div className="aese-card-title">Roles y permisos de referencia</div><div className="aese-card-caption">Acceso mínimo sugerido · sin autenticación real</div></div><Button small onClick={() => setModal("Agregar rol")}><Plus /> Rol</Button></div>{[["Administrador", "Configuración y gestión de accesos", "AD"], ["Instructor", "Gestión de cursos y sesiones OTS", "IN"], ["Estudiante", "Formación asignada y resultados propios", "ES"], ["Auditor · jefatura", "Consulta, trazabilidad y reportes", "AU"]].map(([r,d,code]) => <div className="aese-admin-row" key={r}><div className="aese-avatar">{code}</div><div><b>{r}</b><small>{d}</small></div><button className="aese-text-action" onClick={() => setModal(`Permisos · ${r}`)}>Permisos</button></div>)}</section>
        <section className="aese-card"><div className="aese-card-head"><div><div className="aese-card-title">Extensiones controladas</div><div className="aese-card-caption">Módulos representados; conectores no disponibles</div></div></div>{[["Paquetes SCORM", "Ficha de contenido solamente; runtime pendiente"], ["Power BI", "Indicadores ilustrativos; sin dataset conectado"], ["Mensajería interna", "Hilos locales; sin envíos externos"]].map(([name, sub], i) => <div className="aese-admin-row" key={name}><div><b>{name}</b><small>{sub}</small></div><button className={`aese-toggle${adminToggles[i] ? " on" : ""}`} aria-label={`Alternar ${name}`} onClick={() => setAdminToggles(adminToggles.map((v, j) => j === i ? !v : v))} /></div>)}</section>
      </div>
      <div className="aese-grid" style={{ alignContent: "start" }}>
        <section className="aese-card"><div className="aese-card-head"><div><div className="aese-card-title">Identidad visual</div><div className="aese-card-caption">Marca institucional provisional</div></div></div><div style={{ padding: 18 }}><div style={{ padding: 18, background: "#123c43", borderRadius: 7, color: "#e6f1ec" }}><div style={{ display: "flex", gap: 10, alignItems: "center" }}><div className="aese-mark"><Zap size={17} /></div><div><div style={{ font: "800 15px Manrope", letterSpacing: ".08em" }}>AESE</div><div style={{ fontSize: 9, letterSpacing: ".12em", color: "#b7d2c7" }}>OPERACIÓN SE · ICE / DOCSE</div></div></div></div><div className="aese-footnote">Identificador tipográfico provisional. No es un logotipo oficial ICE ni reemplaza lineamientos de marca aprobados.</div><Button small onClick={() => setModal("Identidad provisional")}>Editar descriptor</Button></div></section>
        <section className="aese-card"><div className="aese-card-head"><div><div className="aese-card-title">Servicios e integraciones</div><div className="aese-card-caption">Estado de concepto, no operacional</div></div></div><div className="aese-list">{[["Active Directory / MFA", "No conectado"], ["SQL Server / IIS", "Sin entorno"], ["Microsoft 365", "No conectado"], ["API del simulador", "Fuera de alcance del demo"]].map(([n,s]) => <div className="aese-row" key={n}><div className="aese-row-main"><div className="aese-row-title">{n}</div><div className="aese-row-sub">Conector no configurado</div></div><Badge tone="neutral">{s}</Badge></div>)}</div></section>
        <div className="aese-banner"><ShieldCheck /><span>Roles y permisos aquí son una demostración de interfaz. No se usa AD, MFA ni datos reales.</span></div>
      </div>
    </div>}
  />;

  const content: Partial<Record<Page, () => React.ReactNode>> = {
    Inicio: dashboard, Expedientes: expedientePage, Cursos: coursesPage, Simulador: simulatorPage, "Evaluación OTS": otsPage,
    Certificación: certificationPage, Reportes: reportsPage, Mensajes: messagesPage, Agenda: agendaPage
  };
  const sharedTrainingProps = {
    people: operators,
    state: training.state,
    update: training.update,
    selectedPerson: selectedOperator.name,
    onSelectPerson: (name: string) => { const person = operators.find(p => p.name === name); if (person) setSelectedOperator(person); },
    onOpenExpediente: () => go("Expedientes"),
    onOpenOts: () => go("Evaluación OTS"),
    onToast: notify
  };

  return <div className="aese">
    <div className="aese-shell">
      <aside className="aese-sidebar">
        <div className="aese-brand"><div className="aese-brand-lockup"><div className="aese-mark"><Zap size={18} /></div><div><div className="aese-brand-name">AESE</div><div className="aese-brand-sub">Operación SE · ICE / DOCSE</div></div></div></div>
        <div className="aese-env"><i /> PROTOTIPO · DATOS SINTÉTICOS</div>
        {["OPERACIÓN", "FORMACIÓN", "GESTIÓN", "SISTEMA"].map(group => <React.Fragment key={group}><div className="aese-nav-label">{group}</div><nav className="aese-nav">{navItems.filter(x => x.group === group).map(item => { const Icon = item.icon; return <button key={item.label} className={`aese-nav-btn${page === item.label ? " active" : ""}`} onClick={() => go(item.label)}><Icon />{item.label}{item.label === "Expedientes" && <span className="aese-nav-count">128</span>}</button>; })}</nav></React.Fragment>)}
        <div className="aese-sidebar-bottom"><strong>ICE · DOCSE</strong>Competencias, entrenamiento<br />y evaluación de operadores<br /><span style={{ display: "block", marginTop: 8, color: "#77998f", font: "9px 'IBM Plex Mono'" }}>VERSIÓN CONCEPTUAL 0.8</span></div>
      </aside>
      <main className="aese-main">
        <header className="aese-topbar"><div className="aese-crumb">AESE <span>›</span> <b>{page}</b></div><div className="aese-top-actions"><label className="aese-search"><Search size={14} /><input aria-label="Buscar en AESE" placeholder="Buscar en el espacio" value={query} onChange={(e) => setQuery(e.target.value)} /></label><button className="aese-icon-btn" aria-label="Notificaciones" onClick={() => notify("No hay notificaciones activas en este entorno.")}><Bell /><span className="aese-notif-dot" /></button><button className="aese-icon-btn" aria-label="Mensajes" onClick={() => go("Mensajes")}><MessageSquare /></button><div className="aese-user" title="Diego Porras · perfil de demostración">DP</div></div></header>
        <div className="aese-content">{page === "Competencias y DNC" ? <CompetenciesModule {...sharedTrainingProps} /> : page === "Programa anual" ? <AnnualProgramModule {...sharedTrainingProps} /> : content[page]?.()}<div hidden={page !== "Administración"}>{adminPage()}</div></div>
      </main>
    </div>
    {toast && <div className="aese-toast" role="status">{toast}</div>}
    {modal && <div className="aese-modal-backdrop" onMouseDown={(e) => { if (e.target === e.currentTarget) setModal(""); }}><section className="aese-modal" role="dialog" aria-modal="true" aria-label={modal}><div className="aese-modal-head"><h3>{modal}</h3><button className="aese-close" aria-label="Cerrar" onClick={() => setModal("")}><X /></button></div><div className="aese-modal-body">
      {modal.includes("SCORM") || modal.includes("paquete") ? <><div className="aese-banner"><Layers3 /><span><b>Ficha ilustrativa.</b> No hay runtime SCORM, carga de paquete ni seguimiento interoperable en esta experiencia.</span></div><p>Contenido: Operación de interruptores · SCORM 1.2<br />Versión de muestra: 0.3 · Estado: referencia de interfaz<br />Módulos visibles: criterios previos, secuencia de maniobra y comprobación.</p></> :
      modal.includes("Power BI") || modal.includes("Conector") ? <><div className="aese-banner"><Activity /><span>Vista de reporte conceptual. No hay conexión a Power BI, workspace ni dataset.</span></div><p>Los indicadores de la pantalla son datos sintéticos locales y no se pueden exportar a un sistema institucional.</p></> :
      modal.includes("evidencia") || modal.includes("Adjuntar") ? <><div className="aese-banner"><Paperclip /><span>La evidencia se representa como metadato local; no se selecciona ni se carga ningún archivo.</span></div><label style={{ display: "block", margin: "14px 0 6px" }}>Referencia descriptiva</label><input className="aese-input" placeholder="Ej. Captura de evento · minuto 09:21" /><label style={{ display: "block", margin: "12px 0 6px" }}>Vincular a criterio</label><select className="aese-input"><option>Conciencia situacional</option><option>Comunicación</option><option>Gestión del error</option></select></> :
      modal.includes("Exportación") ? <><div className="aese-banner"><AlertTriangle /><span>No se crea ni descarga un archivo en este mockup.</span></div><p>Vista de resumen: horas impartidas, sesiones OTS, competencias con brecha y estado de certificación.</p><Button onClick={() => { setModal(""); notify("Resumen preparado en pantalla; exportación externa no disponible."); }}>Ver resumen en pantalla</Button></> :
      modal.includes("simulador") || modal.includes("Simulador") ? <><div className="aese-banner"><AlertTriangle /><span><b>Preparación conceptual únicamente.</b> No se inicia ni controla un simulador real desde esta maqueta.</span></div><p>Escenario: {scenario}<br />Antes de programar una conexión deben confirmarse fabricante, API/protocolo, mapeo de señales y eventos, accesos de red, seguridad y pruebas conjuntas con ICE.</p><Button onClick={() => { setModal(""); go("Evaluación OTS"); notify("Se abrió el formato OTS demostrativo; no se ejecutó un simulador."); }}>Continuar a formato OTS</Button></> :
      modal.includes("Nuevo") || modal.includes("Agregar") || modal.includes("Crear") || modal.includes("Asignar") ? <><p>Formulario de demostración. La información ingresada se mantiene solo en esta vista y no se guarda en un servidor.</p><label style={{ display: "block", margin: "10px 0 5px" }}>Nombre / título</label><input className="aese-input" placeholder="Escriba un nombre descriptivo" /><label style={{ display: "block", margin: "10px 0 5px" }}>Responsable o participante</label><select className="aese-input"><option>Seleccione una persona</option>{operators.map(o => <option key={o.initials}>{o.name}</option>)}</select><label style={{ display: "block", margin: "10px 0 5px" }}>Fecha de referencia</label><input className="aese-input" type="date" /></> :
      <><p>{modal.includes("Curso") ? "Ficha de curso de demostración. Contenido, progreso y materiales son sintéticos; no se inicia un runtime de aprendizaje." : modal.includes("certificación") || modal.includes("Certificación") ? "Revisión humana de evidencia formativa y resultados. Este prototipo no emite una certificación institucional ni cambia una vigencia real." : modal.includes("Identidad") ? "La identidad AESE es un descriptor tipográfico de trabajo. No se dispone de logo ICE aprobado para este mockup." : "Esta acción muestra una ficha informativa en el prototipo. Los cambios no se persisten ni se comunican a sistemas externos."}</p><div className="aese-facts"><div className="aese-fact"><label>Entorno</label><strong>Demostración local</strong></div><div className="aese-fact"><label>Integración</label><strong>No conectada</strong></div><div className="aese-fact"><label>Datos</label><strong>Sintéticos</strong></div></div></>}
      </div><div className="aese-modal-foot"><Button onClick={() => setModal("")}>Cerrar</Button>{(modal.includes("Nuevo") || modal.includes("Agregar") || modal.includes("Crear") || modal.includes("Asignar")) && <Button primary onClick={() => { setModal(""); notify("Formulario de muestra cerrado; no se guardaron datos."); }}>Finalizar demostración</Button>}</div></section></div>}
  </div>;
}

export default AESE;
