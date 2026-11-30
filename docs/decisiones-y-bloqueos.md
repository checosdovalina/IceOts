# Decisiones y bloqueos

Las decisiones siguientes son **técnicas de conservación** o **registros de conflicto**. No sustituyen actas ICE. Donde hay conflicto de fuentes, **no se inventa precedencia contractual**.

## Clasificación de afirmaciones

| Tipo | Qué es | Ejemplo |
| --- | --- | --- |
| Obligación contractual | Condiciones específicas E1/E2/E3 y admisibilidad | F1.1–11, F2, F3.1–8, 80 h E3, C#/.NET/SQL/IIS, 99,5 % |
| Decisión funcional del usuario (planificación) | Libro maestro / capturas 08-nov-2026 | 19 ADM; cierre objetivo 30-nov-2027 |
| Propuesta adicional | AMP-*; motor evaluaciones; SCORM; BI; mensajería; plugins | Requiere PREP-04 |
| Pendiente | PREP-01..; gates ADM-G01..04; TI | Fechas, licencias, tenant, SP neto |

## Decisiones registradas en esta ejecución (análisis)

| ID | Decisión | Estado |
| --- | --- | --- |
| D-ARQ-01 | Conservar OtsEval ASP.NET Core 8 / SQL Server / IIS; no reescribir desde React | Propuesta de líder técnico; pendiente ARQ-01 con TI/DOCSE |
| D-ARQ-02 | Maqueta `referencias/prototipo` = referencia UX, no sistema | Aplicada a la documentación |
| D-ARQ-03 | No Moodle / no garantía `.mbz` | Conforme al libro |
| D-DOM-01 | Escalas DNC / OTS / 0–100 no se convierten entre sí | Propuesto; gate 24/12/2026 |
| D-DOM-02 | Asistencia o curso completo no cierra brecha ni certifica | Regla de dominio del prompt y DET-DNC-06 |
| D-CAL-01 | Calendario vigente = 28 sprints; no el prompt antiguo de 30 | Aplicada; inconsistencia Inicio.csv reportada |
| D-ADM-01 | ADM-CUR/CAL/USR/PER/PRI son incremento **neto** frente a padres APP-* | Pendiente estimación y ADM-G01 |
| D-SEC-01 | Adaptadores ficticios etiquetados; no declarar integración por UI | Norma de trabajo |

## Conflictos y fuentes no leídas

| Conflicto | Fuentes | Tratamiento |
| --- | --- | --- |
| 30 vs 28 sprints | Inicio.csv vs Sprints.csv | Se sigue Sprints.csv (28 + 5 días admin) |
| Cierre 30/11/2027 vs M14 30/12/2027 | Plan usuario vs condiciones específicas | Objetivo adelantado **requiere formalización**; M14 se conserva como referencia |
| Presupuesto 12 meses vs 31 días extra | Inicio / Costos | Efecto monetario vacío |
| Propuesta Volto vs cartel | PDF no extraído vs DOCX contractuales | PDF **sin leer**; no se usa como cláusula |
| Maqueta “estado real” en Inicio.csv vs código OtsEval | Libro describe maqueta Figma; el repo tiene .NET | Ambos ciertos: maqueta ≠ producto; OtsEval es desarrollo local no aceptado |
| F3 “núcleo OtsEval” metodología vs cobertura E2 | DOC metodología vs condiciones | Hay prototipo F3; F1/F2/AD/BI/IIS/E1/E3 incompletos |

## Bloqueos (PREP y gates)

Críticos del libro (estado «Pendiente de registro» en CSV; fórmulas de semáforo no calculadas aquí):

- **PREP-01** notificación/orden de inicio y fecha oficial  
- **PREP-02** expediente contractual definitivo  
- **PREP-03** RACI nominativo  
- **PREP-04** formalizar ampliaciones (SCORM, BI, mensajería, plugins, evaluaciones)  
- **PREP-05..08** equipo, estimación, capacidad, costos  
- **PREP-12..16** SCORM, Power BI, mensajería, plugins, motor evaluaciones  
- **ADM-G01..04** conciliación, modelo, pruebas, capacidad residual — **revisiones propuestas, no aprobaciones**

