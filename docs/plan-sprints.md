# Plan de sprints — calendario vigente (28 × 14 días)

Fuente: `docs/plan/lectura_csv/Sprints.csv` y `Calendario e hitos.csv`.  
Inicio **provisional** 30/10/2026 (PREP-01: no es notificación formal). No se desplaza al 10/11/2026.  
Cierre de desarrollo: 25/11/2027 (G28). Cierre administrativo 26–30/11/2027, **sin nueva funcionalidad**. Objetivo máximo 30/11/2027. E1/E2 contractual de referencia: 30/12/2027 (M14). E3 referencia M9: 30/07/2027.

**Inconsistencia:** Inicio.csv menciona «30 iteraciones»; hay **28 sprints fechados**. Las antiguas tareas S29/S30 se reubicaron en S27/S28; no son dos sprints extra.

SP ROM de ampliaciones AMP son distribución de planificación (117–190 de referencia), **no** velocidad. ADM: «delta no incluido en ROM». Capacidad extra por confirmar.

## Hitos (no asumir ejecución)

| Hito | Fecha | Nota |
| --- | --- | --- |
| Inicio provisional | 30/10/2026 | Recalcular si el acta oficial difiere |
| A-00 alcance/recursos | 26/11/2026 | Formalizar extras |
| A-01 SCORM/plugins; escalas | 24/12/2026 | Gates propuestos |
| ADM-G01 conciliar administración | 07/01/2027 | Revisión propuesta, no aprobación obtenida |
| ADM-G02 modelo y controles | 21/01/2027 | Ídem |
| Infraestructura lista | 10/06/2027 | Prerrequisito julio |
| JUL-A paquete TI | 24/06/2027 | Fin S17 |
| JUL-B recepción técnica | 02/07/2027 | IIS/SQL/BI; no E2 completo; no toda ADM |
| E3 S18 propuesto | 25/06–08/07/2027 | 80 h presenciales; límite contractual ref. 30/07/2027; no sustituir por laboratorio IIS |
| ADM-G03 pruebas ADM | 16/09/2027 | Propuesto |
| ADM-G04 capacidad residual | 30/09/2027 | Propuesto |
| G25–G28 | oct–nov 2027 | Cierre acelerado |
| M14 contractual | 30/12/2027 | Solo referencia |

## Sprints

