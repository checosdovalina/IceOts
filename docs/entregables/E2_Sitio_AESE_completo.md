# Entregable 2 — Aplicativo «Sitio AESE_Operación SE»  
## Documento completo de requisitos (numerales 2.1 a 2.H)

| Campo | Valor |
| --- | --- |
| Fuente | `docs/fuentes/Condiciones_Especificas.docx`, **numeral 2** (hasta antes del numeral 3 / E3) |
| Plazo contractual | **14 meses posterior a la notificación del contrato** (si la notificación coincidiera con el 30/10/2026, M14 de referencia sería ~30/12/2027) |
| Inicio del Plan Maestro | 30/10/2026 **provisional** (PREP-01). Recalcular si el acta oficial difiere |
| Cierre de proyecto (objetivo) | **Última semana de noviembre de 2027 (24–30/11/2027).** Fin de desarrollo/observaciones 25/11; ventana administrativa 26–30/11; **fin 30/11/2027**. Sin funcionalidad nueva en esa semana. Este adelanto respecto de M14 **requiere formalización** |
| Qué incluye este tomo | 2.1 Objetivo; 2.2 ciclo 1–10; A F1, F2 y **F3** (F3 está en el cartel aunque a veces se omita en extractos); B reportes; C configurabilidad; D tecnología; E seguridad; F marca ICE; G analítica/IA futura; H trazabilidad |
| Qué no incluye | Entregable 1 (E1 documental); Entregable 3 (80 h, 9 meses, GECO 5.1–5.3); admisibilidad; ADM/AMP como si fueran cláusula |
| Clasificación | Obligación contractual. Figma, Moodle, SCORM runtime, mensajería y ADM-CUR/CAL/USR/PER/PRI son referencia o **propuesta** |
| Software | OtsEval (ASP.NET Core 8 / C#). Estado: **parcial / prototipo**. No es aceptación ICE |
| Fecha | 11-nov-2026 |
| Lectura por función | [README de entregables](./README.md): E1, E2 F1/F2/F3, E2 E, E3 por separado |

**Reglas de lectura.** Donde el cartel dice «mínimo», el ítem es obligatorio. No se inventan horas, tarifas ni 99,5 % de método. Completar un curso o asistir **no** cierra brecha ni certifica operativamente. El certificado LMS (F2.3.v) ≠ certificación de competencia (H.ix / STR-03). No se controla el simulador ni su API. Identity local ≠ Active Directory ICE. Una captura Power BI o un ZIP SCORM no demuestran integración.

F3 se incluye porque figura en la misma Funcionalidad A del cartel; omitirla reduciría el entregable.

---

## 1. Objetivo (2.1)

### 1.1 Problema, usuarios, restricciones

**Problema.** La Coordinación de la Operación del Sistema Eléctrico requiere un repositorio institucional para (1) perfiles especializados de operadores, (2) cursos virtuales y (3) evaluaciones en simulador OTS, con disponibilidad, integridad y confidencialidad.

**Usuarios.** Operadores y supervisores (rol aplicación `Estudiante` u homologable), instructores OTS (`Instructor`), administradores de plataforma (`Administrador`), jefatura y auditoría (`AuditorJefatura`). Mapeo a cuentas AD ICE: pendiente TI (E.2.ii).

**Objetivos del aplicativo.** Los de 2.1: gestionar F1+F2+F3; repositorio seguro; autenticación/autorización; trazabilidad; versionado; respaldo automático; alta disponibilidad; reportes e indicadores.

**Restricciones.** Datos de carga (2.2.9) los aporta ICE; no PII real en git. No multiempresa. No proctoring con IA. Avisos automáticos de agenda diferidos en el plan de trabajo (no están en este numeral). Marca ICE fija (F). Entregable E3 (formación de instructores) es **otro** plazo (9 meses).

### 1.2 Frases del 2.1 como requisitos

| ID | Texto 2.1 | Cumplimiento mínimo | Estado OtsEval |
| --- | --- | --- | --- |
| OBJ-01 | Perfiles, cursos virtuales y evaluaciones | F1+F2+F3 | Parcial |
| OBJ-02 | FN, técnicos, seguridad, gestión documental | Este documento + pruebas | Análisis iniciado |
| OBJ-03 | Disponibilidad, integridad, confidencialidad | E.3 y E.6 | HA no medida |
| OBJ-04 | Repositorio seguro de recursos | F2.2 + F3.6 | Sin blob institucional |
| OBJ-05 | Autenticación y autorización por perfiles | E.1–E.2 | Identity 4 roles; AD ausente |
| OBJ-06 | Trazabilidad de accesos y modificaciones | E.4 | `AuditLog` parcial |
| OBJ-07 | Control de versiones | F2.1.iv, F2.4 | Ausente |
| OBJ-08 | Respaldo automático | E.5 | Ausente |
| OBJ-09 | Alta disponibilidad | E.6.i 99,5 % | No verificable en local |
| OBJ-10 | Reportes e indicadores | B + D.5 | Vistas/CSV; Power BI apagado |

---

## 2. Ciclo del contratista (2.2)

Las demos de software no cierran 2.2.1–4 ni 2.2.8–10.

| # | Actividad | Producto | En el repositorio | Brecha |
| --- | --- | --- | --- | --- |
| 1 | Análisis | FN/NFR, HU, reportes | Este tomo; `docs/backlog.md`; `docs/matriz-trazabilidad.md` | Validación PO/DOCSE; PDF Volto no leído |
| 2 | Planificación | Estrategia y metodología | `docs/plan-sprints.md` (28×14 días); metodología DOCSE | PREP-01/03/05; capacidad vacía |
| 3 | Diseño | Arquitectura, UI/UX, datos, integraciones | `docs/arquitectura.md`; Razor; Figma Make `TEqm870q2wj8bNM8bEzMLh` | AD, BI, SCORM, almacén, IIS prod |
| 4 | Prototipos | Prototipos de requerimientos | Maqueta React + OtsEval local | ≠ producto aceptado |
| 5 | Desarrollo | C# / .NET (D.2) | Solución OtsEval | F1–F3 incompletos |
| 6 | Pruebas | Unitarias, integración, funcionales, rendimiento, aceptación ICE | 6 pruebas F1/roles | Sin carga, HA, UAT ICE |
| 7 | Implementación | Productivo | No | Autorización expresa; hito julio = preprod planificada |
| 8 | Instrucción de uso | Usuarios y administradores | No | Distinto de E3 80 h |
| 9 | Carga ICE | Perfiles, cursos existentes, evaluaciones | Semilla sintética | APP-26; ambiente acordado |
| 10 | Mantenimiento | Manual de acciones | No | DOC/OPS al cierre |

**Estrategia (2.2.2, no contrato de velocidad).** Conservar OtsEval; sprints de 14 días; no reescribir a React; incrementos con pruebas de rol; adaptadores etiquetados.

---

## 3. A — Funcionalidad 1. Expediente (mínimo 1–11)

**HU padre.** Como instructor o administrador, quiero gestionar el perfil especializado para un expediente trazable. Como operador, quiero ver **el mío**.

Entidades: `OperatorProfile` y colecciones (`Personnel.cs`). IDs plan: APP-03.

| Numeral | Requisito | Campos / modelo | Dado / Cuando / Entonces | Estado |
| --- | --- | --- | --- | --- |
| F1.1 | Información general (profesión, experiencia, títulos) | `Profession`, `AcademicTitles`, `FullName`, `EmployeeNumber`, `JobRole`, `HireDate` | Dado Estudiante sin ficha, cuando instructor guarda con profesión, entonces persiste y el Estudiante no lista todos | Parcial; profesión obligatoria; pruebas 6/6 |
| F1.2 | Competencias por puesto | `JobCompetencyAssignment` | Asignar no borra históricas | Parcial; falta estándar versionado |
| F1.3 | Brechas entrenamiento/operación, duras y blandas | `CompetencyGap`, `GapSource`, `IsHardSkill` | Dos altas = dos filas; cierre ≠ asistencia a curso | Parcial |
| F1.4 | Capacitación (horas, modalidad, interna/externa, instructor-empresa, eje, módulo, certificado, vigencia) | `TrainingRecord`, `CertificateKind` | LMS puede escribir registro **sin** `CertificationRecord` operativo | Parcial |
| F1.5 | Simulaciones OTS (horas, eje, módulo) | `OtsSimulationRecord` | Horas visibles en ficha | Parcial |
| F1.6 | Impactos con indicadores | `TrainingImpactRecord` | Histórico por periodo | Parcial; sin diccionario KPI ICE |
| F1.7 | Eventos (salidas total/parcial, desconexión, racionamiento, normalización transmisión) | `OperationalEventKind` 1–5 | Tipo+fecha+descripción persistidos | Parcial |
| F1.8 | Errores operativos | `OperationalErrorRecord` sensible | Estudiante no ve ajenos; descarga restringible (E.3.iii) | Parcial |
| F1.9 | Incumplimiento Manual de Operación | `ManualNonComplianceRecord` | Requisito + descripción; no borrar al corregir | Parcial |
| F1.10 | Visitas (plantas, subestaciones) | `TechnicalVisit`, `FacilityKind` | Tipo, sitio, fecha, horas | Parcial |
| F1.11 | Experiencia generación, transmisión, centro de gestión alterna | `ExperienceArea`; meses calculados | Inicio obligatorio; fin opcional | Parcial |

**Falta para cierre contractual F1:** baja lógica, auditoría de cambios de ficha, evidencias por registro, carga ICE, UAT.

---

## 4. A — Funcionalidad 2. Cursos virtuales

**HU padre.** Como instructor/administrador de formación, quiero cursos, materiales y seguimiento con evidencia. ADM-CUR-* es incremento neto, no este mínimo.

### 4.1 Gestión de cursos

| Numeral | Requisito | Estado | Brecha / decisión |
| --- | --- | --- | --- |
| F2.1.i | Crear, editar, eliminar | Crear y publicar; sin edición plena ni delete | **Propuesta (consultar):** borrar solo borradores sin referencias; si hay inscripciones, **archivar**. No afirmar que el cartel pida borrado físico de históricos |
| F2.1.ii | Categorías, programas o áreas | `TrainingAxis` texto | ¿Basta eje+código o árbol ADM-CUR-01? Consultar PO |
| F2.1.iii | Módulos, unidades y lecciones | Curso → módulo → lección | Falta nivel «unidad» o acta de equivalencia módulo=unidad |
| F2.1.iv | Versiones de contenidos | Ausente | Ver F2.4 |

### 4.2 Almacenamiento

| Numeral | Requisito | Estado | Brecha |
| --- | --- | --- | --- |
| F2.2.i | Videos, presentaciones, PDF, manuales, evaluaciones, complementario | Lectura HTML + quiz | Repositorio blob versionado, MIME, cuotas, cifrado en reposo (E.3.ii) |
| F2.2.ii | Búsqueda avanzada | Listado por código | Filtros título/eje/tipo/vigencia |

### 4.3 Seguimiento

| Numeral | Requisito | Estado | Brecha |
| --- | --- | --- | --- |
| F2.3.i | Asignación a operadores | `Enroll` + `OperatorProfileId` | Asignación por instructor/cohorte (propuesta ADM) |
| F2.3.ii | Progreso | `%` y `LessonProgress` | Historial de hitos |
| F2.3.iii | Historial de acceso | `AuditLog` genérico | Por lección/recurso |
| F2.3.iv | Resultados de evaluaciones | `QuizScore` | Banco/intentos = AMP-EVA (formalizar); no es F3 |
| F2.3.v | Emisión de certificados | Tipo en `TrainingRecord`; sin PDF | Plantilla ICE de **curso**; no certifica operador (H.ix) |

### 4.4 Gestión documental

| Numeral | Requisito | Estado | Brecha |
| --- | --- | --- | --- |
| F2.4.i | Cursos históricos | Persistencia post-migración (sin wipe) | Política de archivo |
| F2.4.ii | Versiones anteriores de materiales | Ausente | Blob + metadatos por versión |
| F2.4.iii | Vigencia | Ausente | `EffectiveFrom`/`To` |
| F2.4.iv | Documentos normativos por curso | Catálogo global | Relación curso ↔ `RegulatorySource` |
| F2.4.v | Trazabilidad de cambios | Auditoría de creación | Diff actor/fecha/motivo |

---

## 5. A — Funcionalidad 3. Evaluaciones OTS (mínimo 1–8)

**Incluida aunque falte en algunos pegados.** No implica API ni control del simulador: el instructor define pasos/condiciones **en la herramienta**; la ejecución física sigue en el OTS institucional.

**HU padre.** Como instructor, quiero parametrizar criterios, escenarios y sesiones, y registrar observaciones, evidencias, desempeño y factores humanos, para evaluar sin perder autoría.

| Numeral | Requisito del cartel | Modelo OtsEval | Dado / Cuando / Entonces | Estado |
| --- | --- | --- | --- | --- |
| F3.1 | Criterios de evaluación operativa; asociar a conductas observables; integrar requerimientos, normativas, documentación operativa, criterios técnicos, estándares | `RegulatorySource`, `EvaluationCriterion`, `ObservableBehavior` | Dado un criterio vigente, cuando se usa en sesión, entonces queda ligado a conducta y fuente normativa | Parcial (catálogo) |
| F3.2 | Ejercicios y secuencias: pasos, eventos, condiciones iniciales, acciones programadas; reutilización y comparación | `Exercise`, `TrainingSequence`, `SequenceStep`, `Scenario` | Dado un escenario publicado, cuando se reutiliza en dos sesiones, entonces se compara sin copiar destruyendo el original | Parcial |
| F3.3 | Objetivos generales/específicos y competencias por sesión/ejercicio; alinear objetivos–actividades–criterios–evidencias | `TrainingObjective` (`ObjectiveLevel`), `SessionObjective` | Dado un objetivo, cuando se abre la sesión, entonces se ven competencia y criterios asociados | Parcial |
| F3.4 | Bitácora: fecha/hora, instructor, escenario, participante, comentario; ligada a la sesión | `InstructorObservation` | Dado dos anotaciones, cuando se consulta, entonces ambas permanecen con autoría | Parcial; concurrencia NV |
| F3.5 | Evaluación colaborativa; consolidar aportes; preservar autoría | `SessionEvaluator`, `PerformanceEvaluation` | Dado dos evaluadores, cuando ambos califican, entonces no se pisan en silencio las observaciones | Parcial (modelo); falta UX de sala y pruebas de carrera |
| F3.6 | Evidencias: video, audio, imagen, documento; vínculo a competencia, evento, criterio o comentario; consulta para recálculo | `EvidenceItem`, `EvidenceType` | Dado un archivo permitido, cuando se adjunta, entonces se consulta después con permiso | Parcial (tipo + storage local); no política institucional de volumen |
| F3.7 | Desempeño y retroalimentación: individual, correctiva, mejora, entrenamiento adicional; historial del participante | `FeedbackKind`, `CriterionScore`, rúbrica 1–4 | Dado un score, cuando se añade feedback, entonces queda en el historial (no homologar a DNC 1–5 ni a 0–100) | Parcial |
| F3.8 | Factores humanos: liderazgo, comunicación, conciencia situacional, estrés, equipo, decisiones, gestión del error | `HumanFactorType`, `HumanFactorObservation` | Dado especialista HF, cuando registra, entonces se distingue de la nota técnica | Parcial (`hf@ice.go.cr` sintético) |

**Fuera de alcance F3 (explícito de trabajo, no del cartel):** telemetría nativa del simulador. G permite **incorporar después** métricas de video análisis vía API (adaptador).

---

## 6. B — Reportes e indicadores

El cartel pide reportes **automáticos** de sesiones de entrenamiento y evaluación, **por ejemplo**:

| Ejemplo del cartel | Ruta OtsEval | Estado | Brecha |
| --- | --- | --- | --- |
| Individuales | `/Reports/Individual` | Parcial (evaluaciones en pantalla) | Programación automática, formatos (D.5), permisos de descarga |
| Grupales | `/Reports/Group` | Parcial | Ídem |
| Por competencias | `/Reports/Competencies` | Parcial (promedios locales) | Diccionario KPI institucional |
| Por escenario | `/Reports/Scenario` | Parcial | Ídem |
| Históricos | `/Reports/Historical` | Parcial | Serie temporal institucional |
| Dashboards KPI, cumplimiento de competencias, evolución del aprendizaje | `/Reports` + `PowerBI:Enabled=false` | UI; **Power BI no conectado** | PREP-13: tenant, licencias, RLS, refresh, embed vs enlace. «Considerar Power BI» (D.5) no obliga a un único producto, pero sí a formatos seleccionables y tableros |

«Automáticos» se interpreta como generados por el sistema a partir de datos persistidos (no elaboración manual en Excel), **no** como envío de correo no aprobado.

Informes adicionales derivados de F1/F2: expediente, horas, brechas abiertas, avance LMS, materiales por vencer, bitácora (E.4).

---

## 7. C — Escalabilidad y configurabilidad

**Obligación.** Incorporar a futuro criterios, competencias, indicadores, metodologías y rubros **sin rediseñar**. Configuración dinámica de campos, formularios, competencias, escalas y reportes.

| Capacidad | En código | Brecha |
| --- | --- | --- |
| Competencias y criterios de catálogo | Tablas `Competency`, `EvaluationCriterion` | Versionado y vigencia (APP-28) |
| Escalas | `RatingScale` / niveles | No mezclar DNC 1–5, observado 0–5, OTS 1–4, académico 0–100 |
| Formularios y campos dinámicos | `DynamicForm`, `DynamicFormField`, `DynamicFieldValue` | UX de diseño y permisos; no es marketplace de plugins |
| Indicadores y reportes definidos | `IndicatorDefinition`, `ReportDefinition` | No hay diseñador de reportes de usuario final ni Power BI dataset |
| Metodologías nuevas | Parametrización, no código por cada rúbrica | Gobernar quién puede crear escalas |

No se adopta Moodle ni plugins arbitrarios (AMP-PLG es propuesta controlada).

---

## 8. D — Requisitos tecnológicos

| Numeral | Requisito | Decisión / estado | Nota |
| --- | --- | --- | --- |
| D.1 | Arquitectura web responsiva | CSS Razor; maqueta también | Verificar tableta/teléfono (E.6.iii); no solo desktop |
| D.2 | C# sobre .NET; alternativa VS .NET si compatible ICE | **OtsEval net8.0** | Conservar; no reescribir a React |
| D.3 | SQL Server | Proveedor EF `SqlServer`; dev = SQLite | Prod/preprod SQL Server ICE; no cambiar de motor sin aprobación |
| D.4 | Integración Microsoft 365 | Paquetes OpenIdConnect/Graph; `Microsoft365:Enabled=false` | **Adaptador.** Caso E2E pendiente APP-24. No es AD |
| D.5 | Reportes con selección de formato (considerar Power BI) | CSV en algunas vistas; BI apagado | Formatos (PDF/Excel/CSV/BI) a acordar; PREP-13 |
| D.6 | API de intercambio | `/api/v1` (sesiones, operadores, competencias, cursos, ingest) | Autorización por rol; no API pública anónima salvo ingest con clave (clave de **desarrollo**, rotar) |
| D.7 | Hospedaje Microsoft IIS | No instalado aquí | Laboratorio / JUL-B 02/07/2027 planificado; no E2 completo |
| — | Entrega de código fuente | Repositorio OtsEval | Entrega al cierre (OPS/DOC); sin secretos |

---

## 9. E — Seguridad

### 9.1 Gestión de usuarios (E.1)

| Ítem | Cartel | Estado |
| --- | --- | --- |
| i | Registro y autenticación | Login local Identity; registro institucional vía admin, no autoservicio público |
| ii | Perfiles y roles: Administrador, Instructor, estudiante, auditor-jefatura | `AppRoles` exactos |
| iii | Permisos según rol | Políticas `AdminOnly`, `Instructors`, `Audit`; Fallback autenticado. Falta autorización por **objeto** (curso/expediente) completa |

### 9.2 Control de acceso (E.2)

| Ítem | Cartel | Estado |
| --- | --- | --- |
| i | Usuario y contraseña | Sí (política de complejidad Identity) |
| ii | Integración Active Directory ICE | **Ausente.** OpenIdConnect no prueba AD |
| iii | MFA para administradores | Esbozo Identity (`RequireMfaForAdministrators`); no MFA institucional ICE |

### 9.3 Protección de información (E.3)

| Ítem | Cartel | Estado |
| --- | --- | --- |
| i | Cifrado en tránsito | HTTPS/HSTS fuera de Development; local HTTP |
| ii | Cifrado de información almacenada | No verificado (TDE SQL / disco ICE pendientes de TI) |
| iii | Restricción de descarga sensible (evaluaciones, errores operativos) | `RestrictSensitiveDownloads`; UI oculta sensibles a no autorizados. Faltan pruebas de descarga negativa |

### 9.4 Bitácora (E.4)

Registro exigido: inicios de sesión, descarga de archivos, modificaciones de contenido, evaluaciones realizadas. `AuditAction`: Login, Logout, FileDownload, ContentChange, EvaluationRecorded, AccessDenied. **Parcial** (no todas las descargas/ediciones F1/F2 están enganchadas).

### 9.5 Respaldo y recuperación (E.5)

Copias automáticas, recuperación ante fallas, política de retención. Config `Retention` / `BackupCron` es **propuesta de desarrollo**, no evidencia de job SQL Agent ni RPO/RTO acordados. Restauración no ensayada.

### 9.6 Disponibilidad (E.6)

| Ítem | Cartel | Tratamiento |
| --- | --- | --- |
| i | Mínimo **99,5 %** | Obligación. Método, periodo, ambiente y exclusiones **por acordar con TI**. Una demo local no lo demuestra |
| ii | Internet o red institucional ICE | Topología, WAF, VPN: TI |
| iii | PC, tableta, teléfono | D.1 + pruebas de viewport |
| iv | Acceso concurrente múltiple | F3.5 + pruebas de carga (QA-02); no hay cifras de usuarios en este numeral |

---

## 10. F — Marca ICE

Colores, logos y demás lineamientos institucionales. UI Razor usa marca ICE (logo-mark, navy). PREP-17: guía oficial y accesibilidad pendientes de aprobación. **No** tematización libre ni marketplace. El prototipo Figma es referencia visual, no manual de marca firmado.

---

## 11. G — Integración futura de analítica avanzada e IA

**Obligación de arquitectura**, no de implantar un motor de IA ahora.

- Mecanismo de incorporación posterior de métricas (video análisis, patrones conductuales, otras).
- En código: `POST /api/v1/analytics/ingest` + `AnalyticsIngestionEvent` (clave de desarrollo). **Adaptador etiquetado**; no es video análisis real ni «IA completada».
- No se añade proctoring con IA (fuera del cartel y excluido en el plan de trabajo).
- Las métricas ingestadas **no** emiten certificación solas (H + revisión humana).

---

## 12. H — Trazabilidad

Visualizar el hilo (numeración del cartel **v–ix**):

| Numeral | Concepto | Origen de datos | Estado |
| --- | --- | --- | --- |
| H.v | Competencia | Catálogo + asignación F1.2 + criterios F3.1 | Parcial |
| H.vi | Entrenamiento recibido | F1.4, F1.5, F2.3 | Parcial |
| H.vii | Evaluaciones realizadas | F2.3.iv (curso) y F3 (OTS) | Parcial |
| H.viii | Resultados obtenidos | Scores, quiz, impactos F1.6 | Parcial |
| H.ix | Certificaciones alcanzadas | `CertificationRecord`; decisión humana | Entidad/seed; **flujo de emisión no cerrado** |

Vista `/Traceability`. Debe poder recorrerse persona → competencia → curso/sesión → resultado → certificado, con fechas. Completar LMS no rellena H.ix.

---

## 13. Historias de usuario (paquete E2)

Estimación SP **vacía**. Sprints del libro son candidatos, no capacidad.

**F1.** F1-HU-01 alta de expediente; F1-HU-02 competencias y brechas; F1-HU-03 bloques 4–11; F1-HU-04 consulta propia.

**F2.** F2-HU-01 estructura curso; F2-HU-02 repositorio versionado; F2-HU-03 progreso y quiz; F2-HU-04 certificado de curso; F2-HU-05 archivo histórico.

**F3.**  
- F3-HU-01 parametrizar criterios y fuentes.  
- F3-HU-02 reutilizar escenario/secuencia.  
- F3-HU-03 alinear objetivos y competencias.  
- F3-HU-04 anotar bitácora con los cinco campos mínimos.  
- F3-HU-05 dos evaluadores sin sobrescritura.  
- F3-HU-06 adjuntar evidencia y recálculo.  
- F3-HU-07 feedback de desempeño en historial.  
- F3-HU-08 observación HF por especialista.

**B–H.**  
- B-HU-01 generar los cinco tipos de reporte y exportar formato acordado.  
- B-HU-02 dashboard de KPI (transaccional; BI cuando PREP-13).  
- C-HU-01 alta de competencia/criterio/escala/campo de formulario sin release de rediseño.  
- D-HU-01 API autenticada de intercambio.  
- E-HU-01 403 por rol en UI y API.  
- E-HU-02 MFA admin (institucional cuando TI).  
- E-HU-03 bitácora de login, descarga, cambio, evaluación.  
- E-HU-04 backup/restore ensayado.  
- H-HU-01 pantalla de hilo v–ix por operador.

---

## 14. Matriz compacta de estado (E2)

Leyenda: I implementado en prototipo local · P parcial · S simulado · A ausente · NV no verificable.

F1.1–11 **P** · F2.1 **P/A** · F2.2 **A** · F2.3 **P** · F2.4 **A/P** · F3.1–8 **P** · B **P/S** · C **P** · D.1–3 **P** (stack elegido) · D.4–5 **S/A** · D.6 **P** · D.7 **A** · E.1 **P** · E.2.ii **A** · E.2.iii **P** · E.3 **P/A** · E.4 **P** · E.5 **A** · E.6.i **NV** · F **P** · G **S** (ingest) · H **P**.

---

## 15. Secuencia de desarrollo (sobre el código existente)

Fechas **candidatas** alineadas a 28 sprints de 14 días (S01 = 30/10/2026). No son notificación formal ni velocidad comprometida.

1. F1 cierre — S07–S09 (22/01–04/03/2027).  
2. Catálogo F1.2 — S08–S09 (05/02–04/03/2027).  
3. F3 bitácora y evidencias — S13–S17 (16/04–24/06/2027).  
4. F2 edición, archivo, certificado de curso — S10–S16 (05/03–10/06/2027).  
5. Repositorio F2.2/F2.4 — S12–S16 (02/04–10/06/2027), depende TI.  
6. B reportes y tablero — S19–S21 (09/07–19/08/2027); Power BI PREP-13.  
7. E AD/MFA/backup — S20–S23 (23/07–16/09/2027).  
8. C formularios dinámicos — S08–S13 (05/02–29/04/2027) y ajustes hasta UAT.  
9. G ingest de prueba — diseño S03; validación S20+.  
10. H trazabilidad v–ix — consolidar S19–S24 (09/07–30/09/2027).  
11. 2.2.9 carga ICE — S23–S26 (03/09–28/10/2027).  
12. 2.2.7–8 y 10: IIS, instrucción, manual — S26–S28 (15/10–25/11/2027).  
13. **Cierre de proyecto — última semana de noviembre 2027 (24–30/11/2027).**

No se ejecutan todos los sprints de una vez. ADM solo tras estimación neta y ADM-G01. El Gantt está en la sección 18.

---

## 16. Decisiones abiertas (consultar responsable)

1. F2.1.ii categorías vs eje de texto.  
2. F2.1.iii unidades vs dos niveles.  
3. Eliminación vs archivo de cursos.  
4. Plantilla y firmante de F2.3.v vs H.ix.  
5. Almacén de archivos y TDE.  
6. Modalidad Power BI (D.5 / PREP-13).  
7. Tenant AD/M365 y MFA institucional.  
8. Método y periodo del 99,5 %.  
9. Homologación (o no) de escalas DNC/OTS/0–100.  
10. Si el extracto de trabajo omite F3, **sigue vigente** en el cartel.

---

## 17. Limitaciones

- Prima el expediente contractual firmado (PREP-02) si difiere de este DOCX de trabajo.  
- Propuesta Volto PDF no extraída: no se usa como cláusula.  
- GECO 5.1–5.3 aplican a **E3**, no cierran E2.  
- Pruebas actuales: `dotnet test tests/OtsEval.Tests` 6/6 (F1 persistencia/roles), 10-nov-2026.  
- Este documento cumple 2.2.1 como **borrador de análisis**; no es acta de aceptación.

---

## 18. Gantt — fechas entregables posibles (cierre 30/11/2027)

**Supuesto de calendario:** inicio tentativo viernes 30/10/2026; 28 sprints × 14 días hasta **25/11/2027**; **última semana de noviembre 2027** = cierre administrativo **24–30/11/2027** (G28 el 25/11; firmas 26–30/11; **fin de proyecto 30/11/2027**). Si PREP-01 fija otra notificación, se recorren todas las barras.

**Dos relojes.** Objetivo de este Gantt: 30/11/2027. Plazo E2 del cartel: 14 meses desde notificación (~30/12/2027 si el inicio fuera 30/10/2026). El adelanto a noviembre **no modifica el contrato** hasta formalizarse. E3 (80 h) es otro entregable: ejecución propuesta 25/06–08/07/2027; referencia M9 30/07/2027.

Capacidad extra, ADM y ROM 117–190 SP **no** están en estas barras como compromiso.

```mermaid
gantt
    title Sitio AESE_Operación SE — objetivo de cierre 30/11/2027
    dateFormat YYYY-MM-DD
    axisFormat %b %Y

    section Ciclo 2.2
    2.2.1 Analisis FN-NFR           :a1, 2026-10-30, 2026-11-26
    2.2.2 Planificacion             :a2, 2026-10-30, 2026-11-26
    2.2.3 Diseno arquitectura UX    :a3, 2026-11-27, 2026-12-24
    2.2.4 Prototipos                :a4, 2026-12-11, 2027-01-07
    2.2.5 Desarrollo aplicativo     :a5, 2026-12-25, 2027-10-14
    2.2.6 Pruebas y UAT ICE         :a6, 2027-08-20, 2027-09-30
    2.2.9 Carga datos ICE           :a9, 2027-09-03, 2027-10-28
    2.2.7 Implementacion IIS        :a7, 2027-10-29, 2027-11-11
    2.2.8 Instruccion de uso        :a8, 2027-10-29, 2027-11-11
    2.2.10 Manual mantenimiento     :a10, 2027-10-15, 2027-11-25

    section Funcionalidades A
    F1 Expediente operadores        :f1, 2027-01-22, 2027-03-18
    F2 Cursos virtuales LMS         :f2, 2027-03-05, 2027-06-10
    F3 Evaluacion OTS               :f3, 2027-04-16, 2027-06-24

    section B a H
    B Reportes y tableros           :b1, 2027-07-09, 2027-08-19
    C Configurabilidad              :c1, 2027-02-05, 2027-04-29
    D IIS SQL paquete TI            :d1, 2027-06-10, 2027-07-02
    E Seguridad AD MFA backup       :e1, 2027-07-23, 2027-09-16
    F Marca ICE                     :brand, 2026-12-11, 2026-12-24
    G Ingest analitica (adaptador)  :g1, 2027-07-23, 2027-08-19
    H Trazabilidad v-ix             :h1, 2027-07-09, 2027-09-30

    section Hitos
    PREP-01 notificacion            :milestone, m0, 2026-10-30, 1d
    JUL-A paquete TI                :milestone, m1, 2027-06-24, 1d
    JUL-B preproduccion             :milestone, m2, 2027-07-02, 1d
    E3 M9 referencia 80h            :milestone, m3, 2027-07-30, 1d
    G26 go-no-go                    :milestone, m4, 2027-10-28, 1d
    G28 observaciones               :milestone, m5, 2027-11-25, 1d
    Fin proyecto ultima semana nov  :crit, milestone, m6, 2027-11-30, 1d
    M14 contractual solo referencia :milestone, m7, 2027-12-30, 1d
```

### Tabla de barras (para Word y seguimiento)

| ID | Entregable / frente | Inicio posible | Fin posible | Hito de salida |
| --- | --- | --- | --- | --- |
| 2.2.1 | Análisis de la necesidad | 30/10/2026 | 26/11/2026 | A-00 |
| 2.2.2 | Planificación | 30/10/2026 | 26/11/2026 | A-00 |
| 2.2.3 | Diseño | 27/11/2026 | 24/12/2026 | A-01 |
| 2.2.4 | Prototipos | 11/12/2026 | 07/01/2027 | UX-01 |
| 2.2.5 | Desarrollo | 25/12/2026 | 14/10/2027 | G25 |
| F1 | Expediente (A.1) | 22/01/2027 | 18/03/2027 | Demo ficha 1–11 |
| F2 | Cursos virtuales (A.2) | 05/03/2027 | 10/06/2027 | LMS + repositorio inicial |
| F3 | Evaluaciones OTS (A.3) | 16/04/2027 | 24/06/2027 | JUL-A |
| D.7 | Paquete IIS/SQL | 10/06/2027 | 02/07/2027 | JUL-B (preprod, no E2 final) |
| E3 | 80 h instructores (otro entregable) | 25/06/2027 | 08/07/2027 | Ref. contractual 30/07/2027 |
| B | Reportes e indicadores | 09/07/2027 | 19/08/2027 | APP-20/21 |
| E | Seguridad AD/MFA/backup | 23/07/2027 | 16/09/2027 | PREP-20 |
| C | Configurabilidad | 05/02/2027 | 29/04/2027 | APP-28 |
| G | Ingest analítica (adaptador) | 23/07/2027 | 19/08/2027 | No es IA productiva |
| H | Trazabilidad v–ix | 09/07/2027 | 30/09/2027 | UAT |
| 2.2.6 | Pruebas + UAT ICE | 20/08/2027 | 30/09/2027 | QA-03 |
| 2.2.9 | Carga información ICE | 03/09/2027 | 28/10/2027 | APP-26 |
| 2.2.7 | Implementación productiva | 29/10/2027 | 11/11/2027 | G27 |
| 2.2.8 | Instrucción de uso | 29/10/2027 | 11/11/2027 | G27 |
| 2.2.10 | Manual de mantenimiento | 15/10/2027 | 25/11/2027 | G28 |
| — | Observaciones | 12/11/2027 | 25/11/2027 | G28 |
| **Cierre** | **Última semana de noviembre 2027** | **24/11/2027** | **30/11/2027** | **Fin de proyecto; sin desarrollo nuevo** |

Sprints fechados: S01 30/10–12/11/2026 … S28 12–25/11/2027. Detalle en `docs/plan-sprints.md`.