Bloqueos técnicos observados en código:

1. Ausencia de migraciones EF y wipe de SQLite.  
2. Sin suite de pruebas.  
3. Identity local ≠ AD ICE.  
4. SQL Server / IIS / TLS / tenant no confirmados.  
5. GECO 5.1–5.3 ausente (E3).  
6. PDF Volto no legible en este entorno.

## Incremento neto ADM (pendiente de números)

Padres a no duplicar:

| ADM | Padres del libro | Delta típico (cualitativo; **sin SP**) |
| --- | --- | --- |
| ADM-CUR-01 | APP-10, APP-28 | Jerarquía categorías, archivar, borrar solo borradores |
| ADM-CUR-02 | APP-08, APP-09, APP-10 | Solicitudes con motivo; participantes sitio/curso |
| ADM-CUR-03 | APP-10, APP-28 | Defaults y campos personalizados versionados |
| ADM-CUR-04 | APP-09, APP-10, APP-27 | Grupos vs cohortes |
| ADM-CUR-05 | APP-10, APP-11, AMP-SCO-01 | Banco de contenido / selector; no runtime SCORM |
| ADM-CUR-06 | APP-10, APP-26, APP-32 | CSV masivo; JSON prototipo ≠ .mbz |
| ADM-CUR-07 | APP-25, OPS | Restauración académica aislada; no sustituye backup SQL |
| ADM-CAL-01 | APP-06, APP-10, AMP-EVA-01 | Libro 0–100 y pesos; no DNC/OTS |
| ADM-CAL-02 | APP-28, APP-06 | Letras/escalas versionadas |
| ADM-CAL-03 | APP-19, APP-20, APP-32 | Informes/historial; BI no sustituye transaccional |
| ADM-CAL-04 | AMP-EVA, AMP-PLG, APP-28 | Penalizaciones de catálogo; no plugins arbitrarios |
| ADM-USR-01 | APP-27, APP-22, APP-30 | Preferencias/perfil/imágenes; AD vs local |
| ADM-USR-02 | APP-27, APP-09 | Cohortes ≠ roles |
| ADM-USR-03 | APP-26, APP-27, APP-19 | Importación; no crea AD |
| ADM-PER-01 | APP-30 | Roles contextuales |
| ADM-PER-02 | APP-19, APP-30 | Comprobación e informes de permiso |
| ADM-PRI-01 | E2.E; políticas | Políticas versionadas / aceptaciones |
| ADM-PRI-02 | retención | Solicitudes y eliminación controlada |
| ADM-PRI-03 | plugins | Inventario de datos de plugins |

Hitos afectados si se aprueba ADM: S06–S22 y JUL no absorben ADM completa. Riesgo: sobrecarga S10–S21 sin PREP-05/07.

Datos faltantes para estimar: dedicaciones nominativas, ausencias, horas por rol, tarifas, licencias, solape real con código OtsEval ya escrito.

## Primer incremento de software (ejecutado 10-nov-2026 sobre el avance OtsEval)

IDs: **APP-01 parcial + APP-03**. No se reinició S01 ni se tocó ADM/React/producción.

Hecho: migraciones EF, eliminación del wipe SQLite, validación de alta de expediente, brechas históricas, API `/api/v1/operators` con política Audit, regla de dominio curso≠certifica, 6 pruebas automatizadas.

Sigue abierto: GOV/AN S01 (documental ICE), AD/IIS/SQL productivo, desactivar perfil, historial de cambios de ficha, UAT.

**Siguiente incremento recomendado (no iniciado):** APP-04/APP-05 (catálogo de competencias y asignación vigente al expediente) **o**, si el PO prioriza gobierno, S01 GOV-01/02 y AN-01/02.
