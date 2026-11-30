# Backlog — AESE Operación SE

Fuente: Backlog.csv (134 IDs). SP y sprints son planificación, no compromiso. ADM: incremento neto pendiente; no duplicar padres.

## Resumen

| Prefijo | Cantidad | Tratamiento |
| --- | --- | --- |
| GOV/AN/STR/ARQ/UX/APP/CUR/QA/OPS/DOC | 72 línea base fuente (aprox. según tipo) | Conservar; mapear a cartel |
| DET-* | 16 | Subhistoria; no sumar SP padre |
| AMP-* | 19 | ROM adicional; formalizar PREP-04 |
| ADM-* | 19 | Propuesta 08-nov-2026; 57 tareas en Tareas de ejecución; sin SP neto |
| BL-* | 8 | Contenedores |

Estimación: SP inicial presente en 80 filas (referencia 357 SP citada en Inicio.csv). ROM extra AMP 117–190. ADM y DET sin SP neto. No convertir a dinero.

## Historias


### GOV-01 — Definir responsables y toma de decisiones

- **Sprint sugerido / vigente:** 1 / 1
- **Épica:** Gobierno
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Liderazgo VOLTO + DOCSE
- **SP inicial / ROM extra:** 3 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** Inicio del proyecto
- **Historia:** Como equipo, necesitamos identificar responsables de producto, referentes técnicos y aprobadores para resolver decisiones y aceptación.
- **Criterios (DoD del libro):** RACI acordado; aprobadores y suplentes designados; tiempos de respuesta y escalamiento documentados.

### AN-01 — Mapear usuarios y procesos actuales

- **Sprint sugerido / vigente:** 1 / 1
- **Épica:** Análisis / E2
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** PO DOCSE + analista
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** Acceso a usuarios y documentos ICE
- **Historia:** Como analista, quiero entender roles y procesos de entrenamiento/evaluación actuales para no diseñar sobre supuestos.
- **Criterios (DoD del libro):** Perfiles/roles y procesos as-is documentados; usuarios clave revisan y registran observaciones.

### AN-02 — Inventariar insumos y restricciones

- **Sprint sugerido / vigente:** 1 / 1
- **Épica:** Análisis / E2
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Analista + seguridad ICE
- **SP inicial / ROM extra:** 3 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** Acceso a insumos ICE
- **Historia:** Como responsable de solución, quiero inventariar fuentes, políticas, datos y restricciones para fijar el alcance real.
- **Criterios (DoD del libro):** Inventario con dueño, formato, sensibilidad, disponibilidad y decisión pendiente; brechas clasificadas.

### AN-03 — Aprobar requerimientos y trazabilidad

- **Sprint sugerido / vigente:** 2 / 2
- **Épica:** Análisis / E2
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** PO DOCSE + analista
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** AN-01, AN-02, cartel completo
- **Historia:** Como PO, quiero requisitos funcionales/no funcionales enlazados a evidencia para poder controlar cobertura y aceptación.
- **Criterios (DoD del libro):** Requisitos identificados y priorizados; cada uno tiene fuente, criterio de aceptación y responsable; matriz revisada por DOCSE.

### AN-04 — Definir criterios de aceptación contractual

- **Sprint sugerido / vigente:** 2 / 2
- **Épica:** Análisis / E2
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** DOCSE + administración contractual
- **SP inicial / ROM extra:** 3 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** Contrato/cartel completos
- **Historia:** Como ICE, quiero criterios verificables por entregable para aceptar resultados con evidencia objetiva.
- **Criterios (DoD del libro):** Criterios y artefactos de aceptación por fase validados; observaciones y autoridad de firma documentadas.

### AN-05 — Acordar catálogo inicial de indicadores

- **Sprint sugerido / vigente:** 2 / 2
- **Épica:** Análisis / E2
- **Alcance / prioridad:** Línea base propuesta / P1
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** DOCSE + líder técnico
- **SP inicial / ROM extra:** 3 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** AN-01, estrategia de entrenamiento
- **Historia:** Como responsable de entrenamiento, quiero definir métricas para seguir formación, brechas y evaluación.
- **Criterios (DoD del libro):** Definición de indicador, fórmula, origen, frecuencia, filtro, dueño y umbral acordados; vacíos registrados.

### STR-01 — Definir perfiles ocupacionales

- **Sprint sugerido / vigente:** 3 / 3
- **Épica:** E1 Estrategia
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Experto técnico + DOCSE
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** AN-01, requisitos del cartel
- **Historia:** Como responsable DOCSE, quiero perfiles de operador, supervisor e instructor con responsabilidades y competencias esperadas.
- **Criterios (DoD del libro):** Tres perfiles versionados; responsabilidades críticas y competencias asociadas; validación del experto operativo.

### STR-02 — Diseñar modelo de competencias

- **Sprint sugerido / vigente:** 3 / 3
- **Épica:** E1 Estrategia
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Experto técnico + pedagogía
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** STR-01
- **Historia:** Como instructor, quiero competencias técnicas, operativas y conductuales con niveles para evaluar desempeño observable.
- **Criterios (DoD del libro):** Competencias y niveles definidos; descriptores observables y evidencias objetivas asociados; glosario aprobado.

### ARQ-01 — Acordar arquitectura y despliegue objetivo

- **Sprint sugerido / vigente:** 3 / 3
- **Épica:** Arquitectura / E2
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Líder informática + TI ICE
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** AN-02, restricciones ICE
- **Historia:** Como responsable TI, quiero una arquitectura lógica/física compatible con el entorno ICE para reducir riesgo de despliegue.
- **Criterios (DoD del libro):** Diagramas, entornos, componentes, dependencias, responsabilidades de operación y decisiones tecnológicas aprobadas por TI.

### STR-03 — Diseñar certificación y recertificación

- **Sprint sugerido / vigente:** 4 / 4
- **Épica:** E1 Estrategia
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Experto técnico + DOCSE
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** STR-01, STR-02, reglas ICE
- **Historia:** Como responsable de certificación, quiero definir alcance, roles, niveles, vigencia y recertificación.
- **Criterios (DoD del libro):** Modelo documenta alcance, elegibilidad, evaluación, vigencia, recertificación, suspensión/revocatoria y apelación o excepción si aplica; revisión ICE.

### ARQ-02 — Diseñar datos, APIs e integraciones

- **Sprint sugerido / vigente:** 4 / 4
- **Épica:** Arquitectura / E2
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Líder informática
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** ARQ-01, requisitos aprobados
- **Historia:** Como líder técnico, quiero modelos de datos e interfaces para habilitar módulos e integraciones previsibles.
- **Criterios (DoD del libro):** Modelo SQL Server conceptual/lógico; contratos API iniciales; decisiones M365/AD y manejo de errores registradas.

### UX-01 — Validar prototipo navegable

- **Sprint sugerido / vigente:** 4 / 4
- **Épica:** UX / E2
- **Alcance / prioridad:** Línea base propuesta / P1
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Diseño + DOCSE
- **SP inicial / ROM extra:** 3 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** AN-01, perfiles de usuario
- **Historia:** Como usuario operativo, quiero recorrer prototipos de tareas clave para corregir usabilidad antes de construir módulos.
- **Criterios (DoD del libro):** Flujos de perfiles, brechas, capacitación/evaluación y reportes prototipados; sesión de validación y decisiones priorizadas.

### STR-04 — Diseñar evaluación y evidencias

- **Sprint sugerido / vigente:** 5 / 5
- **Épica:** E1 Estrategia
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Experto técnico + DOCSE
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** STR-02, STR-03
- **Historia:** Como evaluador, quiero instrumentos teóricos, prácticos, OTS y observación directa con evidencias trazables.
- **Criterios (DoD del libro):** Tipos, escalas, reglas de resultado, evaluador, evidencia y proceso de revisión documentados; escenario integral incluido.

### APP-01 — Configurar base de aplicación y entornos

- **Sprint sugerido / vigente:** 5 / 5
- **Épica:** Plataforma / E2
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Líder informática + desarrollo
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** ARQ-01
- **Historia:** Como equipo de desarrollo, quiero repositorio, CI y entornos acordados para desplegar incrementos reproducibles.
- **Criterios (DoD del libro):** Código versionado; entornos dev/test separados; pipeline y rollback documentados; variables sensibles fuera del código.

### APP-02 — Implementar autenticación y roles iniciales

- **Sprint sugerido / vigente:** 6 / 6
- **Épica:** Seguridad / E2
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Desarrollo + seguridad ICE
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** APP-01, decisión AD/MFA
- **Historia:** Como usuario autorizado, quiero autenticarme y acceder según mi rol para proteger funciones y datos.
- **Criterios (DoD del libro):** Flujos de ingreso/cierre; autorización por rol en servidor; pruebas de acceso permitido/denegado; auditoría de inicio de sesión.

### CUR-01 — Diseñar estructura del curso de instructores

- **Sprint sugerido / vigente:** 6 / 6
- **Épica:** E3 Capacitación
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Pedagogía + experto técnico
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** Requisitos completos del cartel
- **Historia:** Como instructor OTS, quiero un curso organizado por objetivos/competencias para desarrollar habilidad de entrenamiento.
- **Criterios (DoD del libro):** Malla vincula objetivos, temas, actividades, duración, evaluación y materiales; alinea temas de andragogía, competencia y simulación del PDF.

### STR-05 — Definir proceso de entrenamiento

- **Sprint sugerido / vigente:** 7 / 7
- **Épica:** E1 Estrategia
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Pedagogía + DOCSE
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** STR-02, AN-01
- **Historia:** Como responsable de entrenamiento, quiero procesos para solicitudes, formación inicial, sistémica, emergente y simulador.
- **Criterios (DoD del libro):** Flujos, entradas, responsables, salidas, registros y controles documentados para cada modalidad; revisión DOCSE.

### APP-03 — Administrar perfiles especializados

- **Sprint sugerido / vigente:** 7 / 7
- **Épica:** Perfiles / E2
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Desarrollo
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** APP-02, STR-01
- **Historia:** Como administrador, quiero crear y mantener perfiles ocupacionales para reflejar estructura aprobada.
- **Criterios (DoD del libro):** Crear/editar/activar/desactivar perfil con permisos; historial de cambios; validaciones y pruebas aprobadas.

### STR-06 — Definir plan de implementación del modelo

- **Sprint sugerido / vigente:** 8 / 8
- **Épica:** E1 Estrategia
- **Alcance / prioridad:** Línea base propuesta / P1
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Experto técnico + DOCSE
- **SP inicial / ROM extra:** 3 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** STR-03, STR-04, STR-05
- **Historia:** Como dirección DOCSE, quiero una hoja de ruta para poner en operación certificación y entrenamiento.
- **Criterios (DoD del libro):** Fases, responsables, comunicaciones, recursos, riesgos, dependencias e indicadores propuestos; aprobación y cambios registrados.

### APP-04 — Administrar catálogo de competencias

- **Sprint sugerido / vigente:** 8 / 8
- **Épica:** Competencias / E2
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Desarrollo
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** APP-03, STR-02
- **Historia:** Como administrador de entrenamiento, quiero mantener competencias, niveles y criterios observables del catálogo validado.
- **Criterios (DoD del libro):** Alta/edición/versionado; relaciones con perfil; restricciones ante cambios con evaluaciones existentes; pruebas funcionales.

### APP-05 — Asignar competencias a personas

- **Sprint sugerido / vigente:** 9 / 9
- **Épica:** Competencias / E2
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Desarrollo + DOCSE
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** APP-04, gestión de usuarios
- **Historia:** Como supervisor, quiero asociar perfil y competencias requeridas a cada persona para conocer expectativas individuales.
- **Criterios (DoD del libro):** Asignación con vigencia; validación de perfil; historial preservado al cambiar asignación; permisos aplicados.

### APP-06 — Registrar evaluaciones y resultados

- **Sprint sugerido / vigente:** 9 / 9
- **Épica:** Brechas / E2
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Desarrollo + expertos
- **SP inicial / ROM extra:** 8 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** APP-04, STR-04
- **Historia:** Como evaluador, quiero registrar evaluación de competencias con escala y evidencia para sustentar resultados.
- **Criterios (DoD del libro):** Instrumento, evaluador, fecha, resultados por competencia y evidencia; reglas de obligatorios; trazabilidad a persona/perfil.

### CUR-02 — Desarrollar módulos pedagógicos del curso

- **Sprint sugerido / vigente:** 10 / 10
- **Épica:** E3 Capacitación
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Pedagogía
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** CUR-01, cartel completo
- **Historia:** Como participante, quiero aprender fundamentos de aprendizaje adulto y formación por competencias aplicados al operador.
- **Criterios (DoD del libro):** Materiales con objetivos y actividades sobre andragogía, aprendizaje vivencial, carga cognitiva, entrenamiento deliberado y competencia.

### APP-07 — Calcular y visualizar brechas

