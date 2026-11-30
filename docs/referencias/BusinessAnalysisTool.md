# Revisión: BusinessAnalysisTool (GitHub)

| Campo | Valor |
| --- | --- |
| URL | https://github.com/checosdovalina/BusinessAnalysisTool |
| Origen | Replit (`OTS Energy`); TypeScript; actualización GitHub ~16-oct-2026 |
| Rol respecto a AESE | Prototipo de dominio (DNC, programa anual, simulador, reportes). **No** es el entregable ICE |
| Fecha de revisión | 18-nov-2026 |

## Qué es

Aplicación **React 19 + Express + PostgreSQL (Neon) + Drizzle**. Hay API REST, esquema persistente, pruebas de rutas DNC/reportes y pantallas (dashboard, operadores, DNC, programa anual, solicitudes, escenarios, sesiones, reportes, empresas).

No es C# / .NET / SQL Server / IIS. No sustituye OtsEval.

## Qué se puede adaptar a OtsEval (.NET)

| Idea del prototipo | Destino contractual | Cómo adaptarla |
| --- | --- | --- |
| Perfiles de puesto + competencias + evaluación 1–5 / observado 0–5 | F1.2–F1.3, DET-DNC | APP-04/APP-05 en entidades ya existentes; no copiar `company_id` |
| Programa anual, actividades, horas, reevaluación | DET-PAN, APP-08/09 | Nuevo módulo en ASP.NET; asistencia ≠ cierre de brecha |
| Solicitudes de entrenamiento → sesión | APP-08 | Flujo en C# con roles ICE |
| Escenarios, pasos, sesiones | F3.2–F3.4 | Ya hay `Scenario`/`Exercise`/`TrainingSession`; enriquecer UX, **sin** API del simulador real |
| Reportes por persona/ciclo | 2.B | Razor + export; Power BI aparte (PREP-13) |
| Estética navy / control-room | 2.F | Ya iniciada en `site.css`; no traer Tailwind/Shadcn al runtime ICE |

## Qué no se porta tal cual

- **Multiempresa** (`companies`, `super_admin`): el plan AESE no asume plataforma multiempresa.
- **Roles** `trainer`/`student` vs Administrador, Instructor, Estudiante, AuditorJefatura.
- Referencias **CENACE** / es-MX: el cartel es ICE/DOCSE Costa Rica.
- PostgreSQL + Express + JWT/localStorage: el cartel pide C#, SQL Server, IIS, Identity/AD.
- `simulator/run` con puntos `isCorrect`: no es control del OTS institucional ni evidencia F3.6 de video real.
- LMS F2 (repositorio PDF/video, certificados de curso): **casi no está** en este repo; OtsEval ya tiene una rebanada LMS.

## Decisión

Conservar **OtsEval ASP.NET Core 8**. Usar este GitHub como **especificación viva de flujos DNC/programa/OTS**, no como base a reescribir. El siguiente incremento de código sigue siendo catálogo y asignación de competencias (APP-04/APP-05), tomando las reglas 1–5 / 0–5 de este prototipo sin homologar rúbrica OTS 1–4.