| S | Periodo | Objetivo | Historias comprometibles (libro) | Incremento | AMP/ADM candidatos (no compromiso) |
| --- | --- | --- | --- | --- | --- |
| 1 | 30/10–12/11/2026 | Alinear y descubrir | GOV-01, GOV-02, AN-01, AN-02 | Acta, RACI, as-is, inventario | Sin construcción extra |
| 2 | 13–26/11/2026 | Línea base | AN-03, AN-04, AN-05 | Backlog, matriz, criterios, KPI | Sin construcción extra |
| 3 | 27/11–10/12/2026 | Modelo y arquitectura | STR-01, STR-02, ARQ-01 | Perfiles, competencias, arquitectura | AMP-PLG-01, AMP-SCO-01 |
| 4 | 11–24/12/2026 | Certificación y UX | STR-03, ARQ-02, UX-01 | Certificación v1, APIs, prototipo | AMP-EVA-01, AMP-PLG-01 |
| 5 | 25/12/2026–07/01/2027 | Evaluación y plataforma | STR-04, APP-01 | Marco evidencia; repo/pipeline | AMP-EVA-01 |
| 6 | 08–21/01/2027 | Acceso y curso E3 | APP-02, APP-27, CUR-01 | Roles; malla curso | AMP-PLG-02; ADM-USR-01; ADM-PER-01 |
| 7 | 22/01–04/02/2027 | Perfiles y formación | APP-03, STR-05 | Expediente; procesos formación | ADM-USR/PER; DET-DNC-01 |
| 8 | 05–18/02/2027 | Hoja de ruta y catálogo | STR-06, APP-04, APP-29 | Competencias MVP; API | ADM-USR-01/02; ADM-PER-01 |
| 9 | 19/02–04/03/2027 | Requisitos y brechas | APP-05, APP-06 | Asignación; evaluación | ADM-USR/PER; DET-DNC-02/03 |
| 10 | 05–18/03/2027 | Ruta y contenido | APP-07, APP-10, CUR-02 | Brechas; catálogo cursos | ADM-CUR-01/03; ADM-USR/PER |
| 11 | 19/03–01/04/2027 | Necesidad → plan | APP-08, APP-09, CUR-03 | Solicitud; plan; plantilla sesión | ADM-CUR-01..04; DET-PAN |
| 12 | 02–15/04/2027 | Documentos y prep. OTS | APP-11, APP-30, CUR-04 | Documental; autorización objeto | ADM-CUR-01..05; AMP-EVA/SCO |
| 13 | 16–29/04/2027 | Versionado y catálogo OTS | APP-28, APP-31 | Histórico; escenarios; prep. IIS | ADM-CUR-02/04/05/06; AMP-BI |
| 14 | 30/04–13/05/2027 | Operación OTS | APP-12, APP-13 | Flujo sesión; bitácora | ADM-CUR-05/06 |
| 15 | 14–27/05/2027 | Errores y HF | APP-14, CUR-05 | Aprendizaje operativo; CRM | ADM-CUR-05..07 |
| 16 | 28/05–10/06/2027 | Práctica OTS | APP-15, APP-16, CUR-08 | Rúbricas; evidencias; piloto | ADM-CUR-07; AMP-BI |
| 17 | 11–24/06/2027 | Debrief y paquete TI | APP-17, CUR-06, CUR-09 | Colaboración; JUL-A | ADM-CUR-07; ADM-CAL-01/02 |
| 18 | 25/06–08/07/2027 | E3 instructores | CUR-07, APP-18 | 80 h presenciales; JUL-B 02/07 | ADM-CAL-01/02 (sin sustraer E3) |
| 19 | 09–22/07/2027 | Auditar y reportar | APP-19, APP-20 | Auditoría; reportes | ADM-CAL-01..03; AMP-MSG |
| 20 | 23/07–05/08/2027 | Identidad y dashboards | APP-21, APP-22, APP-32 | KPI; AD test; export | ADM-CAL/PRI |
| 21 | 06–19/08/2027 | MFA y M365 | APP-23, APP-24 | MFA; caso M365 | ADM-CAL-03/04; ADM-PRI-01..03 |
| 22 | 20/08–02/09/2027 | QA cobertura | QA-01, QA-05 | Suite; matriz con evidencia | ADM-CAL-04; ADM-PRI |
| 23 | 03–16/09/2027 | Seguridad y carga | QA-02, QA-06, APP-25, APP-26 | NFR; backup; datos | ADM-PRI-02/03 |
| 24 | 17–30/09/2027 | UAT y ensayo | QA-03, OPS-01, STR-07 | Acta UAT; runbook | AMP-OPS-01 |
| 25 | 01–14/10/2027 | G25 preparación | QA-04, STR-09, APP-26 | Defectos; continuidad financiera | AMP-OPS-01 |
| 26 | 15–28/10/2027 | G26 go/no-go | DOC-01, STR-07, STR-08, APP-26 | Paquete documental | AMP-OPS-01 |
| 27 | 29/10–11/11/2027 | G27 instalar/instruir | OPS-02, DOC-02, OPS-03, STR-08 | Cambio; E1/E2 expediente | AMP-OPS-01 |
| 28 | 12–25/11/2027 | G28 observaciones | GOV-03, STR-08, DOC-02, OPS-03 | Recepción; sin desarrollo nuevo de cierre | — |
| Adm. | 26–30/11/2027 | Firmas | CIE-28; GOV-03 | Sin funcionalidad nueva | — |

## Capacidad y presupuesto (sin cifras inventadas)

- Base previa **357 SP** y ROM extra **117–190 SP**: planificación, no compromiso.  
- ADM **sin SP neto**; 57 tareas en hoja de ejecución.  
- Del corte supuesto 30/10/2027 al 30/11/2027: **31 días** adicionales; efecto monetario **no confirmado** (PREP-08).  
- Costos C-L01..13: partidas con fórmulas; celdas de monto **vacías a propósito**.  
- Si la capacidad real no cubre base + ADM + AMP: informar brecha; **no** recortar obligaciones ni prometer fechas a cualquier costo.

## Uso con el código existente

El calendario **no se reinicia** a una maqueta vacía. S01–S04 siguen siendo obligaciones documentales/arquitectónicas **abiertas** (no hay actas ICE en el repo). El software OtsEval es avance técnico **no aceptado**. Las demos no marcan GOV/AN/STR como cumplidos.

Tras el diagnóstico, el primer incremento **de código** recomendado (ver `decisiones-y-bloqueos.md`) se alinea con APP-01 / APP-03 **sin** saltarse S01 ni absorber ADM.