- **Sprint sugerido / vigente:** 10 / 10
- **Épica:** Brechas / E2
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Desarrollo
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** APP-05, APP-06, reglas DOCSE
- **Historia:** Como supervisor, quiero comparar nivel actual contra requerido para priorizar desarrollo.
- **Criterios (DoD del libro):** Brecha calculada según regla aprobada; filtro por persona/perfil/competencia; fuente y fecha visibles; pruebas límite.

### APP-08 — Gestionar solicitudes de entrenamiento

- **Sprint sugerido / vigente:** 11 / 11
- **Épica:** Capacitación / E2
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Desarrollo + DOCSE
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** APP-02, STR-05
- **Historia:** Como instructor, quiero registrar y priorizar solicitudes para convertir necesidades en acciones de formación.
- **Criterios (DoD del libro):** Solicitud captura motivo, modalidad, competencia objetivo, prioridad, estado, solicitante y aprobación; ciclo de vida trazable.

### CUR-03 — Diseñar sesiones y objetivos observables

- **Sprint sugerido / vigente:** 11 / 11
- **Épica:** E3 Capacitación
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Pedagogía + experto
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** CUR-01, CUR-02
- **Historia:** Como instructor, quiero diseñar sesiones con objetivos medibles y técnicas instruccionales aplicables.
- **Criterios (DoD del libro):** Plantilla liga objetivo observable, secuencia, técnica, tiempo, recursos y evaluación; revisión por especialista pedagógico.

### APP-09 — Planificar rutas de capacitación

- **Sprint sugerido / vigente:** 11 / 11
- **Épica:** Capacitación / E2
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Desarrollo
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** APP-07, APP-08
- **Historia:** Como coordinador, quiero crear planes de entrenamiento a partir de brechas y solicitudes aprobadas.
- **Criterios (DoD del libro):** Plan asigna participante, competencias, modalidad, fechas objetivo, responsable y estado; seguimiento de cumplimiento.

### APP-10 — Administrar cursos virtuales

- **Sprint sugerido / vigente:** 10 / 10
- **Épica:** Cursos / E2
- **Alcance / prioridad:** Línea base propuesta / P1
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Desarrollo + DOCSE
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** APP-02, política de contenido
- **Historia:** Como administrador, quiero catalogar cursos y registrar participación/resultados para dar seguimiento al aprendizaje.
- **Criterios (DoD del libro):** Curso con metadatos, versión, contenido/enlace, población, estado y resultado; integración LMS no supuesta, definir alcance.

### APP-11 — Gestionar documentos y versiones

- **Sprint sugerido / vigente:** 12 / 12
- **Épica:** Documentos / E2
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Desarrollo + gestión documental ICE
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** APP-02, política documental
- **Historia:** Como administrador, quiero controlar documentos vigentes y versiones para usar procedimientos aprobados.
- **Criterios (DoD del libro):** Cargar/metadatos/versión/estado; permisos; historial; consulta de versión vigente y registro de cambios.

### CUR-04 — Crear casos y listas de cotejo

- **Sprint sugerido / vigente:** 12 / 12
- **Épica:** E3 Capacitación
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Experto técnico + pedagogía
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** CUR-03, escenarios autorizados
- **Historia:** Como instructor OTS, quiero casos de práctica y checklists para observar conductas y competencias.
- **Criterios (DoD del libro):** Casos alineados al objetivo y competencia; checklist con evidencias observables, escalas y pauta de debriefing; validación experta.

### APP-12 — Administrar sesiones OTS

- **Sprint sugerido / vigente:** 14 / 14
- **Épica:** Simulador OTS / E2
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Desarrollo + DOCSE
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** APP-02, definición de simulador/OTS
- **Historia:** Como instructor, quiero registrar una sesión OTS con escenario, participantes, objetivos y fecha.
- **Criterios (DoD del libro):** Crear sesión; participantes y roles; escenario/versión; agenda y estado; protección de cambios una vez cerrada.

### APP-13 — Registrar eventos relevantes

- **Sprint sugerido / vigente:** 14 / 14
- **Épica:** Eventos / E2
- **Alcance / prioridad:** Línea base propuesta / P1
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Desarrollo + expertos
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** APP-12, catálogo validado
- **Historia:** Como operador/evaluador, quiero registrar eventos relevantes de la sesión para revisar desempeño contextualizado.
- **Criterios (DoD del libro):** Evento ligado a sesión y tiempo; tipo, descripción, severidad/etiqueta configurada; permisos y bitácora.

### APP-14 — Registrar errores operativos para aprendizaje

- **Sprint sugerido / vigente:** 15 / 15
- **Épica:** Error operativo / E2
- **Alcance / prioridad:** Línea base propuesta / P1
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Desarrollo + DOCSE
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** APP-12, gobernanza de datos
- **Historia:** Como instructor, quiero registrar errores y factores asociados en un entorno de aprendizaje no punitivo.
- **Criterios (DoD del libro):** Registro estructurado vinculado a sesión/evento/evidencia; taxonomía acordada; acceso restringido y uso revisado por DOCSE.

### CUR-05 — Incorporar factores humanos y CRM

- **Sprint sugerido / vigente:** 15 / 15
- **Épica:** E3 Capacitación
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Experto técnico + pedagogía
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** CUR-03, CUR-04
- **Historia:** Como participante, quiero practicar comunicación, coordinación y gestión de carga en sesiones OTS.
- **Criterios (DoD del libro):** Actividad práctica incluye factores humanos/CRM; conductas observables y debriefing; validación técnica-pedagógica.

### APP-15 — Evaluar desempeño en simulación

- **Sprint sugerido / vigente:** 16 / 16
- **Épica:** Evaluación OTS / E2
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Desarrollo + experto técnico
- **SP inicial / ROM extra:** 8 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** APP-12, APP-06, CUR-04
- **Historia:** Como evaluador, quiero puntuar competencias durante OTS mediante indicadores observables para sustentar progreso.
- **Criterios (DoD del libro):** Evaluación selecciona escala/checklist; resultados y evidencias se vinculan a competencia/participante; guardado y cierre auditables.

### APP-16 — Adjuntar evidencias con control de acceso

- **Sprint sugerido / vigente:** 16 / 16
- **Épica:** Evidencias / E2
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Desarrollo + seguridad ICE
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** APP-06, decisiones de almacenamiento
- **Historia:** Como evaluador, quiero asociar evidencia a una evaluación para justificar hallazgos.
- **Criterios (DoD del libro):** Tipos permitidos, metadatos, vinculación y permisos acordados; descarga/control; evento de acceso y retención definidos con ICE.

### CUR-06 — Preparar evaluación y debriefing de instructores

- **Sprint sugerido / vigente:** 17 / 17
- **Épica:** E3 Capacitación
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Pedagogía + experto
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** CUR-04, CUR-05
- **Historia:** Como facilitador, quiero evaluar la práctica y dar retroalimentación estructurada para que el participante mejore.
- **Criterios (DoD del libro):** Rúbrica, checklist de observación, guía de debriefing, plan de mejora y evidencia de aprendizaje; revisión experta.

### APP-17 — Habilitar evaluación colaborativa

- **Sprint sugerido / vigente:** 17 / 17
- **Épica:** Evaluación colaborativa / E2
- **Alcance / prioridad:** Línea base propuesta / P1
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Desarrollo + DOCSE
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** APP-15, reglas DOCSE
- **Historia:** Como equipo evaluador, quiero consolidar observaciones de varios evaluadores con autoría y resolución de discrepancias.
- **Criterios (DoD del libro):** Observaciones identifican autor/fecha; regla de consenso/escalamiento configurada; cierre no borra aportes originales.

### CUR-07 — Ejecutar curso presencial para instructores

- **Sprint sugerido / vigente:** 18 / 18
- **Épica:** E3 Capacitación
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Experto técnico + pedagogía + DOCSE
- **SP inicial / ROM extra:** 8 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** CUR-01 a CUR-06, logística ICE, plazo contractual M9
- **Historia:** Como coordinador, quiero impartir y documentar la capacitación presencial para instructores en instalaciones DOCSE.
- **Criterios (DoD del libro):** Agenda/temas ejecutados, participantes, asistencia, evaluaciones y retroalimentación registrados; materiales y evidencia entregados; acta/aceptación ICE.

### APP-18 — Registrar factores humanos de sesión

- **Sprint sugerido / vigente:** 18 / 18
- **Épica:** Factores humanos / E2
- **Alcance / prioridad:** Línea base propuesta / P1
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Desarrollo + DOCSE
- **SP inicial / ROM extra:** 3 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** APP-12, CUR-05, política ICE
- **Historia:** Como instructor, quiero estructurar observaciones de factores humanos para incorporarlas al análisis de desempeño.
- **Criterios (DoD del libro):** Campos y taxonomía aprobados; asociación con sesión/evaluación; controles de privacidad y uso acordados.

### APP-19 — Implementar bitácora de auditoría

- **Sprint sugerido / vigente:** 19 / 19
- **Épica:** Trazabilidad / E2
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Desarrollo + seguridad
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** APP-01, APP-02
- **Historia:** Como auditor autorizado, quiero consultar acciones críticas para reconstruir quién hizo qué y cuándo.
- **Criterios (DoD del libro):** Eventos de creación, edición, acceso crítico y cambios de estado con actor/fecha/objeto; registros protegidos y consultables por permiso.

### APP-20 — Construir reportes operativos

- **Sprint sugerido / vigente:** 19 / 19
- **Épica:** Indicadores / E2
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Desarrollo + DOCSE
- **SP inicial / ROM extra:** 8 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** APP-05 a 10, AN-05
- **Historia:** Como coordinador, quiero reportes de horas, brechas, planes, evaluaciones y evolución para gestionar entrenamiento.
- **Criterios (DoD del libro):** Cada reporte concuerda con definiciones de AN-05; filtros/exportación permitidos; pruebas con datos muestra aprobadas.

### APP-21 — Crear dashboards de seguimiento

- **Sprint sugerido / vigente:** 20 / 20
- **Épica:** Indicadores / E2
- **Alcance / prioridad:** Línea base propuesta / P1
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Desarrollo + DOCSE
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** APP-20, AN-05
- **Historia:** Como líder de entrenamiento, quiero visualizar indicadores para detectar retrasos y competencias con brecha.
- **Criterios (DoD del libro):** Tarjetas/gráficos calculados desde fuentes identificadas; filtros por rol; fecha de actualización y criterios visibles.

### APP-22 — Integrar Active Directory/identidad ICE

- **Sprint sugerido / vigente:** 20 / 20
- **Épica:** Integraciones / E2
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Líder informática + TI ICE
- **SP inicial / ROM extra:** 8 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** APP-02, acceso técnico y decisión de TI ICE
- **Historia:** Como usuario ICE, quiero usar identidad institucional para reducir cuentas separadas.
- **Criterios (DoD del libro):** Protocolo, atributos, aprovisionamiento, baja y errores probados en ambiente de prueba ICE; contingencia definida.

### APP-23 — Implementar MFA según diseño aprobado

- **Sprint sugerido / vigente:** 21 / 21
- **Épica:** Integraciones / E2
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Desarrollo + seguridad ICE
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** APP-22, política de identidad ICE
- **Historia:** Como responsable de seguridad, quiero exigir MFA donde corresponda para mitigar acceso no autorizado.
- **Criterios (DoD del libro):** Política/roles de MFA acordados; flujos y recuperación probados; evidencia de pruebas y excepciones aprobadas.

### APP-24 — Integrar Microsoft 365 según caso validado

- **Sprint sugerido / vigente:** 21 / 21
- **Épica:** Integraciones / E2
- **Alcance / prioridad:** Línea base propuesta / P1
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Líder informática + TI ICE
- **SP inicial / ROM extra:** 8 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** Acceso/tenant/licencias, ARQ-02
- **Historia:** Como usuario, quiero usar la integración aprobada de Microsoft 365 para el flujo identificado.
- **Criterios (DoD del libro):** Caso de uso e interfaces aprobados; permisos mínimos; manejo de fallos; prueba end-to-end en tenant de prueba.

### QA-01 — Ejecutar pruebas funcionales integrales

- **Sprint sugerido / vigente:** 22 / 22
- **Épica:** Calidad / E2
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** QA + PO DOCSE
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** Módulos priorizados completos
- **Historia:** Como PO, quiero confirmar los flujos prioritarios de extremo a extremo antes del UAT.
- **Criterios (DoD del libro):** Casos ligados a requisitos; resultados/evidencia por build; defectos con severidad y repro; cero defectos bloqueantes para UAT.

### APP-25 — Configurar respaldos y recuperación

- **Sprint sugerido / vigente:** 23 / 23
- **Épica:** Respaldo / E2
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Desarrollo + TI ICE
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** Infraestructura ICE, requisitos continuidad
- **Historia:** Como operación TI, quiero recuperar datos y aplicación dentro de objetivos acordados.
- **Criterios (DoD del libro):** Frecuencia/retención y RPO/RTO definidos por ICE; respaldo y restauración probados; responsables y evidencias documentados.

### QA-02 — Realizar pruebas de rendimiento y seguridad

