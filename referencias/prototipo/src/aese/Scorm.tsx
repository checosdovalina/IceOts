import React, { useState } from "react";
import {
  ArrowLeft, ArrowRight, BookOpen, Check, CheckCircle2, ChevronDown,
  ChevronRight, CircleHelp, Clock3, FileText, Layers3, ListChecks, Pause,
  Play, RotateCcw, ShieldCheck, Volume2,
} from "lucide-react";
import "./scorm.css";

const lessons = [
  { title: "Reconocimiento de condiciones", time: "08 min", done: true },
  { title: "Estabilidad de frecuencia", time: "12 min", done: true },
  { title: "Criterios para la maniobra", time: "10 min", done: false },
  { title: "Verificación de comprensión", time: "06 min", done: false },
  { title: "Cierre y referencias", time: "04 min", done: false },
];

export function Scorm() {
  const [active, setActive] = useState(2);
  const [playing, setPlaying] = useState(false);
  const [complete, setComplete] = useState(false);
  const [tab, setTab] = useState("Contenido");
  const [toast, setToast] = useState("");
  const [answers, setAnswers] = useState<number[]>([]);
  const [showPackage, setShowPackage] = useState(false);
  const totalProgress = Math.round((active / lessons.length) * 100);
  const notify = (text: string) => {
    setToast(text);
    window.setTimeout(() => setToast(""), 2300);
  };
  const next = () => {
    if (active < lessons.length - 1) {
      setActive(active + 1);
      setPlaying(false);
      setComplete(false);
      setTab("Contenido");
    } else {
      notify("Fin del contenido de muestra.");
    }
  };

  return (
    <main className="scorm-shell">
      <header className="scorm-top">
        <button className="scorm-back" onClick={() => notify("En el aplicativo, volvería al catálogo de cursos.")}><ArrowLeft size={15} /> Cursos</button>
        <div className="scorm-top-title"><span>FORMACIÓN · OPERACIÓN</span><b>Protección y maniobras de transmisión</b></div>
        <div className="scorm-user"><span>MR</span><div><b>Mariana Rojas</b><small>Operadora · demostración</small></div><ChevronDown size={13} /></div>
      </header>
      <div className="scorm-banner"><span className="scorm-package-icon"><Layers3 size={14} /></span><div><b>Paquete SCORM de referencia</b><small>Reproducción conceptual · comunicación con LMS/SCORM aún no conectada</small></div><button onClick={() => setShowPackage(!showPackage)}>{showPackage ? "Ocultar detalles" : "Ver paquete"} <ChevronRight size={12} /></button></div>
      <div className="scorm-body">
        <aside className="scorm-course-side">
          <div className="scorm-course-cover">
            <div className="scorm-cover-kicker">RUTA FORMATIVA · 2025</div>
            <div className="scorm-cover-graphic"><span className="scorm-orbit o1" /><span className="scorm-orbit o2" /><span className="scorm-orbit o3" /><i /></div>
            <h1>Protección y maniobras de transmisión</h1>
            <p>Programa operativo · actualización 1.4</p>
          </div>
          <div className="scorm-progress-box"><div className="scorm-progress-label"><span>Tu avance</span><b>{complete ? Math.min(100, totalProgress + 20) : totalProgress}%</b></div><div className="scorm-track"><span style={{ width: `${complete ? Math.min(100, totalProgress + 20) : totalProgress}%` }} /></div><small>2 de 5 unidades revisadas</small></div>
          <div className="scorm-side-heading">CONTENIDO DEL CURSO <button onClick={() => setTab(tab === "Contenido" ? "Resumen" : "Contenido")}>{tab === "Contenido" ? "Contraer" : "Expandir"}</button></div>
          {tab === "Contenido" && <div className="scorm-lessons">{lessons.map((lesson, i) => <button key={lesson.title} className={`scorm-lesson ${active === i ? "active" : ""}`} onClick={() => { setActive(i); setComplete(false); setPlaying(false); }}>
            <span className={`scorm-lesson-state ${lesson.done ? "done" : ""}`}>{lesson.done ? <Check size={11} /> : <span>{String(i + 1).padStart(2, "0")}</span>}</span><span className="scorm-lesson-main"><b>{lesson.title}</b><small><Clock3 size={10} /> {lesson.time}</small></span>{active === i && <span className="scorm-current-dot" />}
          </button>)}</div>}
          <div className="scorm-course-meta"><span><Clock3 size={12} /> 40 min</span><span><BookOpen size={12} /> 5 unidades</span><span><ShieldCheck size={12} /> Versión vigente</span></div>
        </aside>
        <section className="scorm-main">
          <div className="scorm-crumb">Mis cursos <ChevronRight size={11} /> Protección y maniobras <ChevronRight size={11} /> <b>Unidad {String(active + 1).padStart(2, "0")}</b></div>
          {showPackage && <div className="scorm-package-detail"><Layers3 size={15} /><div><b>Referencia de manifiesto</b><small>SCORM 1.2 · imsmanifest.xml · estado conceptual. Versión estándar y comportamiento de reanudación requieren validación técnica.</small></div><span>NO CONECTADO</span></div>}
          <div className="scorm-player">
            <div className="scorm-player-top"><span>UNIDAD {String(active + 1).padStart(2, "0")} <i /> {lessons[active].time}</span><button onClick={() => notify("Los subtítulos y audio dependen del contenido del paquete.")}><Volume2 size={14} /> Audio y subtítulos</button></div>
            <div className="scorm-visual">
              <div className="scorm-visual-bg"><span className="scorm-gridline g1" /><span className="scorm-gridline g2" /><span className="scorm-gridline g3" /><span className="scorm-gridline g4" /><span className="scorm-signal s1" /><span className="scorm-signal s2" /><span className="scorm-signal s3" /><div className="scorm-node n1">CC</div><div className="scorm-node n2">S/E</div><div className="scorm-node n3">LÍNEA</div><div className="scorm-node n4">G</div><span className="scorm-live-label"><i /> RED DE TRANSMISIÓN · ESQUEMA DIDÁCTICO</span></div>
              <button className={`scorm-play ${playing ? "is-playing" : ""}`} onClick={() => setPlaying(!playing)} aria-label={playing ? "Pausar contenido" : "Reproducir contenido"}>{playing ? <Pause size={20} /> : <Play size={20} fill="currentColor" />}</button>
              {playing && <div className="scorm-playing">CONTENIDO EN REPRODUCCIÓN · MUESTRA</div>}
              <div className="scorm-player-caption"><span>PROTECCIÓN DE SISTEMAS</span><b>{lessons[active].title}</b></div>
              <div className="scorm-timeline"><span style={{ width: playing ? "48%" : complete ? "100%" : "23%" }} /><i /></div>
              <div className="scorm-player-controls"><span>{playing ? "04:16" : "00:00"} <b>/ 10:00</b></span><span><RotateCcw size={13} /> <CircleHelp size={13} /></span></div>
            </div>
            <div className="scorm-player-foot"><span><ShieldCheck size={13} /> Progreso guardado en esta demostración</span><span>Unidad {active + 1} de {lessons.length}</span></div>
          </div>
          <div className="scorm-tabs">{["Contenido", "Notas", "Referencias"].map(item => <button className={tab === item ? "active" : ""} key={item} onClick={() => setTab(item)}>{item}</button>)}</div>
          {tab === "Contenido" && <article className="scorm-lesson-content"><div className="scorm-section-kicker">CRITERIO OPERATIVO · MATERIAL DE EJEMPLO</div><h2>Reconocer señales antes de ejecutar</h2><p>Antes de autorizar una maniobra, confirme la condición del sistema, valide las indicaciones disponibles y comunique la intención mediante un ciclo cerrado.</p><div className="scorm-callout"><span><ListChecks size={15} /></span><p><b>Puntos para observar</b><br />Identifica cambios relevantes · verifica la información · verbaliza la decisión y confirma la instrucción.</p></div><div className="scorm-lesson-actions"><button className="scorm-link" onClick={() => setTab("Referencias")}><FileText size={13} /> Abrir procedimiento asociado</button><button className="scorm-mark" onClick={() => { setComplete(true); setPlaying(false); notify("Unidad marcada como revisada en esta sesión de muestra."); }}><CheckCircle2 size={14} /> {complete ? "Unidad revisada" : "Marcar unidad revisada"}</button></div></article>}
          {tab === "Notas" && <article className="scorm-lesson-content"><div className="scorm-section-kicker">ESPACIO PERSONAL · LOCAL</div><h2>Notas de aprendizaje</h2><textarea className="scorm-notes" placeholder="Anota aquí una pregunta para revisar con tu instructor..." onChange={() => {}} /><button className="scorm-mark" onClick={() => notify("Nota guardada localmente en la vista de demostración.")}>Guardar nota</button></article>}
          {tab === "Referencias" && <article className="scorm-lesson-content"><div className="scorm-section-kicker">DOCUMENTOS ASOCIADOS</div><h2>Referencias del módulo</h2><div className="scorm-reference"><FileText size={16} /><div><b>Procedimiento de operación · ejemplo</b><small>Documento ilustrativo · versión y vigencia por validar con DOCSE</small></div><button onClick={() => notify("Documento de ejemplo: no se entrega un archivo real.")}>Consultar</button></div><div className="scorm-reference"><FileText size={16} /><div><b>Criterios de evaluación OTS</b><small>Referencia conceptual vinculada a la competencia</small></div><button onClick={() => notify("Referencia de diseño; aún no existe enlace documental.")}>Consultar</button></div></article>}
          <div className="scorm-bottom-nav"><button onClick={() => { setActive(Math.max(0, active - 1)); setComplete(false); }} disabled={active === 0}><ArrowLeft size={13} /> Unidad anterior</button><span>Avance del curso <b>{complete ? Math.min(100, totalProgress + 20) : totalProgress}%</b></span><button className="next" onClick={next}>Siguiente unidad <ArrowRight size={13} /></button></div>
        </section>
      </div>
      <footer className="scorm-footer"><span><ShieldCheck size={13} /> Vista de aprendizaje conceptual · no conectado al LMS ICE</span><span>SCORM ilustra estructura, avance y reanudación posibles; no confirma compatibilidad certificada.</span></footer>
      {toast && <div className="scorm-toast">{toast}</div>}
    </main>
  );
}
