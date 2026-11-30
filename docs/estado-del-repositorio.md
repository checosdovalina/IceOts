# Estado del repositorio — AESE Operación SE (OtsEval)

Fecha de inspección: 10-nov-2026. Alcance: análisis y documentación; **no se modificó código de aplicación, paquetes, base de datos ni infraestructura**.

## 1. Inventario de fuentes leídas y limitaciones

| Fuente | Ubicación | Leída | Limitación |
| --- | --- | --- | --- |
| Plan maestro (libro vigente) | `docs/plan/Plan_Maestro_AESE_Administracion_Cursos_Usuarios_Calificaciones.xlsx` (209 372 B, SHA256 `3d079287…`) | Estructura y SHA del inventario; contenido operativo vía CSV | No se evaluaron valores calculados de fórmulas Excel |
| 14 hojas CSV | `docs/plan/lectura_csv/` | Sí | Fórmulas conservadas como texto; vacío ≠ cero |
| Condiciones específicas | `docs/fuentes/Condiciones_Especificas.docx` | Sí (texto extraído) | Formato Word; numerales citados desde extracción, no desde PDF oficial ICE |
| Condiciones de admisibilidad | `docs/fuentes/Condiciones_de_Admisibilidad.docx` | Sí (puntos 1–3 / 1.1–1.2.2) | Anexos oficiales de declaraciones juradas ICE no están en este árbol |
| Estructura y metodología | `docs/fuentes/DOCSE_Estructura_y_metodologia.doc` | Sí vía `textutil` | Word antiguo; conversión local, no es el .doc de oferta firmado |
| Propuesta Volto r2 | `docs/fuentes/Propuesta_Volto_r2.pdf` | **No extraída** | Sin `pdftotext`/OCR en este entorno. **No se inventa su contenido.** No se le atribuye precedencia contractual. Solicitar conversión a texto o PDF con capa de texto. |
| Inventario SHA256 | `docs/INVENTARIO_SHA256.json` | Sí | Integridad del paquete Cursor, no del cartel ICE |
| Prototipo Figma/React | `referencias/prototipo/` | `package.json`, README, módulos AESE/SCORM/Power BI/admin | Importación Figma confirmada; preview en figma.com **no ejecutada** |
| Código OtsEval | `src/` | Solución .NET 8, controladores, entidades, seed, Program.cs | Compilación histórica verificada en sesiones previas; esta ejecución no recompila |
| Oferta/admisibilidad (trabajo local) | `oferta/admisibilidad/` | Presente como borradores de propuesta | No es aceptación ICE; CVs/cartas nominativas pendientes |
| GECO 5.1–5.3 | — | **Ausente** | Requerido para E3; no está en el repositorio |
| Enlace Figma (paquete Cursor) | https://www.figma.com/make/kUNptx6kTsgWIX31fKmb3K | No se ejecutó el preview | Conservar como referencia del paquete |
| Enlace Figma (usuario, 10-nov-2026) | https://www.figma.com/make/TEqm870q2wj8bNM8bEzMLh | Preview **visto** (Inicio): tabs AESE / Power BI / SCORM; nav expediente–administración; datos sintéticos; aviso «sin integraciones». Overlay Figma pidió recargar/login; no se recorrieron el resto de páginas dentro del iframe. | Misma familia que `referencias/prototipo`. **No** es backend ni aceptación. ID de Make distinto al del paquete. |

**Inconsistencia documental del libro:** la hoja Inicio dice *«Sprints: 30 iteraciones»*; la hoja Sprints contiene **28 filas fechadas** (2026-10-30 → 2027-11-25) más ventana administrativa 26–30/11/2027. Se reporta; no se reconstruye el calendario de 30 sprints.

## 2. Separación maqueta / producto

Hay **dos frentes de código**, no equivalentes.

| Aspecto | `referencias/prototipo` (maqueta) | `src/` OtsEval (repositorio de desarrollo) |
| --- | --- | --- |
| Naturaleza | Frontend React 19 + Vite 7 + Tailwind 4; estado en memoria | ASP.NET Core 8 / C# / Razor / EF Core / Identity |
| Persistencia | Se pierde al recargar | SQLite en desarrollo (`Database:Provider` por defecto Sqlite); SQL Server referenciado en csproj y `Program.cs` |
| AuthN/Z | UI de roles, sin servidor | Identity cookie; roles Administrador, Instructor, Estudiante, AuditorJefatura; políticas AdminOnly / Instructors / Audit; fallback autenticado |
| SCORM / Power BI / AD | Pantallas sintéticas | Paquetes OpenIdConnect/Graph **sin flujo institucional verificado**; Power BI no conectado; sin runtime SCORM |
| Datos | Ficticios | Semilla demo (`instructor@ice.go.cr` y equivalentes sintéticos). **No son personas reales.** |
| Uso permitido | Navegación, marca ICE, interacciones de referencia | Base tecnológica a conservar; no reescribir a React |

La metodología DOCSE menciona OtsEval / ASP.NET Core / C# / SQL Server / Identity. **Ese código existe** en este repositorio. La mención no prueba implementación completa ni aceptación.

## 3. Arquitectura verificable del código OtsEval

Proyectos:

- `src/OtsEval.Domain` — entidades F1 (expediente), F2 (LMS), F3 (sesión OTS), catálogo, auditoría.
- `src/OtsEval.Infrastructure` — `AppDbContext`, Identity, SQLite + SqlServer, `SeedData`.
- `src/OtsEval.Web` — MVC Razor, API `/api/v1`, Swagger.