- **Sprint sugerido / vigente:** 23 / 23
- **Épica:** Calidad / E2
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** QA + seguridad/TI ICE
- **SP inicial / ROM extra:** 8 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** Entorno representativo, datos de prueba
- **Historia:** Como ICE, quiero verificar rendimiento y controles de seguridad del alcance desplegable.
- **Criterios (DoD del libro):** Escenarios y umbrales definidos por ICE; pruebas realizadas en ambiente acordado; hallazgos priorizados y plan de remediación.

### APP-26 — Cargar información suministrada por ICE

- **Sprint sugerido / vigente:** 23 / 23
- **Épica:** Datos / E2
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Desarrollo + data owner ICE
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** Datos ICE, diccionario y permisos
- **Historia:** Como administrador, quiero cargar catálogos/datos aprobados sin perder consistencia ni trazabilidad.
- **Criterios (DoD del libro):** Mapeo, limpieza, validación, conteos antes/después, errores y aprobación del dueño de datos; carga repetible o rollback.

### QA-03 — Ejecutar aceptación de usuarios

- **Sprint sugerido / vigente:** 24 / 24
- **Épica:** UAT / E2
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** PO DOCSE + QA
- **SP inicial / ROM extra:** 8 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** QA-01, QA-02, APP-26, criterios AN-04
- **Historia:** Como usuario DOCSE, quiero validar tareas reales y registrar aprobación u observaciones antes de producción.
- **Criterios (DoD del libro):** Casos UAT aprobados; participantes por rol; evidencias; defectos priorizados; acta de aprobación o rechazo con condiciones.

### OPS-01 — Preparar despliegue IIS y SQL Server

- **Sprint sugerido / vigente:** 24 / 24
- **Épica:** Despliegue / E2
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Líder informática + TI ICE
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** Arquitectura ICE, QA-02, accesos
- **Historia:** Como administrador ICE, quiero instrucciones repetibles para instalar versión aprobada en infraestructura objetivo.
- **Criterios (DoD del libro):** Runbook, prerequisitos, variables/secretos, migraciones, rollback y validación; ensayo en ambiente equivalente.

### STR-07 — Definir indicadores de entrenamiento y competencia

- **Sprint sugerido / vigente:** 24 / 24
- **Épica:** E1 Estrategia
- **Alcance / prioridad:** Línea base propuesta / P1
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Experto técnico + DOCSE
- **SP inicial / ROM extra:** 3 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** AN-05, STR-02, reportes
- **Historia:** Como dirección, quiero medir horas, brechas, cumplimiento, resultados y evolución con reglas comunes.
- **Criterios (DoD del libro):** Indicadores, fuentes, fórmulas y periodicidad documentados; propuesta de metas validada; brechas de datos identificadas.

### QA-04 — Corregir hallazgos y ejecutar regresión

- **Sprint sugerido / vigente:** 25 / 25
- **Épica:** Estabilización / E2
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Desarrollo + QA
- **SP inicial / ROM extra:** 8 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** QA-03
- **Historia:** Como usuario, quiero que los defectos de aceptación estén resueltos sin romper flujos aprobados.
- **Criterios (DoD del libro):** Defectos bloqueantes/caros cerrados o con excepción firmada; regresión ejecutada; release candidate identificado.

### DOC-01 — Entregar manuales y documentación técnica

- **Sprint sugerido / vigente:** 26 / S26; antes S25
- **Épica:** Documentación / E2
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Líder informática + QA
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** Versión candidata estable
- **Historia:** Como administrador y usuario, quiero guías vigentes para operar y mantener el aplicativo.
- **Criterios (DoD del libro):** Manuales por rol, arquitectura, modelo datos, APIs, operación/mantenimiento y versión; revisión de ICE.

### OPS-02 — Desplegar y validar en producción

- **Sprint sugerido / vigente:** 27 / S27; antes S25
- **Épica:** Despliegue / E2
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** TI ICE + equipo desarrollo
- **SP inicial / ROM extra:** 8 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** OPS-01, QA-03/04, aprobación ICE
- **Historia:** Como ICE, quiero habilitar la versión aceptada con control de cambio y verificación posterior.
- **Criterios (DoD del libro):** Cambio autorizado; backup previo; checklist de smoke tests; rollback probado/documentado; responsables de guardia.

### STR-08 — Entregar paquete documental versionado

- **Sprint sugerido / vigente:** 28 / S28; antes S29
- **Épica:** E1 Estrategia
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Experto técnico + DOCSE
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** STR-01 a STR-07, cartel completo
- **Historia:** Como DOCSE, quiero recibir los modelos de perfil, certificación, competencias, evaluación y entrenamiento listos para gobernar.
- **Criterios (DoD del libro):** Documentos aprobados/versionados; matriz de trazabilidad; dueños y vigencia asignados; acta de entrega.

### DOC-02 — Transferir código fuente y conocimiento

- **Sprint sugerido / vigente:** 27 / S27; antes S29
- **Épica:** Transferencia / E2
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Líder informática + equipo ICE
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** DOC-01, OPS-02
- **Historia:** Como equipo ICE, quiero recibir código, instrucciones de construcción, operación y sesiones de transferencia para continuidad.
- **Criterios (DoD del libro):** Código fuente/versión y dependencias entregados; proceso de build/deploy documentado; sesiones y asistentes registrados; recepción ICE.

### OPS-03 — Verificar monitoreo y soporte inicial

- **Sprint sugerido / vigente:** 27 / S27; antes S30
- **Épica:** Operación / E2
- **Alcance / prioridad:** Línea base propuesta / P1
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** TI ICE + desarrollo
- **SP inicial / ROM extra:** 3 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** OPS-02, políticas ICE
- **Historia:** Como operador TI, quiero identificar fallas y escalar incidentes durante estabilización.
- **Criterios (DoD del libro):** Monitoreo/logs, alertas, niveles de severidad, ruta de escalamiento y periodo de estabilización acordados; simulación de incidente.

### GOV-02 — Establecer ritmo Scrum y tablero

- **Sprint sugerido / vigente:** 1 / 1
- **Épica:** Gobierno
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Scrum Master/PM propuesto
- **SP inicial / ROM extra:** 2 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** GOV-01
- **Historia:** Como equipo, quiero una cadencia de planificación/revisión/retro para entregar incrementos y desbloquear dependencias.
- **Criterios (DoD del libro):** Calendario de eventos, tablero, política de priorización, registro de decisiones y canal de impedimentos acordados.

### GOV-03 — Cerrar aceptación, pendientes y cambios

- **Sprint sugerido / vigente:** 28 / S28; antes S30
- **Épica:** Cierre
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** PO DOCSE + dirección
- **SP inicial / ROM extra:** 3 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** OPS-02, STR-08, DOC-02, contrato y presupuesto confirmados
- **Historia:** Como patrocinador, quiero distinguir aceptación entregada de backlog futuro para cerrar el periodo de trabajo con control.
- **Criterios (DoD del libro):** Acta de cierre por entregable; pendientes clasificados como defecto/cambio/futuro; responsables y mecanismo de seguimiento definidos.

### APP-27 — Administrar usuarios y permisos

- **Sprint sugerido / vigente:** 6 / 6
- **Épica:** Seguridad / E2
- **Alcance / prioridad:** Línea base propuesta / P0
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Desarrollo + TI ICE
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** APP-01, decisión de identidad
- **Historia:** Como administrador, quiero habilitar o retirar acceso por rol para que solo usuarios autorizados usen módulos.
- **Criterios (DoD del libro):** Alta/baja/estado y asignación de rol controladas; mínimo privilegio; cambios auditados; revisión con identidad institucional.

### APP-28 — Versionar catálogos y evaluaciones

- **Sprint sugerido / vigente:** 13 / 13
- **Épica:** Versionado / E2
- **Alcance / prioridad:** Línea base propuesta / P1
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Desarrollo + DOCSE
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** APP-04, STR-04
- **Historia:** Como responsable de entrenamiento, quiero conservar la versión aplicada para interpretar resultados históricos correctamente.
- **Criterios (DoD del libro):** Catálogos/instrumentos publicados con versión efectiva; actualización no reescribe evaluaciones previas; comparación disponible.

### APP-29 — Publicar APIs internas documentadas

- **Sprint sugerido / vigente:** 8 / 8
- **Épica:** APIs / E2
- **Alcance / prioridad:** Línea base propuesta / P1
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Líder informática
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** ARQ-02, APP-02
- **Historia:** Como integrador autorizado, quiero contratos API versionados para consumir funciones aprobadas de forma segura.
- **Criterios (DoD del libro):** Especificación OpenAPI/contrato, autenticación, autorización, validación, límites y errores; pruebas de contrato.

### APP-30 — Aplicar autorización por objeto/dato

- **Sprint sugerido / vigente:** 12 / 12
- **Épica:** Seguridad / E2
- **Alcance / prioridad:** Línea base propuesta / P1
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Desarrollo + seguridad ICE
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** APP-02, APP-16, política ICE
- **Historia:** Como responsable de datos, quiero limitar visualización de expedientes/evidencias por función y necesidad.
- **Criterios (DoD del libro):** Matriz de acceso aprobada; pruebas negativas por rol; logs de acceso; excepciones autorizadas.

### APP-31 — Relacionar escenario OTS con objetivos

- **Sprint sugerido / vigente:** 13 / 13
- **Épica:** Evaluación OTS / E2
- **Alcance / prioridad:** Línea base propuesta / P1
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Experto técnico + desarrollo
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** APP-12, STR-02, CUR-04
- **Historia:** Como instructor, quiero enlazar escenario y versión con objetivos y competencias para evaluar en contexto.
- **Criterios (DoD del libro):** Escenario referencia objetivos, riesgos o eventos críticos, competencias y versión; catálogo aprobado por DOCSE.

### APP-32 — Exportar reportes autorizados

- **Sprint sugerido / vigente:** 20 / 20
- **Épica:** Reportes / E2
- **Alcance / prioridad:** Línea base propuesta / P2
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Desarrollo + DOCSE
- **SP inicial / ROM extra:** 3 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** APP-20, controles de acceso
- **Historia:** Como usuario autorizado, quiero exportar resultados filtrados para análisis y archivo operativo.
- **Criterios (DoD del libro):** Formatos y campos autorizados; filtros coinciden con vista; exportación auditada; límites de datos acordados.

### CUR-08 — Pilotear el curso con instructores muestra

- **Sprint sugerido / vigente:** 16 / 16
- **Épica:** E3 Capacitación
- **Alcance / prioridad:** Línea base propuesta / P1
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Pedagogía + DOCSE
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** CUR-01 a CUR-06, disponibilidad participantes
- **Historia:** Como responsable pedagógico, quiero validar materiales y tiempos antes de la entrega formal del curso.
- **Criterios (DoD del libro):** Piloto ejecutado; comentarios clasificados; cambios incorporados o rechazados con razón; materiales finalizados.

### CUR-09 — Preparar logística y evidencia de capacitación

- **Sprint sugerido / vigente:** 17 / 17
- **Épica:** E3 Capacitación
- **Alcance / prioridad:** Línea base propuesta / P1
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Coordinación DOCSE + VOLTO
- **SP inicial / ROM extra:** 3 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** CUR-07, logística DOCSE
- **Historia:** Como coordinador, quiero asegurar sede, simulador, agenda y evaluación para ejecutar la formación presencial.
- **Criterios (DoD del libro):** Checklist logístico aprobado; disponibilidad simulador/escenarios verificada; convocatorias, lista y formatos listos.

### QA-05 — Medir cobertura de requisitos

- **Sprint sugerido / vigente:** 22 / 22
- **Épica:** Calidad / E2
- **Alcance / prioridad:** Línea base propuesta / P1
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** QA + analista
- **SP inicial / ROM extra:** 3 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** AN-03, QA-01
- **Historia:** Como PO, quiero ver requisitos trazados a pruebas y evidencia para detectar huecos antes del despliegue.
- **Criterios (DoD del libro):** Matriz actualizada requisito-historia-prueba-evidencia; sin requisitos P0 huérfanos o excepción aprobada.

### QA-06 — Validar accesibilidad y compatibilidad operativa

- **Sprint sugerido / vigente:** 23 / 23
- **Épica:** Calidad / E2
- **Alcance / prioridad:** Línea base propuesta / P1
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** QA + usuarios DOCSE
- **SP inicial / ROM extra:** 3 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** Prototipo, entorno ICE
- **Historia:** Como usuario, quiero completar flujos críticos en navegadores/estaciones soportadas por ICE.
- **Criterios (DoD del libro):** Matriz de navegadores/dispositivos soportados aprobada; flujos críticos y hallazgos comprobados; ajustes priorizados.

### STR-09 — Definir ciclo de mejora del entrenamiento

- **Sprint sugerido / vigente:** 25 / 25
- **Épica:** E1 Estrategia
- **Alcance / prioridad:** Línea base propuesta / P1
- **Tipo / decisión:** Línea base fuente · Se conserva; sin reducción
- **Rol propuesto:** Experto técnico + DOCSE
- **SP inicial / ROM extra:** 3 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** STR-07, resultados piloto
- **Historia:** Como responsable de formación, quiero usar resultados y tendencias para actualizar programa y materiales.
- **Criterios (DoD del libro):** Ciclo periódico, entradas, responsables, umbrales y control de versión descritos; vinculado a indicadores.

