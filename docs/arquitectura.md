# Arquitectura — AESE Operación SE

Estado: **decisión de conservación**, no rediseño. Pendiente de revisión DOCSE/TI (ARQ-01/ARQ-02, PREP-15/18/20). No se implementa en esta ejecución.

## 1. Decisión

**Conservar** la solución existente:

- ASP.NET Core 8 / C#
- EF Core 8
- SQL Server (objetivo institucional) + SQLite solo desarrollo local
- ASP.NET Core Identity (puente; **no equivale** a AD ICE)
- Despliegue IIS (objetivo; no verificado aquí)
- API REST `/api/v1` para integración futura
- UI Razor MVC con marca ICE; reutilizar navegación/interacciones de `referencias/prototipo` donde encaje, **sin** sustituir el backend

**No** se adopta Moodle, ni se reescribe a React/Vite como sistema productivo, ni se cambia de motor de base sin justificación y aprobación.

Versiones de Windows Server, IIS, SQL Server, licencias Power BI, conectividad, AD/M365 y mecanismo de embedding: **por confirmar con TI ICE**. No se presuponen.

## 2. Vista lógica (propuesta alineada al código actual)

```
[Navegador ICE]
    ├── Razor MVC (expediente, LMS, sesiones OTS, catálogo, reportes CSV)
    └── (futuro) informes Power BI incrustados o enlace autorizado — AMP-BI, PREP-13

[OtsEval.Web]
    ├── Autorización por rol y (futuro) por objeto / contexto de curso
    ├── Identity cookies (+ futuro OpenID Connect / Entra ID)
    └── API /api/v1 (sessions, operators, competencies, courses, ingest)

[OtsEval.Domain]     reglas y entidades
[OtsEval.Infrastructure]
    ├── AppDbContext
    ├── Identity
    └── archivos de evidencia (almacenamiento a definir con TI)

[SQL Server]         productivo / preproducción
[SQLite]             solo desarrollo; no es la base F3 institucional
```

Módulos de dominio (no necesariamente microservicios):

1. Identidad y auditoría  
2. Expediente del operador (F1)  
3. Competencias / DNC / brechas  
4. Formación y contenidos (F2)  
5. Evaluación OTS (F3) — **sin** control del simulador  
6. Programa anual y solicitudes  
7. Certificación (decisión humana)  
8. Administración académica (ADM: incremento neto, no segundo LMS)  
9. Adaptadores: SCORM, Power BI, mensajería, AD — **etiquetados** hasta integración real  

## 3. Modelos de escala (propuestos, no homologables)

| Modelo | Escala | Uso |
| --- | --- | --- |
| DNC requerido | 1–5 | Perfil / estándar versionado |
| DNC observado | 0–5 (0 = no demostrado) | Evaluación de competencia |
| Rúbrica OTS | 1–4 | Sesión de simulador |
| Calificación académica | 0–100 | Libro ADM-CAL; no convierte DNC ni OTS |

Completar un curso o asistir **no** cierra brecha ni certifica. Requiere reevaluación, evidencia y validación autorizada. Conservar histórico; no sobrescribir observaciones.

## 4. Identidad y permisos

Actual: cookie Identity, cuatro roles, políticas MVC. Fallback: usuario autenticado.

Faltante (PREP-20, APP-22/23/30):

- Atributos AD vs campos locales editables  
- MFA institucional (no solo token Identity)  
- Autorización por objeto (curso, cohorte, evidencia)  
- Pruebas positivas y negativas por rol (ocultar botón ≠ denegar API)  

No asumir multiempresa/multitenant.

## 5. Datos y persistencia

Hoy: `EnsureCreated` + wipe si faltan tablas nuevas. **Inaceptable** para preproducción.

Objetivo:

- Migraciones EF revisadas, versionadas, con rollback documentado  
- Proveedor SQL Server en ambientes ICE  
- Auditoría actor / fecha / motivo en cambios críticos  
- Evidencias con retención; solicitudes ADM-PRI no borran evidencia histórica automáticamente  
- Semillas sintéticas; nunca personas reales ni secretos  

## 6. Integraciones (adaptadores)

| Integración | Estado | Etiqueta obligatoria |
| --- | --- | --- |
| Simulador OTS | No hay API | Fuera de alcance de control |
| SCORM | Ausente | Spike AMP-SCO / PREP-12; un ZIP no demuestra runtime |
| Power BI | Ausente | PREP-13; captura ≠ embedding |
| AD / M365 / Graph | Paquetes NuGet | Adaptador de desarrollo hasta prueba con tenant no productivo |
| Mensajería | Ausente | Texto interno asíncrono; sin correo/SMS no aprobado |
| Plugins | Ausente | Catálogo controlado; no marketplace |

Toda pantalla de maqueta que simule estas integraciones debe seguir etiquetada **simulación**.

## 7. Despliegue y entornos

Objetivos del libro (no evidencias):

- Infraestructura preparada: 10/06/2027  
- Paquete instalable preproducción: 24/06/2027  
- Configuración conjunta TI: 25/06–01/07/2027  
- Recepción técnica: 02/07/2027 (IIS, SQL, Power BI) — ver Laboratorio IIS; **no** implica que ADM esté cerrada en julio  

Entornos separados (dev / test / preprod / prod), runbook IIS, monitoreo y transferencia: OPS-01/02; no verificados.

Disponibilidad 99,5 % (condiciones específicas 2.E): método, período y ambiente **por confirmar**; una prueba corta no demuestra el nivel.

## 8. Relación con la maqueta React

Reutilizar: información arquitectónica de navegación, flujos de expediente/DNC/programa, administración visual, marca ICE.

No reutilizar como: estado de verdad, modelo de datos, seguridad, SCORM, BI, respaldos JSON sintéticos.

## 9. Decisiones abiertas (no inventar precedencia)

1. Versión SCORM y reproductor.  
2. Modalidad Power BI (workspace, RLS, embed vs enlace).  
3. Tenant AD/M365 de prueba y mapeo de atributos.  
4. RPO/RTO y cifrado en reposo.  
5. Estimación neta ADM vs padres APP-*.  
6. Cierre adelantado a 30/11/2027 vs M14 contractual 30/12/2027.

Hasta resolverlas, el código permanece en la base .NET documentada aquí.
