# Punto 3 — Equipo técnico nominado (admisibilidad)

El ingeniero eléctrico de potencia es **una sola persona** y debe constar en E1, E2 y E3. Los requisitos de software (i–ix) sí pueden fraccionarse entre miembros.

Sustituir los corchetes por personas reales. No nominar a quien no pueda ser verificado.

## Organigrama mínimo admisible

| Código | Rol en la oferta | Perfil cartel | Entregables |
| --- | --- | --- | --- |
| IE-01 | Líder de dominio DOCSE / instructor OTS | Ing. eléctrico o afín, énfasis potencia (1.1 + nota 1.2) | E1 + E2 + E3 |
| IS-01 | Líder técnico del aplicativo | Ing. sistemas o afín, ≥ 3 años desarrollo (1.2.1) | E2 |
| IS-02 | Arquitectura, backend, API, autenticación | Cubre i, vi, vii, viii (y ix si aplica) | E2 |
| IS-03 | Datos y SQL Server | Cubre ii, iii | E2 |
| IS-04 | Requerimientos / analista | Cubre iv | E1 apoyo + E2 |
| IS-05 | UI/UX y frontend | Cubre v, vi | E2 |

IS-01 puede ser la misma persona que IS-02 si el CV demuestra los 3 años **y** arquitectura/API/seguridad. No inflar la plantilla: ICE verifica dedicación.

## Matriz de cobertura 1.2.2 (marcar un responsable primario)

| Requisito DOCSE | Primario | Respaldo | Evidencia (proyecto, años, stack) |
| --- | --- | --- | --- |
| i. Arquitectura e implementación de soluciones | IS-0_ | | |
| ii. Gobierno y modelado de datos | IS-0_ | | |
| iii. Diseño y desarrollo de bases de datos | IS-0_ | | |
| iv. Historias de usuario / levantamiento | IS-0_ | IE-01 (dominio eléctrico) | |
| v. UI/UX | IS-0_ | | |
| vi. Frontend y backend web | IS-0_ | | |
| vii. APIs | IS-0_ | | |
| viii. Autenticación, cifrado, prevención de ataques | IS-0_ | | |
| ix. Metodología ágil | IS-0_ | | |

Stack a declarar (alineado al cartel): C# / .NET, SQL Server, IIS, integración Microsoft 365 / Power BI / Active Directory.

## Dedicación del ingeniero eléctrico (obligatoria en los tres entregables)

| Entregable | Función de IE-01 | Producto visible |
| --- | --- | --- |
| E1 Estrategia documental | Valida perfiles, competencias de tiempo real/post-operativo/supervisión, certificación y escenarios | Firma técnica de perfiles y matriz |
| E2 Aplicativo | Product owner de dominio: expediente de operador, criterios OTS, rúbricas, carga de datos ICE | Historias de usuario y aceptación funcional |
| E3 Capacitación 80 h | Instructor titular de los cuatro objetivos específicos | Planes de lección 5.2 y evaluación 5.3 |

## Carta de asignación de equipo (membrete del oferente)

```
[MEMBRETE DEL OFERENTE]

San José, [fecha]

El suscrito [REPRESENTANTE], [puesto], nominamos al siguiente equipo para el cartel
[NÚMERO], y declaramos que las personas estarán disponibles en los plazos de 9 y 14 meses.

1. [NOMBRE IE-01], Ingeniero eléctrico, líder de dominio. Participa en los tres entregables.
2. [NOMBRE IS-01], Ingeniero en sistemas, líder del aplicativo.
3. [resto]

Autorizamos al ICE a verificar títulos, certificaciones y cartas de referencia.

[Firma] [Teléfono] [Correo]
```