### BL-01 — Integración directa con simulador OTS

- **Sprint sugerido / vigente:** Futuro / Futuro
- **Épica:** Extensiones
- **Alcance / prioridad:** Candidato fuera de línea base / P2
- **Tipo / decisión:** Candidato fuente · Sin cambio de alcance
- **Rol propuesto:** Por definir
- **SP inicial / ROM extra:** 8 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** Definición técnica y acceso del proveedor
- **Historia:** Como instructor, quiero importar eventos automáticamente del simulador para reducir captura manual.
- **Criterios (DoD del libro):** Solo estimar cuando ICE confirme fabricante, API, datos, licencias, ciberseguridad y entorno de pruebas.

### BL-02 — Analítica avanzada de desempeño

- **Sprint sugerido / vigente:** Futuro / Futuro
- **Épica:** Extensiones
- **Alcance / prioridad:** Candidato fuera de línea base / P2
- **Tipo / decisión:** Candidato fuente · Sin cambio de alcance
- **Rol propuesto:** Por definir
- **SP inicial / ROM extra:** 8 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** Datos históricos suficientes y evaluación de privacidad
- **Historia:** Como dirección, quiero analizar tendencias longitudinales para orientar intervenciones.
- **Criterios (DoD del libro):** Definir privacidad, tamaño de muestra, interpretabilidad y validación antes de cualquier métrica predictiva.

### BL-03 — Experiencia móvil o uso en campo

- **Sprint sugerido / vigente:** Futuro / Futuro
- **Épica:** Extensiones
- **Alcance / prioridad:** Candidato fuera de línea base / P2
- **Tipo / decisión:** Candidato fuente · Sin cambio de alcance
- **Rol propuesto:** Por definir
- **SP inicial / ROM extra:** 8 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** Política de dispositivos ICE
- **Historia:** Como evaluador, quiero capturar evidencia desde dispositivos móviles si el entorno operativo lo requiere.
- **Criterios (DoD del libro):** Validar conectividad, dispositivos gestionados, uso sin conexión y riesgo operacional antes de estimar.

### BL-04 — Integración LMS/SCORM

- **Sprint sugerido / vigente:** Futuro / Ver AMP-SCO-01 a 03
- **Épica:** Extensiones
- **Alcance / prioridad:** Candidato fuera de línea base / P2
- **Tipo / decisión:** Referencia/contenedor; no sumar como ampliación · Elegido para incluir/estimar. Implementación y ROM en tres historias hijas; 5 SP históricos no se suman a 117–190 SP.
- **Rol propuesto:** Por definir
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** LMS institucional y caso de uso validado
- **Historia:** Como administrador, quiero sincronizar cursos y resultados con plataforma de aprendizaje existente.
- **Criterios (DoD del libro):** Confirmar LMS, estándares, dirección de sincronización, catálogo y permisos.

### BL-05 — Multiidioma y localización

- **Sprint sugerido / vigente:** Futuro / Futuro
- **Épica:** Extensiones
- **Alcance / prioridad:** Candidato fuera de línea base / P2
- **Tipo / decisión:** Candidato fuente · Sin cambio de alcance
- **Rol propuesto:** Por definir
- **SP inicial / ROM extra:** 3 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** Decisión institucional
- **Historia:** Como usuario, quiero cambiar idioma si se identifica necesidad institucional.
- **Criterios (DoD del libro):** Definir idiomas, dueño de traducciones y tratamiento de contenido/documentos.

### BL-06 — Portal de autoservicio del participante

- **Sprint sugerido / vigente:** Futuro / Futuro
- **Épica:** Extensiones
- **Alcance / prioridad:** Candidato fuera de línea base / P2
- **Tipo / decisión:** Candidato fuente · Sin cambio de alcance
- **Rol propuesto:** Por definir
- **SP inicial / ROM extra:** 5 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** Reglas de certificación y seguridad
- **Historia:** Como operador, quiero consultar mis brechas, plan y evidencias autorizadas.
- **Criterios (DoD del libro):** Validar política de acceso, visibilidad de evaluación y apelación antes de diseño.

### BL-07 — Notificaciones automatizadas

- **Sprint sugerido / vigente:** Futuro / Futuro
- **Épica:** Extensiones
- **Alcance / prioridad:** Candidato fuera de línea base / P2
- **Tipo / decisión:** Candidato fuente · Automatización diferida; fechas/estados básicos se mantienen dentro del alcance base aplicable.
- **Rol propuesto:** Por definir
- **SP inicial / ROM extra:** 3 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** APP-24 y reglas de notificación
- **Historia:** Como usuario, quiero recibir avisos por vencimientos, asignaciones y cursos.
- **Criterios (DoD del libro):** Acordar canales, plantillas, frecuencia y consentimiento institucional; validar con M365.

### BL-08 — Entorno de recuperación alterno

- **Sprint sugerido / vigente:** Futuro / Futuro
- **Épica:** Extensiones
- **Alcance / prioridad:** Candidato fuera de línea base / P2
- **Tipo / decisión:** Candidato fuente · Sin cambio de alcance
- **Rol propuesto:** Por definir
- **SP inicial / ROM extra:** 8 / mín — máx —
- **Estado libro:** Por refinar
- **Dependencias:** Arquitectura e infraestructura ICE
- **Historia:** Como TI, quiero continuidad en sitio alterno si ICE requiere recuperación geográfica.
- **Criterios (DoD del libro):** Definir objetivos RTO/RPO, región, costo, pruebas y responsabilidades contractuales.

### AMP-SCO-01 — Precisar estándar SCORM y probar interoperabilidad

- **Sprint sugerido / vigente:** 3 / S03 Ventana conservada; recursos adicionales pendientes
- **Épica:** E2 ampliación — SCORM
- **Alcance / prioridad:** Ampliación elegida; cambio/capacidad pendientes / P1-A
- **Tipo / decisión:** Historia adicional ROM · Inclusión funcional elegida por usuario; aprobación contractual/recursos pendiente
- **Rol propuesto:** Líder técnico + especialista LMS + QA
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín 3 máx 5
- **Estado libro:** Propuesto; no comprometido
- **Dependencias:** Gate A-00; BL-04; TI ICE; muestras autorizadas
- **Historia:** Como usuario autorizado de AESE, quiero precisar estándar scorm y probar interoperabilidad para disponer de la funcionalidad adicional elegida.
- **Criterios (DoD del libro):** Versión/estándar, importación, lanzamiento y variables de tracking definidos; un paquete representativo se prueba; solución y licencias decididas.

### AMP-SCO-02 — Importar, lanzar y seguir contenido SCORM

- **Sprint sugerido / vigente:** 12 / S12–S13 Ventana conservada; recursos adicionales pendientes
- **Épica:** E2 ampliación — SCORM
- **Alcance / prioridad:** Ampliación elegida; cambio/capacidad pendientes / P1-A
- **Tipo / decisión:** Historia adicional ROM · Inclusión funcional elegida por usuario; aprobación contractual/recursos pendiente
- **Rol propuesto:** Desarrollo + especialista LMS
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín 8 máx 13
- **Estado libro:** Propuesto; no comprometido
- **Dependencias:** AMP-SCO-01; APP-10; APP-11; APP-30
- **Historia:** Como usuario autorizado de AESE, quiero importar, lanzar y seguir contenido scorm para disponer de la funcionalidad adicional elegida.
- **Criterios (DoD del libro):** Importación validada; lanzamiento autorizado; progreso/estado/resultado acordados persisten por participante y curso; errores quedan trazados.

### AMP-SCO-03 — Cerrar seguimiento, reanudación y aceptación SCORM

- **Sprint sugerido / vigente:** 14 / S14–S15 Ventana conservada; recursos adicionales pendientes
- **Épica:** E2 ampliación — SCORM
- **Alcance / prioridad:** Ampliación elegida; cambio/capacidad pendientes / P1-A
- **Tipo / decisión:** Historia adicional ROM · Inclusión funcional elegida por usuario; aprobación contractual/recursos pendiente
- **Rol propuesto:** Desarrollo + QA + DOCSE
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín 5 máx 8
- **Estado libro:** Propuesto; no comprometido
- **Dependencias:** AMP-SCO-02; reglas de finalización del curso
- **Historia:** Como usuario autorizado de AESE, quiero cerrar seguimiento, reanudación y aceptación scorm para disponer de la funcionalidad adicional elegida.
- **Criterios (DoD del libro):** Reanudar una sesión conserva datos acordados; finalización/resultado aparecen en la ruta del participante; casos de interoperabilidad y accesos aprobados.

### AMP-BI-01 — Definir dataset, permisos y operación Power BI

- **Sprint sugerido / vigente:** 13 / S13 Definición BI adelantada para preparar ambiente
- **Épica:** E2 ampliación — Power BI
- **Alcance / prioridad:** Ampliación elegida; cambio/capacidad pendientes / P1-A
- **Tipo / decisión:** Historia adicional ROM · Inclusión funcional elegida por usuario; aprobación contractual/recursos pendiente
- **Rol propuesto:** BI + dueño de datos + TI ICE
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín 3 máx 5
- **Estado libro:** Propuesto; no comprometido
- **Dependencias:** Gate A-00; AN-05; dueño de datos; tenant/licencias. Modelo y datos de prueba antes de APP-20; conciliación funcional final tras APP-20.
- **Historia:** Como usuario autorizado de AESE, quiero definir dataset, permisos y operación power bi para disponer de la funcionalidad adicional elegida.
- **Criterios (DoD del libro):** Dataset/caso de uso, workspace, licencias, identidad, reglas por rol, actualización y responsables confirmados antes de construir.

### AMP-BI-02 — Publicar integración y reporte Power BI

- **Sprint sugerido / vigente:** 16 / S16–S17 Conexión/reporte técnico de referencia para julio; S21 Reporte funcional final y datos reales autorizados
- **Épica:** E2 ampliación — Power BI
- **Alcance / prioridad:** Ampliación elegida; cambio/capacidad pendientes / P1-A
- **Tipo / decisión:** Historia adicional ROM · Inclusión funcional elegida por usuario; aprobación contractual/recursos pendiente
- **Rol propuesto:** BI + desarrollo + TI ICE
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín 8 máx 13
- **Estado libro:** Propuesto; no comprometido
- **Dependencias:** AMP-BI-01; etapa julio con dataset técnico autorizado. Etapa final depende de APP-20/21/32; no se declara BI funcional completo en julio.
- **Historia:** Como usuario autorizado de AESE, quiero publicar integración y reporte power bi para disponer de la funcionalidad adicional elegida.
- **Criterios (DoD del libro):** Reporte acordado publicado en workspace aprobado; actualizaciones verificadas; datos concilian; acceso restringido por los roles definidos.

### AMP-BI-03 — Validar seguridad y transferir operación BI

- **Sprint sugerido / vigente:** 17 / S17 Validación técnica de configuración para julio; S22 Validación final de seguridad, KPI y operación BI
- **Épica:** E2 ampliación — Power BI
- **Alcance / prioridad:** Ampliación elegida; cambio/capacidad pendientes / P1-A
- **Tipo / decisión:** Historia adicional ROM · Inclusión funcional elegida por usuario; aprobación contractual/recursos pendiente
- **Rol propuesto:** QA + BI + seguridad ICE
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín 3 máx 5
- **Estado libro:** Propuesto; no comprometido
- **Dependencias:** AMP-BI-02; cuentas por rol; datos autorizados
- **Historia:** Como usuario autorizado de AESE, quiero validar seguridad y transferir operación bi para disponer de la funcionalidad adicional elegida.
- **Criterios (DoD del libro):** Pruebas por rol y refresh aprobadas; propietario operativo, runbook y evidencia de conciliación entregados; incidencias bloqueantes cerradas.

### AMP-MSG-01 — Definir mensajería interna y privacidad

- **Sprint sugerido / vigente:** 19 / S19 Ventana conservada; recursos adicionales pendientes
- **Épica:** E2 ampliación — Mensajería
- **Alcance / prioridad:** Ampliación elegida; cambio/capacidad pendientes / P1-A
- **Tipo / decisión:** Historia adicional ROM · Inclusión funcional elegida por usuario; aprobación contractual/recursos pendiente
- **Rol propuesto:** Analista + seguridad ICE + UX
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín 3 máx 5
- **Estado libro:** Propuesto; no comprometido
- **Dependencias:** Gate A-00; identidad/roles; política de retención
- **Historia:** Como usuario autorizado de AESE, quiero definir mensajería interna y privacidad para disponer de la funcionalidad adicional elegida.
- **Criterios (DoD del libro):** Destinatarios autorizados, reglas de conversación, retención, búsqueda y auditoría acordados; prototipo de bandeja aprobado.

### AMP-MSG-02 — Implementar bandeja e hilos internos

