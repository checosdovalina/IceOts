# 1.2.2 — Cómo se cubre cada requisito y qué se implementa

Los nueve requisitos pueden cubrirse por **distintos miembros**. El ingeniero eléctrico IE-01 **no sustituye** al ingeniero de sistemas: entra como dueño de dominio en el equipo del aplicativo (historias, aceptación, criterios OTS, carga de datos DOCSE).

Solución de producto: **Sitio AESE_Operación SE** sobre ASP.NET Core (C# / .NET), SQL Server, IIS, Identity + Active Directory ICE, API REST, Power BI / M365. Base ya existente: prototipo **OtsEval** (evaluación OTS). Hay que construir expediente de operador (F1) y LMS (F2).

---

## Cómo empezar (igual para todos los incisos)

1. Taller de arranque (semana 1–2) con DOCSE, IE-01 e IS-01: inventario de insumos, roles, ambientes ICE.
2. Backlog inicial (INVEST) firmado por IE-01 y Administrador de Contrato.
3. Arquitectura de referencia (C4: contexto, contenedores, componentes) y modelo de datos v0.
4. Sprints de 2 semanas; DEMO a DOCSE cada sprint; Definition of Done incluye seguridad y trazabilidad.
5. Cada requisito i–ix queda con **un responsable nominado** y **una carta de empleador/cliente** verificable.

---

## i. Desarrollo de arquitectura e implementación de soluciones

**Qué pide DOCSE:** alguien que haya diseñado e implantado sistemas, no solo programado pantallas.

**Quién:** IS-01 (líder técnico), respaldo IS-02.

**Cómo se empieza**

- Diagrama de contexto: Sitio AESE, SQL Server ICE, AD, M365, Power BI, OTS (evidencias), eventual IA/video-análisis.
- Decisión de capas: Domain / Infrastructure / Web (ya usada en OtsEval).
- Ambientes: desarrollo, pruebas ICE, producción IIS.
- NFR: 99,5 %, responsivo, concurrente, copias 02:00.

**Solución a implementar**

- Arquitectura web .NET en IIS, SQL Server, API `/api/v1`, ingest `analytics/ingest` para IA futura.
- Tres bounded contexts: **Expediente**, **LMS**, **Evaluación OTS**.
- Configuración dinámica (formularios, escalas, competencias) para no rediseñar al crecer.
- Entrega de código fuente al ICE.

**Evidencia para carta:** nombre del sistema, cliente, si diseñó la arquitectura, si lo puso en producción, stack (.NET / SQL Server / IIS).

---

## ii. Modelos de gestión y gobierno de datos

**Qué pide DOCSE:** manejo y modelado de bases de datos **y** modelos de información (quién es dueño del dato, calidad, retención, trazabilidad).

**Quién:** IS-03 (datos), respaldo IS-01. IE-01 valida el modelo de información operativa (competencia, evento, error, simulación).

**Cómo se empieza**

- Catálogo de entidades del pliego (persona, puesto, competencia, brecha, curso, sesión OTS, evidencia, certificado).
- Matriz de dueños: DOCSE (dominio), Administrador (plataforma), Auditor (consulta).
- Política de retención (auditoría y evidencias sensibles; en prototipo 2555 días como punto de partida institucional).
- Clasificación: público / interno / sensible (evaluaciones, errores operativos).

**Solución a implementar**

- Modelo relacional SQL Server con claves, índices únicos (códigos de sesión, competencia, ejercicio).
- Entidades auditables (`CreatedBy`, `ModifiedAt`, `IsDeleted`).
- Bitácora de negocio: login, descarga, cambio de contenido, evaluación.
- Versionado de materiales didácticos y vigencia.
- Linaje: competencia → entrenamiento → evaluación → resultado → certificación.

**Evidencia para carta:** modeló un modelo de información o un gobierno de datos (no solo “usé SQL”).

---

## iii. Diseño y desarrollo de bases de datos

**Qué pide DOCSE:** diseño físico/lógico y construcción de la BD.

**Quién:** IS-03, respaldo IS-01.

**Cómo se empieza**

- ER del expediente (F1), LMS (F2) y OTS (F3).
- Convención de nombres, tipos, integridad referencial, `ON DELETE` restrictivo en árboles (objetivos).
- Script de migración a SQL Server ICE; seed solo de catálogos, no de datos personales reales.

**Solución a implementar**

- SQL Server como motor de producción (SQLite solo en laboratorio).
- Tablas ya existentes OTS: competencias, criterios, secuencias, sesiones, evidencias, certificaciones.
- Nuevas: `OperatorProfile`, `WorkExperience`, `TrainingRecord`, `OperationalEvent`, `OperationalError`, `ManualNonCompliance`, `SiteVisit`, `Course`, `CourseVersion`, `Enrollment`, `LessonProgress`.
- Índices y copias de seguridad (`BackupCron`). Recuperación ante fallas documentada en el manual de mantenimiento.

**Evidencia para carta:** diseñó esquema, escribió scripts, administró SQL Server o equivalente.

---

## iv. Historias de usuario o levantamiento de requerimientos

**Qué pide DOCSE:** análisis de necesidad, no solo código. El ciclo 2.2 del cartel empieza aquí.

**Quién:** IS-04 (analista) **con IE-01 obligatorio** (dominio eléctrico y OTS).

**Cómo se empieza**

- Talleres por funcionalidad: F1 expediente, F2 cursos, F3 OTS, reportes, seguridad.
- Formato de historia: *Como [rol ICE] quiero [acción] para [valor DOCSE]*, criterios de aceptación Gherkin, NFR, datos de prueba ICE.
- Trazabilidad: historia → criterio pliego → pantalla → tabla → prueba de aceptación ICE.
- IE-01 firma el backlog de dominio (competencias, escenarios, Manual de Operación).

**Solución a implementar**

- Backlog en sprints; prototipos navegables antes de cerrar F1/F2.
- Roles de historia: Administrador, Instructor, Estudiante (operador), Auditor-jefatura, Especialista HF.
- Criterios de aceptación alineados al pliego (p. ej. bitácora de instructor: fecha, nombre, escenario, participante, comentario).

**Evidencia para carta:** levantó requerimientos o escribió HU en un aplicativo real; IE-01: validó requerimientos de operación/OTS.

---

## v. Diseño de interfaces de usuario (UI/UX)

**Qué pide DOCSE:** diseño de interfaz y experiencia, no solo CSS suelto.

**Quién:** IS-05, validación de jefatura/instructor con IE-01 (flujo de sesión OTS en sala).

**Cómo se empieza**

- Mapas de flujo: login AD → expediente → curso → sesión OTS en vivo (varios evaluadores) → debriefing → reporte.
- Wireframes desktop (sala de control / oficina) y prueba en tablet (el cartel pide móvil).
- Lineamientos de marca ICE (colores, logos) aplicados al layout.
- Accesibilidad de lectura en sala (contraste, tipografía, no depender de hover).

**Solución a implementar**

- UI responsiva MVC (o Razor + componentes) con `_Layout` institucional ICE.
- Diseño para **evaluación colaborativa en tiempo de simulador**: captura rápida de observación sin salir del escenario.
- Dashboards de KPIs (horas, brechas, cumplimiento, evolución).
- Restricción visual de descargas sensibles según rol.

**Evidencia para carta:** diseñó UI/UX de un sistema en uso (wireframes, prototipo, o producto).

---

## vi. Desarrollo del frontend y del backend de una aplicación web

**Qué pide DOCSE:** capacidad full-stack web.

**Quién:** IS-01 / IS-02 (backend), IS-05 (frontend). Puede ser la misma persona si el CV lo sostiene.

**Cómo se empieza**

- Vertical slice 1: login + catálogo de competencias + una sesión OTS (ya hay camino en OtsEval).
- Vertical slice 2: alta de operador y una brecha.
- Vertical slice 3: un curso con una lección y progreso.

**Solución a implementar**

- Backend: controladores ASP.NET, servicios, EF Core, autorización por políticas (`AdminOnly`, `Instructors`, `Audit`).
- Frontend: vistas por módulo F1/F2/F3, validación anti-forgery, JSON para APIs.
- Pruebas: unitarias, integración, funcionales, rendimiento, aceptación ICE (ciclo 2.2).

**Evidencia para carta:** desarrolló front **y** back, o el equipo cubre ambos con dos cartas.

---

## vii. Desarrollo de APIs para exponer funcionalidades y datos

**Qué pide DOCSE:** APIs de intercambio, no solo la web.

**Quién:** IS-02, respaldo IS-01.

**Cómo se empieza**

- Contrato OpenAPI (Swagger ya previsto en OtsEval).
- Recursos: sesiones, competencias, indicadores, expediente (lectura por rol), ingest de analítica.
- Autenticación de API (cookie de aplicación + API key solo para ingest de IA, a sustituir por AD/app registration ICE).

**Solución a implementar**

- `GET /api/v1/sessions`, `GET /api/v1/competencies`, `GET /api/v1/indicators`.
- `POST /api/v1/analytics/ingest` para video-análisis / IA futura (requisito G del pliego).
- Endpoints de expediente y LMS en la misma versiónada `v1`.
- Consumo futuro Power BI / M365 sobre la API o vistas SQL gobernadas.

**Evidencia para carta:** diseñó o publicó APIs de un sistema (REST, documentación, consumidores).

---

## viii. Autenticación, cifrado de datos y prevención de ataques

**Qué pide DOCSE:** seguridad de la aplicación, no un antivirus de oficina.

**Quién:** IS-01 o perfil seguridad; no dejarlo “implícito”.

**Cómo se empieza**

- Matriz de roles del cartel: Administrador, Instructor, Estudiante, Auditor-jefatura.
- Hardening: MFA administradores, AD ICE, TLS, secretos fuera del código.
- Amenazas: IDOR en expedientes, descarga de errores operativos, CSRF, inyección, fuerza bruta.

**Solución a implementar** (ya esbozada en prototipo; hay que cerrarla en ICE)

- Autenticación usuario/contraseña **e** integración Active Directory.
- MFA para administradores (`RequireMfaForAdministrators`).
- Cookies HttpOnly + Secure; HSTS; lockout a 5 intentos; contraseña mínima 8 con complejidad.
- Cifrado en tránsito (TLS); cifrado en reposo (SQL TDE / BitLocker en servidor ICE — coordinar con ICE).
- Restricción de descarga de contenidos sensibles.
- Bitácora: inicios de sesión, descargas, modificaciones, evaluaciones.
- Autorización por política; evidencias `IsSensitive`.
- No dejar `AllowAnonymous` en ingest de producción sin rotación de clave y red restringida.

**Evidencia para carta:** implementó auth (AD/Identity), TLS, roles, o hardening en un aplicativo.

---

## ix. Metodología ágil de desarrollo

**Qué pide DOCSE:** forma de trabajar verificable, no “somos ágiles” en una diapositiva.

**Quién:** IS-01 como Scrum Master o coach; todo el equipo participa; IE-01 es Product Owner de dominio.

**Cómo se empieza**

- Scrum de 2 semanas, o Kanban si DOCSE no puede sprint review fijo: declararlo.
- Artefactos: backlog priorizado, sprint goal, DoD, burndown, retrospectiva.
- Roles: PO (IE-01 + enlace DOCSE), SM (IS-01), Developers (IS-0n).
- Ceremonias: planning, daily corta, review con DOCSE, retro.

**Solución a implementar**

- 14 meses ≈ 28 sprints; mes 9 incluye E3 (instructores) sobre prototipo estable.
- Incrementos: M1–2 análisis y arquitectura; M3–6 F3 endurecido + F1; M7–10 F2 + reportes; M11–12 pruebas ICE; M13–14 producción, carga de datos, manual.
- Cada HU de iv entra al sprint; sin HU aceptada por IE-01 no se desarrolla dominio eléctrico.

**Evidencia para carta:** el firmante describe sprints, roles o ceremonias en un proyecto real (no un curso Scrum aislado, salvo que se complemente con proyecto).

---

## Nota — participación de IE-01 en el equipo del aplicativo

| Ritual / entregable | Qué hace el ingeniero eléctrico |
| --- | --- |
| Inception y HU (iv) | Traduce operación en tiempo real, post-operativo, supervisión y Manual de Operación a criterios de aceptación |
| Modelo de datos (ii–iii) | Valida catálogos de competencias, eventos relevantes, errores, visitas a plantas |
| UI de sesión OTS (v–vi) | Prueba que se pueda evaluar en simulador sin perder el escenario |
| API / reportes (vii) | Define indicadores que importan a DOCSE |
| Seguridad (viii) | Clasifica qué es sensible (errores, evaluaciones) |
| Ágil (ix) | Product Owner de dominio; acepta o rechaza incrementos de F1 y F3 |
| Carga de datos (ciclo 2.2.9) | Supervisa perfiles de operadores, cursos y evaluaciones ICE |

La carta de asignación del oferente debe nombrarlo **explícitamente** en el equipo E2, no solo en E1 y E3.

---

## Carta de verificación (cierre del cartel)

ICE verificará. Cada carta de i–ix (o una carta que cubra varios requisitos de **la misma persona**) debe llevar:

- Membrete de la compañía **emisora** (empleador o cliente, no el oferente hablando de sí mismo)
- Nombre y **firma** del responsable
- Número de teléfono
- Correo electrónico
- Dato de localización: puesto del firmante, dirección, nombre del proyecto, fechas

Plantilla corta por requisito (repetir o combinar):

```
[MEMBRETE]

Certifico que [NOMBRE], cédula [N], en el proyecto [X] de [EMPRESA/CLIENTE]
durante [mes/año–mes/año], desempeñó [requisito i / ii / …] de la siguiente forma:
[hechos: arquitectura implantada / modelo de datos / SQL Server / HU / UI / front-back /
API / AD y cifrado / Scrum].

Autorizo al ICE a verificar esta información.

[Nombre] [Puesto] Tel: [ ] Correo: [ ]
```