Migraciones EF: `src/OtsEval.Infrastructure/Data/Migrations/` (`InitialCreate`). `SeedData` llama `SchemaUpgrade.ApplyAsync` (Migrate; si el SQLite vino de EnsureCreated, sella el historial **sin borrar**). El wipe `EnsureDeleted` se eliminó el 10-nov-2026.

Pruebas: `tests/OtsEval.Tests` (xUnit + `WebApplicationFactory`). Ejecutado 10-nov-2026: **6/6 correctas**. No es aceptación ICE.

## 4. Estado por dominio (implementado / parcial / simulado / ausente / no verificable)

Leyenda: **I** implementado en prototipo local · **P** parcial · **S** simulado o UI sin backend institucional · **A** ausente · **NV** no verificable en esta inspección.

### A. Expediente (E2 F1)

| Capacidad | Estado | Evidencia |
| --- | --- | --- |
| Datos de operador / perfil | P | `OperatorsController`, `OperatorProfile` |
| Competencias y asignación a puesto | P | `Competency`, `JobCompetencyAssignment` |
| Brechas | P | `CompetencyGap`; no hay estándar versionado DNC 1–5 vs observado 0–5 como DET-DNC |
| Formación / certificados | P | `TrainingRecord`; completar LMS escribe registro; **completar curso no debe cerrar brecha** (regla de dominio: aún no forzada de punta a punta) |
| Horas OTS | P | `OtsSimulationRecord` / sesiones |
| Eventos / errores / incumplimientos / visitas / experiencia | P | entidades `Operational*` , `TechnicalVisit`, `PositionExperience` |
| Evidencias con historial | P | `EvidenceItem`; retención/cifrado/RPO no verificados |
| Certificación con revisión humana | P/A | `CertificationRecord` existe; no hay flujo de no-emisión por sola asistencia demostrado con pruebas |

### B. Competencias y DNC

Catálogo y asignación: **P**. Evaluaciones históricas DNC con autor/fecha/evidencia y criticidad: **P/A** (mezcla con rúbrica OTS). Cálculo de brechas reproducible y propuesta de capacitación: **P**.

### C. Programa anual

Solicitud → plan → asistencia → reentrenamiento: **A/P**. No hay ciclo anual institucional ni metas de horas por operador como DET-PAN.

### D. Formación (LMS F2)

Catálogo, módulos, lecciones, inscripción, quiz, progreso: **P** (`CoursesController`, entidades `VirtualCourse*`). Categorías jerárquicas, banco de contenido, PDF certificado, video, SCORM runtime: **A**.

### E. Evaluación OTS (F3)

Sesiones, participantes, evaluadores, observaciones, rúbrica, factores humanos, evidencias: **P**. Colaboración sin sobrescritura silenciosa: **NV**. Control del simulador / API: **A** (correcto: no se asume).

### F. Certificación

Entidad presente; ruta de requisitos trazable + decisión humana: **P/A**.

### G. Evaluaciones en línea (motor completo)

Quiz de lección: **P**. Banco, cuestionarios, intentos, tiempos, corrección auto/manual, rúbricas académicas 0–100: **A**. Proctoring IA: no está y **no se agrega**.

### H. SCORM

**A** en OtsEval. Vista conceptual en maqueta (**S**). Versión, paquetes de prueba, seguimiento, reanudación: **PREP-12** pendiente.

### I. Power BI

**S** en maqueta; ingestión `AnalyticsIngestionEvent` **P**; embedding/licencias/RLS: **A**. PREP-13 pendiente.

### J. Mensajería

**A** en producto. **S** en maqueta. No asumir correo/SMS.

### K. Agenda

Fechas de sesión **P**. Avisos automáticos: **diferidos**; no están en alcance comprometido.

### L. Administración / plugins / marca

UI ICE en Razor **P**. `/Admin/Users` (E2 E.1 / ADM-USR-01): directorio, perfil local, roles, suspensión **P**. Cohortes e importación **A**. Plugins controlados: **A**. Marketplace / tematización libre: no adoptar.

### Identidad, ops, calidad

| Tema | Estado |
| --- | --- |
| AD ICE / M365 end-to-end | A (paquetes presentes ≠ integración) |
| MFA administrativo Identity | P (esbozo; no MFA institucional) |
| IIS / SQL Server productivo | A en este entorno |
| Disponibilidad 99,5 % | NV (una demo local no lo demuestra) |
| Pruebas automatizadas | P (F1 + AdminUsers E.1; sin cobertura E1/E3/NFR) |
| Secretos en repo | No se encontraron `.env` de producción; seed usa credenciales **demo sintéticas** — no usar en ICE |

## 5. Qué no debe hacerse a partir de este estado

- No convertir la maqueta React en arquitectura definitiva.
- No adoptar Moodle ni garantizar `.mbz` porque el prototipo tenga respaldo JSON.
- No marcar S01–S04 como aceptados por existir pantallas.
- No desplazar el inicio provisional 30/10/2026 al día de hoy.
- No inventar horas, tarifas, velocidad ni presupuesto.

## 6. Conclusión de estado

Existe **base productiva en desarrollo** (OtsEval .NET 8), no un repositorio vacío. El alcance contractual E1/E2/E3 y las 115 historias previas **no están cubiertas**. Las 19 ADM son propuestas. El primer trabajo de software no es reescribir: es **gobernar S01**, **congelar persistencia (migraciones, sin wipe)** y **cerrar el expediente F1 de extremo a extremo** con pruebas y autorización, sin declarar integración institucional.