- **Sprint sugerido / vigente:** 20 / S20 Ventana conservada; recursos adicionales pendientes
- **Épica:** E2 ampliación — Mensajería
- **Alcance / prioridad:** Ampliación elegida; cambio/capacidad pendientes / P1-A
- **Tipo / decisión:** Historia adicional ROM · Inclusión funcional elegida por usuario; aprobación contractual/recursos pendiente
- **Rol propuesto:** Desarrollo + UX
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín 8 máx 13
- **Estado libro:** Propuesto; no comprometido
- **Dependencias:** AMP-MSG-01; APP-02; APP-30
- **Historia:** Como usuario autorizado de AESE, quiero implementar bandeja e hilos internos para disponer de la funcionalidad adicional elegida.
- **Criterios (DoD del libro):** Usuarios autorizados envían/consultan texto en hilos; listado y lectura funcionan; accesos ajenos son denegados; autor y fecha quedan preservados.

### AMP-MSG-03 — Aplicar retención, auditoría y pruebas de mensajería

- **Sprint sugerido / vigente:** 21 / S21 Ventana conservada; recursos adicionales pendientes
- **Épica:** E2 ampliación — Mensajería
- **Alcance / prioridad:** Ampliación elegida; cambio/capacidad pendientes / P1-A
- **Tipo / decisión:** Historia adicional ROM · Inclusión funcional elegida por usuario; aprobación contractual/recursos pendiente
- **Rol propuesto:** Desarrollo + QA + seguridad ICE
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín 5 máx 8
- **Estado libro:** Propuesto; no comprometido
- **Dependencias:** AMP-MSG-02; política de retención aprobada
- **Historia:** Como usuario autorizado de AESE, quiero aplicar retención, auditoría y pruebas de mensajería para disponer de la funcionalidad adicional elegida.
- **Criterios (DoD del libro):** Retención/baja se ejecutan según política; auditoría y permisos verificados; no hay exposición en reportes/logs no autorizados; manual de operación listo.

### AMP-PLG-01 — Diseñar extensiones controladas y política de plugins

- **Sprint sugerido / vigente:** 3 / S03–S04 Ventana conservada; recursos adicionales pendientes
- **Épica:** E2 ampliación — Plugins controlados
- **Alcance / prioridad:** Ampliación elegida; cambio/capacidad pendientes / P1-A
- **Tipo / decisión:** Historia adicional ROM · Inclusión funcional elegida por usuario; aprobación contractual/recursos pendiente
- **Rol propuesto:** Arquitectura + seguridad ICE + DevOps
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín 5 máx 8
- **Estado libro:** Propuesto; no comprometido
- **Dependencias:** Gate A-00; ARQ-01; ARQ-02; políticas TI
- **Historia:** Como usuario autorizado de AESE, quiero diseñar extensiones controladas y política de plugins para disponer de la funcionalidad adicional elegida.
- **Criterios (DoD del libro):** Catálogo permitido, instalación/aprobación, compatibilidad, permisos y reversión definidos; revisión de seguridad y ADR aprobado.

### AMP-PLG-02 — Implementar catálogo y ciclo de vida controlado

- **Sprint sugerido / vigente:** 6 / S06–S08 Ventana conservada; recursos adicionales pendientes
- **Épica:** E2 ampliación — Plugins controlados
- **Alcance / prioridad:** Ampliación elegida; cambio/capacidad pendientes / P1-A
- **Tipo / decisión:** Historia adicional ROM · Inclusión funcional elegida por usuario; aprobación contractual/recursos pendiente
- **Rol propuesto:** Desarrollo + DevOps
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín 8 máx 13
- **Estado libro:** Propuesto; no comprometido
- **Dependencias:** AMP-PLG-01; APP-01; APP-02; pipeline
- **Historia:** Como usuario autorizado de AESE, quiero implementar catálogo y ciclo de vida controlado para disponer de la funcionalidad adicional elegida.
- **Criterios (DoD del libro):** Un módulo de referencia aprobado se registra, habilita/deshabilita y despliega por el mecanismo acordado; acceso reservado y cambios auditados.

### AMP-PLG-03 — Probar actualización, rollback y seguridad de extensiones

- **Sprint sugerido / vigente:** 9 / S09–S10 Ventana conservada; recursos adicionales pendientes
- **Épica:** E2 ampliación — Plugins controlados
- **Alcance / prioridad:** Ampliación elegida; cambio/capacidad pendientes / P1-A
- **Tipo / decisión:** Historia adicional ROM · Inclusión funcional elegida por usuario; aprobación contractual/recursos pendiente
- **Rol propuesto:** DevOps + QA + seguridad ICE
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín 8 máx 13
- **Estado libro:** Propuesto; no comprometido
- **Dependencias:** AMP-PLG-02; repositorio aprobado; entorno de pruebas
- **Historia:** Como usuario autorizado de AESE, quiero probar actualización, rollback y seguridad de extensiones para disponer de la funcionalidad adicional elegida.
- **Criterios (DoD del libro):** Actualización y reversión ensayadas sin pérdida de datos; módulo no aprobado se bloquea; evidencia de compatibilidad, auditoría y recuperación entregada.

### AMP-EVA-01 — Precisar reglas del motor de evaluación online

- **Sprint sugerido / vigente:** 4 / S04–S05 Ventana conservada; recursos adicionales pendientes
- **Épica:** E2 ampliación — Evaluaciones online
- **Alcance / prioridad:** Ampliación elegida; cambio/capacidad pendientes / P1-A
- **Tipo / decisión:** Historia adicional ROM · Inclusión funcional elegida por usuario; aprobación contractual/recursos pendiente
- **Rol propuesto:** Analista + experto evaluación + arquitectura
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín 5 máx 8
- **Estado libro:** Propuesto; no comprometido
- **Dependencias:** Gate A-00; STR-04; APP-06; decisiones de DOCSE
- **Historia:** Como usuario autorizado de AESE, quiero precisar reglas del motor de evaluación online para disponer de la funcionalidad adicional elegida.
- **Criterios (DoD del libro):** Tipos de ítem/evaluación, intentos, duración, umbral, rúbricas, revisión manual, publicación y relación con competencias/certificación acordados.

### AMP-EVA-02 — Construir banco de preguntas y autoría versionada

- **Sprint sugerido / vigente:** 12 / S12–S14 Ventana conservada; recursos adicionales pendientes
- **Épica:** E2 ampliación — Evaluaciones online
- **Alcance / prioridad:** Ampliación elegida; cambio/capacidad pendientes / P1-A
- **Tipo / decisión:** Historia adicional ROM · Inclusión funcional elegida por usuario; aprobación contractual/recursos pendiente
- **Rol propuesto:** Desarrollo + experto evaluación
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín 8 máx 13
- **Estado libro:** Propuesto; no comprometido
- **Dependencias:** AMP-EVA-01; APP-10; APP-11; APP-28; APP-30
- **Historia:** Como usuario autorizado de AESE, quiero construir banco de preguntas y autoría versionada para disponer de la funcionalidad adicional elegida.
- **Criterios (DoD del libro):** Autor autorizado crea/versiona ítems y compone evaluaciones; la versión publicada se mantiene histórica; acceso al banco y respuestas restringido.

### AMP-EVA-03 — Ejecutar exámenes y calificación objetiva

- **Sprint sugerido / vigente:** 15 / S15–S17 Ventana conservada; recursos adicionales pendientes
- **Épica:** E2 ampliación — Evaluaciones online
- **Alcance / prioridad:** Ampliación elegida; cambio/capacidad pendientes / P1-A
- **Tipo / decisión:** Historia adicional ROM · Inclusión funcional elegida por usuario; aprobación contractual/recursos pendiente
- **Rol propuesto:** Desarrollo + QA + experto evaluación
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín 13 máx 21
- **Estado libro:** Propuesto; no comprometido
- **Dependencias:** AMP-EVA-02; identidad; reglas de intentos/tiempo
- **Historia:** Como usuario autorizado de AESE, quiero ejecutar exámenes y calificación objetiva para disponer de la funcionalidad adicional elegida.
- **Criterios (DoD del libro):** Intentos y tiempo se controlan; respuestas persisten; scoring objetivo validado; cierre/revisión dejan trazabilidad; interrupción y reanudación siguen reglas aprobadas.

### AMP-EVA-04 — Incorporar tareas, rúbricas y revisión humana

- **Sprint sugerido / vigente:** 19 / S19–S20 Ventana conservada; recursos adicionales pendientes
- **Épica:** E2 ampliación — Evaluaciones online
- **Alcance / prioridad:** Ampliación elegida; cambio/capacidad pendientes / P1-A
- **Tipo / decisión:** Historia adicional ROM · Inclusión funcional elegida por usuario; aprobación contractual/recursos pendiente
- **Rol propuesto:** Desarrollo + experto evaluación + QA
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín 8 máx 13
- **Estado libro:** Propuesto; no comprometido
- **Dependencias:** AMP-EVA-01; AMP-EVA-03; APP-15; APP-16; APP-17
- **Historia:** Como usuario autorizado de AESE, quiero incorporar tareas, rúbricas y revisión humana para disponer de la funcionalidad adicional elegida.
- **Criterios (DoD del libro):** Entrega y revisión manual de tareas usan rúbrica versionada; evaluador, evidencia, comentarios y cambios de nota quedan auditados; no se altera la evaluación OTS.

### AMP-EVA-05 — Integrar resultados y validar el motor completo

- **Sprint sugerido / vigente:** 21 / S21 Ventana conservada; recursos adicionales pendientes
- **Épica:** E2 ampliación — Evaluaciones online
- **Alcance / prioridad:** Ampliación elegida; cambio/capacidad pendientes / P1-A
- **Tipo / decisión:** Historia adicional ROM · Inclusión funcional elegida por usuario; aprobación contractual/recursos pendiente
- **Rol propuesto:** QA + desarrollo + DOCSE
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín 8 máx 13
- **Estado libro:** Propuesto; no comprometido
- **Dependencias:** AMP-EVA-03; AMP-EVA-04; APP-20; APP-21; reglas de certificación
- **Historia:** Como usuario autorizado de AESE, quiero integrar resultados y validar el motor completo para disponer de la funcionalidad adicional elegida.
- **Criterios (DoD del libro):** Resultados de cuestionarios/tareas/exámenes se concilian con reportes; pruebas por rol, accesibilidad e integridad ejecutadas; flujos y criterios aprobados para UAT.

### AMP-QA-01 — Validar ampliaciones sin regresiones contractuales

- **Sprint sugerido / vigente:** 22 / S22–S23 Ventana conservada; recursos adicionales pendientes
- **Épica:** E2 ampliación — Transversal ampliaciones
- **Alcance / prioridad:** Ampliación elegida; cambio/capacidad pendientes / P1-A
- **Tipo / decisión:** Historia adicional ROM · Inclusión funcional elegida por usuario; aprobación contractual/recursos pendiente
- **Rol propuesto:** QA + seguridad + equipo técnico
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín 5 máx 8
- **Estado libro:** Propuesto; no comprometido
- **Dependencias:** Ampliaciones integrables; QA-01/02/05/06; entornos representativos
- **Historia:** Como usuario autorizado de AESE, quiero validar ampliaciones sin regresiones contractuales para disponer de la funcionalidad adicional elegida.
- **Criterios (DoD del libro):** Regresión de base y ampliaciones, permisos, rendimiento/seguridad y trazabilidad evidenciadas; defectos bloqueantes tratados; no se exceptúan requisitos por añadir alcance.

### AMP-OPS-01 — Aceptar, documentar y liberar las ampliaciones

- **Sprint sugerido / vigente:** 24 / S24–S27 UAT/documentación/liberación alineada al despliegue final en S27
- **Épica:** E2 ampliación — Transversal ampliaciones
- **Alcance / prioridad:** Ampliación elegida; cambio/capacidad pendientes / P1-A
- **Tipo / decisión:** Historia adicional ROM · Inclusión funcional elegida por usuario; aprobación contractual/recursos pendiente
- **Rol propuesto:** PO DOCSE + QA + DevOps + TI ICE
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín 3 máx 5
- **Estado libro:** Propuesto; no comprometido
- **Dependencias:** AMP-QA-01; QA-03; OPS-01/02; autoridad de cambio
- **Historia:** Como usuario autorizado de AESE, quiero aceptar, documentar y liberar las ampliaciones para disponer de la funcionalidad adicional elegida.
- **Criterios (DoD del libro):** UAT de ampliaciones aprobada, código/documentación/runbooks y licencias identificados; cambio productivo y rollback autorizados; pendientes separados de obligaciones base.

### DET-DNC-01 — Estándares versionados por puesto

- **Sprint sugerido / vigente:** 7 / S07–S08
- **Épica:** E2 detalle maqueta — DNC/Plan anual/OTS
- **Alcance / prioridad:** Detalle de base por validar / P1 por validar
- **Tipo / decisión:** Detalle/subhistoria; NO sumar SP padre · Detalle de base por validar. Origen: maqueta AESE exportada a Figma; no aprobación contractual.
- **Rol propuesto:** Analista + desarrollo + QA + experto DOCSE
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín — máx —
- **Estado libro:** Visual en maqueta; implementación real pendiente
- **Dependencias:** STR-01/02; escala aprobada
- **Historia:** Como responsable autorizado de formación, quiero estándares versionados por puesto para mantener trazabilidad del desarrollo del operador.
- **Criterios (DoD del libro):** Crear/editar/activar perfil; competencia requerida y crítica; escala DNC 1–5 propuesta, versionada y validada; conservar estándar histórico al cambiarlo.

### DET-DNC-02 — Perfil vigente por operador

- **Sprint sugerido / vigente:** 9 / S09–S09
- **Épica:** E2 detalle maqueta — DNC/Plan anual/OTS
- **Alcance / prioridad:** Detalle de base por validar / P1 por validar
- **Tipo / decisión:** Detalle/subhistoria; NO sumar SP padre · Detalle de base por validar. Origen: maqueta AESE exportada a Figma; no aprobación contractual.
- **Rol propuesto:** Analista + desarrollo + QA + experto DOCSE
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín — máx —
- **Estado libro:** Visual en maqueta; implementación real pendiente
- **Dependencias:** DET-DNC-01; APP-02
- **Historia:** Como responsable autorizado de formación, quiero perfil vigente por operador para mantener trazabilidad del desarrollo del operador.
- **Criterios (DoD del libro):** Asignar perfil con vigencia y permisos; cambio no altera evaluaciones históricas; sin perfil no registrar evaluación.

### DET-DNC-03 — Evaluación DNC y evidencia histórica

- **Sprint sugerido / vigente:** 9 / S09–S10
- **Épica:** E2 detalle maqueta — DNC/Plan anual/OTS
- **Alcance / prioridad:** Detalle de base por validar / P1 por validar
- **Tipo / decisión:** Detalle/subhistoria; NO sumar SP padre · Detalle de base por validar. Origen: maqueta AESE exportada a Figma; no aprobación contractual.
- **Rol propuesto:** Analista + desarrollo + QA + experto DOCSE
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín — máx —
- **Estado libro:** Visual en maqueta; implementación real pendiente
- **Dependencias:** DET-DNC-02; reglas DOCSE
- **Historia:** Como responsable autorizado de formación, quiero evaluación dnc y evidencia histórica para mantener trazabilidad del desarrollo del operador.
- **Criterios (DoD del libro):** Registrar observación 0–5 propuesta (0: no demostrado), evidencia/contexto, evaluador y fecha; cada envío agrega registro; congelar nivel requerido/versión usados; sin datos mostrar Sin evaluar.

### DET-DNC-04 — Brechas por última evaluación

- **Sprint sugerido / vigente:** 10 / S10–S10
- **Épica:** E2 detalle maqueta — DNC/Plan anual/OTS
- **Alcance / prioridad:** Detalle de base por validar / P1 por validar
- **Tipo / decisión:** Detalle/subhistoria; NO sumar SP padre · Detalle de base por validar. Origen: maqueta AESE exportada a Figma; no aprobación contractual.
- **Rol propuesto:** Analista + desarrollo + QA + experto DOCSE
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín — máx —
- **Estado libro:** Visual en maqueta; implementación real pendiente
- **Dependencias:** DET-DNC-03; regla de cálculo validada
- **Historia:** Como responsable autorizado de formación, quiero brechas por última evaluación para mantener trazabilidad del desarrollo del operador.
- **Criterios (DoD del libro):** Comparar última observación con estándar aprobado; explicar regla de vigencia frente a perfil actual e histórico; no convertir falta de evaluación en cumplimiento; filtros por persona/perfil y prioridad crítica.

### DET-DNC-05 — Brecha a capacitación trazable

- **Sprint sugerido / vigente:** 11 / S11–S12
- **Épica:** E2 detalle maqueta — DNC/Plan anual/OTS
- **Alcance / prioridad:** Detalle de base por validar / P1 por validar
- **Tipo / decisión:** Detalle/subhistoria; NO sumar SP padre · Detalle de base por validar. Origen: maqueta AESE exportada a Figma; no aprobación contractual.
- **Rol propuesto:** Analista + desarrollo + QA + experto DOCSE
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín — máx —
- **Estado libro:** Visual en maqueta; implementación real pendiente
- **Dependencias:** DET-DNC-04; STR-05
- **Historia:** Como responsable autorizado de formación, quiero brecha a capacitación trazable para mantener trazabilidad del desarrollo del operador.
- **Criterios (DoD del libro):** Crear solicitud/actividad desde brecha sin duplicar; conservar vínculo persona-competencia-evaluación-actividad; validación de aprobación según rol; permitir actividad independiente.

### DET-DNC-06 — Reevaluación y cierre de brecha

- **Sprint sugerido / vigente:** 19 / S19–S20
- **Épica:** E2 detalle maqueta — DNC/Plan anual/OTS
- **Alcance / prioridad:** Detalle de base por validar / P1 por validar
- **Tipo / decisión:** Detalle/subhistoria; NO sumar SP padre · Detalle de base por validar. Origen: maqueta AESE exportada a Figma; no aprobación contractual.
- **Rol propuesto:** Analista + desarrollo + QA + experto DOCSE
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín — máx —
- **Estado libro:** Visual en maqueta; implementación real pendiente
- **Dependencias:** DET-DNC-05; DET-PAN-04; APP-15
- **Historia:** Como responsable autorizado de formación, quiero reevaluación y cierre de brecha para mantener trazabilidad del desarrollo del operador.
- **Criterios (DoD del libro):** Capacitación completada no cierra brecha por asistencia; generar reevaluación, agregar observación con evidencia y conservar historial; reflejar resultado actual conforme regla y revisión autorizada.

### DET-PAN-01 — Programa anual por ciclo y unidad

- **Sprint sugerido / vigente:** 11 / S11–S12
- **Épica:** E2 detalle maqueta — DNC/Plan anual/OTS
- **Alcance / prioridad:** Detalle de base por validar / P1 por validar
- **Tipo / decisión:** Detalle/subhistoria; NO sumar SP padre · Detalle de base por validar. Origen: maqueta AESE exportada a Figma; no aprobación contractual.
- **Rol propuesto:** Analista + desarrollo + QA + experto DOCSE
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín — máx —
- **Estado libro:** Visual en maqueta; implementación real pendiente
- **Dependencias:** APP-08/09; reglas de ciclo DOCSE
- **Historia:** Como responsable autorizado de formación, quiero programa anual por ciclo y unidad para mantener trazabilidad del desarrollo del operador.
- **Criterios (DoD del libro):** Filtrar por año/unidad institucional autorizada; reunir actividades y estados por operador; aislar ciclos; no implica plataforma multiempresa ni agenda personal nueva.

### DET-PAN-02 — Metas de horas y sesiones

- **Sprint sugerido / vigente:** 12 / S12–S13
- **Épica:** E2 detalle maqueta — DNC/Plan anual/OTS
- **Alcance / prioridad:** Candidato incremental a validar / P1 por validar
- **Tipo / decisión:** Detalle/subhistoria; NO sumar SP padre · Candidato incremental a validar. Origen: maqueta AESE exportada a Figma; no aprobación contractual.
- **Rol propuesto:** Analista + desarrollo + QA + experto DOCSE
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín — máx —
- **Estado libro:** Visual en maqueta; implementación real pendiente
- **Dependencias:** DET-PAN-01; AN-05; aprobación de alcance
- **Historia:** Como responsable autorizado de formación, quiero metas de horas y sesiones para mantener trazabilidad del desarrollo del operador.
- **Criterios (DoD del libro):** Metas anuales editables por rol con historial; fórmulas de avance definidas y sin división por cero; distinguir horas y sesiones realizadas. Metas UI detalladas no se afirman obligación textual.

### DET-PAN-03 — Planear actividades vinculadas o independientes

- **Sprint sugerido / vigente:** 11 / S11–S13
- **Épica:** E2 detalle maqueta — DNC/Plan anual/OTS
- **Alcance / prioridad:** Detalle de base por validar / P1 por validar
- **Tipo / decisión:** Detalle/subhistoria; NO sumar SP padre · Detalle de base por validar. Origen: maqueta AESE exportada a Figma; no aprobación contractual.
- **Rol propuesto:** Analista + desarrollo + QA + experto DOCSE
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín — máx —
- **Estado libro:** Visual en maqueta; implementación real pendiente
- **Dependencias:** DET-PAN-01; DET-DNC-05; APP-12
- **Historia:** Como responsable autorizado de formación, quiero planear actividades vinculadas o independientes para mantener trazabilidad del desarrollo del operador.
- **Criterios (DoD del libro):** Capturar operador, modalidad, nombre, objetivo, fechas coherentes y horas positivas; referencias opcionales a solicitud aprobada, brecha, ciclo o sesión válida; impedir vínculos incompatibles.

### DET-PAN-04 — Ejecución, asistencia y resultado

- **Sprint sugerido / vigente:** 14 / S14–S16
- **Épica:** E2 detalle maqueta — DNC/Plan anual/OTS
- **Alcance / prioridad:** Detalle de base por validar / P1 por validar
- **Tipo / decisión:** Detalle/subhistoria; NO sumar SP padre · Detalle de base por validar. Origen: maqueta AESE exportada a Figma; no aprobación contractual.
- **Rol propuesto:** Analista + desarrollo + QA + experto DOCSE
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín — máx —
- **Estado libro:** Visual en maqueta; implementación real pendiente
- **Dependencias:** DET-PAN-03; reglas evaluación
- **Historia:** Como responsable autorizado de formación, quiero ejecución, asistencia y resultado para mantener trazabilidad del desarrollo del operador.
- **Criterios (DoD del libro):** Registrar horas reales, asistencia, resultado y feedback por participante con evidencia; distinguir pendiente/aprobado/no aprobado; preservar correcciones auditables y permisos.

### DET-PAN-05 — Reentrenamiento y reevaluaciones pendientes

- **Sprint sugerido / vigente:** 19 / S19–S20
- **Épica:** E2 detalle maqueta — DNC/Plan anual/OTS
- **Alcance / prioridad:** Candidato incremental a validar / P1 por validar
- **Tipo / decisión:** Detalle/subhistoria; NO sumar SP padre · Candidato incremental a validar. Origen: maqueta AESE exportada a Figma; no aprobación contractual.
- **Rol propuesto:** Analista + desarrollo + QA + experto DOCSE
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín — máx —
- **Estado libro:** Visual en maqueta; implementación real pendiente
- **Dependencias:** DET-PAN-04; DET-DNC-06
- **Historia:** Como responsable autorizado de formación, quiero reentrenamiento y reevaluaciones pendientes para mantener trazabilidad del desarrollo del operador.
- **Criterios (DoD del libro):** Proponer nueva actividad por resultado insuficiente sin borrar anterior; responsable/fecha/estado; listar reevaluaciones; cierre sujeto a evidencia, no a presencia. Automatismo exacto requiere estimación.

### DET-PAN-06 — Documentos del ciclo y vigencia

- **Sprint sugerido / vigente:** 12 / S12–S14
- **Épica:** E2 detalle maqueta — DNC/Plan anual/OTS
- **Alcance / prioridad:** Detalle de base por validar / P1 por validar
- **Tipo / decisión:** Detalle/subhistoria; NO sumar SP padre · Detalle de base por validar. Origen: maqueta AESE exportada a Figma; no aprobación contractual.
- **Rol propuesto:** Analista + desarrollo + QA + experto DOCSE
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín — máx —
- **Estado libro:** Visual en maqueta; implementación real pendiente
- **Dependencias:** APP-11; política retención/seguridad
- **Historia:** Como responsable autorizado de formación, quiero documentos del ciclo y vigencia para mantener trazabilidad del desarrollo del operador.
- **Criterios (DoD del libro):** Reutilizar repositorio: documento/versión/vigencia/responsable/permisos y vínculo al ciclo; carga/descarga protegida; metadatos de maqueta no son archivos reales; listar por vencer sin avisos automáticos.

### DET-PAN-07 — Acciones de mejora del programa

- **Sprint sugerido / vigente:** 20 / S20–S21
- **Épica:** E2 detalle maqueta — DNC/Plan anual/OTS
- **Alcance / prioridad:** Candidato incremental a validar / P1 por validar
- **Tipo / decisión:** Detalle/subhistoria; NO sumar SP padre · Candidato incremental a validar. Origen: maqueta AESE exportada a Figma; no aprobación contractual.
- **Rol propuesto:** Analista + desarrollo + QA + experto DOCSE
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín — máx —
- **Estado libro:** Visual en maqueta; implementación real pendiente
- **Dependencias:** STR-09; resultado de piloto; PO
- **Historia:** Como responsable autorizado de formación, quiero acciones de mejora del programa para mantener trazabilidad del desarrollo del operador.
- **Criterios (DoD del libro):** Registrar acción, origen, responsable, fecha y estado; evidencia/revisión para cierre; historial y filtros; confirmar si módulo aplicativo adicional o ejecución documental antes de comprometer.

### DET-OTS-01 — Escenarios, objetivos y secuencias

- **Sprint sugerido / vigente:** 13 / S13–S14
- **Épica:** E2 detalle maqueta — DNC/Plan anual/OTS
- **Alcance / prioridad:** Detalle de base por validar / P1 por validar
- **Tipo / decisión:** Detalle/subhistoria; NO sumar SP padre · Detalle de base por validar. Origen: maqueta AESE exportada a Figma; no aprobación contractual.
- **Rol propuesto:** Analista + desarrollo + QA + experto DOCSE
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín — máx —
- **Estado libro:** Visual en maqueta; implementación real pendiente
- **Dependencias:** CUR-04; expertos; APP-12/31
- **Historia:** Como responsable autorizado de formación, quiero escenarios, objetivos y secuencias para mantener trazabilidad del desarrollo del operador.
- **Criterios (DoD del libro):** Biblioteca versionada de escenarios/objetivos/competencias; condiciones iniciales, pasos y eventos; checklist previo y permisos; no conexión ni control del simulador real.

### DET-OTS-02 — Bitácora, observadores y evidencias

- **Sprint sugerido / vigente:** 15 / S15–S16
- **Épica:** E2 detalle maqueta — DNC/Plan anual/OTS
- **Alcance / prioridad:** Detalle de base por validar / P1 por validar
- **Tipo / decisión:** Detalle/subhistoria; NO sumar SP padre · Detalle de base por validar. Origen: maqueta AESE exportada a Figma; no aprobación contractual.
- **Rol propuesto:** Analista + desarrollo + QA + experto DOCSE
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín — máx —
- **Estado libro:** Visual en maqueta; implementación real pendiente
- **Dependencias:** APP-12; acceso archivos; escala aprobada
- **Historia:** Como responsable autorizado de formación, quiero bitácora, observadores y evidencias para mantener trazabilidad del desarrollo del operador.
- **Criterios (DoD del libro):** Observaciones por sesión/participante/criterio con hora y autor; múltiples observadores conservan autoría; evidencias reales protegidas y autoría al consolidar; escala OTS 1–4 ilustrativa, no confundir con DNC.

### DET-OTS-03 — Debriefing a expediente y seguimiento

- **Sprint sugerido / vigente:** 16 / S16–S17
- **Épica:** E2 detalle maqueta — DNC/Plan anual/OTS
- **Alcance / prioridad:** Detalle de base por validar / P1 por validar
- **Tipo / decisión:** Detalle/subhistoria; NO sumar SP padre · Detalle de base por validar. Origen: maqueta AESE exportada a Figma; no aprobación contractual.
- **Rol propuesto:** Analista + desarrollo + QA + experto DOCSE
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín — máx —
- **Estado libro:** Visual en maqueta; implementación real pendiente
- **Dependencias:** DET-OTS-02; criterios experto; APP-09
- **Historia:** Como responsable autorizado de formación, quiero debriefing a expediente y seguimiento para mantener trazabilidad del desarrollo del operador.
- **Criterios (DoD del libro):** Documentar fortalezas, mejora y reflexión del participante; revisión humana; acción vinculada a competencia/sesión/expediente; no modificar automáticamente certificación ni estándar; referencia a reevaluación posterior.

### ADM-CUR-01 — Cursos y categorías jerárquicas

- **Sprint sugerido / vigente:** 10 / S10–S12
- **Épica:** E2 — administración académica
- **Alcance / prioridad:** Detalle / delta por validar / P1 por validar
- **Tipo / decisión:** Propuesta; conciliación no aditiva con padres · Detalle / delta por validar; desglosar delta frente a APP-10; APP-28; no duplicar SP ni reemplazar obligación existente.
- **Rol propuesto:** Analista + desarrollo + QA
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín — máx —
- **Estado libro:** Propuesto; visual demostrativo / producción pendiente
- **Dependencias:** APP-10; APP-27/30; modelo académico
- **Historia:** Como administrador autorizado de formación, quiero cursos y categorías jerárquicas para gestionar formación, acceso y evidencias con control.
- **Criterios (DoD del libro):** Administrar cursos/categorías/subcategorías, añadir categoría, crear/editar/archivar curso, borrar solo borradores sin referencias. Identificadores únicos; impedir ciclos y cambios que destruyan expedientes/evidencias; permisos y auditoría; borrado con confirmación y rechazo si está referenciado.

### ADM-CUR-02 — Solicitudes y participantes de cursos

- **Sprint sugerido / vigente:** 11 / S11–S13
- **Épica:** E2 — administración académica
- **Alcance / prioridad:** Detalle / delta por validar / P1 por validar
- **Tipo / decisión:** Propuesta; conciliación no aditiva con padres · Detalle / delta por validar; desglosar delta frente a APP-08; APP-09; APP-10; no duplicar SP ni reemplazar obligación existente.
- **Rol propuesto:** Analista + desarrollo + DOCSE + QA
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín — máx —
- **Estado libro:** Propuesto; visual demostrativo / producción pendiente
- **Dependencias:** ADM-CUR-01; ADM-USR-02; reglas DOCSE
- **Historia:** Como administrador autorizado de formación, quiero solicitudes y participantes de cursos para gestionar formación, acceso y evidencias con control.
- **Criterios (DoD del libro):** Solicitud de curso y solicitudes pendientes: enviar, aprobar/rechazar con motivo, conservar historial e impedir duplicado. Participantes del sitio/curso, asignación individual/cohorte con roles y fechas; validar usuario/curso vigentes y altas/bajas institucionales. Participación no certifica ni cierra brechas.

### ADM-CUR-03 — Valores por defecto y campos de cursos

- **Sprint sugerido / vigente:** 10 / S10–S12
- **Épica:** E2 — administración académica
- **Alcance / prioridad:** Ampliación candidata por estimar / P1 por validar
- **Tipo / decisión:** Propuesta; conciliación no aditiva con padres · Ampliación candidata por estimar; desglosar delta frente a APP-10; APP-28; no duplicar SP ni reemplazar obligación existente.
- **Rol propuesto:** Analista + desarrollo + QA
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín — máx —
- **Estado libro:** Propuesto; visual demostrativo / producción pendiente
- **Dependencias:** ADM-CUR-01; reglas de finalización y evaluación aprobadas
- **Historia:** Como administrador autorizado de formación, quiero valores por defecto y campos de cursos para gestionar formación, acceso y evidencias con control.
- **Criterios (DoD del libro):** Ajustes por defecto de curso, finalización de actividad por defecto, campos personalizados de curso: tipo, obligatoriedad, catálogo y alcance. Versionar cambios; aplicar a nuevas instancias o migración explícita; no recalificar cursos previos silenciosamente.

### ADM-CUR-04 — Grupos, agrupamientos y metadatos

- **Sprint sugerido / vigente:** 11 / S11–S13
- **Épica:** E2 — administración académica
- **Alcance / prioridad:** Ampliación candidata por estimar / P1 por validar
- **Tipo / decisión:** Propuesta; conciliación no aditiva con padres · Ampliación candidata por estimar; desglosar delta frente a APP-09; APP-10; APP-27; no duplicar SP ni reemplazar obligación existente.
- **Rol propuesto:** Analista + desarrollo + QA
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín — máx —
- **Estado libro:** Propuesto; visual demostrativo / producción pendiente
- **Dependencias:** ADM-USR-02; ADM-PER-01; modelo de membresías
- **Historia:** Como administrador autorizado de formación, quiero grupos, agrupamientos y metadatos para gestionar formación, acceso y evidencias con control.
- **Criterios (DoD del libro):** Grupos/agrupamientos de formación; campos personalizados de grupo y agrupamiento. Crear, asignar y consultar miembros, validar duplicados y acceso por contexto; no confundir cohorte institucional con grupo local de un curso. Histórico de membresía y ausencia de acceso transversal no autorizado.

### ADM-CUR-05 — Banco de contenido y selector de actividades

- **Sprint sugerido / vigente:** 12 / S12–S15
- **Épica:** E2 — administración académica
- **Alcance / prioridad:** Ampliación candidata por estimar / P1 por validar
- **Tipo / decisión:** Propuesta; conciliación no aditiva con padres · Ampliación candidata por estimar; desglosar delta frente a APP-10; APP-11; AMP-SCO-01; no duplicar SP ni reemplazar obligación existente.
- **Rol propuesto:** Desarrollo + UX + QA + experto
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín — máx —
- **Estado libro:** Propuesto; visual demostrativo / producción pendiente
- **Dependencias:** ADM-CUR-01; APP-11/16; arquitectura SCORM/plugins
- **Historia:** Como administrador autorizado de formación, quiero banco de contenido y selector de actividades para gestionar formación, acceso y evidencias con control.
- **Criterios (DoD del libro):** Banco de contenido del sitio; configurar selector y actividades recomendadas. Catalogar contenido versionado con permisos/autoría y tipos aprobados; enlazar a curso sin perder versión; SCORM usa alcance/runtime acordado, no compatibilidad universal ni instalación libre de plugins.

### ADM-CUR-06 — Carga masiva y descarga de cursos

- **Sprint sugerido / vigente:** 13 / S13–S15
- **Épica:** E2 — administración académica
- **Alcance / prioridad:** Ampliación candidata por estimar / P1 por validar
- **Tipo / decisión:** Propuesta; conciliación no aditiva con padres · Ampliación candidata por estimar; desglosar delta frente a APP-10; APP-26; APP-32; no duplicar SP ni reemplazar obligación existente.
- **Rol propuesto:** Desarrollo + QA + DBA
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín — máx —
- **Estado libro:** Propuesto; visual demostrativo / producción pendiente
- **Dependencias:** ADM-CUR-01/05; APP-16/19; límites y formatos TI
- **Historia:** Como administrador autorizado de formación, quiero carga masiva y descarga de cursos para gestionar formación, acceso y evidencias con control.
- **Criterios (DoD del libro):** Subir cursos desde plantilla CSV: columnas/esquema/duplicados/referencias validados, previsualización, selección de errores y resumen final repetible; no parcialidad silenciosa. Descargar contenido autorizado con manifiesto/versiones y registro de acceso; formato a aprobar. JSON sintético del prototipo NO equivale a paquetes Moodle .mbz ni importador productivo.

### ADM-CUR-07 — Respaldos académicos y restauración

- **Sprint sugerido / vigente:** 15 / S15–S17
- **Épica:** E2 — administración académica
- **Alcance / prioridad:** Detalle técnico / delta por validar / P1 por validar
- **Tipo / decisión:** Propuesta; conciliación no aditiva con padres · Detalle técnico / delta por validar; desglosar delta frente a APP-25; APP-10; APP-19; no duplicar SP ni reemplazar obligación existente.
- **Rol propuesto:** DevOps + DBA + desarrollo + QA
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín — máx —
- **Estado libro:** Propuesto; visual demostrativo / producción pendiente
- **Dependencias:** APP-25; laboratorio IIS; DBA; política de datos y trabajos
- **Historia:** Como administrador autorizado de formación, quiero respaldos académicos y restauración para gestionar formación, acceso y evidencias con control.
- **Criterios (DoD del libro):** Copia por defecto, importación, copia programada, restauración y copia/restauración asincrónica: definir permisos, retención, ámbito de participantes/notas/evidencias, colas/reintento y reporte. Restaurar en entorno aislado, comprobar integridad y rollback; no sobrescribir datos reales sin autorización. Reutilizar respaldo técnico existente, no sustituir prueba SQL/archivos ni asumir compatibilidad .mbz. Programación real pendiente de backend.

### ADM-CAL-01 — Libro de calificaciones y ponderación

- **Sprint sugerido / vigente:** 17 / S17–S20
- **Épica:** E2 — administración académica
- **Alcance / prioridad:** Ampliación candidata por estimar / P1 por validar
- **Tipo / decisión:** Propuesta; conciliación no aditiva con padres · Ampliación candidata por estimar; desglosar delta frente a APP-06; APP-10; AMP-EVA-01; no duplicar SP ni reemplazar obligación existente.
- **Rol propuesto:** Analista + desarrollo + QA + experto
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín — máx —
- **Estado libro:** Propuesto; visual demostrativo / producción pendiente
- **Dependencias:** Motor online AMP-EVA; ADM-CUR-01; reglas DOCSE; AN-05
- **Historia:** Como administrador autorizado de formación, quiero libro de calificaciones y ponderación para gestionar formación, acceso y evidencias con control.
- **Criterios (DoD del libro):** Ajustes generales, categorías e ítems: nota por curso/persona, pesos, máximos/mínimos, ausentes, intento válido y redondeo. Casos de cálculo esperado y suma de pesos; pendiente no equivale a cero/aprobado; cambios con autor y justificación. No reemplazar DNC requerido 1–5/observado 0–5 ni rúbrica OTS 1–4; sin certificación automática.

### ADM-CAL-02 — Escalas y letras versionadas

- **Sprint sugerido / vigente:** 17 / S17–S19
- **Épica:** E2 — administración académica
- **Alcance / prioridad:** Ampliación candidata por estimar / P1 por validar
- **Tipo / decisión:** Propuesta; conciliación no aditiva con padres · Ampliación candidata por estimar; desglosar delta frente a APP-28; APP-06; no duplicar SP ni reemplazar obligación existente.
- **Rol propuesto:** Analista + desarrollo + DOCSE + QA
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín — máx —
- **Estado libro:** Propuesto; visual demostrativo / producción pendiente
- **Dependencias:** ADM-CAL-01; decisión de escalas DOCSE
- **Historia:** Como administrador autorizado de formación, quiero escalas y letras versionadas para gestionar formación, acceso y evidencias con control.
- **Criterios (DoD del libro):** Escalas y letras de calificación con rangos no superpuestos, valores límite y vigencia. Versionar y fijar escala usada al evaluar; no reescribir histórico ni homologar DNC/OTS automáticamente; aprobar cualquier equivalencia de dominio.

### ADM-CAL-03 — Informes e historial de calificaciones

- **Sprint sugerido / vigente:** 19 / S19–S21
- **Épica:** E2 — administración académica
- **Alcance / prioridad:** Detalle / delta por validar / P1 por validar
- **Tipo / decisión:** Propuesta; conciliación no aditiva con padres · Detalle / delta por validar; desglosar delta frente a APP-19; APP-20; APP-32; no duplicar SP ni reemplazar obligación existente.
- **Rol propuesto:** Desarrollo + QA + analista BI
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín — máx —
- **Estado libro:** Propuesto; visual demostrativo / producción pendiente
- **Dependencias:** ADM-CAL-01/02; APP-30; catálogo KPI y datos
- **Historia:** Como administrador autorizado de formación, quiero informes e historial de calificaciones para gestionar formación, acceso y evidencias con control.
- **Criterios (DoD del libro):** Ajustes de informe del calificador, historial, informe general y usuario. Filtrar curso/persona/periodo, mostrar cálculo/versión; correcciones anexan autor, motivo, antes/después y fecha; permisos por contexto y exportación autorizada. Power BI no sustituye registro transaccional ni su auditoría.

### ADM-CAL-04 — Penalizaciones y extensiones aprobadas

- **Sprint sugerido / vigente:** 20 / S20–S22
- **Épica:** E2 — administración académica
- **Alcance / prioridad:** Ampliación candidata por estimar / P1 por validar
- **Tipo / decisión:** Propuesta; conciliación no aditiva con padres · Ampliación candidata por estimar; desglosar delta frente a AMP-EVA-01; AMP-PLG-01; APP-28; no duplicar SP ni reemplazar obligación existente.
- **Rol propuesto:** Experto DOCSE + desarrollo + seguridad + QA
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín — máx —
- **Estado libro:** Propuesto; visual demostrativo / producción pendiente
- **Dependencias:** ADM-CAL-01/02; política DOCSE; revisión plugins TI
- **Historia:** Como administrador autorizado de formación, quiero penalizaciones y extensiones aprobadas para gestionar formación, acceso y evidencias con control.
- **Criterios (DoD del libro):** Gestionar actividades soportadas y plugins de penalización: catálogo permitido, regla/versión, alcance, aprobación y simulación de nota antes de activar. Sin instalar código arbitrario ni descuentos retroactivos silenciosos; preservar nota original y política aplicada; validación pedagógica y seguridad.

### ADM-USR-01 — Cuentas, preferencias y perfiles

- **Sprint sugerido / vigente:** 6 / S06–S09
- **Épica:** E2 — administración académica
- **Alcance / prioridad:** Detalle / delta por validar / P1 por validar
- **Tipo / decisión:** Propuesta; conciliación no aditiva con padres · Detalle / delta por validar; desglosar delta frente a APP-27; APP-22; APP-30; no duplicar SP ni reemplazar obligación existente.
- **Rol propuesto:** Desarrollo + seguridad + QA
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín — máx —
- **Estado libro:** Propuesto; visual demostrativo / producción pendiente
- **Dependencias:** APP-02/22/27; matriz atributos y privacidad
- **Historia:** Como administrador autorizado de formación, quiero cuentas, preferencias y perfiles para gestionar formación, acceso y evidencias con control.
- **Criterios (DoD del libro):** Examinar lista, crear/gestionar usuario, preferencias predeterminadas, campos de perfil y notas; imágenes con tipos/tamaño/consentimiento según política. Distinguir atributos AD sincronizados y editables locales; no contraseñas en Excel, no guardar credenciales en demo. Notas restringidas y cambios auditados; baja no destruye evidencia histórica.

### ADM-USR-02 — Cohortes y membresías

- **Sprint sugerido / vigente:** 8 / S08–S10
- **Épica:** E2 — administración académica
- **Alcance / prioridad:** Ampliación candidata por estimar / P1 por validar
- **Tipo / decisión:** Propuesta; conciliación no aditiva con padres · Ampliación candidata por estimar; desglosar delta frente a APP-27; APP-09; no duplicar SP ni reemplazar obligación existente.
- **Rol propuesto:** Analista + desarrollo + QA
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín — máx —
- **Estado libro:** Propuesto; visual demostrativo / producción pendiente
- **Dependencias:** ADM-USR-01; ADM-PER-01; estructura ICE
- **Historia:** Como administrador autorizado de formación, quiero cohortes y membresías para gestionar formación, acceso y evidencias con control.
- **Criterios (DoD del libro):** Cohortes y campos personalizados de cohorte; crear/editar/archivar, afiliación por unidad/vigencia; reglas de asignación y datos mínimos. Separar cohorte de rol: membresía sola no concede permisos superiores; consultar y auditar incorporaciones y retiros.

### ADM-USR-03 — Acciones masivas e importación de usuarios

- **Sprint sugerido / vigente:** 9 / S09–S11
- **Épica:** E2 — administración académica
- **Alcance / prioridad:** Ampliación candidata por estimar / P1 por validar
- **Tipo / decisión:** Propuesta; conciliación no aditiva con padres · Ampliación candidata por estimar; desglosar delta frente a APP-26; APP-27; APP-19; no duplicar SP ni reemplazar obligación existente.
- **Rol propuesto:** Desarrollo + QA + administrador ICE
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín — máx —
- **Estado libro:** Propuesto; visual demostrativo / producción pendiente
- **Dependencias:** ADM-USR-01/02; ADM-PER-01; APP-22; formato de imágenes y carga
- **Historia:** Como administrador autorizado de formación, quiero acciones masivas e importación de usuarios para gestionar formación, acceso y evidencias con control.
- **Criterios (DoD del libro):** Acciones masivas, subir usuarios y subir imágenes: plantilla validada, previsualización, duplicados y atributos institucionales protegidos; confirmación de suspensión/asignación; resultado por fila y reintentos sin duplicación. Importación no crea cuentas AD sin contrato de integración. Imágenes sujetas a restricciones/privacidad; sin borrado físico masivo por defecto.

### ADM-PER-01 — Roles y asignación contextual

- **Sprint sugerido / vigente:** 6 / S06–S10
- **Épica:** E2 — administración académica
- **Alcance / prioridad:** Detalle / delta por validar / P1 por validar
- **Tipo / decisión:** Propuesta; conciliación no aditiva con padres · Detalle / delta por validar; desglosar delta frente a APP-02; APP-27; APP-30; no duplicar SP ni reemplazar obligación existente.
- **Rol propuesto:** Seguridad + desarrollo + QA
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín — máx —
- **Estado libro:** Propuesto; visual demostrativo / producción pendiente
- **Dependencias:** Seguridad ICE; APP-22/23; matriz aprobada
- **Historia:** Como administrador autorizado de formación, quiero roles y asignación contextual para gestionar formación, acceso y evidencias con control.
- **Criterios (DoD del libro):** Políticas de usuario, administradores del sitio, definir roles, asignar roles del sistema y roles a cohortes. Matriz explícita, mínimo privilegio, separación de funciones y prevención de autoelevación; revisar asignaciones no soportadas por contexto. Cohorte no elude autorización por objeto ni sustituye AD/MFA.

### ADM-PER-02 — Comprobación e informe de permisos

- **Sprint sugerido / vigente:** 9 / S09–S11
- **Épica:** E2 — administración académica
- **Alcance / prioridad:** Detalle / delta por validar / P1 por validar
- **Tipo / decisión:** Propuesta; conciliación no aditiva con padres · Detalle / delta por validar; desglosar delta frente a APP-30; APP-19; APP-20; no duplicar SP ni reemplazar obligación existente.
- **Rol propuesto:** Seguridad + QA + desarrollo
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín — máx —
- **Estado libro:** Propuesto; visual demostrativo / producción pendiente
- **Dependencias:** ADM-PER-01; catálogo de acciones/recursos
- **Historia:** Como administrador autorizado de formación, quiero comprobación e informe de permisos para gestionar formación, acceso y evidencias con control.
- **Criterios (DoD del libro):** Comprobar permisos del sistema, asignaciones no soportadas e informe de permisos: consulta usuario/rol/contexto, explicar concesión/denegación y origen; pruebas negativas de privilegios y exportación autorizada. Una UI que oculta botones no equivale a autorización en servidor.

### ADM-PRI-01 — Políticas y privacidad versionadas

- **Sprint sugerido / vigente:** 20 / S20–S22
- **Épica:** E2 — administración académica
- **Alcance / prioridad:** Ampliación candidata por estimar / P1 por validar
- **Tipo / decisión:** Propuesta; conciliación no aditiva con padres · Ampliación candidata por estimar; desglosar delta frente a APP-19; APP-30; AN-02; no duplicar SP ni reemplazar obligación existente.
- **Rol propuesto:** Analista + seguridad + jurídica ICE + QA
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín — máx —
- **Estado libro:** Propuesto; visual demostrativo / producción pendiente
- **Dependencias:** Jurídica/privacidad ICE; inventario de datos; reglas acordadas en S05
- **Historia:** Como administrador autorizado de formación, quiero políticas y privacidad versionadas para gestionar formación, acceso y evidencias con control.
- **Criterios (DoD del libro):** Opciones de privacidad, configuraciones de política y registro de datos: finalidad, categorías, dueño, retención, versión/fecha/aceptación aplicable. Aprobación jurídica/TI; alcance y base legal por validar, sin afirmar cumplimiento legal automático. Consulta restringida y registro de cambios.

### ADM-PRI-02 — Solicitudes de datos y eliminación controlada

- **Sprint sugerido / vigente:** 21 / S21–S23
- **Épica:** E2 — administración académica
- **Alcance / prioridad:** Ampliación candidata por estimar / P1 por validar
- **Tipo / decisión:** Propuesta; conciliación no aditiva con padres · Ampliación candidata por estimar; desglosar delta frente a APP-16; APP-19; APP-30; APP-32; no duplicar SP ni reemplazar obligación existente.
- **Rol propuesto:** Seguridad + desarrollo + QA + responsable datos
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín — máx —
- **Estado libro:** Propuesto; visual demostrativo / producción pendiente
- **Dependencias:** ADM-PRI-01; responsable datos; custodia y bloqueo legal
- **Historia:** Como administrador autorizado de formación, quiero solicitudes de datos y eliminación controlada para gestionar formación, acceso y evidencias con control.
- **Criterios (DoD del libro):** Solicitudes de datos: registrar/verificar identidad, asignar, aprobar/rechazar, exportar/eliminar según decisión; evidencia de cada transición y plazos a aprobar. Eliminación bloqueada por retención/obligación/evidencia; minimización/anonimización solo autorizada; no borrar evaluaciones históricas por simple baja. Prototipo no ejecuta borrado institucional real.

### ADM-PRI-03 — Registro de privacidad de plugins

- **Sprint sugerido / vigente:** 21 / S21–S23
- **Épica:** E2 — administración académica
- **Alcance / prioridad:** Ampliación candidata por estimar / P1 por validar
- **Tipo / decisión:** Propuesta; conciliación no aditiva con padres · Ampliación candidata por estimar; desglosar delta frente a AMP-PLG-01; APP-19; APP-30; no duplicar SP ni reemplazar obligación existente.
- **Rol propuesto:** Seguridad + analista + desarrollo + QA
- **SP inicial / ROM extra:** vacío (no interpretar como cero) / mín — máx —
- **Estado libro:** Propuesto; visual demostrativo / producción pendiente
- **Dependencias:** ADM-PRI-01; catálogo controlado AMP-PLG; seguridad TI
- **Historia:** Como administrador autorizado de formación, quiero registro de privacidad de plugins para gestionar formación, acceso y evidencias con control.
- **Criterios (DoD del libro):** Registro de privacidad de plugins: inventariar extensión/versión, datos tratados, destinatario, retención, permisos, dueño y aprobación; impedir activación sin revisión. Vincular penalizaciones, SCORM y BI cuando aplique; no autoriza nuevos proveedores ni conexión externa.
